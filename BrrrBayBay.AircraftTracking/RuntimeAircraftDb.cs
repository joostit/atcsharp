using BrrrBayBay.AdsbHandling;
using BrrrBayBay.AdsbHandling.MessageParsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrrrBayBay.AircraftTracking
{
    public class RuntimeAircraftDb : IDisposable
    {
        private System.Threading.Timer cleanupTimer;

        private int maxIdleTimeout = 120;

        private int idleTimerInterval = 10;

        private int ShortTraceTime = 300;

        /// <summary>
        /// The dictionary of aircraft with their ICAO24 as key
        /// </summary>
        private Dictionary<string, Aircraft> collection;

        private object colletionLock = new object();

        public event AircraftEventHandler AircraftAdded;

        public event AircraftEventHandler AircraftRemoved;

        public Dictionary<string, Aircraft> TrackedCraft
        {
            get
            {
                return collection;
            }
        }

        internal RuntimeAircraftDb()
        {
            collection = new Dictionary<string, Aircraft>();
            cleanupTimer = new System.Threading.Timer(new TimerCallback(cleanup), null, idleTimerInterval * 1000, idleTimerInterval * 1000);
        }


        private void cleanup(object cb)
        {
            List<string> overdue = new List<string>();
            lock (colletionLock)
            {
                DateTime now = DateTime.UtcNow;
                foreach (KeyValuePair<string, Aircraft> kvp in collection)
                {
                    if ((now - kvp.Value.LastUpdate).TotalSeconds > maxIdleTimeout)
                    {
                        overdue.Add(kvp.Key);
                    }
                }

                foreach (string icao24 in overdue)
                {
                    collection.Remove(icao24);
                }
            }

            // Raise the events outside the lock
            foreach (string icao24 in overdue)
            {
                raiseAircraftRemoved(icao24);
            }

        }


        internal void processAdsbMessage(AdsbMessage adsbMsg, BaseStationMessage bsMsg)
        {
            bool newlyAdded = false;
            if ((adsbMsg == null) || (bsMsg == null)) return;
            
            lock (colletionLock)
            {
                if (!collection.ContainsKey(bsMsg.Icao24))
                {
                    AddNew(bsMsg);
                    newlyAdded = true;
                }
                updateAircraft(adsbMsg, bsMsg);
            }

            if (newlyAdded)
            {
                ThreadPool.QueueUserWorkItem(delegate(object na)
                {
                    raiseAircraftAdded(bsMsg.Icao24);
                });
            }
        }


        private void AddNew(BaseStationMessage bsMsg)
        {
            lock (colletionLock)
            {
                Aircraft ac = new Aircraft();
                ac.FirstSeen = DateTime.UtcNow;
                ac.Icao24 = bsMsg.Icao24;
                collection.Add(bsMsg.Icao24, ac);
            }
        }


        private void updateAircraft(AdsbMessage msg, BaseStationMessage bsMsg)
        {
            Aircraft ac;
            lock (colletionLock)
            {
                ac = collection[bsMsg.Icao24];
            }
            ac.CountMessagesReceived++;

            if (bsMsg != null)
            {
                applyBaseStationMessageToAircraft(ac, bsMsg);
            }
            ac.LastUpdate = bsMsg.MessageLogged;
        }

        private void applyBaseStationMessageToAircraft(Aircraft ac, BaseStationMessage bsMsg)
        {
            switch (bsMsg.MessageType)
            {
                case BaseStationMessageType.Unknown:
                    break;

                case BaseStationMessageType.Transmission:
                    processBaseStationTransmissionMessage(ac, bsMsg);
                    break;

                case BaseStationMessageType.StatusChange:

                    break;

                case BaseStationMessageType.NewAircraft:
                    break;

                case BaseStationMessageType.NewIdentifier:
                    break;

                case BaseStationMessageType.UserClicked:
                    break;

                case BaseStationMessageType.UserDoubleClicked:
                    break;

                default:
                    break;
            }
        }

        private void processBaseStationTransmissionMessage(Aircraft ac, BaseStationMessage bsMsg)
        {
            bool updateCoordinates = false;

            switch (bsMsg.TransmissionType)
            {
                case BaseStationTransmissionType.None:
                    // Do nothing
                    break;

                case BaseStationTransmissionType.IdentificationAndCategory:
                    ac.Callsign = bsMsg.Callsign;
                    break;

                case BaseStationTransmissionType.SurfacePosition:
                    // Do nothing
                    break;

                case BaseStationTransmissionType.AirbornePosition:
                    ac.BarometricAltitude = bsMsg.Altitude;
                    ac.Longitude = bsMsg.Longitude;
                    ac.Latitude = bsMsg.Latitude;
                    ac.Emergency = bsMsg.Emergency;
                    ac.Ident = bsMsg.IdentActive;
                    ac.OnGround = bsMsg.OnGround;
                    updateCoordinates = true;
                    break;

                case BaseStationTransmissionType.AirborneVelocity:
                    ac.GroundSpeed = bsMsg.GroundSpeed;
                    ac.VerticalRate = bsMsg.VerticalRate;
                    ac.Track = bsMsg.Track;
                    updateCoordinates = true;
                    break;

                case BaseStationTransmissionType.SurveillanceAlt:
                    // Do nothing
                    break;

                case BaseStationTransmissionType.SurveillanceId:
                    // Do nothing
                    break;

                case BaseStationTransmissionType.AirToAir:
                    // Do nothing
                    break;

                case BaseStationTransmissionType.AllCallReply:
                    // Do nothing
                    break;

                default:
                    break;
            }

            if (updateCoordinates)
            {
                ac.UpdateCoordinates(DateTime.UtcNow, ShortTraceTime);
            }
        }

        private void raiseAircraftAdded(string icao24)
        {
            if (AircraftAdded != null)
            {
                AircraftAdded.Invoke(this, new AircraftEventArgs(icao24));
            }
        }

        private void raiseAircraftRemoved(string icao24)
        {
            if (AircraftRemoved != null)
            {
                AircraftRemoved.Invoke(this, new AircraftEventArgs(icao24));
            }
        }


        public void Dispose()
        {
            cleanupTimer.Dispose();
            AircraftAdded = null;
            AircraftRemoved = null;
            collection.Clear();
        }
    }
}
