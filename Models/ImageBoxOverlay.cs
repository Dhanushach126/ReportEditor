namespace ReportFusion.Models
{
    public class ImageBoxOverlay : OverlayElement
    {
        private string _sharedImagePath = string.Empty;
        private string _stretchMode = "Uniform"; // None, Fill, Uniform, UniformToFill
        private double _cornerRadius = 0;

        public ImageBoxOverlay()
        {
            Name = "Image Box";
        }

        // Reference to shared image asset to avoid duplicative heavy memory footprint
        public string SharedImagePath
        {
            get => _sharedImagePath;
            set => SetProperty(ref _sharedImagePath, value);
        }

        public string StretchMode
        {
            get => _stretchMode;
            set => SetProperty(ref _stretchMode, value);
        }

        public double CornerRadius
        {
            get => _cornerRadius;
            set => SetProperty(ref _cornerRadius, value);
        }

        public override OverlayElement Clone()
        {
            var clone = new ImageBoxOverlay
            {
                SharedImagePath = this.SharedImagePath, // Shared immutable reference
                StretchMode = this.StretchMode,
                CornerRadius = this.CornerRadius
            };
            CopyBasePropertiesTo(clone);
            return clone;
        }
    }
}
