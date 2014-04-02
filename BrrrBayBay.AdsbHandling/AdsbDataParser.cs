using BrrrBayBay.AdsbHandling;
using BrrrBayBay.AdsbHandling.MessageParsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay
{
    /// <summary>
    /// Parses data from the ADSB receiver to usefull messages
    /// </summary>
    public class AdsbDataParser
    {
        public event ModeSMessageEventHandler MessageReceived;
        ASCIIEncoding encoder = new ASCIIEncoding();
        private object processingLock = new object();

        /// <summary>
        /// See interface docs.
        /// </summary>
        public bool IgnoreBadMessages { get; set; }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long TotalMessages { get; set; }

        /// <summary>
        /// See interface docs.
        /// </summary>
        public long TotalBadMessages { get; set; }

        /// <summary>
        /// The background thread that will dispatch Port30003 messages for us.
        /// </summary>
        private BackgroundThreadQueue<ModeSMessageEventArgs> _MessageProcessingAndDispatchQueue;

        /// <summary>
        /// Set to the time of the last message from the receiver.
        /// </summary>
        private DateTime _LastMessageUtc;

        /// <summary>
        /// See interface docs.
        /// </summary>
        public Statistics Statistics { get; private set; }

        /// <summary>
        /// See interface docs.
        /// </summary>
        internal BeastMessageBytesExtractor BytesExtractor { get; private set; }

        /// <summary>
        /// See interface docs.
        /// </summary>
        internal RawMessageTranslator RawMessageTranslator { get; private set; }
        /// <summary>
        /// The object that can translate Mode-S messages for us.
        /// </summary>
        private ModeSTranslator _ModeSMessageTranslator;

        /// <summary>
        /// The object that can translate ADS-B messages for us.
        /// </summary>
        private AdsbTranslator _AdsbMessageTranslator;

        /// <summary>
        /// The object that can strip Mode-S parity bits for us.
        /// </summary>
        private ModeSParity _ModeSParity;

        /// <summary>
        /// The object that can decompress messages for us.
        /// </summary>
        private BaseStationMessageCompressor _Compressor;

        public AdsbDataParser()
        {
            IgnoreBadMessages = true;
            Statistics = Statistics.Instance;
            BytesExtractor = new BeastMessageBytesExtractor();
            RawMessageTranslator = new RawMessageTranslator();
            RawMessageTranslator.Statistics = Statistics;
            _ModeSMessageTranslator = new ModeSTranslator();
            _AdsbMessageTranslator = new AdsbTranslator();
            _ModeSParity = new ModeSParity();
            _Compressor = new BaseStationMessageCompressor();

            _ModeSMessageTranslator.Statistics = Statistics;
            _AdsbMessageTranslator.Statistics = Statistics;

            _MessageProcessingAndDispatchQueue = new BackgroundThreadQueue<ModeSMessageEventArgs>("parser");
            _MessageProcessingAndDispatchQueue.StartBackgroundThread(ProcessAndDispatchMessageQueueItem, HandleMessageDispatchException);
        }

        public void processReceivedBytes(byte[] data, int length)
        {
            processBytes(data, length);
        }


        public void processBytes(byte[] data, int length)
        {
            lock (processingLock)
            {
                var now = Clock.Instance.UtcNow;

                if (length > 0)
                {
                    if (Statistics.Lock != null)
                    {
                        lock (Statistics.Lock) Statistics.BytesReceived += length;
                    }
                    _LastMessageUtc = now;

                    ExtractedBytes msgBytes = new ExtractedBytes();
                    msgBytes.Format = ExtractedBytesFormat.ModeS;
                    msgBytes.Bytes = data;
                    msgBytes.ChecksumFailed = false;
                    msgBytes.Length = length;
                    msgBytes.SignalLevel = null;
                    msgBytes.Offset = 0;
                    msgBytes.HasParity = true;
                    ProcessModeSMessageBytes(now, msgBytes);
                }
            }
        }

        /// <summary>
        /// Translates the bytes for a Mode-S message into a cooked message object and causes a message received event to be raised on the background thread.
        /// </summary>
        /// <param name="now"></param>
        /// <param name="extractedBytes"></param>
        public void ProcessModeSMessageBytes(DateTime now, ExtractedBytes extractedBytes)
        {
            if (extractedBytes.Length == 7 || extractedBytes.Length == 14)
            {
                if (extractedBytes.HasParity) _ModeSParity.StripParity(extractedBytes.Bytes, extractedBytes.Offset, extractedBytes.Length);

                try
                {
                    var modeSMessage = _ModeSMessageTranslator.Translate(extractedBytes.Bytes, extractedBytes.Offset, extractedBytes.SignalLevel);
                    if (modeSMessage != null)
                    {
                        bool hasPIField = modeSMessage.ParityInterrogatorIdentifier != null;
                        bool isPIWithBadParity = hasPIField && modeSMessage.ParityInterrogatorIdentifier != 0;
                        var adsbMessage = _AdsbMessageTranslator.Translate(modeSMessage);

                        if ((hasPIField || isPIWithBadParity || adsbMessage == null) && Statistics.Lock != null)
                        {
                            lock (Statistics.Lock)
                            {
                                if (hasPIField)
                                {
                                    ++Statistics.ModeSWithPIField;
                                }
                                if (isPIWithBadParity)
                                {
                                    ++Statistics.ModeSWithBadParityPIField;
                                }
                                if (adsbMessage == null)
                                {
                                    ++Statistics.ModeSNotAdsbCount;
                                }
                            }
                        }

                        BaseStationMessage bsMsg = null;
                        bsMsg = RawMessageTranslator.Translate(now, modeSMessage, adsbMessage);

                        ++TotalMessages;
                        _MessageProcessingAndDispatchQueue.Enqueue(new ModeSMessageEventArgs(now, modeSMessage, adsbMessage, bsMsg));
                    }
                }
                catch (Exception)
                {
                    ++TotalBadMessages;
                    if (!IgnoreBadMessages) throw;
                }
            }
        }


        /// <summary>
        /// Called on a background thread to raise an event indicating that a message has been picked up.
        /// </summary>
        /// <param name="message"></param>
        private void ProcessAndDispatchMessageQueueItem(ModeSMessageEventArgs message)
        {
            if (MessageReceived != null)
            {
                MessageReceived.Invoke(this, message);
            }
        }


        /// <summary>
        /// Called when an unhandled exception bubbles up out of <see cref="ProcessAndDispatchMessageQueueItem"/>.
        /// </summary>
        /// <param name="ex"></param>
        private void HandleMessageDispatchException(Exception ex)
        {
            throw ex;
        }
    }
}
