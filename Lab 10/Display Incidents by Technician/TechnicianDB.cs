using System;
using System.Collections.Generic;
using System.Text;

namespace Display_Incidents_by_Technician
{
    internal class TechnicianDB
    {
        private static readonly string Dir = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string Path = System.IO.Path.Combine(Dir, "Technicians.txt");

        public static List<Technicians> GetTechnicians()
        {
            List<Technicians> technicians = new List<Technicians>();
            using (StreamReader reader = new StreamReader(Path))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine()!;
                    string[] fields = line.Split('|');
                    Technicians technician = new Technicians
                    {
                        TechID = int.Parse(fields[0]),
                        Name = fields[1].Trim()
                    };
                    technicians.Add(technician);
                }
            }
            return technicians;
        }
    }
}
