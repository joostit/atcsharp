// Copyright © 2010 onwards, Andrew Whewell
// All rights reserved.
//
// Redistribution and use of this software in source and binary forms, with or without modification, are permitted provided that the following conditions are met:
//    * Redistributions of source code must retain the above copyright notice, this list of conditions and the following disclaimer.
//    * Redistributions in binary form must reproduce the above copyright notice, this list of conditions and the following disclaimer in the documentation and/or other materials provided with the distribution.
//    * Neither the name of the author nor the names of the program's contributors may be used to endorse or promote products derived from this software without specific prior written permission.
//
// THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE AUTHORS OF THE SOFTWARE BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.

using BrrrBayBay.AdsbHandling.MessageParsing;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace BrrrBayBay.AircraftTracking
{
    /// <summary>
    /// The default implementation of <see cref="IAircraft"/>.
    /// </summary>
    public class Aircraft : INotifyPropertyChanged
    {
        #region Fields
        /// <summary>
        /// Number of ticks in a second.
        /// </summary>
        private const long TicksPerSecond = 10000000L;

        /// <summary>
        /// The threshold distance in KM between two points that can cause the trails to reset. If the distance between
        /// two consecutive points for an aircraft is higher than this and the time threshold is passed (see <see cref="_ResetCoordinatesTime"/>)
        /// then the trail is reset.
        /// </summary>
        /// <remarks>This is about 10 nautical miles. Any 'jump' between two positions that is less than this distance will never
        /// trigger a trail reset, even if it is wrong. This figure may need tuning. It needs to be quite large though to counteract
        /// the 'shrinking time' effect arising from not knowing the real time a message was transmitted by an aircraft (BaseStation's
        /// timestamp is inaccurate).</remarks>
        private const double _ResetCoordinatesDistance = 18.0;

        /// <summary>
        /// See <see cref="_ResetCoordinatesDistance"/>. The period is in 100-nanosecond units. If the distance between two points exceeds
        /// <see cref="_ResetCoordinatesDistance"/> then the factor by which it is exceeded is multiplied by this threshold. This is the
        /// time that the aircraft is given to cover that distance - if it manages to cover it quicker then the trail is reset. If
        /// it took longer than this then the aircraft just dropped out of range for a bit and the trail is preserved.
        /// </summary>
        /// <remarks>Originally this was set at the speed of an SR-71, ~ mach 3, but in tests with a receiver that was transmitting
        /// a lot of bad positions some A319s were seen travelling at mach 2 :) So it's had to be tuned down quite a bit. The speed
        /// of sound at sea level is 0.34 km/sec.</remarks>
        private const double _ResetCoordinatesTime = (18.0 / 0.4) * 10000000.0;  // anything that covers 18km in under 45 seconds will reset the trail
        #endregion

        #region Properties

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long DataVersion { get; set; }

        private string _Icao24;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public string Icao24
        {
            get
            {
                return _Icao24;
            }
            set
            {
                if (value != _Icao24)
                {
                    _Icao24 = value;
                    NotifyPropertyChanged("Icao24");
                }
            }
        }


        private string _Callsign;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public string Callsign
        {
            get
            { return _Callsign; }
            set
            {
                if (value != _Callsign)
                {
                    _Callsign = value;
                    NotifyPropertyChanged("Callsign");
                }
            }
        }


        private int? _BarometricAltitude;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public int? BarometricAltitude
        {
            get
            {
                return _BarometricAltitude;
            }
            set
            {
                if (value != _BarometricAltitude)
                {
                    _BarometricAltitude = value;
                    NotifyPropertyChanged("BarometricAltitude");
                }
            }
        }

        private float? _AirSpeed;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public float? AirSpeed
        {
            get
            {
                return _AirSpeed;
            }
            set
            {
                if (value != _AirSpeed)
                {
                    _AirSpeed = value;
                    NotifyPropertyChanged("AirSpeed");
                }
            }
        }


        private float? _GroundSpeed;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public float? GroundSpeed
        {
            get
            {
                return _GroundSpeed;
            }
            set
            {
                if (value != _GroundSpeed)
                {
                    _GroundSpeed = value;
                    NotifyPropertyChanged("GroundSpeed");
                }
            }
        }


        private double? _Latitude;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public double? Latitude
        {
            get
            {
                return _Latitude;
            }
            set
            {
                if (value != _Latitude)
                {
                    _Latitude = value;
                    NotifyPropertyChanged("Latitude");
                }
            }
        }

        private double? _Longitude;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public double? Longitude
        {
            get
            {
                return _Longitude;
            }
            set
            {
                if (value != _Longitude)
                {
                    _Longitude = value;
                    NotifyPropertyChanged("Longitude");
                }
            }
        }


        private DateTime? _PositionTime;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public DateTime? PositionTime
        {
            get
            {
                return _PositionTime;
            }
            set
            {
                if (value != _PositionTime)
                {
                    _PositionTime = value;
                    NotifyPropertyChanged("PositionTime");
                }
            }
        }

        private float? _Track;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public float? Track
        {
            get
            {
                return _Track;
            }
            set
            {
                if (value != _Track)
                {
                    _Track = value;
                    NotifyPropertyChanged("Track");
                }
            }
        }


        private int? _VerticalRate;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public int? VerticalRate
        {
            get
            {
                return _VerticalRate;
            }
            set
            {
                if (value != _VerticalRate)
                {
                    _VerticalRate = value;
                    NotifyPropertyChanged("VerticalRate");
                }
            }
        }


        private bool? _Emergency;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public bool? Emergency
        {
            get
            {
                return _Emergency;
            }
            set
            {
                if (value != _Emergency)
                {
                    _Emergency = value;
                    NotifyPropertyChanged("Emergency");
                }
            }
        }


        private string _Registration;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public string Registration
        {
            get
            {
                return _Registration;
            }
            set
            {
                if (value != _Registration)
                {
                    _Registration = value;
                    NotifyPropertyChanged("Registration");
                }
            }
        }


        private DateTime _FirstSeen;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public DateTime FirstSeen
        {
            get
            {
                return _FirstSeen;
            }
            set
            {
                if (value != _FirstSeen)
                {
                    _FirstSeen = value;
                    NotifyPropertyChanged("FirstSeen");
                }
            }
        }


        private long _CountMessagesReceived;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public long CountMessagesReceived
        {
            get
            {
                return _CountMessagesReceived;
            }
            set
            {
                if (value != _CountMessagesReceived)
                {
                    _CountMessagesReceived = value;
                    NotifyPropertyChanged("CountMessagesReceived");
                }
            }
        }

        private DateTime _lastUpdate;

        /// <summary>
        /// See interface docs.
        /// </summary>
        public DateTime LastUpdate
        {
            get
            {
                return _lastUpdate;
            }
            set
            {
                _lastUpdate = value;
                NotifyPropertyChanged("LastUpdate");
            }
        }


        /// <summary>
        /// See interface docs.
        /// </summary>
        public List<Coordinate> FullCoordinates { get; private set; }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public List<Coordinate> ShortCoordinates { get; private set; }

        private bool? _OnGround;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public bool? OnGround
        {
            get
            {
                return _OnGround;
            }
            set
            {
                if (value != _OnGround)
                {
                    _OnGround = value;
                    NotifyPropertyChanged("OnGround");
                }
            }
        }


        private bool? _ident;

        /// <summary>
        /// Ident Active
        /// </summary>
        public bool? Ident
        {
            get
            {
                return _ident;
            }
            set
            {
                _ident = value;
                NotifyPropertyChanged("Ident");
            }
        }

        #endregion

        #region Constructors
        /// <summary>
        /// Creates a new object.
        /// </summary>
        public Aircraft()
        {
            FullCoordinates = new List<Coordinate>();
            ShortCoordinates = new List<Coordinate>();
        }
        #endregion


        #region ResetCoordinates, UpdateCoordinates
        /// <summary>
        /// See interface docs.
        /// </summary>
        public void ResetCoordinates()
        {
            lock (this)
            {
                FullCoordinates.Clear();
                ShortCoordinates.Clear();
            }
        }

        /// <summary>
        /// See interface docs.
        /// </summary>
        /// <param name="utcNow"></param>
        /// <param name="shortCoordinateSeconds"></param>
        public void UpdateCoordinates(DateTime utcNow, int shortCoordinateSeconds)
        {
            if(Latitude != null && Longitude != null) {
                var nowTick = utcNow.Ticks;

                var lastFullCoordinate = FullCoordinates.Count == 0 ? null : FullCoordinates[FullCoordinates.Count - 1];
                var secondLastFullCoordinate = FullCoordinates.Count < 2 ? null : FullCoordinates[FullCoordinates.Count - 2];
                if(lastFullCoordinate == null || Latitude != lastFullCoordinate.Latitude || Longitude != lastFullCoordinate.Longitude || BarometricAltitude != lastFullCoordinate.Altitude || GroundSpeed != lastFullCoordinate.GroundSpeed) {
                    PositionTime = utcNow;

                    // Check to see whether the aircraft appears to be moving impossibly fast and, if it is, reset its trail. Do this even if
                    // the gap between this message and the last is below the threshold for adding to the trails.
                    if(lastFullCoordinate != null) {
                        var distance = GreatCircleMaths.Distance(lastFullCoordinate.Latitude, lastFullCoordinate.Longitude, Latitude, Longitude);
                        if(distance > _ResetCoordinatesDistance) {
                            var fastestTime = _ResetCoordinatesTime * (distance / _ResetCoordinatesDistance);
                            if(nowTick - lastFullCoordinate.Tick < fastestTime) ResetCoordinates();
                        }
                    }

                    // Only update the trails if more than one second has elapsed since the last position update
                    long lastUpdateTick = lastFullCoordinate == null ? 0 : lastFullCoordinate.Tick;
                    if(nowTick - lastUpdateTick >= TicksPerSecond) {
                        var track = Round.TrackHeading(Track);
                        var altitude = Round.TrackAltitude(BarometricAltitude);
                        var groundSpeed = Round.TrackGroundSpeed(GroundSpeed);
                        var coordinate = new Coordinate(DataVersion, nowTick, Latitude.Value, Longitude.Value, track, altitude, groundSpeed);
                        var positionChanged = lastFullCoordinate != null && (coordinate.Latitude != lastFullCoordinate.Latitude || coordinate.Longitude != lastFullCoordinate.Longitude);

                        if(FullCoordinates.Count > 1 &&
                            track != null && lastFullCoordinate.Heading == track && secondLastFullCoordinate.Heading == track &&
                            (!positionChanged || lastFullCoordinate.Altitude == altitude && secondLastFullCoordinate.Altitude == altitude) &&
                            (!positionChanged || lastFullCoordinate.GroundSpeed == groundSpeed && secondLastFullCoordinate.GroundSpeed == groundSpeed)
                        ) {
                            FullCoordinates[FullCoordinates.Count - 1] = coordinate;
                        } else {
                            FullCoordinates.Add(coordinate);
                        }

                        long earliestAllowable = nowTick - (TicksPerSecond * shortCoordinateSeconds);
                        var firstAllowableIndex = ShortCoordinates.FindIndex(c => c.Tick >= earliestAllowable);
                        if(firstAllowableIndex == -1)    ShortCoordinates.Clear();
                        else if(firstAllowableIndex > 0) ShortCoordinates.RemoveRange(0, firstAllowableIndex);
                        ShortCoordinates.Add(coordinate);

                    }
                }
            }
        }
        #endregion


        public event PropertyChangedEventHandler PropertyChanged;
        public Aircraft AircraftData { get; set; }

        private void NotifyPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

    }
}
