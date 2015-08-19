using BrrrBayBay.AircraftTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.ATCSharpMain
{
    public class AircraftModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        
        private bool _isVisibleOnMap = false;

        public Boolean IsVisibleOnMap
        {
            get
            {
                return _isVisibleOnMap;
            }
            private set
            {
                if (value != _isVisibleOnMap)
                {
                    _isVisibleOnMap = value;
                    NotifyPropertyChanged("IsVisibleOnMap");
                }
            }
        }

        private bool _isVisibleInList = false;

        public Boolean IsVisibleInList
        {
            get
            {
                return _isVisibleInList;
            }
            private set
            {
                if (value != _isVisibleInList)
                {
                    _isVisibleInList = value;
                    NotifyPropertyChanged("IsVisibleInList");
                }
            }
        }

        private Aircraft _aircraftdata = null;

        public Aircraft AircraftData
        {
            get
            {
                return _aircraftdata;
            }
            set
            {
                // First unhook the old PropertyChanged event if needed
                if(_aircraftdata != null)
                {
                    try
                    {
                        _aircraftdata.PropertyChanged -= _aircraftdata_PropertyChanged;
                    }
                    catch { }
                }
                _aircraftdata = value;
                NotifyPropertyChanged("AircraftData");
                _aircraftdata.PropertyChanged += _aircraftdata_PropertyChanged;
            }
        }


        private FilteringCriteria _filterCriteria;

        public FilteringCriteria FilterCriteria
        {
            get { return _filterCriteria; }
            set
            {
                if(_filterCriteria != null)
                {
                    try
                    {
                        _filterCriteria.PropertyChanged -= _filterCriteria_PropertyChanged;
                    }
                    catch { }
                }
                _filterCriteria = value;
                NotifyPropertyChanged("FilterCriteria");

                if (_filterCriteria != null)
                {
                    _filterCriteria.PropertyChanged += _filterCriteria_PropertyChanged;
                }
                updateFilters();
            }
        }

        private bool _isSelected;

        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                _isSelected = value;
                NotifyPropertyChanged("IsSelected");
            }
        }


        public AircraftModel()
        {

        }


        private void _filterCriteria_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            updateFilters();
        }


        private void _aircraftdata_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            updateFilters();
        }


        private void updateFilters()
        {
            if (AircraftData == null || FilterCriteria == null) return;

            IsVisibleOnMap = setOnMapVisibility();
            IsVisibleInList = setInListVisibility();
        }

        private bool setOnMapVisibility()
        {
            if (FilterCriteria.RequireValidCallsign)
            {
                if (AircraftData.Callsign == null) return false;
            }

            if (AircraftData.Latitude == null || AircraftData.Longitude == null) return false;

            return true;
        }

        private bool setInListVisibility()
        {
            if (FilterCriteria.RequireValidCallsign)
            {
                if (AircraftData.Callsign == null) return false;
            }

            if (FilterCriteria.RequireValidPosition)
            {
                if (AircraftData.Latitude == null || AircraftData.Longitude == null) return false;
            }

            return true;

        }


        private void NotifyPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

    }
}
