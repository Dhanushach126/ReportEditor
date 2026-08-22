using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ReportFusion.Engines;
using ReportFusion.Models;

namespace ReportFusion.Controls
{
    public partial class ReportCanvas : UserControl
    {
        public static readonly DependencyProperty TargetPageProperty =
            DependencyProperty.Register(nameof(TargetPage), typeof(Models.Page), typeof(ReportCanvas),
                new PropertyMetadata(null, OnTargetPageChanged));

        public static readonly DependencyProperty SelectedElementProperty =
            DependencyProperty.Register(nameof(SelectedElement), typeof(OverlayElement), typeof(ReportCanvas),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedElementChanged));

        public static readonly DependencyProperty ZoomLevelProperty =
            DependencyProperty.Register(nameof(ZoomLevel), typeof(double), typeof(ReportCanvas),
                new PropertyMetadata(1.0, OnZoomLevelChanged));

        public static readonly DependencyProperty ShowGridProperty =
            DependencyProperty.Register(nameof(ShowGrid), typeof(bool), typeof(ReportCanvas),
                new PropertyMetadata(true, OnShowGridChanged));

        public static readonly DependencyProperty SnapToGridProperty =
            DependencyProperty.Register(nameof(SnapToGrid), typeof(bool), typeof(ReportCanvas),
                new PropertyMetadata(true));

        public static readonly DependencyProperty ShowBandsProperty =
            DependencyProperty.Register(nameof(ShowBands), typeof(bool), typeof(ReportCanvas),
                new PropertyMetadata(true, OnShowBandsChanged));

        public static readonly DependencyProperty BandsProperty =
            DependencyProperty.Register(nameof(Bands), typeof(ObservableCollection<ReportBand>), typeof(ReportCanvas),
                new PropertyMetadata(null, OnBandsChanged));

        public static readonly DependencyProperty ActiveToolProperty =
            DependencyProperty.Register(nameof(ActiveTool), typeof(string), typeof(ReportCanvas),
                new PropertyMetadata("Select"));

        public Models.Page? TargetPage
        {
            get => (Models.Page?)GetValue(TargetPageProperty);
            set => SetValue(TargetPageProperty, value);
        }

        public OverlayElement? SelectedElement
        {
            get => (OverlayElement?)GetValue(SelectedElementProperty);
            set => SetValue(SelectedElementProperty, value);
        }

        public double ZoomLevel
        {
            get => (double)GetValue(ZoomLevelProperty);
            set => SetValue(ZoomLevelProperty, value);
        }

        public bool ShowGrid
        {
            get => (bool)GetValue(ShowGridProperty);
            set => SetValue(ShowGridProperty, value);
        }

        public bool SnapToGrid
        {
            get => (bool)GetValue(SnapToGridProperty);
            set => SetValue(SnapToGridProperty, value);
        }

        public bool ShowBands
        {
            get => (bool)GetValue(ShowBandsProperty);
            set => SetValue(ShowBandsProperty, value);
        }

        public ObservableCollection<ReportBand>? Bands
        {
            get => (ObservableCollection<ReportBand>?)GetValue(BandsProperty);
            set => SetValue(BandsProperty, value);
        }

        public string ActiveTool
        {
            get => (string)GetValue(ActiveToolProperty);
            set => SetValue(ActiveToolProperty, value);
        }

        public event Action<double, double>? CursorCoordinatesChanged;
        public event Action? ElementModified;

        private readonly PdfExportEngine _exportEngine = new PdfExportEngine();
        private readonly Dictionary<OverlayElement, FrameworkElement> _elementMap = new Dictionary<OverlayElement, FrameworkElement>();
        private SelectionAdorner? _currentAdorner;
        private AdornerLayer? _adornerLayer;

        public ReportCanvas()
        {
            InitializeComponent();
            Loaded += (s, e) =>
            {
                _adornerLayer = AdornerLayer.GetAdornerLayer(ElementsCanvas);
                DrawGrid();
                DrawBands();
                RebuildElements();
            };
            KeyDown += OnCanvasKeyDown;
        }

        private static void OnTargetPageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ReportCanvas canvas)
            {
                if (e.OldValue is Models.Page oldPage)
                {
                    oldPage.Overlays.CollectionChanged -= canvas.OnOverlaysCollectionChanged;
                    oldPage.PropertyChanged -= canvas.OnPagePropertyChanged;
                }
                if (e.NewValue is Models.Page newPage)
                {
                    newPage.Overlays.CollectionChanged += canvas.OnOverlaysCollectionChanged;
                    newPage.PropertyChanged += canvas.OnPagePropertyChanged;
                }
                canvas.DrawGrid();
                canvas.DrawBands();
                canvas.RebuildElements();
            }
        }

        private void OnPagePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            DrawGrid();
            DrawBands();
        }

        private void OnOverlaysCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            RebuildElements();
        }

        private static void OnSelectedElementChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ReportCanvas canvas)
            {
                canvas.UpdateSelectionAdorner();
            }
        }

        private static void OnZoomLevelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ReportCanvas canvas && e.NewValue is double zoom)
            {
                canvas.CanvasScale.ScaleX = zoom;
                canvas.CanvasScale.ScaleY = zoom;
            }
        }

        private static void OnShowGridChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ReportCanvas canvas)
            {
                canvas.DrawGrid();
            }
        }

        private static void OnShowBandsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ReportCanvas canvas)
            {
                canvas.DrawBands();
            }
        }

        private static void OnBandsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ReportCanvas canvas)
            {
                canvas.DrawBands();
            }
        }

        public void DrawGrid()
        {
            GridCanvas.Children.Clear();
            if (!ShowGrid || TargetPage == null) return;

            double width = TargetPage.Width;
            double height = TargetPage.Height;
            double step = 20.0;

            for (double x = step; x < width; x += step)
            {
                var line = new System.Windows.Shapes.Line
                {
                    X1 = x, Y1 = 0,
                    X2 = x, Y2 = height,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 0.5,
                    StrokeDashArray = new DoubleCollection { 1, 3 }
                };
                GridCanvas.Children.Add(line);
            }

            for (double y = step; y < height; y += step)
            {
                var line = new System.Windows.Shapes.Line
                {
                    X1 = 0, Y1 = y,
                    X2 = width, Y2 = y,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 0.5,
                    StrokeDashArray = new DoubleCollection { 1, 3 }
                };
                GridCanvas.Children.Add(line);
            }

            // Draw margin outline
            if (TargetPage.Margin > 0)
            {
                var marginRect = new System.Windows.Shapes.Rectangle
                {
                    Width = width - (TargetPage.Margin * 2),
                    Height = height - (TargetPage.Margin * 2),
                    Stroke = new SolidColorBrush(Color.FromRgb(203, 213, 225)),
                    StrokeThickness = 1,
                    StrokeDashArray = new DoubleCollection { 4, 4 }
                };
                Canvas.SetLeft(marginRect, TargetPage.Margin);
                Canvas.SetTop(marginRect, TargetPage.Margin);
                GridCanvas.Children.Add(marginRect);
            }
        }

        public void DrawBands()
        {
            BandsGuideCanvas.Children.Clear();
            if (!ShowBands || TargetPage == null || Bands == null) return;

            double cumulativeY = 0;
            double pageWidth = TargetPage.Width;

            foreach (var band in Bands)
            {
                if (!band.IsVisible) continue;

                cumulativeY += band.Height;
                if (cumulativeY > TargetPage.Height) break;

                // Band divider line
                var line = new System.Windows.Shapes.Line
                {
                    X1 = 0, Y1 = cumulativeY,
                    X2 = pageWidth, Y2 = cumulativeY,
                    Stroke = new SolidColorBrush(Color.FromArgb(160, 59, 130, 246)),
                    StrokeThickness = 1,
                    StrokeDashArray = new DoubleCollection { 4, 2 }
                };
                BandsGuideCanvas.Children.Add(line);

                // Band Pill Badge Label
                var badge = new Border
                {
                    Background = new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(59, 130, 246)),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(3),
                    Padding = new Thickness(6, 2, 6, 2),
                    Child = new TextBlock
                    {
                        Text = $"🏷 {band.Name} ({band.Height:0}px)",
                        FontSize = 9.5,
                        FontWeight = FontWeights.SemiBold,
                        Foreground = new SolidColorBrush(Color.FromRgb(96, 165, 250))
                    }
                };
                Canvas.SetLeft(badge, 4);
                Canvas.SetTop(badge, Math.Max(2, cumulativeY - 18));
                BandsGuideCanvas.Children.Add(badge);
            }
        }

        public void RebuildElements()
        {
            ElementsCanvas.Children.Clear();
            _elementMap.Clear();
            RemoveCurrentAdorner();

            if (TargetPage == null) return;

            foreach (var overlay in TargetPage.Overlays)
            {
                AddElementVisual(overlay);
            }

            UpdateSelectionAdorner();
        }

        private void AddElementVisual(OverlayElement overlay)
        {
            var visual = _exportEngine.CreateVisualElement(overlay);
            if (visual is FrameworkElement fe)
            {
                var container = new Border
                {
                    Child = fe,
                    Tag = overlay,
                    Cursor = Cursors.Hand
                };

                Canvas.SetLeft(container, overlay.X);
                Canvas.SetTop(container, overlay.Y);
                Panel.SetZIndex(container, overlay.ZIndex);

                container.MouseDown += (s, e) =>
                {
                    if (ActiveTool == "Select")
                    {
                        SelectedElement = overlay;
                        e.Handled = true;
                    }
                };

                container.MouseLeftButtonDown += (s, e) =>
                {
                    if (e.ClickCount == 2 && overlay is TextFieldOverlay textOverlay)
                    {
                        StartInlineTextEdit(container, textOverlay);
                        e.Handled = true;
                    }
                };

                overlay.PropertyChanged += (s, e) =>
                {
                    Canvas.SetLeft(container, overlay.X);
                    Canvas.SetTop(container, overlay.Y);
                    Panel.SetZIndex(container, overlay.ZIndex);
                    container.Visibility = overlay.IsVisible ? Visibility.Visible : Visibility.Collapsed;

                    if (e.PropertyName != nameof(OverlayElement.X) && e.PropertyName != nameof(OverlayElement.Y) && e.PropertyName != nameof(OverlayElement.ZIndex))
                    {
                        var newVisual = _exportEngine.CreateVisualElement(overlay);
                        if (newVisual is FrameworkElement nfe)
                        {
                            container.Child = nfe;
                        }
                    }
                    _currentAdorner?.InvalidateVisual();
                };

                _elementMap[overlay] = container;
                ElementsCanvas.Children.Add(container);
            }
        }

        private void StartInlineTextEdit(Border container, TextFieldOverlay textOverlay)
        {
            var textBox = new TextBox
            {
                Text = !string.IsNullOrWhiteSpace(textOverlay.Expression) ? textOverlay.Expression : textOverlay.Text,
                FontSize = textOverlay.FontSize,
                FontFamily = new FontFamily(textOverlay.FontFamily),
                FontWeight = textOverlay.IsBold ? FontWeights.Bold : FontWeights.Normal,
                FontStyle = textOverlay.IsItalic ? FontStyles.Italic : FontStyles.Normal,
                Foreground = Brushes.Black,
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(59, 130, 246)),
                BorderThickness = new Thickness(1.5),
                AcceptsReturn = false
            };

            var originalChild = container.Child;
            container.Child = textBox;
            textBox.Focus();
            textBox.SelectAll();

            void CommitEdit()
            {
                if (textBox.Text.StartsWith("$F{") || textBox.Text.StartsWith("$P{") || textBox.Text.StartsWith("$V{") || textBox.Text.Contains("{"))
                {
                    textOverlay.Expression = textBox.Text;
                    textOverlay.Text = textBox.Text;
                }
                else
                {
                    textOverlay.Text = textBox.Text;
                    textOverlay.Expression = string.Empty;
                }
                container.Child = originalChild;
                ElementModified?.Invoke();
            }

            textBox.LostFocus += (s, e) => CommitEdit();
            textBox.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    CommitEdit();
                    e.Handled = true;
                }
                else if (e.Key == Key.Escape)
                {
                    container.Child = originalChild;
                    e.Handled = true;
                }
            };
        }

        private void UpdateSelectionAdorner()
        {
            RemoveCurrentAdorner();
            if (_adornerLayer == null)
            {
                _adornerLayer = AdornerLayer.GetAdornerLayer(ElementsCanvas);
            }
            if (_adornerLayer == null || SelectedElement == null) return;

            if (_elementMap.TryGetValue(SelectedElement, out var visual))
            {
                _currentAdorner = new SelectionAdorner(visual, SelectedElement, () =>
                {
                    if (SnapToGrid)
                    {
                        SelectedElement.X = Math.Round(SelectedElement.X / 10.0) * 10.0;
                        SelectedElement.Y = Math.Round(SelectedElement.Y / 10.0) * 10.0;
                        SelectedElement.Width = Math.Round(SelectedElement.Width / 10.0) * 10.0;
                        SelectedElement.Height = Math.Round(SelectedElement.Height / 10.0) * 10.0;
                    }
                    ElementModified?.Invoke();
                });
                _adornerLayer.Add(_currentAdorner);
            }
        }

        private void RemoveCurrentAdorner()
        {
            if (_currentAdorner != null && _adornerLayer != null)
            {
                _adornerLayer.Remove(_currentAdorner);
                _currentAdorner = null;
            }
        }

        private void OnPageSheetMouseDown(object sender, MouseButtonEventArgs e)
        {
            Point p = e.GetPosition(PageSheet);
            double x = SnapToGrid ? Math.Round(p.X / 10.0) * 10.0 : Math.Round(p.X, 1);
            double y = SnapToGrid ? Math.Round(p.Y / 10.0) * 10.0 : Math.Round(p.Y, 1);

            if (ActiveTool == "Select")
            {
                SelectedElement = null;
                Focus();
            }
            else if (TargetPage != null)
            {
                OverlayElement? newElement = null;

                if (ActiveTool == "StaticText")
                {
                    newElement = new TextFieldOverlay
                    {
                        Name = "Static Label",
                        Text = "Static Text",
                        X = x, Y = y, Width = 140, Height = 28,
                        FontSize = 14, FontFamily = "Segoe UI", ColorHex = "#0F172A"
                    };
                }
                else if (ActiveTool == "TextField")
                {
                    newElement = new TextFieldOverlay
                    {
                        Name = "Data Field",
                        Text = "Customer: {CustomerName}",
                        Expression = "$F{CustomerName}",
                        BindingKey = "CustomerName",
                        X = x, Y = y, Width = 180, Height = 28,
                        FontSize = 14, FontFamily = "Segoe UI", ColorHex = "#0F172A", IsBold = true
                    };
                }
                else if (ActiveTool == "Image")
                {
                    newElement = new ImageBoxOverlay
                    {
                        Name = "Company Logo",
                        X = x, Y = y, Width = 140, Height = 60,
                        StretchMode = "Uniform", BorderColorHex = "#CBD5E1", BorderThickness = 1
                    };
                }
                else if (ActiveTool == "Rectangle")
                {
                    newElement = new ShapeOverlay
                    {
                        Name = "Rectangle Box",
                        X = x, Y = y, Width = 160, Height = 60,
                        ShapeType = "Rectangle", FillHex = "#F1F5F9", StrokeHex = "#94A3B8", StrokeThickness = 1, CornerRadius = 4
                    };
                }
                else if (ActiveTool == "Line")
                {
                    newElement = new ShapeOverlay
                    {
                        Name = "Divider Line",
                        X = x, Y = y, Width = 240, Height = 2,
                        ShapeType = "Line", StrokeHex = "#CBD5E1", StrokeThickness = 1.5
                    };
                }
                else if (ActiveTool == "Ellipse")
                {
                    newElement = new ShapeOverlay
                    {
                        Name = "Circle Accent",
                        X = x, Y = y, Width = 60, Height = 60,
                        ShapeType = "Ellipse", FillHex = "#3B82F6", StrokeHex = "#1D4ED8", StrokeThickness = 1
                    };
                }
                else if (ActiveTool == "Table")
                {
                    newElement = new TableOverlay
                    {
                        Name = "Detail Table",
                        X = x, Y = y, Width = 500, Height = 140
                    };
                }
                else if (ActiveTool == "Barcode")
                {
                    newElement = new BarcodeOverlay
                    {
                        Name = "QR Code",
                        X = x, Y = y, Width = 80, Height = 80,
                        CodeType = "QRCode", ContentExpression = "https://reportfusion.io"
                    };
                }
                else if (ActiveTool == "PageNumber")
                {
                    newElement = new TextFieldOverlay
                    {
                        Name = "Page Number",
                        X = x, Y = y, Width = 150, Height = 22,
                        Text = "Page 1 of 1",
                        Expression = "Page $V{PAGE_NUMBER} of $V{PAGE_COUNT}",
                        FontSize = 10, FontFamily = "Segoe UI", ColorHex = "#94A3B8", TextAlignment = "Right"
                    };
                }

                if (newElement != null)
                {
                    TargetPage.Overlays.Add(newElement);
                    SelectedElement = newElement;
                    ActiveTool = "Select";
                    ElementModified?.Invoke();
                }
            }
        }

        private void OnPageSheetMouseMove(object sender, MouseEventArgs e)
        {
            Point p = e.GetPosition(PageSheet);
            HorizontalRuler.TrackerPosition = p.X;
            VerticalRuler.TrackerPosition = p.Y;
            CursorCoordinatesChanged?.Invoke(p.X, p.Y);
        }

        private void OnCanvasScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            HorizontalRuler.InvalidateVisual();
            VerticalRuler.InvalidateVisual();
        }

        private void OnPageSheetMouseUp(object sender, MouseButtonEventArgs e)
        {
        }

        private void OnCanvasKeyDown(object sender, KeyEventArgs e)
        {
            if (SelectedElement == null || TargetPage == null) return;

            double step = (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) ? 10.0 : 1.0;

            if (e.Key == Key.Delete || e.Key == Key.Back)
            {
                TargetPage.Overlays.Remove(SelectedElement);
                SelectedElement = null;
                ElementModified?.Invoke();
                e.Handled = true;
            }
            else if (e.Key == Key.Left)
            {
                SelectedElement.X = Math.Max(0, SelectedElement.X - step);
                ElementModified?.Invoke();
                e.Handled = true;
            }
            else if (e.Key == Key.Right)
            {
                SelectedElement.X = Math.Min(TargetPage.Width - SelectedElement.Width, SelectedElement.X + step);
                ElementModified?.Invoke();
                e.Handled = true;
            }
            else if (e.Key == Key.Up)
            {
                SelectedElement.Y = Math.Max(0, SelectedElement.Y - step);
                ElementModified?.Invoke();
                e.Handled = true;
            }
            else if (e.Key == Key.Down)
            {
                SelectedElement.Y = Math.Min(TargetPage.Height - SelectedElement.Height, SelectedElement.Y + step);
                ElementModified?.Invoke();
                e.Handled = true;
            }
        }
    }
}
