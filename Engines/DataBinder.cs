using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using ReportFusion.Models;

namespace ReportFusion.Engines
{
    public class DataBinder
    {
        private static readonly Regex JasperFieldRegex = new Regex(@"\$F\{([^}]+)\}", RegexOptions.Compiled);
        private static readonly Regex JasperParamRegex = new Regex(@"\$P\{([^}]+)\}", RegexOptions.Compiled);
        private static readonly Regex JasperVarRegex = new Regex(@"\$V\{([^}]+)\}", RegexOptions.Compiled);
        private static readonly Regex SimpleBraceRegex = new Regex(@"\{([^}]+)\}", RegexOptions.Compiled);

        /// <summary>
        /// Binds data from a DataRowModel into the matching fields of a page's overlays.
        /// </summary>
        public void ApplyDataBinding(Page page, DataRowModel dataRow, Dictionary<string, object>? parameters = null, int pageIndex = 1, int totalPages = 1)
        {
            if (page == null || dataRow == null) return;

            foreach (var overlay in page.Overlays)
            {
                if (overlay is TextFieldOverlay textField)
                {
                    string evaluated = EvaluateTextExpression(textField, dataRow, parameters, pageIndex, totalPages);
                    textField.Text = evaluated;
                }
                else if (overlay is ImageBoxOverlay imageBox)
                {
                    if (!string.IsNullOrWhiteSpace(imageBox.BindingKey))
                    {
                        object? boundValue = dataRow[imageBox.BindingKey];
                        if (boundValue != null)
                        {
                            imageBox.SharedImagePath = boundValue.ToString() ?? string.Empty;
                        }
                    }
                }
                else if (overlay is BarcodeOverlay barcode)
                {
                    if (!string.IsNullOrWhiteSpace(barcode.BindingKey))
                    {
                        object? boundValue = dataRow[barcode.BindingKey];
                        if (boundValue != null)
                        {
                            barcode.ContentExpression = boundValue.ToString() ?? string.Empty;
                        }
                    }
                    else if (!string.IsNullOrWhiteSpace(barcode.ContentExpression))
                    {
                        barcode.ContentExpression = EvaluateRawExpression(barcode.ContentExpression, dataRow, parameters, pageIndex, totalPages);
                    }
                }
                else if (overlay is TableOverlay table)
                {
                    if (!string.IsNullOrWhiteSpace(table.TableDatasetKey) && dataRow[table.TableDatasetKey] is List<Dictionary<string, object>> dynamicRows)
                    {
                        table.SampleRows = dynamicRows;
                    }
                }
            }
        }

        public string EvaluateTextExpression(TextFieldOverlay textField, DataRowModel dataRow, Dictionary<string, object>? parameters, int pageIndex, int totalPages)
        {
            // 1. If explicit Expression is set (e.g. $F{CustomerName} or "Customer: " + $F{CustomerName})
            string expr = !string.IsNullOrWhiteSpace(textField.Expression) ? textField.Expression : textField.Text;

            // 2. If BindingKey is set and text contains standard template
            if (!string.IsNullOrWhiteSpace(textField.BindingKey))
            {
                object? directVal = dataRow[textField.BindingKey];
                if (directVal != null)
                {
                    if (string.IsNullOrWhiteSpace(expr) || expr == $"{{{textField.BindingKey}}}" || expr == $"$F{{{textField.BindingKey}}}")
                    {
                        return FormatValue(directVal, textField.FormatPattern);
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(expr))
            {
                if (!string.IsNullOrWhiteSpace(textField.BindingKey) && dataRow[textField.BindingKey] != null)
                {
                    return FormatValue(dataRow[textField.BindingKey], textField.FormatPattern);
                }
                return string.Empty;
            }

            return EvaluateRawExpression(expr, dataRow, parameters, pageIndex, totalPages, textField.FormatPattern);
        }

        public string EvaluateRawExpression(string expression, DataRowModel dataRow, Dictionary<string, object>? parameters, int pageIndex, int totalPages, string? formatPattern = null)
        {
            if (string.IsNullOrEmpty(expression)) return string.Empty;

            // Replace Jasper $F{FieldName}
            string result = JasperFieldRegex.Replace(expression, match =>
            {
                string key = match.Groups[1].Value.Trim();
                object? val = dataRow[key];
                return val != null ? FormatValue(val, formatPattern) : string.Empty;
            });

            // Replace Jasper $P{ParamName}
            result = JasperParamRegex.Replace(result, match =>
            {
                string key = match.Groups[1].Value.Trim();
                if (parameters != null && parameters.TryGetValue(key, out var val) && val != null)
                {
                    return val.ToString() ?? string.Empty;
                }
                return string.Empty;
            });

            // Replace Jasper $V{VarName}
            result = JasperVarRegex.Replace(result, match =>
            {
                string key = match.Groups[1].Value.Trim().ToUpperInvariant();
                return key switch
                {
                    "PAGE_NUMBER" => pageIndex.ToString(),
                    "PAGE_COUNT" => totalPages.ToString(),
                    "NOW" or "TODAY" or "DATE" => DateTime.Now.ToString("yyyy-MM-dd"),
                    "TIMESTAMP" => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    _ => string.Empty
                };
            });

            // Replace simple {FieldName} tokens (e.g. {CustomerName}, {Amount}, {DueDate})
            result = SimpleBraceRegex.Replace(result, match =>
            {
                string key = match.Groups[1].Value.Trim();
                // Check if key has format specification like {Amount:C2}
                string pattern = formatPattern ?? string.Empty;
                if (key.Contains(':'))
                {
                    var parts = key.Split(':', 2);
                    key = parts[0].Trim();
                    pattern = parts[1].Trim();
                }

                if (key.Equals("PAGE_NUMBER", StringComparison.OrdinalIgnoreCase)) return pageIndex.ToString();
                if (key.Equals("PAGE_COUNT", StringComparison.OrdinalIgnoreCase)) return totalPages.ToString();

                object? val = dataRow[key];
                if (val != null)
                {
                    return FormatValue(val, pattern);
                }

                if (parameters != null && parameters.TryGetValue(key, out var pVal) && pVal != null)
                {
                    return pVal.ToString() ?? string.Empty;
                }

                return match.Value; // Keep unmatched token as is
            });

            return result;
        }

        private static string FormatValue(object? value, string? formatPattern)
        {
            if (value == null) return string.Empty;

            if (!string.IsNullOrWhiteSpace(formatPattern))
            {
                try
                {
                    if (value is IFormattable formattable)
                    {
                        return formattable.ToString(formatPattern, CultureInfo.CurrentCulture);
                    }
                    if (double.TryParse(value.ToString(), out double numVal))
                    {
                        return numVal.ToString(formatPattern, CultureInfo.CurrentCulture);
                    }
                    if (DateTime.TryParse(value.ToString(), out DateTime dateVal))
                    {
                        return dateVal.ToString(formatPattern, CultureInfo.CurrentCulture);
                    }
                }
                catch
                {
                    // Fallback to standard ToString if pattern fails
                }
            }

            return value.ToString() ?? string.Empty;
        }
    }
}
