using System;
using System.Collections.Generic;
using System.Text;

namespace airport.models
{
    public class TransitStop
    {
        public int route_code { get; set; }
        public int stop_number { get; set; }
        public string stop_airport_code { get; set; }
        public DateTime arrival_time { get; set; }
        public DateTime departure_time { get; set; }
    }
}
