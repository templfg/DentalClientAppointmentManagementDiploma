using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalClientAppointmentManagement.Classes
{
    public class BookedTimeSlot
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string PatientName { get; set; } = "";
        public string ProcedureName { get; set; } = "";
    }
}
