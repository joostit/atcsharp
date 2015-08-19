using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.ATCSharpMain
{
    public class FilteringCriteria : INotifyPropertyChanged
    {


        private bool _requireValidPosition;

        public bool RequireValidPosition
        {
            get { return _requireValidPosition; }
            set { _requireValidPosition = value; }
        }

        private bool _requireValidCallsign;

        public bool RequireValidCallsign
        {
            get { return _requireValidCallsign; }
            set { _requireValidCallsign = value; }
        }



        public FilteringCriteria()
        {
            _requireValidPosition = false;
            _requireValidCallsign = true;
        }


        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
