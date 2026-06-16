using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalClientAppointmentManagement.Classes
{
    public class TimeSlot
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int DurationMinutes { get; set; }
        public bool IsBooked { get; set; }
        public string BookedPatientName { get; set; } = "";
        public string BookedProcedureName { get; set; } = "";
    }
}
