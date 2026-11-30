using System;
using System.Collections.Generic;
using System.Text;
using ProjectorReservationSystem.Models;

namespace ProjectorReservationSystem
{
    public static class Session
    {
        public static User? CurrentUser { get; set; }   // remove the ? if your project didn't allow it earlier
    }
}
