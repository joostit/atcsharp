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
using System.Linq;
using System.Text;

namespace BrrrBayBay.AircraftTracking
{
    /// <summary>
    /// The default implementation of <see cref="IAircraft"/>.
    /// </summary>
    public class Aircraft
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
        public int UniqueId { get; set; }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long DataVersion { get; set; }

        private int _ReceiverId;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public int ReceiverId { get { return _ReceiverId; } set { if(value != _ReceiverId) { _ReceiverId = value; ReceiverIdChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long ReceiverIdChanged { get; private set; }

        private int? _SignalLevel;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public int? SignalLevel { get { return _SignalLevel; } set { if(value != _SignalLevel) { _SignalLevel = value; SignalLevelChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long SignalLevelChanged { get; private set; }

        private string _Icao24;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public string Icao24 { get { return _Icao24; } set { if(value != _Icao24) { _Icao24 = value; Icao24Changed = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long Icao24Changed { get; private set; }

        private bool _Icao24Invalid;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public bool Icao24Invalid { get { return _Icao24Invalid; } set { if(value != _Icao24Invalid) { _Icao24Invalid = value; Icao24InvalidChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long Icao24InvalidChanged { get; private set; }

        private string _Callsign;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public string Callsign { get { return _Callsign; } set { if(value != _Callsign) { _Callsign = value; CallsignChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long CallsignChanged { get; private set; }

        private int? _BarometricAltitude;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public int? BarometricAltitude { get { return _BarometricAltitude; } set { if(value != _BarometricAltitude) { _BarometricAltitude = value; AltitudeChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long AltitudeChanged { get; private set; }

        private float? _AirSpeed;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public float? AirSpeed { get { return _AirSpeed; } set { if (value != _AirSpeed) { _AirSpeed = value; AirSpeedChanged = DataVersion; } } }


        private float? _GroundSpeed;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public float? GroundSpeed { get { return _GroundSpeed; } set { if(value != _GroundSpeed) { _GroundSpeed = value; GroundSpeedChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long AirSpeedChanged { get; private set; }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long GroundSpeedChanged { get; private set; }

        private double? _Latitude;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public double? Latitude { get { return _Latitude; } set { if(value != _Latitude) { _Latitude = value; LatitudeChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long LatitudeChanged { get; private set; }

        private double? _Longitude;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public double? Longitude { get { return _Longitude; } set { if(value != _Longitude) { _Longitude = value; LongitudeChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long LongitudeChanged { get; private set; }

        private DateTime? _PositionTime;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public DateTime? PositionTime { get { return _PositionTime; } set { if(value != _PositionTime) { _PositionTime = value; PositionTimeChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long PositionTimeChanged { get; private set; }

        private float? _Track;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public float? Track { get { return _Track; } set { if(value != _Track) { _Track = value; TrackChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long TrackChanged { get; private set; }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public bool IsTransmittingTrack { get; set; }

        private int? _VerticalRate;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public int? VerticalRate { get { return _VerticalRate; } set { if(value != _VerticalRate) { _VerticalRate = value; VerticalRateChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long VerticalRateChanged { get; private set; }

        private int? _Squawk;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public int? Squawk { get { return _Squawk; } set { if(value != _Squawk) { _Squawk = value; SquawkChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long SquawkChanged { get; private set; }

        private bool? _Emergency;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public bool? Emergency { get { return _Emergency; } set { if(value != _Emergency) { _Emergency = value; EmergencyChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long EmergencyChanged { get; private set; }

        private string _Registration;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public string Registration { get { return _Registration; } set { if(value != _Registration) { _Registration = value; RegistrationChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long RegistrationChanged { get; private set; }

        private string _IcaoCompliantRegistration;
        private string _IcaoCompliantRegistrationBasedOnRegistration;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public string IcaoCompliantRegistration
        {
            get
            {
                if(_IcaoCompliantRegistrationBasedOnRegistration != Registration) {
                    _IcaoCompliantRegistrationBasedOnRegistration = Registration;
                    _IcaoCompliantRegistration = Describe.IcaoCompliantRegistration(Registration);
                }

                return _IcaoCompliantRegistration;
            }
        }

        private DateTime _FirstSeen;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public DateTime FirstSeen { get { return _FirstSeen; } set { if(value != _FirstSeen) { _FirstSeen = value; FirstSeenChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long FirstSeenChanged { get; private set; }

        private long _CountMessagesReceived;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public long CountMessagesReceived { get { return _CountMessagesReceived; } set { if(value != _CountMessagesReceived) { _CountMessagesReceived = value; CountMessagesReceivedChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long CountMessagesReceivedChanged { get; private set; }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public DateTime LastUpdate { get; set; }

        private string _Type;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public string Type { get { return _Type; } set { if(value != _Type) { _Type = value; TypeChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long TypeChanged { get; private set; }

        private string _LineNumber;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public string LineNumber { get { return _LineNumber; } set { if(value != _LineNumber) { _LineNumber = value; LineNumberChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long LineNumberChanged { get; private set; }

        private string _Icao24Country;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public string Icao24Country { get { return _Icao24Country; } set { if(value != _Icao24Country) { _Icao24Country = value; Icao24CountryChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long Icao24CountryChanged { get; private set; }
        /// <summary>
        /// See interface docs.
        /// </summary>
        public long FirstCoordinateChanged { get; set; }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long LastCoordinateChanged { get; set; }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public DateTime LatestCoordinateTime { get; set; }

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
        public bool? OnGround { get { return _OnGround; } set { if(value != _OnGround) { _OnGround = value; OnGroundChanged = DataVersion; } } }

        /// <summary>
        /// Ident Active
        /// </summary>
        public bool? Ident { get; set; }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long OnGroundChanged { get; set; }

        private SpeedType _SpeedType;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public SpeedType SpeedType { get { return _SpeedType; } set { if(value != _SpeedType) { _SpeedType = value; SpeedTypeChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long SpeedTypeChanged { get; set; }

        private bool _CallsignIsSuspect;
        /// <summary>
        /// See interface docs.
        /// </summary>
        public bool CallsignIsSuspect { get { return _CallsignIsSuspect; } set { if(value != _CallsignIsSuspect) { _CallsignIsSuspect = value; CallsignIsSuspectChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long CallsignIsSuspectChanged { get; set; }

        private string _UserTag { get; set; }
        /// <summary>
        /// See interface docs.
        /// </summary>
        public string UserTag { get { return _UserTag; } set { if(value != _UserTag) { _UserTag = value; UserTagChanged = DataVersion; } } }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long UserTagChanged { get; set; }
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

        #region Clone
        /// <summary>
        /// See interface docs. Creates a shallow copy - all objects held by the aircraft are immutable so we
        /// don't need to make copies of them.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            Aircraft result = new Aircraft();

            lock(this) {
                result.BarometricAltitude = BarometricAltitude;
                result.Callsign = Callsign;
                result.CallsignIsSuspect = CallsignIsSuspect;
                result.CountMessagesReceived = CountMessagesReceived;
                result.FirstCoordinateChanged = FirstCoordinateChanged;
                result.LastCoordinateChanged = LastCoordinateChanged;
                result.FullCoordinates.AddRange(FullCoordinates);
                result.ShortCoordinates.AddRange(ShortCoordinates);
                result.DataVersion = DataVersion;
                result.Emergency = Emergency;
                result.FirstSeen = FirstSeen;
                result.GroundSpeed = GroundSpeed;
                result.Icao24 = Icao24;
                result.Icao24Country = Icao24Country;
                result.Icao24Invalid = Icao24Invalid;
                result.IsTransmittingTrack = IsTransmittingTrack;
                result.LastUpdate = LastUpdate;
                result.LatestCoordinateTime = LatestCoordinateTime;
                result.Latitude = Latitude;
                result.LineNumber = LineNumber;
                result.Longitude = Longitude;
                result.OnGround = OnGround;
                result.PositionTime = PositionTime;
                result.ReceiverId = ReceiverId;
                result.Registration = Registration;
                result.SignalLevel = SignalLevel;
                result.SpeedType = SpeedType;
                result.Squawk = Squawk;
                result.Track = Track;
                result.Type = Type;
                result.UniqueId = UniqueId;
                result.UserTag = UserTag;
                result.VerticalRate = VerticalRate;

                result.AltitudeChanged = AltitudeChanged;
                result.CallsignChanged = CallsignChanged;
                result.CallsignIsSuspectChanged = CallsignIsSuspectChanged;
                result.CountMessagesReceivedChanged = CountMessagesReceivedChanged;
                result.EmergencyChanged = EmergencyChanged;
                result.FirstSeenChanged = FirstSeenChanged;
                result.GroundSpeedChanged = GroundSpeedChanged;
                result.Icao24Changed = Icao24Changed;
                result.Icao24CountryChanged = Icao24CountryChanged;
                result.Icao24InvalidChanged = Icao24InvalidChanged;
                result.LatitudeChanged = LatitudeChanged;
                result.LineNumberChanged = LineNumberChanged;
                result.LongitudeChanged = LongitudeChanged;
                result.OnGroundChanged = OnGroundChanged;
                result.PositionTimeChanged = PositionTimeChanged;
                result.ReceiverIdChanged = ReceiverIdChanged;
                result.RegistrationChanged = RegistrationChanged;
                result.SignalLevelChanged = SignalLevelChanged;
                result.SpeedTypeChanged = SpeedTypeChanged;
                result.SquawkChanged = SquawkChanged;
                result.TrackChanged = TrackChanged;
                result.TypeChanged = TypeChanged;
                result.UserTagChanged = UserTagChanged;
                result.VerticalRateChanged = VerticalRateChanged;
            }

            return result;
        }
        #endregion

        #region ResetCoordinates, UpdateCoordinates
        /// <summary>
        /// See interface docs.
        /// </summary>
        public void ResetCoordinates()
        {
            lock(this) {
                LatestCoordinateTime = default(DateTime);
                FullCoordinates.Clear();
                ShortCoordinates.Clear();
                FirstCoordinateChanged = 0;
                LastCoordinateChanged = 0;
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

                        if(FirstCoordinateChanged == 0) FirstCoordinateChanged = DataVersion;
                        LastCoordinateChanged = DataVersion;
                        LatestCoordinateTime = utcNow;
                    }
                }
            }
        }
        #endregion

    }
}
