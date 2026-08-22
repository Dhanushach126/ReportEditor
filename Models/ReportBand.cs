using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ReportFusion.Models
{
    public class ReportBand : INotifyPropertyChanged
    {
        private string _name = "Detail";
        private string _bandType = "Detail"; // Title, PageHeader, ColumnHeader, Detail, ColumnFooter, PageFooter, Summary, Background
        private double _height = 120;
        private bool _isVisible = true;
        private string _backgroundColorHex = "#00000000";

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string BandType
        {
            get => _bandType;
            set => SetProperty(ref _bandType, value);
        }

        public double Height
        {
            get => _height;
            set => SetProperty(ref _height, value);
        }

        public bool IsVisible
        {
            get => _isVisible;
            set => SetProperty(ref _isVisible, value);
        }

        public string BackgroundColorHex
        {
            get => _backgroundColorHex;
            set => SetProperty(ref _backgroundColorHex, value);
        }

        public ReportBand Clone()
        {
            return new ReportBand
            {
                Name = this.Name,
                BandType = this.BandType,
                Height = this.Height,
                IsVisible = this.IsVisible,
                BackgroundColorHex = this.BackgroundColorHex
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(storage, value)) return false;
            storage = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }
    }
}
