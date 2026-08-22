using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ReportFusion.Models
{
    public class TableColumnDefinition
    {
        public string Header { get; set; } = "Column";
        public string BindingKey { get; set; } = "Field";
        public double Width { get; set; } = 100;
        public string Alignment { get; set; } = "Left";
        public string Format { get; set; } = string.Empty;

        public TableColumnDefinition Clone()
        {
            return new TableColumnDefinition
            {
                Header = this.Header,
                BindingKey = this.BindingKey,
                Width = this.Width,
                Alignment = this.Alignment,
                Format = this.Format
            };
        }
    }

    public class TableOverlay : OverlayElement
    {
        private string _headerBackgroundHex = "#1E293B";
        private string _headerForegroundHex = "#F8FAFC";
        private string _rowBackgroundHex = "#0F172A";
        private string _altRowBackgroundHex = "#1E293B";
        private string _rowForegroundHex = "#E2E8F0";
        private double _rowHeight = 26;
        private double _headerHeight = 30;
        private bool _showGridLines = true;
        private string _tableDatasetKey = "LineItems";

        public TableOverlay()
        {
            Name = "Data Table";
            Width = 500;
            Height = 180;
            Columns = new ObservableCollection<TableColumnDefinition>
            {
                new TableColumnDefinition { Header = "Item Description", BindingKey = "Description", Width = 220 },
                new TableColumnDefinition { Header = "Qty", BindingKey = "Quantity", Width = 60, Alignment = "Right" },
                new TableColumnDefinition { Header = "Unit Price", BindingKey = "UnitPrice", Width = 100, Alignment = "Right", Format = "C2" },
                new TableColumnDefinition { Header = "Total", BindingKey = "Total", Width = 120, Alignment = "Right", Format = "C2" }
            };
        }

        public ObservableCollection<TableColumnDefinition> Columns { get; set; }

        public string HeaderBackgroundHex
        {
            get => _headerBackgroundHex;
            set => SetProperty(ref _headerBackgroundHex, value);
        }

        public string HeaderForegroundHex
        {
            get => _headerForegroundHex;
            set => SetProperty(ref _headerForegroundHex, value);
        }

        public string RowBackgroundHex
        {
            get => _rowBackgroundHex;
            set => SetProperty(ref _rowBackgroundHex, value);
        }

        public string AltRowBackgroundHex
        {
            get => _altRowBackgroundHex;
            set => SetProperty(ref _altRowBackgroundHex, value);
        }

        public string RowForegroundHex
        {
            get => _rowForegroundHex;
            set => SetProperty(ref _rowForegroundHex, value);
        }

        public double RowHeight
        {
            get => _rowHeight;
            set => SetProperty(ref _rowHeight, value);
        }

        public double HeaderHeight
        {
            get => _headerHeight;
            set => SetProperty(ref _headerHeight, value);
        }

        public bool ShowGridLines
        {
            get => _showGridLines;
            set => SetProperty(ref _showGridLines, value);
        }

        public string TableDatasetKey
        {
            get => _tableDatasetKey;
            set => SetProperty(ref _tableDatasetKey, value);
        }

        public List<Dictionary<string, object>> SampleRows { get; set; } = new List<Dictionary<string, object>>
        {
            new Dictionary<string, object> { { "Description", "Standard Subscription Plan" }, { "Quantity", 1 }, { "UnitPrice", 49.00 }, { "Total", 49.00 } },
            new Dictionary<string, object> { { "Description", "Document Storage Addon (100GB)" }, { "Quantity", 2 }, { "UnitPrice", 15.00 }, { "Total", 30.00 } },
            new Dictionary<string, object> { { "Description", "Priority Support SLA" }, { "Quantity", 1 }, { "UnitPrice", 25.00 }, { "Total", 25.00 } }
        };

        public override OverlayElement Clone()
        {
            var clone = new TableOverlay
            {
                HeaderBackgroundHex = this.HeaderBackgroundHex,
                HeaderForegroundHex = this.HeaderForegroundHex,
                RowBackgroundHex = this.RowBackgroundHex,
                AltRowBackgroundHex = this.AltRowBackgroundHex,
                RowForegroundHex = this.RowForegroundHex,
                RowHeight = this.RowHeight,
                HeaderHeight = this.HeaderHeight,
                ShowGridLines = this.ShowGridLines,
                TableDatasetKey = this.TableDatasetKey,
                Columns = new ObservableCollection<TableColumnDefinition>()
            };

            foreach (var col in this.Columns)
            {
                clone.Columns.Add(col.Clone());
            }

            foreach (var r in this.SampleRows)
            {
                clone.SampleRows.Add(new Dictionary<string, object>(r));
            }

            CopyBasePropertiesTo(clone);
            return clone;
        }
    }
}
