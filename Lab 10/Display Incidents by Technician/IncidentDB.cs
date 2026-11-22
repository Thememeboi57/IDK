using System;
using System.Collections.Generic;
using System.Text;

namespace Display_Incidents_by_Technician
{
    internal class IncidentDB
    {
        private static readonly string Dir = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string Path = System.IO.Path.Combine(Dir, "Incidents.txt");
        public static List<Incident> GetIncidents()
        {
            List<Incident> incidents = new List<Incident>();
            using (StreamReader reader = new StreamReader(Path))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine()!;
                    string[] fields = line.Split('|');
                    Incident incident = new Incident
                    {
                        IncidentID = int.Parse(fields[0]),
                        CustomerID = int.Parse(fields[1]),
                        ProductCode = fields[2].Trim(),
                        TechID = string.IsNullOrWhiteSpace(fields[3]) ? (int?)null : int.Parse(fields[3]),
                        DateOpened = DateTime.Parse(fields[4]),
                        DateClosed = string.IsNullOrWhiteSpace(fields[5]) ? (DateTime?)null : DateTime.Parse(fields[5]),
                        Title = fields[6].Trim(),
                        Description = fields[7].Trim()
                    };
                    incidents.Add(incident);
                }
            }
            return incidents;
        }
    }
}
