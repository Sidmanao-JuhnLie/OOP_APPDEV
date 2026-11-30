using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectorReservationSystem
{
    public static class AppEvents
    {
        public static event Action? DataChanged;

        public static void NotifyDataChanged()
        {
            if (DataChanged == null) return;

            foreach (Delegate handler in DataChanged.GetInvocationList())
            {
                try
                {
                    ((Action)handler)();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Refresh failed in " + handler.Method.Name + ":\n" + ex.Message);
                }
            }
        }
    }
}
