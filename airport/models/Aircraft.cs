using System;
using System.Collections.Generic;
using System.Text;

namespace airport.models
{
    public class Aircraft
    {
        public string airport_code { get; set; }
        public string aircraft_code { get; set; }
        public string model { get; set; }
        public int capacity { get; set; }
    }
}
