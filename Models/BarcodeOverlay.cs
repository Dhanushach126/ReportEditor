namespace ReportFusion.Models
{
    public class BarcodeOverlay : OverlayElement
    {
        private string _codeType = "QRCode"; // "QRCode", "Code128", "DataMatrix"
        private string _contentExpression = "https://reportfusion.internal/verify/12345";
        private string _foregroundHex = "#0F172A";
        private string _backgroundHex = "#FFFFFF";
        private bool _showHumanReadableText = true;

        public BarcodeOverlay()
        {
            Name = "QR / Barcode";
            Width = 90;
            Height = 90;
        }

        public string CodeType
        {
            get => _codeType;
            set => SetProperty(ref _codeType, value);
        }

        public string ContentExpression
        {
            get => _contentExpression;
            set => SetProperty(ref _contentExpression, value);
        }

        public string ForegroundHex
        {
            get => _foregroundHex;
            set => SetProperty(ref _foregroundHex, value);
        }

        public string BackgroundHex
        {
            get => _backgroundHex;
            set => SetProperty(ref _backgroundHex, value);
        }

        public bool ShowHumanReadableText
        {
            get => _showHumanReadableText;
            set => SetProperty(ref _showHumanReadableText, value);
        }

        public override OverlayElement Clone()
        {
            var clone = new BarcodeOverlay
            {
                CodeType = this.CodeType,
                ContentExpression = this.ContentExpression,
                ForegroundHex = this.ForegroundHex,
                BackgroundHex = this.BackgroundHex,
                ShowHumanReadableText = this.ShowHumanReadableText
            };
            CopyBasePropertiesTo(clone);
            return clone;
        }
    }
}
