// Copyright © 2010 onwards, Andrew Whewell
// All rights reserved.
//
// Redistribution and use of this software in source and binary forms, with or without modification, are permitted provided that the following conditions are met:
//    * Redistributions of source code must retain the above copyright notice, this list of conditions and the following disclaimer.
//    * Redistributions in binary form must reproduce the above copyright notice, this list of conditions and the following disclaimer in the documentation and/or other materials provided with the distribution.
//    * Neither the name of the author nor the names of the program's contributors may be used to endorse or promote products derived from this software without specific prior written permission.
//
// THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE AUTHORS OF THE SOFTWARE BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BrrrBayBay.AircraftTracking
{
    /// <summary>
    /// A static class that can produce descriptions of objects that implement common interfaces.
    /// </summary>
    public static class Describe
    {
        
        /// <summary>
        /// Returns a number of bytes formatted as 'n B', 'n KB', 'n MB' etc.
        /// </summary>
        /// <param name="fullSize"></param>
        /// <returns></returns>
        public static string Bytes(long fullSize)
        {
            string result = "";

            double size = fullSize;
            if(fullSize < 1024) result = String.Format("{0:N0} {1}", size, "B");
            else if(fullSize < 0x100000L) result = String.Format("{0:N2} {1}", size / 1024.0, "kiB");
            else if(fullSize < 0x40000000L) result = String.Format("{0:N2} {1}", size / 1048576.0, "MiB");
            else if(fullSize < 0x10000000000L) result = String.Format("{0:N2} {1}", size / 1073741824.0, "GiB");
            else result = String.Format("{0:N2} {1}", size / 1099511627776.0, "TeB");

            return result;
        }

        /// <summary>
        /// Returns the timespan formatted as a number of hours, minutes and seconds.
        /// </summary>
        /// <param name="timeSpan"></param>
        /// <returns></returns>
        public static string TimeSpan(TimeSpan timeSpan)
        {
            return String.Format("{0:00}:{1:00}:{2:00}", (long)timeSpan.TotalHours, timeSpan.Minutes, timeSpan.Seconds);
        }

        /// <summary>
        /// Appends the separator to the string if the string isn't empty. Returns the string so that you can chain it.
        /// </summary>
        /// <param name="stringBuilder"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        private static StringBuilder AddSeparator(StringBuilder stringBuilder, string separator)
        {
            if(stringBuilder.Length > 0) stringBuilder.Append(separator);

            return stringBuilder;
        }

        /// <summary>
        /// Returns the registration passed across with characters that contravene the ICAO registration rules stripped out or transformed to upper-case as appropriate.
        /// </summary>
        /// <param name="registration"></param>
        /// <returns></returns>
        public static string IcaoCompliantRegistration(string registration)
        {
            string result = null;

            if(registration != null) {
                var buffer = new StringBuilder();
                foreach(var ch in registration) {
                    if(Char.IsDigit(ch) || (ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z') || ch == '-') buffer.Append(Char.ToUpper(ch));
                }

                result = buffer.ToString();
            }

            return result;
        }

       
    }
}
