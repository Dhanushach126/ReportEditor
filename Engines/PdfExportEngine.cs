using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Xps.Packaging;
using ReportFusion.Models;

namespace ReportFusion.Engines
{
    public class PdfExportEngine
    {
        /// <summary>
        /// Creates a high-fidelity WPF FixedDocument from a list of generated report pages.
        /// </summary>
        public FixedDocument CreateFixedDocument(IEnumerable<Models.Page> pages)
        {
            var fixedDoc = new FixedDocument();

            foreach (var pageModel in pages)
            {
                var pageContent = new PageContent();
                var fixedPage = new FixedPage
                {
                    Width = pageModel.Width,
                    Height = pageModel.Height,
                    Background = Brushes.White
                };

                // Add background / margin container
                var canvas = new Canvas
                {
                    Width = pageModel.Width,
                    Height = pageModel.Height,
                    Background = Brushes.White,
                    ClipToBounds = true
                };

                // Render each overlay element
                foreach (var overlay in pageModel.Overlays)
                {
                    if (!overlay.IsVisible) continue;

                    UIElement? visual = CreateVisualElement(overlay);
                    if (visual != null)
                    {
                        Canvas.SetLeft(visual, overlay.X);
                        Canvas.SetTop(visual, overlay.Y);
                        Panel.SetZIndex(visual, overlay.ZIndex);
                        canvas.Children.Add(visual);
                    }
                }

                fixedPage.Children.Add(canvas);
                ((System.Windows.Markup.IAddChild)pageContent).AddChild(fixedPage);
                fixedDoc.Pages.Add(pageContent);
            }

            return fixedDoc;
        }

        /// <summary>
        /// Exports generated pages to an XPS document file.
        /// </summary>
        public void ExportToXps(IEnumerable<Models.Page> pages, string outputFilePath)
        {
            var fixedDoc = CreateFixedDocument(pages);
            if (File.Exists(outputFilePath))
            {
                File.Delete(outputFilePath);
            }

            using (var xpsDoc = new XpsDocument(outputFilePath, FileAccess.ReadWrite))
            {
                var writer = XpsDocument.CreateXpsDocumentWriter(xpsDoc);
                writer.Write(fixedDoc);
            }
        }

        /// <summary>
        /// Renders page to high-res PNG image.
        /// </summary>
        public void ExportToPng(Models.Page pageModel, string outputImagePath, int dpi = 300)
        {
            var canvas = new Canvas
            {
                Width = pageModel.Width,
                Height = pageModel.Height,
                Background = Brushes.White
            };

            foreach (var overlay in pageModel.Overlays)
            {
                if (!overlay.IsVisible) continue;
                UIElement? visual = CreateVisualElement(overlay);
                if (visual != null)
                {
                    Canvas.SetLeft(visual, overlay.X);
                    Canvas.SetTop(visual, overlay.Y);
                    canvas.Children.Add(visual);
                }
            }

            canvas.Measure(new Size(pageModel.Width, pageModel.Height));
            canvas.Arrange(new Rect(0, 0, pageModel.Width, pageModel.Height));
            canvas.UpdateLayout();

            double scale = dpi / 96.0;
            int pixelWidth = (int)(pageModel.Width * scale);
            int pixelHeight = (int)(pageModel.Height * scale);

            var rtb = new RenderTargetBitmap(pixelWidth, pixelHeight, dpi, dpi, PixelFormats.Pbgra32);
            rtb.Render(canvas);

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));

            using (var stream = File.Create(outputImagePath))
            {
                encoder.Save(stream);
            }
        }

        public UIElement? CreateVisualElement(OverlayElement overlay)
        {
            if (overlay is TextFieldOverlay textOverlay)
            {
                var border = new Border
                {
                    Width = textOverlay.Width,
                    Height = textOverlay.Height,
                    Background = ParseBrush(textOverlay.BackgroundColorHex),
                    BorderBrush = ParseBrush(textOverlay.BorderColorHex),
                    BorderThickness = new Thickness(textOverlay.BorderThickness),
                    Opacity = textOverlay.Opacity
                };

                var textBlock = new TextBlock
                {
                    Text = textOverlay.Text,
                    FontSize = textOverlay.FontSize,
                    FontFamily = new FontFamily(textOverlay.FontFamily),
                    Foreground = ParseBrush(textOverlay.ColorHex),
                    FontWeight = textOverlay.IsBold ? FontWeights.Bold : FontWeights.Normal,
                    FontStyle = textOverlay.IsItalic ? FontStyles.Italic : FontStyles.Normal,
                    TextWrapping = TextWrapping.Wrap,
                    HorizontalAlignment = textOverlay.TextAlignment switch
                    {
                        "Center" => HorizontalAlignment.Center,
                        "Right" => HorizontalAlignment.Right,
                        _ => HorizontalAlignment.Left
                    },
                    VerticalAlignment = textOverlay.VerticalAlignment switch
                    {
                        "Center" => VerticalAlignment.Center,
                        "Bottom" => VerticalAlignment.Bottom,
                        _ => VerticalAlignment.Top
                    }
                };

                if (textOverlay.IsUnderline)
                {
                    textBlock.TextDecorations = TextDecorations.Underline;
                }

                border.Child = textBlock;
                return border;
            }
            else if (overlay is ShapeOverlay shape)
            {
                if (shape.ShapeType == "Line")
                {
                    var line = new System.Windows.Shapes.Line
                    {
                        Stroke = ParseBrush(shape.StrokeHex),
                        StrokeThickness = shape.StrokeThickness,
                        Opacity = shape.Opacity
                    };

                    if (shape.LineOrientation == "Vertical")
                    {
                        line.X1 = 0; line.Y1 = 0;
                        line.X2 = 0; line.Y2 = shape.Height;
                    }
                    else
                    {
                        line.X1 = 0; line.Y1 = 0;
                        line.X2 = shape.Width; line.Y2 = 0;
                    }
                    return line;
                }
                else if (shape.ShapeType == "Ellipse")
                {
                    return new System.Windows.Shapes.Ellipse
                    {
                        Width = shape.Width,
                        Height = shape.Height,
                        Fill = ParseBrush(shape.FillHex),
                        Stroke = ParseBrush(shape.StrokeHex),
                        StrokeThickness = shape.StrokeThickness,
                        Opacity = shape.Opacity
                    };
                }
                else // Rectangle
                {
                    return new Border
                    {
                        Width = shape.Width,
                        Height = shape.Height,
                        Background = ParseBrush(shape.FillHex),
                        BorderBrush = ParseBrush(shape.StrokeHex),
                        BorderThickness = new Thickness(shape.StrokeThickness),
                        CornerRadius = new CornerRadius(shape.CornerRadius),
                        Opacity = shape.Opacity
                    };
                }
            }
            else if (overlay is ImageBoxOverlay img)
            {
                var border = new Border
                {
                    Width = img.Width,
                    Height = img.Height,
                    CornerRadius = new CornerRadius(img.CornerRadius),
                    BorderBrush = ParseBrush(img.BorderColorHex),
                    BorderThickness = new Thickness(img.BorderThickness),
                    Background = ParseBrush(img.BackgroundColorHex),
                    Opacity = img.Opacity,
                    ClipToBounds = true
                };

                if (!string.IsNullOrWhiteSpace(img.SharedImagePath) && File.Exists(img.SharedImagePath))
                {
                    try
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(img.SharedImagePath, UriKind.RelativeOrAbsolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();

                        var imageControl = new Image
                        {
                            Source = bitmap,
                            Stretch = img.StretchMode switch
                            {
                                "Fill" => Stretch.Fill,
                                "UniformToFill" => Stretch.UniformToFill,
                                "None" => Stretch.None,
                                _ => Stretch.Uniform
                            }
                        };
                        border.Child = imageControl;
                    }
                    catch
                    {
                        // Fallback placeholder if image load fails
                        border.Child = new TextBlock
                        {
                            Text = $"[Image: {System.IO.Path.GetFileName(img.SharedImagePath)}]",
                            HorizontalAlignment = HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center,
                            Foreground = Brushes.Gray,
                            FontSize = 11
                        };
                    }
                }
                else
                {
                    border.Child = new TextBlock
                    {
                        Text = "🖼 Image Placeholder",
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Foreground = Brushes.SteelBlue,
                        FontSize = 12,
                        FontWeight = FontWeights.SemiBold
                    };
                }
                return border;
            }
            else if (overlay is BarcodeOverlay barcode)
            {
                var border = new Border
                {
                    Width = barcode.Width,
                    Height = barcode.Height,
                    Background = ParseBrush(barcode.BackgroundHex),
                    BorderBrush = ParseBrush(barcode.BorderColorHex),
                    BorderThickness = new Thickness(barcode.BorderThickness),
                    Padding = new Thickness(4)
                };

                var panel = new StackPanel
                {
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                // Draw mock QR / barcode pattern
                var grid = new UniformGrid { Rows = 5, Columns = 5, Width = barcode.Width - 16, Height = barcode.Height - (barcode.ShowHumanReadableText ? 26 : 16) };
                for (int i = 0; i < 25; i++)
                {
                    bool filled = (i % 2 == 0 || i % 3 == 0 || i == 0 || i == 4 || i == 20 || i == 24);
                    grid.Children.Add(new Rectangle
                    {
                        Fill = filled ? ParseBrush(barcode.ForegroundHex) : Brushes.Transparent,
                        Margin = new Thickness(1)
                    });
                }
                panel.Children.Add(grid);

                if (barcode.ShowHumanReadableText)
                {
                    panel.Children.Add(new TextBlock
                    {
                        Text = barcode.ContentExpression.Length > 16 ? barcode.ContentExpression.Substring(0, 16) + "..." : barcode.ContentExpression,
                        FontSize = 8,
                        Foreground = ParseBrush(barcode.ForegroundHex),
                        HorizontalAlignment = HorizontalAlignment.Center,
                        Margin = new Thickness(0, 2, 0, 0)
                    });
                }

                border.Child = panel;
                return border;
            }
            else if (overlay is TableOverlay table)
            {
                var container = new Border
                {
                    Width = table.Width,
                    Height = table.Height,
                    BorderBrush = ParseBrush(table.BorderColorHex),
                    BorderThickness = new Thickness(table.BorderThickness > 0 ? table.BorderThickness : 1),
                    Background = ParseBrush(table.RowBackgroundHex)
                };

                var tableGrid = new Grid();
                tableGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(table.HeaderHeight) });

                int rowIndex = 1;
                foreach (var row in table.SampleRows)
                {
                    tableGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(table.RowHeight) });
                    rowIndex++;
                }

                // Add columns
                foreach (var col in table.Columns)
                {
                    tableGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(col.Width) });
                }

                // Render Header
                for (int c = 0; c < table.Columns.Count; c++)
                {
                    var colDef = table.Columns[c];
                    var headerCell = new Border
                    {
                        Background = ParseBrush(table.HeaderBackgroundHex),
                        BorderBrush = ParseBrush(table.BorderColorHex),
                        BorderThickness = new Thickness(0, 0, c < table.Columns.Count - 1 ? 1 : 0, 1),
                        Padding = new Thickness(6, 4, 6, 4)
                    };
                    var headerText = new TextBlock
                    {
                        Text = colDef.Header,
                        FontWeight = FontWeights.Bold,
                        Foreground = ParseBrush(table.HeaderForegroundHex),
                        FontSize = 12,
                        HorizontalAlignment = colDef.Alignment switch
                        {
                            "Right" => HorizontalAlignment.Right,
                            "Center" => HorizontalAlignment.Center,
                            _ => HorizontalAlignment.Left
                        }
                    };
                    headerCell.Child = headerText;
                    Grid.SetRow(headerCell, 0);
                    Grid.SetColumn(headerCell, c);
                    tableGrid.Children.Add(headerCell);
                }

                // Render Rows
                for (int r = 0; r < table.SampleRows.Count; r++)
                {
                    var rowData = table.SampleRows[r];
                    var rowBg = (r % 2 == 1) ? ParseBrush(table.AltRowBackgroundHex) : ParseBrush(table.RowBackgroundHex);

                    for (int c = 0; c < table.Columns.Count; c++)
                    {
                        var colDef = table.Columns[c];
                        var cell = new Border
                        {
                            Background = rowBg,
                            BorderBrush = ParseBrush(table.BorderColorHex),
                            BorderThickness = new Thickness(0, 0, c < table.Columns.Count - 1 ? 1 : 0, r < table.SampleRows.Count - 1 ? 1 : 0),
                            Padding = new Thickness(6, 4, 6, 4)
                        };

                        string cellValue = rowData.TryGetValue(colDef.BindingKey, out var val) && val != null ? val.ToString() ?? "" : "";
                        var cellText = new TextBlock
                        {
                            Text = cellValue,
                            Foreground = ParseBrush(table.RowForegroundHex),
                            FontSize = 11,
                            HorizontalAlignment = colDef.Alignment switch
                            {
                                "Right" => HorizontalAlignment.Right,
                                "Center" => HorizontalAlignment.Center,
                                _ => HorizontalAlignment.Left
                            }
                        };
                        cell.Child = cellText;
                        Grid.SetRow(cell, r + 1);
                        Grid.SetColumn(cell, c);
                        tableGrid.Children.Add(cell);
                    }
                }

                container.Child = tableGrid;
                return container;
            }

            return null;
        }

        public static Brush ParseBrush(string? hex)
        {
            if (string.IsNullOrWhiteSpace(hex)) return Brushes.Transparent;
            try
            {
                var color = (Color)ColorConverter.ConvertFromString(hex);
                return new SolidColorBrush(color);
            }
            catch
            {
                return Brushes.Transparent;
            }
        }
    }
}
