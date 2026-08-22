namespace ReportFusion.Models
{
    public class ShapeOverlay : OverlayElement
    {
        private string _shapeType = "Rectangle"; // "Rectangle", "Line", "Ellipse"
        private string _fillHex = "#3B82F6";
        private string _strokeHex = "#1D4ED8";
        private double _strokeThickness = 1.0;
        private double _cornerRadius = 4.0;
        private string _lineOrientation = "Horizontal"; // "Horizontal", "Vertical"

        public ShapeOverlay()
        {
            Name = "Shape";
            Width = 150;
            Height = 40;
        }

        public string ShapeType
        {
            get => _shapeType;
            set => SetProperty(ref _shapeType, value);
        }

        public string FillHex
        {
            get => _fillHex;
            set => SetProperty(ref _fillHex, value);
        }

        public string StrokeHex
        {
            get => _strokeHex;
            set => SetProperty(ref _strokeHex, value);
        }

        public double StrokeThickness
        {
            get => _strokeThickness;
            set => SetProperty(ref _strokeThickness, value);
        }

        public double CornerRadius
        {
            get => _cornerRadius;
            set => SetProperty(ref _cornerRadius, value);
        }

        public string LineOrientation
        {
            get => _lineOrientation;
            set => SetProperty(ref _lineOrientation, value);
        }

        public override OverlayElement Clone()
        {
            var clone = new ShapeOverlay
            {
                ShapeType = this.ShapeType,
                FillHex = this.FillHex,
                StrokeHex = this.StrokeHex,
                StrokeThickness = this.StrokeThickness,
                CornerRadius = this.CornerRadius,
                LineOrientation = this.LineOrientation
            };
            CopyBasePropertiesTo(clone);
            return clone;
        }
    }
}
