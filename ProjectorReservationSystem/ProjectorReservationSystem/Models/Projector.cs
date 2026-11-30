using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectorReservationSystem.Models
{
    public class Projector
    {
        private int _availableQty;                       // private field

        public int Id { get; set; }
        public string Code { get; set; } = "";
        public string Model { get; set; } = "";
        public string Location { get; set; } = "";
        public string Condition { get; set; } = "Available";
        public DateTime LastChecked { get; set; } = DateTime.Today;
        public int TotalQty { get; set; }

        public int AvailableQty                          // controlled property
        {
            get { return _availableQty; }
            set
            {
                if (value < 0) throw new ArgumentException("Quantity cannot be negative.");
                _availableQty = value;
            }
        }

        public Projector() { }                           // empty constructor (for reading from DB)

        public Projector(string code, string model, string location, string condition, int totalQty)
        {
            Code = code;
            Model = model;
            Location = location;
            Condition = condition;
            TotalQty = totalQty;
            AvailableQty = totalQty;                     // a new projector starts fully available
        }

        // business rule, not in a button click
        public bool CanBeReserved() => Condition == "Available" && AvailableQty > 0;
    }
}
