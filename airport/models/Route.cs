using System;
using System.Collections.Generic;
using System.Text;

namespace airport.models
{
    public class Route
    {
        public int route_code { get; set; }
        public string start_airport_code { get; set; }
        public string end_airport_code { get; set; }
        public decimal flight_hours { get; set; }
        public string home_airport_code { get; set; }
        public string aircraft_code { get; set; }
        public DateTime departure_time { get; set; }
        public int total_stops { get; set; }
    }
}
