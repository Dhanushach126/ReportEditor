using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows.Input;
using Microsoft.Win32;
using ReportFusion.Engines;
using ReportFusion.Models;
using ReportFusion.Services;
using Page = ReportFusion.Models.Page;

namespace ReportFusion.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly BatchGenerator _batchGenerator = new BatchGenerator();
        private readonly PdfExportEngine _exportEngine = new PdfExportEngine();
        private readonly TemplateSerializationService _serializationService = new TemplateSerializationService();

        private Template _activeTemplate;
        private OverlayElement? _selectedElement;
        private int _requestedCount = 5;
        private Page? _selectedGeneratedPage;
        private string _statusMessage = "Ready — Jaspersoft Report Studio loaded.";
        private string _activeTool = "Select";
        private int _selectedTabIndex = 0; // 0 = Design, 1 = Source, 2 = Preview
        private string _sourceJson = string.Empty;
        private double _zoomLevel = 1.0;
        private bool _showGrid = true;
        private bool _snapToGrid = true;
        private bool _showBands = true;
        private double _cursorX = 0;
        private double _cursorY = 0;
        private string _selectedTemplateName = "Commercial Tax Invoice";

        // Undo / Redo stacks
        private readonly Stack<string> _undoStack = new Stack<string>();
        private readonly Stack<string> _redoStack = new Stack<string>();

        public MainViewModel()
        {
            // Run Phase 7 architectural verification tests
            Tests.EngineVerificationTests.RunAllTests();

            _activeTemplate = MockDataService.GetSampleInvoiceTemplate();
            DataRows = new ObservableCollection<DataRowModel>(MockDataService.GetSampleDataRows());
            GeneratedPages = new ObservableCollection<Page>();

            // Available fonts & sizes
            FontFamilies = new ObservableCollection<string>
            {
                "Segoe UI", "Arial", "Calibri", "Helvetica", "Times New Roman", "Courier New", "Georgia", "Verdana", "Tahoma", "Impact"
            };

            FontSizes = new ObservableCollection<double> { 8, 9, 10, 11, 12, 13, 14, 15, 16, 18, 20, 22, 24, 28, 32, 36, 48, 72 };

            // Pre-built Template Gallery list
            TemplateGalleryList = new ObservableCollection<string>
            {
                "Commercial Tax Invoice",
                "Certificate of Achievement",
                "Employee Salary Payslip",
                "Shipping & Logistics Dispatch Label"
            };

            // Color Swatches
            ColorSwatches = new ObservableCollection<string>
            {
                "#00000000", // Transparent
                "#0F172A",   // Slate 900
                "#1E293B",   // Slate 800
                "#64748B",   // Slate 500
                "#CBD5E1",   // Slate 300
                "#F8FAFC",   // Slate 50
                "#FFFFFF",   // Pure White
                "#2563EB",   // Blue
                "#38BDF8",   // Sky
                "#059669",   // Emerald Green
                "#D97706",   // Amber
                "#DC2626",   // Red
                "#7C3AED",   // Violet
                "#DB2777"    // Pink
            };

            // Initialize commands
            GenerateBatchCommand = new RelayCommand(_ => ExecuteGenerateBatch());
            LoadSampleDataCommand = new RelayCommand(_ => ExecuteLoadSampleData());
            NewTemplateCommand = new RelayCommand(_ => ExecuteNewTemplate());
            OpenTemplateCommand = new RelayCommand(_ => ExecuteOpenTemplate());
            SaveTemplateCommand = new RelayCommand(_ => ExecuteSaveTemplate());
            ExportPdfCommand = new RelayCommand(_ => ExecuteExportPdf());
            ExportXpsCommand = new RelayCommand(_ => ExecuteExportXps());
            ExportPngCommand = new RelayCommand(_ => ExecuteExportPng());
            PrintDocumentCommand = new RelayCommand(_ => ExecutePrintDocument());

            SelectToolCommand = new RelayCommand(p => ExecuteSelectTool(p?.ToString() ?? "Select"));
            DeleteElementCommand = new RelayCommand(_ => ExecuteDeleteSelectedElement());
            DuplicateElementCommand = new RelayCommand(_ => ExecuteDuplicateSelectedElement());
            BringToFrontCommand = new RelayCommand(_ => ExecuteBringToFront());
            SendToBackCommand = new RelayCommand(_ => ExecuteSendToBack());
            AlignLeftCommand = new RelayCommand(_ => ExecuteAlignLeft());
            AlignCenterCommand = new RelayCommand(_ => ExecuteAlignCenter());
            AlignRightCommand = new RelayCommand(_ => ExecuteAlignRight());
            AlignTopCommand = new RelayCommand(_ => ExecuteAlignTop());
            AlignMiddleCommand = new RelayCommand(_ => ExecuteAlignMiddle());
            AlignBottomCommand = new RelayCommand(_ => ExecuteAlignBottom());

            UndoCommand = new RelayCommand(_ => ExecuteUndo(), _ => _undoStack.Count > 0);
            RedoCommand = new RelayCommand(_ => ExecuteRedo(), _ => _redoStack.Count > 0);
            ApplySourceChangesCommand = new RelayCommand(_ => ExecuteApplySourceChanges());
            AddFieldCommand = new RelayCommand(_ => ExecuteAddNewField());

            ImportCsvCommand = new RelayCommand(_ => ExecuteImportCsv());
            ImportJsonCommand = new RelayCommand(_ => ExecuteImportJson());
            AddRowCommand = new RelayCommand(_ => ExecuteAddRow());
            DeleteSelectedRowCommand = new RelayCommand(p => ExecuteDeleteRow(p as DataRowModel));

            ApplyTextColorCommand = new RelayCommand(c => ExecuteApplyTextColor(c?.ToString()));
            ApplyFillColorCommand = new RelayCommand(c => ExecuteApplyFillColor(c?.ToString()));
            ApplyBorderColorCommand = new RelayCommand(c => ExecuteApplyBorderColor(c?.ToString()));

            // Initial batch run
            ExecuteGenerateBatch();
            UpdateSourceJson();
        }

        public Template ActiveTemplate
        {
            get => _activeTemplate;
            set
            {
                if (SetProperty(ref _activeTemplate, value))
                {
                    SelectedElement = null;
                    UpdateSourceJson();
                }
            }
        }

        public OverlayElement? SelectedElement
        {
            get => _selectedElement;
            set
            {
                if (_selectedElement != null) _selectedElement.IsSelected = false;
                if (SetProperty(ref _selectedElement, value))
                {
                    if (_selectedElement != null) _selectedElement.IsSelected = true;
                    OnPropertyChanged(nameof(IsElementSelected));
                    OnPropertyChanged(nameof(SelectedTextField));
                    OnPropertyChanged(nameof(SelectedShape));
                    OnPropertyChanged(nameof(SelectedImage));
                    OnPropertyChanged(nameof(SelectedTable));
                    OnPropertyChanged(nameof(SelectedBarcode));
                }
            }
        }

        public bool IsElementSelected => SelectedElement != null;
        public TextFieldOverlay? SelectedTextField => SelectedElement as TextFieldOverlay;
        public ShapeOverlay? SelectedShape => SelectedElement as ShapeOverlay;
        public ImageBoxOverlay? SelectedImage => SelectedElement as ImageBoxOverlay;
        public TableOverlay? SelectedTable => SelectedElement as TableOverlay;
        public BarcodeOverlay? SelectedBarcode => SelectedElement as BarcodeOverlay;

        public int RequestedCount
        {
            get => _requestedCount;
            set => SetProperty(ref _requestedCount, value);
        }

        public ObservableCollection<DataRowModel> DataRows { get; }
        public ObservableCollection<Page> GeneratedPages { get; }
        public ObservableCollection<string> FontFamilies { get; }
        public ObservableCollection<double> FontSizes { get; }
        public ObservableCollection<string> TemplateGalleryList { get; }
        public ObservableCollection<string> ColorSwatches { get; }

        public string SelectedTemplateName
        {
            get => _selectedTemplateName;
            set
            {
                if (SetProperty(ref _selectedTemplateName, value))
                {
                    LoadTemplateFromGallery(value);
                }
            }
        }

        public Page? SelectedGeneratedPage
        {
            get => _selectedGeneratedPage;
            set => SetProperty(ref _selectedGeneratedPage, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public string ActiveTool
        {
            get => _activeTool;
            set => SetProperty(ref _activeTool, value);
        }

        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set
            {
                if (SetProperty(ref _selectedTabIndex, value))
                {
                    if (_selectedTabIndex == 1) // Source tab
                    {
                        UpdateSourceJson();
                    }
                    else if (_selectedTabIndex == 2) // Preview tab
                    {
                        ExecuteGenerateBatch();
                    }
                }
            }
        }

        public string SourceJson
        {
            get => _sourceJson;
            set => SetProperty(ref _sourceJson, value);
        }

        public double ZoomLevel
        {
            get => _zoomLevel;
            set => SetProperty(ref _zoomLevel, Math.Round(value, 2));
        }

        public bool ShowGrid
        {
            get => _showGrid;
            set => SetProperty(ref _showGrid, value);
        }

        public bool SnapToGrid
        {
            get => _snapToGrid;
            set => SetProperty(ref _snapToGrid, value);
        }

        public bool ShowBands
        {
            get => _showBands;
            set => SetProperty(ref _showBands, value);
        }

        public double CursorX
        {
            get => _cursorX;
            set => SetProperty(ref _cursorX, Math.Round(value, 1));
        }

        public double CursorY
        {
            get => _cursorY;
            set => SetProperty(ref _cursorY, Math.Round(value, 1));
        }

        // Commands
        public ICommand GenerateBatchCommand { get; }
        public ICommand LoadSampleDataCommand { get; }
        public ICommand NewTemplateCommand { get; }
        public ICommand OpenTemplateCommand { get; }
        public ICommand SaveTemplateCommand { get; }
        public ICommand ExportPdfCommand { get; }
        public ICommand ExportXpsCommand { get; }
        public ICommand ExportPngCommand { get; }
        public ICommand PrintDocumentCommand { get; }
        public ICommand SelectToolCommand { get; }
        public ICommand DeleteElementCommand { get; }
        public ICommand DuplicateElementCommand { get; }
        public ICommand BringToFrontCommand { get; }
        public ICommand SendToBackCommand { get; }
        public ICommand AlignLeftCommand { get; }
        public ICommand AlignCenterCommand { get; }
        public ICommand AlignRightCommand { get; }
        public ICommand AlignTopCommand { get; }
        public ICommand AlignMiddleCommand { get; }
        public ICommand AlignBottomCommand { get; }
        public ICommand UndoCommand { get; }
        public ICommand RedoCommand { get; }
        public ICommand ApplySourceChangesCommand { get; }
        public ICommand AddFieldCommand { get; }
        public ICommand ImportCsvCommand { get; }
        public ICommand ImportJsonCommand { get; }
        public ICommand AddRowCommand { get; }
        public ICommand DeleteSelectedRowCommand { get; }
        public ICommand ApplyTextColorCommand { get; }
        public ICommand ApplyFillColorCommand { get; }
        public ICommand ApplyBorderColorCommand { get; }

        public void PushUndoState()
        {
            string state = _serializationService.SerializeTemplate(ActiveTemplate);
            _undoStack.Push(state);
            _redoStack.Clear();
        }

        private void ExecuteUndo()
        {
            if (_undoStack.Count == 0) return;
            string currentState = _serializationService.SerializeTemplate(ActiveTemplate);
            _redoStack.Push(currentState);

            string prevState = _undoStack.Pop();
            ActiveTemplate = _serializationService.DeserializeTemplate(prevState);
            StatusMessage = "Undo performed.";
        }

        private void ExecuteRedo()
        {
            if (_redoStack.Count == 0) return;
            string nextState = _redoStack.Pop();
            string currentState = _serializationService.SerializeTemplate(ActiveTemplate);
            _undoStack.Push(currentState);

            ActiveTemplate = _serializationService.DeserializeTemplate(nextState);
            StatusMessage = "Redo performed.";
        }

        private void ExecuteSelectTool(string toolName)
        {
            ActiveTool = toolName;
            StatusMessage = toolName == "Select"
                ? "Select Mode: Click element to select/drag/resize."
                : $"Placement Mode: Click on canvas to place a {toolName}.";
        }

        private void ExecuteDeleteSelectedElement()
        {
            if (SelectedElement != null)
            {
                PushUndoState();
                ActiveTemplate.SourcePage.Overlays.Remove(SelectedElement);
                SelectedElement = null;
                StatusMessage = "Element deleted.";
            }
        }

        private void ExecuteDuplicateSelectedElement()
        {
            if (SelectedElement != null)
            {
                PushUndoState();
                var clone = SelectedElement.Clone();
                clone.Id = Guid.NewGuid().ToString();
                clone.Name = $"{SelectedElement.Name} (Copy)";
                clone.X += 20;
                clone.Y += 20;
                ActiveTemplate.SourcePage.Overlays.Add(clone);
                SelectedElement = clone;
                StatusMessage = "Element duplicated.";
            }
        }

        private void ExecuteBringToFront()
        {
            if (SelectedElement != null && ActiveTemplate.SourcePage.Overlays.Count > 0)
            {
                int maxZ = ActiveTemplate.SourcePage.Overlays.Max(o => o.ZIndex);
                SelectedElement.ZIndex = maxZ + 1;
                StatusMessage = "Element brought to front.";
            }
        }

        private void ExecuteSendToBack()
        {
            if (SelectedElement != null && ActiveTemplate.SourcePage.Overlays.Count > 0)
            {
                int minZ = ActiveTemplate.SourcePage.Overlays.Min(o => o.ZIndex);
                SelectedElement.ZIndex = Math.Max(0, minZ - 1);
                StatusMessage = "Element sent to back.";
            }
        }

        private void ExecuteAlignLeft()
        {
            if (SelectedElement != null)
            {
                PushUndoState();
                SelectedElement.X = ActiveTemplate.SourcePage.Margin;
                StatusMessage = "Aligned to left margin.";
            }
        }

        private void ExecuteAlignCenter()
        {
            if (SelectedElement != null)
            {
                PushUndoState();
                SelectedElement.X = (ActiveTemplate.SourcePage.Width - SelectedElement.Width) / 2.0;
                StatusMessage = "Centered horizontally on page.";
            }
        }

        private void ExecuteAlignRight()
        {
            if (SelectedElement != null)
            {
                PushUndoState();
                SelectedElement.X = ActiveTemplate.SourcePage.Width - ActiveTemplate.SourcePage.Margin - SelectedElement.Width;
                StatusMessage = "Aligned to right margin.";
            }
        }

        private void ExecuteAlignTop()
        {
            if (SelectedElement != null)
            {
                PushUndoState();
                SelectedElement.Y = ActiveTemplate.SourcePage.Margin;
                StatusMessage = "Aligned to top margin.";
            }
        }

        private void ExecuteAlignMiddle()
        {
            if (SelectedElement != null)
            {
                PushUndoState();
                SelectedElement.Y = (ActiveTemplate.SourcePage.Height - SelectedElement.Height) / 2.0;
                StatusMessage = "Centered vertically on page.";
            }
        }

        private void ExecuteAlignBottom()
        {
            if (SelectedElement != null)
            {
                PushUndoState();
                SelectedElement.Y = ActiveTemplate.SourcePage.Height - ActiveTemplate.SourcePage.Margin - SelectedElement.Height;
                StatusMessage = "Aligned to bottom margin.";
            }
        }

        private void ExecuteApplyTextColor(string? hex)
        {
            if (SelectedTextField != null && !string.IsNullOrWhiteSpace(hex))
            {
                PushUndoState();
                SelectedTextField.ColorHex = hex;
                StatusMessage = $"Applied text color {hex}";
            }
        }

        private void ExecuteApplyFillColor(string? hex)
        {
            if (SelectedElement != null && !string.IsNullOrWhiteSpace(hex))
            {
                PushUndoState();
                if (SelectedShape != null) SelectedShape.FillHex = hex;
                SelectedElement.BackgroundColorHex = hex;
                StatusMessage = $"Applied background/fill color {hex}";
            }
        }

        private void ExecuteApplyBorderColor(string? hex)
        {
            if (SelectedElement != null && !string.IsNullOrWhiteSpace(hex))
            {
                PushUndoState();
                if (SelectedShape != null) SelectedShape.StrokeHex = hex;
                SelectedElement.BorderColorHex = hex;
                if (SelectedElement.BorderThickness == 0) SelectedElement.BorderThickness = 1;
                StatusMessage = $"Applied border color {hex}";
            }
        }

        public void LoadTemplateFromGallery(string templateName)
        {
            PushUndoState();
            switch (templateName)
            {
                case "Certificate of Achievement":
                    ActiveTemplate = MockDataService.GetCertificateTemplate();
                    break;
                case "Employee Salary Payslip":
                    ActiveTemplate = MockDataService.GetPayslipTemplate();
                    break;
                case "Shipping & Logistics Dispatch Label":
                    ActiveTemplate = MockDataService.GetShippingLabelTemplate();
                    break;
                default:
                    ActiveTemplate = MockDataService.GetSampleInvoiceTemplate();
                    break;
            }
            ExecuteGenerateBatch();
            StatusMessage = $"Loaded pre-built template: '{templateName}'.";
        }

        public void UpdateSourceJson()
        {
            try
            {
                SourceJson = _serializationService.SerializeTemplate(ActiveTemplate);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Serialization error: {ex.Message}";
            }
        }

        private void ExecuteApplySourceChanges()
        {
            try
            {
                PushUndoState();
                ActiveTemplate = _serializationService.DeserializeTemplate(SourceJson);
                StatusMessage = "Applied JRXML/JSON source changes to template successfully!";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Invalid template JSON syntax: {ex.Message}";
            }
        }

        private void ExecuteNewTemplate()
        {
            PushUndoState();
            ActiveTemplate = new Template
            {
                Name = "New Blank Template",
                Description = "Custom Jasper report layout"
            };
            StatusMessage = "Created new blank report template.";
        }

        private void ExecuteOpenTemplate()
        {
            try
            {
                var dialog = new OpenFileDialog
                {
                    Filter = "ReportFusion / Jasper Template (*.json;*.jrxml)|*.json;*.jrxml|All Files (*.*)|*.*",
                    Title = "Open Template"
                };

                if (dialog.ShowDialog() == true)
                {
                    string json = File.ReadAllText(dialog.FileName);
                    PushUndoState();
                    ActiveTemplate = _serializationService.DeserializeTemplate(json);
                    StatusMessage = $"Loaded template from {Path.GetFileName(dialog.FileName)}";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error opening template: {ex.Message}";
            }
        }

        private void ExecuteSaveTemplate()
        {
            try
            {
                var dialog = new SaveFileDialog
                {
                    Filter = "ReportFusion Template (*.json)|*.json|Jasper JRXML (*.jrxml)|*.jrxml",
                    FileName = $"{ActiveTemplate.Name.Replace(" ", "_")}.json",
                    Title = "Save Template"
                };

                if (dialog.ShowDialog() == true)
                {
                    string json = _serializationService.SerializeTemplate(ActiveTemplate);
                    File.WriteAllText(dialog.FileName, json);
                    StatusMessage = $"Template successfully saved to {dialog.FileName}";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error saving template: {ex.Message}";
            }
        }

        private void ExecuteExportPdf()
        {
            try
            {
                if (GeneratedPages.Count == 0) ExecuteGenerateBatch();

                var dialog = new SaveFileDialog
                {
                    Filter = "XPS / PDF Document (*.xps)|*.xps|High-Res PNG Page (*.png)|*.png",
                    FileName = $"{ActiveTemplate.Name.Replace(" ", "_")}_Export.xps",
                    Title = "Export Report Document"
                };

                if (dialog.ShowDialog() == true)
                {
                    if (dialog.FileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                    {
                        var pageToExport = SelectedGeneratedPage ?? GeneratedPages[0];
                        _exportEngine.ExportToPng(pageToExport, dialog.FileName);
                    }
                    else
                    {
                        _exportEngine.ExportToXps(GeneratedPages, dialog.FileName);
                    }
                    StatusMessage = $"Successfully exported {GeneratedPages.Count} pages to {dialog.FileName}";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error exporting PDF/XPS: {ex.Message}";
            }
        }

        private void ExecuteExportXps() => ExecuteExportPdf();

        private void ExecuteExportPng()
        {
            try
            {
                if (GeneratedPages.Count == 0) ExecuteGenerateBatch();
                var dialog = new SaveFileDialog
                {
                    Filter = "PNG Image (*.png)|*.png",
                    FileName = "Report_Page_1.png"
                };
                if (dialog.ShowDialog() == true)
                {
                    var page = SelectedGeneratedPage ?? GeneratedPages[0];
                    _exportEngine.ExportToPng(page, dialog.FileName);
                    StatusMessage = $"Exported PNG to {dialog.FileName}";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error exporting PNG: {ex.Message}";
            }
        }

        private void ExecutePrintDocument()
        {
            try
            {
                if (GeneratedPages.Count == 0) ExecuteGenerateBatch();
                var printDialog = new System.Windows.Controls.PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    var fixedDoc = _exportEngine.CreateFixedDocument(GeneratedPages);
                    printDialog.PrintDocument(fixedDoc.DocumentPaginator, ActiveTemplate.Name);
                    StatusMessage = "Printed document successfully.";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Print error: {ex.Message}";
            }
        }

        private void ExecuteImportCsv()
        {
            try
            {
                var dialog = new OpenFileDialog
                {
                    Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                    Title = "Import Dataset CSV"
                };

                if (dialog.ShowDialog() == true)
                {
                    var lines = File.ReadAllLines(dialog.FileName);
                    if (lines.Length < 2) throw new Exception("CSV must contain at least a header row and 1 data row.");

                    var headers = lines[0].Split(',').Select(h => h.Trim().Trim('"')).ToArray();
                    DataRows.Clear();

                    for (int i = 1; i < lines.Length; i++)
                    {
                        if (string.IsNullOrWhiteSpace(lines[i])) continue;
                        var values = lines[i].Split(',');
                        var row = new DataRowModel();
                        for (int h = 0; h < headers.Length && h < values.Length; h++)
                        {
                            string val = values[h].Trim().Trim('"');
                            if (double.TryParse(val, out double numVal))
                                row.Fields[headers[h]] = numVal;
                            else
                                row.Fields[headers[h]] = val;
                        }
                        DataRows.Add(row);
                    }

                    ExecuteGenerateBatch();
                    StatusMessage = $"Imported {DataRows.Count} rows from {Path.GetFileName(dialog.FileName)} ({headers.Length} fields discovered).";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error importing CSV: {ex.Message}";
            }
        }

        private void ExecuteImportJson()
        {
            try
            {
                var dialog = new OpenFileDialog
                {
                    Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*",
                    Title = "Import Dataset JSON Array"
                };

                if (dialog.ShowDialog() == true)
                {
                    string json = File.ReadAllText(dialog.FileName);
                    using var doc = JsonDocument.Parse(json);

                    if (doc.RootElement.ValueKind != JsonValueKind.Array)
                        throw new Exception("JSON root must be an array of objects [ { ... }, { ... } ].");

                    DataRows.Clear();
                    foreach (var item in doc.RootElement.EnumerateArray())
                    {
                        var row = new DataRowModel();
                        foreach (var prop in item.EnumerateObject())
                        {
                            row.Fields[prop.Name] = prop.Value.ToString();
                        }
                        DataRows.Add(row);
                    }

                    ExecuteGenerateBatch();
                    StatusMessage = $"Imported {DataRows.Count} rows from {Path.GetFileName(dialog.FileName)}.";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error importing JSON: {ex.Message}";
            }
        }

        private void ExecuteAddRow()
        {
            var newRow = new DataRowModel();
            if (DataRows.Count > 0)
            {
                foreach (var k in DataRows[0].Fields.Keys)
                {
                    newRow.Fields[k] = $"New {k}";
                }
            }
            else
            {
                newRow.Fields["CustomerName"] = "New Customer";
                newRow.Fields["Amount"] = 1000.00;
            }
            DataRows.Add(newRow);
            ExecuteGenerateBatch();
            StatusMessage = $"Added new data row (#{DataRows.Count}).";
        }

        private void ExecuteDeleteRow(DataRowModel? row)
        {
            if (row != null && DataRows.Contains(row))
            {
                DataRows.Remove(row);
                ExecuteGenerateBatch();
                StatusMessage = "Deleted data row.";
            }
        }

        private void ExecuteAddNewField()
        {
            int nextIdx = DataRows.Count > 0 ? DataRows[0].Fields.Count + 1 : 1;
            string key = $"CustomField_{nextIdx}";
            foreach (var row in DataRows)
            {
                row.Fields[key] = $"Value {nextIdx}";
            }
            StatusMessage = $"Added new field '{key}'. You can bind elements using $F{{{key}}}.";
        }

        public void ExecuteGenerateBatch()
        {
            try
            {
                StatusMessage = "Compiling template and binding dataset records...";
                GeneratedPages.Clear();

                var rowsList = new List<DataRowModel>(DataRows);
                List<Page> results = _batchGenerator.Generate(ActiveTemplate, rowsList, RequestedCount);

                foreach (var page in results)
                {
                    GeneratedPages.Add(page);
                }

                StatusMessage = $"Compiled {GeneratedPages.Count} data-bound pages successfully!";
                if (GeneratedPages.Count > 0)
                {
                    SelectedGeneratedPage = GeneratedPages[0];
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error generating batch: {ex.Message}";
            }
        }

        private void ExecuteLoadSampleData()
        {
            DataRows.Clear();
            foreach (var row in MockDataService.GetSampleDataRows())
            {
                DataRows.Add(row);
            }
            ExecuteGenerateBatch();
            StatusMessage = "Loaded sample dataset (5 invoice rows).";
        }
    }
}
