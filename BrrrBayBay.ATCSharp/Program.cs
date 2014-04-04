using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BrrrBayBay.ATCSharp
{
    static class Program
    {
        public static Boolean RestartAfterClose { get; set; }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            RestartAfterClose = true;   // just once to get the application to run

            while (RestartAfterClose)
            {
                RestartAfterClose = false;

                MainForm frm = new MainForm();
                Application.Run(frm);
                frm.Dispose();
                frm = null;

                if (RestartAfterClose)
                {
                    GC.Collect();
                    Thread.Sleep(500);
                }
            }
        }
    }
}
