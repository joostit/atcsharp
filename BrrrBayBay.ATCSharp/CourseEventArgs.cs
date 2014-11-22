using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.ATCSharp
{
    public class CourseEventArgs : EventArgs
    {

        public bool ValidCourse { get; private set; }
        public double Course { get; private set; }
        public double Distance { get; private set; }

        public CourseEventArgs()
        {
            ValidCourse = false;
        }

        public CourseEventArgs(double course, double distance)
        {
            ValidCourse = true;
            Course = course;
            Distance = distance;
        }
    }
}
