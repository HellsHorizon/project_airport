using System;
using System.Collections.Generic;
using System.Text;

namespace airport.models
{
    public class Personnel
    {
        public string airport_code { get; set; }
        public string person_inn { get; set; }
        public string full_name { get; set; }
        public int job_code { get; set; }
        public int? crew_code { get; set; }
        public int? service_code { get; set; }
    }
}
