using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using ReportFusion.Models;

namespace ReportFusion.Services
{
    public class TemplateSerializationService
    {
        private readonly JsonSerializerOptions _jsonOptions;

        public TemplateSerializationService()
        {
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
        }

        public string SerializeTemplate(Template template)
        {
            var root = new JsonObject
            {
                ["templateId"] = template.TemplateId,
                ["name"] = template.Name,
                ["description"] = template.Description,
                ["orientation"] = template.Orientation,
                ["page"] = new JsonObject
                {
                    ["pageId"] = template.SourcePage.PageId,
                    ["width"] = template.SourcePage.Width,
                    ["height"] = template.SourcePage.Height,
                    ["margin"] = template.SourcePage.Margin
                }
            };

            // Parameters
            var paramsObj = new JsonObject();
            foreach (var kv in template.Parameters)
            {
                paramsObj[kv.Key] = JsonValue.Create(kv.Value?.ToString() ?? "");
            }
            root["parameters"] = paramsObj;

            // Variables
            var varsObj = new JsonObject();
            foreach (var kv in template.Variables)
            {
                varsObj[kv.Key] = JsonValue.Create(kv.Value);
            }
            root["variables"] = varsObj;

            // Bands
            var bandsArray = new JsonArray();
            foreach (var band in template.Bands)
            {
                bandsArray.Add(new JsonObject
                {
                    ["name"] = band.Name,
                    ["bandType"] = band.BandType,
                    ["height"] = band.Height,
                    ["isVisible"] = band.IsVisible,
                    ["backgroundColorHex"] = band.BackgroundColorHex
                });
            }
            root["bands"] = bandsArray;

            // Elements / Overlays
            var elementsArray = new JsonArray();
            foreach (var overlay in template.SourcePage.Overlays)
            {
                var elObj = new JsonObject
                {
                    ["id"] = overlay.Id,
                    ["type"] = overlay.GetType().Name,
                    ["name"] = overlay.Name,
                    ["x"] = overlay.X,
                    ["y"] = overlay.Y,
                    ["width"] = overlay.Width,
                    ["height"] = overlay.Height,
                    ["rotation"] = overlay.Rotation,
                    ["zIndex"] = overlay.ZIndex,
                    ["bindingKey"] = overlay.BindingKey,
                    ["backgroundColorHex"] = overlay.BackgroundColorHex,
                    ["borderColorHex"] = overlay.BorderColorHex,
                    ["borderThickness"] = overlay.BorderThickness,
                    ["opacity"] = overlay.Opacity,
                    ["bandType"] = overlay.BandType,
                    ["isVisible"] = overlay.IsVisible
                };

                if (overlay is TextFieldOverlay text)
                {
                    elObj["text"] = text.Text;
                    elObj["expression"] = text.Expression;
                    elObj["fontSize"] = text.FontSize;
                    elObj["fontFamily"] = text.FontFamily;
                    elObj["colorHex"] = text.ColorHex;
                    elObj["isBold"] = text.IsBold;
                    elObj["isItalic"] = text.IsItalic;
                    elObj["isUnderline"] = text.IsUnderline;
                    elObj["textAlignment"] = text.TextAlignment;
                    elObj["verticalAlignment"] = text.VerticalAlignment;
                    elObj["formatPattern"] = text.FormatPattern;
                }
                else if (overlay is ShapeOverlay shape)
                {
                    elObj["shapeType"] = shape.ShapeType;
                    elObj["fillHex"] = shape.FillHex;
                    elObj["strokeHex"] = shape.StrokeHex;
                    elObj["strokeThickness"] = shape.StrokeThickness;
                    elObj["cornerRadius"] = shape.CornerRadius;
                    elObj["lineOrientation"] = shape.LineOrientation;
                }
                else if (overlay is ImageBoxOverlay img)
                {
                    elObj["sharedImagePath"] = img.SharedImagePath;
                    elObj["stretchMode"] = img.StretchMode;
                    elObj["cornerRadius"] = img.CornerRadius;
                }
                else if (overlay is BarcodeOverlay barcode)
                {
                    elObj["codeType"] = barcode.CodeType;
                    elObj["contentExpression"] = barcode.ContentExpression;
                    elObj["foregroundHex"] = barcode.ForegroundHex;
                    elObj["backgroundHex"] = barcode.BackgroundHex;
                    elObj["showHumanReadableText"] = barcode.ShowHumanReadableText;
                }
                else if (overlay is TableOverlay table)
                {
                    elObj["headerBackgroundHex"] = table.HeaderBackgroundHex;
                    elObj["headerForegroundHex"] = table.HeaderForegroundHex;
                    elObj["rowBackgroundHex"] = table.RowBackgroundHex;
                    elObj["altRowBackgroundHex"] = table.AltRowBackgroundHex;
                    elObj["rowForegroundHex"] = table.RowForegroundHex;
                    elObj["rowHeight"] = table.RowHeight;
                    elObj["headerHeight"] = table.HeaderHeight;
                    elObj["showGridLines"] = table.ShowGridLines;
                    elObj["tableDatasetKey"] = table.TableDatasetKey;

                    var colsArray = new JsonArray();
                    foreach (var col in table.Columns)
                    {
                        colsArray.Add(new JsonObject
                        {
                            ["header"] = col.Header,
                            ["bindingKey"] = col.BindingKey,
                            ["width"] = col.Width,
                            ["alignment"] = col.Alignment,
                            ["format"] = col.Format
                        });
                    }
                    elObj["columns"] = colsArray;
                }

                elementsArray.Add(elObj);
            }
            root["elements"] = elementsArray;

            return root.ToJsonString(_jsonOptions);
        }

        public Template DeserializeTemplate(string json)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var template = new Template
            {
                TemplateId = root.TryGetProperty("templateId", out var tId) ? tId.GetString() ?? Guid.NewGuid().ToString() : Guid.NewGuid().ToString(),
                Name = root.TryGetProperty("name", out var name) ? name.GetString() ?? "Template" : "Template",
                Description = root.TryGetProperty("description", out var desc) ? desc.GetString() ?? "" : "",
                Orientation = root.TryGetProperty("orientation", out var orient) ? orient.GetString() ?? "Portrait" : "Portrait"
            };

            if (root.TryGetProperty("page", out var pageEl))
            {
                template.SourcePage.PageId = pageEl.TryGetProperty("pageId", out var pId) ? pId.GetString() ?? Guid.NewGuid().ToString() : Guid.NewGuid().ToString();
                template.SourcePage.Width = pageEl.TryGetProperty("width", out var w) ? w.GetDouble() : 816;
                template.SourcePage.Height = pageEl.TryGetProperty("height", out var h) ? h.GetDouble() : 1056;
                template.SourcePage.Margin = pageEl.TryGetProperty("margin", out var m) ? m.GetDouble() : 48;
            }

            // Parameters
            if (root.TryGetProperty("parameters", out var pObj))
            {
                foreach (var prop in pObj.EnumerateObject())
                {
                    template.Parameters[prop.Name] = prop.Value.GetString() ?? "";
                }
            }

            // Variables
            if (root.TryGetProperty("variables", out var vObj))
            {
                foreach (var prop in vObj.EnumerateObject())
                {
                    template.Variables[prop.Name] = prop.Value.GetString() ?? "";
                }
            }

            // Bands
            if (root.TryGetProperty("bands", out var bandsArr))
            {
                template.Bands.Clear();
                foreach (var bEl in bandsArr.EnumerateArray())
                {
                    template.Bands.Add(new ReportBand
                    {
                        Name = bEl.TryGetProperty("name", out var bName) ? bName.GetString() ?? "" : "",
                        BandType = bEl.TryGetProperty("bandType", out var bType) ? bType.GetString() ?? "Detail" : "Detail",
                        Height = bEl.TryGetProperty("height", out var bH) ? bH.GetDouble() : 80,
                        IsVisible = !bEl.TryGetProperty("isVisible", out var bVis) || bVis.GetBoolean(),
                        BackgroundColorHex = bEl.TryGetProperty("backgroundColorHex", out var bBg) ? bBg.GetString() ?? "#00000000" : "#00000000"
                    });
                }
            }

            // Overlays
            template.SourcePage.Overlays.Clear();
            if (root.TryGetProperty("elements", out var elsArr))
            {
                foreach (var el in elsArr.EnumerateArray())
                {
                    string type = el.TryGetProperty("type", out var tProp) ? tProp.GetString() ?? "TextFieldOverlay" : "TextFieldOverlay";
                    OverlayElement? element = null;

                    if (type == nameof(TextFieldOverlay) || type == "TextField")
                    {
                        var tf = new TextFieldOverlay
                        {
                            Text = el.TryGetProperty("text", out var txt) ? txt.GetString() ?? "" : "",
                            Expression = el.TryGetProperty("expression", out var exp) ? exp.GetString() ?? "" : "",
                            FontSize = el.TryGetProperty("fontSize", out var fs) ? fs.GetDouble() : 14.0,
                            FontFamily = el.TryGetProperty("fontFamily", out var ff) ? ff.GetString() ?? "Segoe UI" : "Segoe UI",
                            ColorHex = el.TryGetProperty("colorHex", out var cHex) ? cHex.GetString() ?? "#0F172A" : "#0F172A",
                            IsBold = el.TryGetProperty("isBold", out var bold) && bold.GetBoolean(),
                            IsItalic = el.TryGetProperty("isItalic", out var it) && it.GetBoolean(),
                            IsUnderline = el.TryGetProperty("isUnderline", out var un) && un.GetBoolean(),
                            TextAlignment = el.TryGetProperty("textAlignment", out var ta) ? ta.GetString() ?? "Left" : "Left",
                            VerticalAlignment = el.TryGetProperty("verticalAlignment", out var va) ? va.GetString() ?? "Top" : "Top",
                            FormatPattern = el.TryGetProperty("formatPattern", out var fp) ? fp.GetString() ?? "" : ""
                        };
                        element = tf;
                    }
                    else if (type == nameof(ShapeOverlay) || type == "Shape")
                    {
                        var shape = new ShapeOverlay
                        {
                            ShapeType = el.TryGetProperty("shapeType", out var st) ? st.GetString() ?? "Rectangle" : "Rectangle",
                            FillHex = el.TryGetProperty("fillHex", out var fh) ? fh.GetString() ?? "#3B82F6" : "#3B82F6",
                            StrokeHex = el.TryGetProperty("strokeHex", out var sh) ? sh.GetString() ?? "#1D4ED8" : "#1D4ED8",
                            StrokeThickness = el.TryGetProperty("strokeThickness", out var sth) ? sth.GetDouble() : 1.0,
                            CornerRadius = el.TryGetProperty("cornerRadius", out var cr) ? cr.GetDouble() : 4.0,
                            LineOrientation = el.TryGetProperty("lineOrientation", out var lo) ? lo.GetString() ?? "Horizontal" : "Horizontal"
                        };
                        element = shape;
                    }
                    else if (type == nameof(ImageBoxOverlay) || type == "Image")
                    {
                        var img = new ImageBoxOverlay
                        {
                            SharedImagePath = el.TryGetProperty("sharedImagePath", out var sip) ? sip.GetString() ?? "" : "",
                            StretchMode = el.TryGetProperty("stretchMode", out var sm) ? sm.GetString() ?? "Uniform" : "Uniform",
                            CornerRadius = el.TryGetProperty("cornerRadius", out var cr) ? cr.GetDouble() : 0
                        };
                        element = img;
                    }
                    else if (type == nameof(BarcodeOverlay) || type == "Barcode")
                    {
                        var bar = new BarcodeOverlay
                        {
                            CodeType = el.TryGetProperty("codeType", out var ct) ? ct.GetString() ?? "QRCode" : "QRCode",
                            ContentExpression = el.TryGetProperty("contentExpression", out var ce) ? ce.GetString() ?? "" : "",
                            ForegroundHex = el.TryGetProperty("foregroundHex", out var fgh) ? fgh.GetString() ?? "#0F172A" : "#0F172A",
                            BackgroundHex = el.TryGetProperty("backgroundHex", out var bgh) ? bgh.GetString() ?? "#FFFFFF" : "#FFFFFF",
                            ShowHumanReadableText = !el.TryGetProperty("showHumanReadableText", out var shrt) || shrt.GetBoolean()
                        };
                        element = bar;
                    }
                    else if (type == nameof(TableOverlay) || type == "Table")
                    {
                        var tbl = new TableOverlay
                        {
                            HeaderBackgroundHex = el.TryGetProperty("headerBackgroundHex", out var hbg) ? hbg.GetString() ?? "#1E293B" : "#1E293B",
                            HeaderForegroundHex = el.TryGetProperty("headerForegroundHex", out var hfg) ? hfg.GetString() ?? "#F8FAFC" : "#F8FAFC",
                            RowBackgroundHex = el.TryGetProperty("rowBackgroundHex", out var rbg) ? rbg.GetString() ?? "#0F172A" : "#0F172A",
                            AltRowBackgroundHex = el.TryGetProperty("altRowBackgroundHex", out var arbg) ? arbg.GetString() ?? "#1E293B" : "#1E293B",
                            RowForegroundHex = el.TryGetProperty("rowForegroundHex", out var rfg) ? rfg.GetString() ?? "#E2E8F0" : "#E2E8F0",
                            RowHeight = el.TryGetProperty("rowHeight", out var rh) ? rh.GetDouble() : 26,
                            HeaderHeight = el.TryGetProperty("headerHeight", out var hh) ? hh.GetDouble() : 30,
                            ShowGridLines = !el.TryGetProperty("showGridLines", out var sgl) || sgl.GetBoolean(),
                            TableDatasetKey = el.TryGetProperty("tableDatasetKey", out var tdk) ? tdk.GetString() ?? "LineItems" : "LineItems"
                        };

                        if (el.TryGetProperty("columns", out var colsArr))
                        {
                            tbl.Columns.Clear();
                            foreach (var colEl in colsArr.EnumerateArray())
                            {
                                tbl.Columns.Add(new TableColumnDefinition
                                {
                                    Header = colEl.TryGetProperty("header", out var ch) ? ch.GetString() ?? "" : "",
                                    BindingKey = colEl.TryGetProperty("bindingKey", out var cbk) ? cbk.GetString() ?? "" : "",
                                    Width = colEl.TryGetProperty("width", out var cw) ? cw.GetDouble() : 100,
                                    Alignment = colEl.TryGetProperty("alignment", out var ca) ? ca.GetString() ?? "Left" : "Left",
                                    Format = colEl.TryGetProperty("format", out var cf) ? cf.GetString() ?? "" : ""
                                });
                            }
                        }
                        element = tbl;
                    }

                    if (element != null)
                    {
                        element.Id = el.TryGetProperty("id", out var id) ? id.GetString() ?? Guid.NewGuid().ToString() : Guid.NewGuid().ToString();
                        element.Name = el.TryGetProperty("name", out var n) ? n.GetString() ?? "Element" : "Element";
                        element.X = el.TryGetProperty("x", out var x) ? x.GetDouble() : 0;
                        element.Y = el.TryGetProperty("y", out var y) ? y.GetDouble() : 0;
                        element.Width = el.TryGetProperty("width", out var ew) ? ew.GetDouble() : 120;
                        element.Height = el.TryGetProperty("height", out var eh) ? eh.GetDouble() : 30;
                        element.Rotation = el.TryGetProperty("rotation", out var rot) ? rot.GetDouble() : 0;
                        element.ZIndex = el.TryGetProperty("zIndex", out var zi) ? zi.GetInt32() : 0;
                        element.BindingKey = el.TryGetProperty("bindingKey", out var bk) ? bk.GetString() ?? "" : "";
                        element.BackgroundColorHex = el.TryGetProperty("backgroundColorHex", out var bg) ? bg.GetString() ?? "#00000000" : "#00000000";
                        element.BorderColorHex = el.TryGetProperty("borderColorHex", out var bc) ? bc.GetString() ?? "#00000000" : "#00000000";
                        element.BorderThickness = el.TryGetProperty("borderThickness", out var bt) ? bt.GetDouble() : 0;
                        element.Opacity = el.TryGetProperty("opacity", out var op) ? op.GetDouble() : 1.0;
                        element.BandType = el.TryGetProperty("bandType", out var bnd) ? bnd.GetString() ?? "Detail" : "Detail";
                        element.IsVisible = !el.TryGetProperty("isVisible", out var vis) || vis.GetBoolean();

                        template.SourcePage.Overlays.Add(element);
                    }
                }
            }

            return template;
        }
    }
}
