using BrrrBayBay.AdsbHandling.Settings;
using BrrrBayBay.Receiver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrrrBayBay.AdsbHandling
{
    public class NetworkListener : IAdsbDataReceiver
    {
        public event FrameReceivedEventHandler FrameReceived;
        private byte startChar = 42;
        private byte stopChar = 59;
        private Boolean run = true;
        private NetworkListenerSettings Settings;
        private Thread clientThread;
        private TcpClient server;
        

        public NetworkListener()
        {

        }

       

        public void start()
        {
            clientThread = new Thread(listenerThreadMethod);
            clientThread.IsBackground = true;
            clientThread.Name = "TCPClientThread";

            // initialize the connection on this thread, so we can catch connection exceptions on the initialisation caller
            try
            {
                server = new TcpClient(Settings.ServerIP, Settings.ServerPort);
                clientThread.Start();
            }
            catch (Exception exc)
            {
                throw exc;
            }
            
        }


        private void listenerThreadMethod(object na)
        {
            NetworkStream ns = null;

            try
            {
                byte[] data = new byte[1024];
                int recv;

                ns = server.GetStream();
                ns.Flush();

                while (run)
                {
                    try
                    {
                        data = new byte[1024];

                        byte lastRead = 0;
                        while (lastRead != startChar)
                        {
                            lastRead = (byte)ns.ReadByte();
                            Thread.Sleep(0);
                        }

                        data[0] = lastRead;
                        int rdIndex = 1;
                        while ((lastRead != stopChar) && (rdIndex < data.Length))
                        {
                            int rdVal = (byte)ns.ReadByte();
                            if (rdVal == -1)
                            {
                                Thread.Sleep(0);
                            }
                            else
                            {
                                lastRead = (byte)rdVal;
                                data[rdIndex] = lastRead;
                                rdIndex++;
                            }
                        }

                        recv = rdIndex;
                        byte[] msg = new byte[recv];
                        Array.Copy(data, msg, recv);
                        asyncRaiseFrameReceived(msg);
                    }
                    catch (IOException)
                    { }
                }
                Console.WriteLine("Disconnecting from server...");
            }
            catch (ThreadAbortException) { }
            catch (ThreadInterruptedException) { }

            try
            {
                ns.Close();
                ns.Dispose();
            }
            catch { }

            try
            {
                server.Close();
            }
            catch { }
        }


        private void asyncRaiseFrameReceived(byte[] frame)
        {
            byte[] data = new byte[ (frame.Length - 2) / 2];
            int dataIndex = 0;
            for (int i = 1; i < frame.Length - 1; i += 2)
            {
                byte[] byteChars = new byte[2];
                byteChars[0] = frame[i];
                byteChars[1] = frame[i + 1];

                string hex = ASCIIEncoding.ASCII.GetString(byteChars);
                byte dataByte = Convert.ToByte(hex, 16);
                data[dataIndex] = dataByte;
                dataIndex++;
            }

            ThreadPool.QueueUserWorkItem(raiseFramereceived, data);
        }


        private void raiseFramereceived(object frameByteArray)
        {
            if (FrameReceived != null)
            {
                byte[] data = (byte[]) frameByteArray;
                FrameReceived.Invoke(this, new FrameReceivedEventArgs(data, data.Length));
            }
        }

        public void initialize(NetworkListenerSettings settings)
        {
            this.Settings = settings;
        }

        public void initialize()
        {
            initialize(new NetworkListenerSettings()); ;   
        }

        public void stop()
        {
            run = false;
            clientThread.Interrupt();
        }

        public void Dispose()
        {
            FrameReceived = null;
            try
            {
                stop();
            }
            catch { }
            server = null;

        }
    }
}
