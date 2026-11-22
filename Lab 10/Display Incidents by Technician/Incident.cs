using System;
using System.Collections.Generic;
using System.Text;

namespace Display_Incidents_by_Technician
{
    internal class Incident
    {
        public int IncidentID { get; set; }
        public int CustomerID { get; set; }
        public string ProductCode { get; set; } = "";
        public int? TechID { get; set; }
        public DateTime DateOpened { get; set; }
        public DateTime? DateClosed { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";


    }
}
