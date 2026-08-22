using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ReportFusion.Models
{
    public class Template : INotifyPropertyChanged
    {
        private string _templateId = Guid.NewGuid().ToString();
        private string _name = "Default Template";
        private string _description = "Jasper-style Report Template";
        private string _orientation = "Portrait"; // Portrait, Landscape
        private Page _sourcePage = new Page();
        private ObservableCollection<ReportBand> _bands = new ObservableCollection<ReportBand>();
        private Dictionary<string, string> _bindings = new Dictionary<string, string>();
        private Dictionary<string, object> _parameters = new Dictionary<string, object>();
        private Dictionary<string, string> _variables = new Dictionary<string, string>();

        public Template()
        {
            // Initialize default standard Jaspersoft bands
            _bands.Add(new ReportBand { Name = "Title", BandType = "Title", Height = 80 });
            _bands.Add(new ReportBand { Name = "Page Header", BandType = "PageHeader", Height = 40 });
            _bands.Add(new ReportBand { Name = "Column Header", BandType = "ColumnHeader", Height = 30 });
            _bands.Add(new ReportBand { Name = "Detail", BandType = "Detail", Height = 200 });
            _bands.Add(new ReportBand { Name = "Column Footer", BandType = "ColumnFooter", Height = 30 });
            _bands.Add(new ReportBand { Name = "Page Footer", BandType = "PageFooter", Height = 40 });
            _bands.Add(new ReportBand { Name = "Summary", BandType = "Summary", Height = 80 });
        }

        public string TemplateId
        {
            get => _templateId;
            set => SetProperty(ref _templateId, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public string Orientation
        {
            get => _orientation;
            set => SetProperty(ref _orientation, value);
        }

        public Page SourcePage
        {
            get => _sourcePage;
            set => SetProperty(ref _sourcePage, value);
        }

        public ObservableCollection<ReportBand> Bands
        {
            get => _bands;
            set => SetProperty(ref _bands, value);
        }

        public Dictionary<string, string> Bindings
        {
            get => _bindings;
            set => SetProperty(ref _bindings, value);
        }

        public Dictionary<string, object> Parameters
        {
            get => _parameters;
            set => SetProperty(ref _parameters, value);
        }

        public Dictionary<string, string> Variables
        {
            get => _variables;
            set => SetProperty(ref _variables, value);
        }

        public List<OverlayElement> Elements
        {
            get => new List<OverlayElement>(_sourcePage.Overlays);
            set
            {
                _sourcePage.Overlays.Clear();
                foreach (var el in value)
                {
                    _sourcePage.Overlays.Add(el);
                }
                OnPropertyChanged();
            }
        }

        public Template Clone()
        {
            var clone = new Template
            {
                TemplateId = this.TemplateId,
                Name = this.Name,
                Description = this.Description,
                Orientation = this.Orientation,
                SourcePage = this.SourcePage.Clone(),
                Bindings = new Dictionary<string, string>(this.Bindings),
                Parameters = new Dictionary<string, object>(this.Parameters),
                Variables = new Dictionary<string, string>(this.Variables),
                Bands = new ObservableCollection<ReportBand>()
            };

            foreach (var band in this.Bands)
            {
                clone.Bands.Add(band.Clone());
            }

            return clone;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(storage, value)) return false;
            storage = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
