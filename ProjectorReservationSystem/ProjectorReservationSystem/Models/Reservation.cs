using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectorReservationSystem.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProjectorId { get; set; }
        public DateTime ReservedDate { get; set; }
        public string StartTime { get; set; } = "";
        public string EndTime { get; set; } = "";
        public string Status { get; set; } = "Pending";

        // filled by the JOIN, only for showing in the grid
        public string BorrowerName { get; set; } = "";
        public string ProjectorCode { get; set; } = "";
        public DateTime UpdatedAt { get; set; }
        public bool IsUnread { get; set; }

    }
}
