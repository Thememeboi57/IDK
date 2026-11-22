using System.Collections.Generic;
using System.Linq;

namespace Display_Incidents_by_Technician
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DisplayIncidents();
        }
        private void DisplayIncidents()
        {
            List<Technicians> technicians = TechnicianDB.GetTechnicians();
            List<Incident> incidents = IncidentDB.GetIncidents();

            var query =
                from technician in technicians
                join incident in incidents
                on (int?)technician.TechID equals incident.TechID
                where incident.DateClosed != null
                orderby technician.Name, incident.DateOpened
                select new
                {
                    TechnicianName = technician.Name,
                    Incident = incident
                };

            // Display column headings
            lstIncidents.Items.Add(
                "Technician".PadRight(20) +
                "Product".PadRight(12) +
                "Date Opened".PadRight(15) +
                "Date Closed".PadRight(15) +
                "Title");

            string previousTechnician = "";

            foreach (var item in query)
            {
                string technicianName = "";

                if (item.TechnicianName != previousTechnician)
                {
                    technicianName = item.TechnicianName;
                    previousTechnician = item.TechnicianName;
                }

                string line =
                    technicianName.PadRight(20) +
                    item.Incident.ProductCode.PadRight(12) +
                    item.Incident.DateOpened.ToShortDateString().PadRight(15) +
                    item.Incident.DateClosed.Value.ToShortDateString().PadRight(15) +
                    item.Incident.Title;

                lstIncidents.Items.Add(line);
            }
        }
    }
}
