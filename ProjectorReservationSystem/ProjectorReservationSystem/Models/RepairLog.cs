using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectorReservationSystem.Models
{
    public class RepairLog
    {
        public int Id { get; set; }
        public int ProjectorId { get; set; }
        public string ProjectorCode { get; set; } = "";   // filled by the JOIN, for the grid
        public DateTime LoggedDate { get; set; }
        public string Issue { get; set; } = "";
        public string Technician { get; set; } = "";
        public string Status { get; set; } = "Under Repair";   // Under Repair / Completed
    }
}
