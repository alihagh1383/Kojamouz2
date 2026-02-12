using Kojamouz.Domain.Category.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.Domain.Location.ValueObjects
{
    public class LocationPoint
    {
        public double X { get; set; }
        public double Y { get; set; }
        private LocationPoint() { }
        public static LocationPoint TryCreate(double x, double y)
        {
            //Todo
            return new LocationPoint() { X = x, Y = y };
        }
    }
}
