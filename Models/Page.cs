using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ReportFusion.Models
{
    public class Page : INotifyPropertyChanged
    {
        private string _pageId = Guid.NewGuid().ToString();
        private int _pageIndex;
        private double _width = 816; // Standard 8.5 x 11 in @ 96 DPI (Letter)
        private double _height = 1056;
        private double _margin = 48;
        private ObservableCollection<OverlayElement> _overlays = new ObservableCollection<OverlayElement>();

        public string PageId
        {
            get => _pageId;
            set => SetProperty(ref _pageId, value);
        }

        public int PageIndex
        {
            get => _pageIndex;
            set => SetProperty(ref _pageIndex, value);
        }

        public double Width
        {
            get => _width;
            set => SetProperty(ref _width, value);
        }

        public double Height
        {
            get => _height;
            set => SetProperty(ref _height, value);
        }

        public double Margin
        {
            get => _margin;
            set => SetProperty(ref _margin, value);
        }

        public ObservableCollection<OverlayElement> Overlays
        {
            get => _overlays;
            set => SetProperty(ref _overlays, value);
        }

        /// <summary>
        /// Performs a deep copy of the page and its overlay elements.
        /// </summary>
        public Page Clone()
        {
            var clonedPage = new Page
            {
                PageId = Guid.NewGuid().ToString(),
                PageIndex = this.PageIndex,
                Width = this.Width,
                Height = this.Height,
                Margin = this.Margin,
                Overlays = new ObservableCollection<OverlayElement>()
            };

            foreach (var overlay in this.Overlays)
            {
                clonedPage.Overlays.Add(overlay.Clone());
            }

            return clonedPage;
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
