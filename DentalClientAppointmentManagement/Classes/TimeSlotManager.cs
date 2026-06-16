using DentalClientAppointmentManagement.ModelDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalClientAppointmentManagement.Classes
{
    public class TimeSlotManager
    {
        private Model1 Model = new Model1();
        private int slotIntervalMinutes = 30;

        // Получение списка временных слотов для записи с отметкой забронированных
        public List<TimeSlot> GetListReadyToViewTimeSlots(DateTime date, int DoctorId, int ProcedureId)
        {
            Procedure procedure = Model.Procedure.FirstOrDefault( x => x.ProcedureId == ProcedureId );
            int duration = procedure != null ? procedure.DurationMinutes : slotIntervalMinutes;

            return GetMarkedSlots( GetListAllTimeSlots(date, duration), GetListBlockedSlots(date, DoctorId, duration) );
        }

        // Получение списка всех временных слотов 
        public List<TimeSlot> GetListAllTimeSlots(DateTime date, int procedureDuration)
        {
            List<TimeSlot> slots = new List<TimeSlot>();
            DateTime currentSlot = date.Add(new TimeSpan( 9, 0, 0 ));
            DateTime endOfWork = date.Add(new TimeSpan(18, 0, 0));

            while (currentSlot.AddMinutes(procedureDuration) <= endOfWork)
            {
                slots.Add(new TimeSlot
                {
                    StartTime = currentSlot,
                    EndTime = currentSlot.AddMinutes(procedureDuration),
                    DurationMinutes = procedureDuration,
                    IsBooked = false
                });

                currentSlot = currentSlot.AddMinutes(slotIntervalMinutes);
            }

            return slots;
        }

        // Получение списка забронированных временных слотов
        public List<BookedTimeSlot> GetListBlockedSlots(DateTime date, int doctorId, int duration)
        {
            var activeAppointments = Model.Appointment
                .Include("Procedure")
                .Where(x => x.AppointmentDate == date.Date
                            && x.AppointmentStatusId == 1)
                .ToList();

            if (doctorId != 0)
            {
                activeAppointments = activeAppointments.Where(x => x.DoctorId == doctorId).ToList();
            }

            List<BookedTimeSlot> bookedSlots = new List<BookedTimeSlot>();

            foreach (var appointment in activeAppointments)
            {
                DateTime appointmentStart = appointment.AppointmentDate.Add(appointment.AppointmentTime);

                string patientName = "";
                var client = Model.Client.Find(appointment.ClientId);
                if (client != null)
                {
                    patientName = $"{client.MiddleName} {client.FirstName} {client.LastName}";
                }

                bookedSlots.Add(new BookedTimeSlot
                {
                    StartTime = appointmentStart,
                    EndTime = appointmentStart.AddMinutes(duration),
                    PatientName = patientName,
                    ProcedureName = appointment.Procedure?.ProcedureName ?? ""
                });
            }

            return bookedSlots;
        }

        // Получение списка отмеченных слотов
        private List<TimeSlot> GetMarkedSlots(List<TimeSlot> allSlots, List<BookedTimeSlot> bookedSlots)
        {
            foreach (var booked in bookedSlots)
            {
                var overlappingSlots = allSlots.Where(slot =>
                    slot.StartTime < booked.EndTime && slot.EndTime > booked.StartTime
                ).ToList();

                foreach (var slot in overlappingSlots)
                {
                    slot.IsBooked = true;
                    slot.BookedPatientName = booked.PatientName;
                    slot.BookedProcedureName = booked.ProcedureName;
                }
            }

            return allSlots;
        }

        // Метод возвращает первый свободный временной слот 
        // для данной даты от данного времени
        public DateTime GetFirstEmptySlot(DateTime date, TimeSpan fromTime, int doctorId = 0, int ProcedureId = 0)
        {
            List<TimeSlot> markedSlots = GetListReadyToViewTimeSlots(date, doctorId, ProcedureId);

            return markedSlots.OrderBy(x => x.StartTime).First(x => !x.IsBooked
                                                               && x.StartTime > DateTime.Now.Date.Add(fromTime)).StartTime;
        }

        // Метод возвращает первый свободный временной слот 
        // для данной даты
        public DateTime GetFirstEmptySlot(DateTime date, int doctorId = 0, int ProcedureId = 0)
        {
            List<TimeSlot> markedSlots = GetListReadyToViewTimeSlots(date, doctorId, ProcedureId);

            return markedSlots.OrderBy(x => x.StartTime).First(x => !x.IsBooked).StartTime;
        }
    }
}
