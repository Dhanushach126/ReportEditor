namespace ReportFusion.Models
{
    public class TextFieldOverlay : OverlayElement
    {
        private string _text = string.Empty;
        private string _expression = string.Empty; // Jasper expression e.g. "$F{CustomerName}" or "$P{ReportTitle}"
        private double _fontSize = 14.0;
        private string _fontFamily = "Segoe UI";
        private string _colorHex = "#0F172A";
        private bool _isBold = false;
        private bool _isItalic = false;
        private bool _isUnderline = false;
        private string _textAlignment = "Left"; // Left, Center, Right, Justify
        private string _verticalAlignment = "Top"; // Top, Center, Bottom
        private string _formatPattern = string.Empty; // e.g. "C2" (Currency), "yyyy-MM-dd" (Date), "N2" (Number)

        public TextFieldOverlay()
        {
            Name = "Text Field";
        }

        public string Text
        {
            get => _text;
            set => SetProperty(ref _text, value);
        }

        public string Expression
        {
            get => _expression;
            set => SetProperty(ref _expression, value);
        }

        public double FontSize
        {
            get => _fontSize;
            set => SetProperty(ref _fontSize, Math.Max(4, Math.Round(value, 1)));
        }

        public string FontFamily
        {
            get => _fontFamily;
            set => SetProperty(ref _fontFamily, value);
        }

        public string ColorHex
        {
            get => _colorHex;
            set => SetProperty(ref _colorHex, value);
        }

        public bool IsBold
        {
            get => _isBold;
            set => SetProperty(ref _isBold, value);
        }

        public bool IsItalic
        {
            get => _isItalic;
            set => SetProperty(ref _isItalic, value);
        }

        public bool IsUnderline
        {
            get => _isUnderline;
            set => SetProperty(ref _isUnderline, value);
        }

        public string TextAlignment
        {
            get => _textAlignment;
            set => SetProperty(ref _textAlignment, value);
        }

        public string VerticalAlignment
        {
            get => _verticalAlignment;
            set => SetProperty(ref _verticalAlignment, value);
        }

        public string FormatPattern
        {
            get => _formatPattern;
            set => SetProperty(ref _formatPattern, value);
        }

        public override OverlayElement Clone()
        {
            var clone = new TextFieldOverlay
            {
                Text = this.Text,
                Expression = this.Expression,
                FontSize = this.FontSize,
                FontFamily = this.FontFamily,
                ColorHex = this.ColorHex,
                IsBold = this.IsBold,
                IsItalic = this.IsItalic,
                IsUnderline = this.IsUnderline,
                TextAlignment = this.TextAlignment,
                VerticalAlignment = this.VerticalAlignment,
                FormatPattern = this.FormatPattern
            };
            CopyBasePropertiesTo(clone);
            return clone;
        }
    }
}
