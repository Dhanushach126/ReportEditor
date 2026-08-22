using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ReportFusion.Models
{
    public abstract class OverlayElement : INotifyPropertyChanged
    {
        private string _id = Guid.NewGuid().ToString();
        private string _name = "Element";
        private double _x;
        private double _y;
        private double _width = 120;
        private double _height = 30;
        private double _rotation = 0;
        private int _zIndex = 0;
        private string _bindingKey = string.Empty;
        private string _backgroundColorHex = "#00000000"; // Transparent default
        private string _borderColorHex = "#00000000";
        private double _borderThickness = 0;
        private double _opacity = 1.0;
        private bool _isSelected = false;
        private bool _isVisible = true;
        private string _bandType = "Detail"; // Title, PageHeader, ColumnHeader, Detail, ColumnFooter, PageFooter, Summary, Background

        public string Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public double X
        {
            get => _x;
            set => SetProperty(ref _x, Math.Round(value, 2));
        }

        public double Y
        {
            get => _y;
            set => SetProperty(ref _y, Math.Round(value, 2));
        }

        public double Width
        {
            get => _width;
            set => SetProperty(ref _width, Math.Max(1, Math.Round(value, 2)));
        }

        public double Height
        {
            get => _height;
            set => SetProperty(ref _height, Math.Max(1, Math.Round(value, 2)));
        }

        public double Rotation
        {
            get => _rotation;
            set => SetProperty(ref _rotation, value);
        }

        public int ZIndex
        {
            get => _zIndex;
            set => SetProperty(ref _zIndex, value);
        }

        public string BindingKey
        {
            get => _bindingKey;
            set => SetProperty(ref _bindingKey, value);
        }

        public string BackgroundColorHex
        {
            get => _backgroundColorHex;
            set => SetProperty(ref _backgroundColorHex, value);
        }

        public string BorderColorHex
        {
            get => _borderColorHex;
            set => SetProperty(ref _borderColorHex, value);
        }

        public double BorderThickness
        {
            get => _borderThickness;
            set => SetProperty(ref _borderThickness, value);
        }

        public double Opacity
        {
            get => _opacity;
            set => SetProperty(ref _opacity, value);
        }

        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        public bool IsVisible
        {
            get => _isVisible;
            set => SetProperty(ref _isVisible, value);
        }

        public string BandType
        {
            get => _bandType;
            set => SetProperty(ref _bandType, value);
        }

        public abstract OverlayElement Clone();

        public event PropertyChangedEventHandler? PropertyChanged;

        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(storage, value)) return false;
            storage = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }

        protected void CopyBasePropertiesTo(OverlayElement target)
        {
            target.Id = this.Id;
            target.Name = this.Name;
            target.X = this.X;
            target.Y = this.Y;
            target.Width = this.Width;
            target.Height = this.Height;
            target.Rotation = this.Rotation;
            target.ZIndex = this.ZIndex;
            target.BindingKey = this.BindingKey;
            target.BackgroundColorHex = this.BackgroundColorHex;
            target.BorderColorHex = this.BorderColorHex;
            target.BorderThickness = this.BorderThickness;
            target.Opacity = this.Opacity;
            target.BandType = this.BandType;
            target.IsVisible = this.IsVisible;
        }
    }
}
