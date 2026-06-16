namespace DentalClientAppointmentManagement.ModelDB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Appointment")]
    public partial class Appointment
    {
        public int AppointmentId { get; set; }

        public int ClientId { get; set; }

        public int DoctorId { get; set; }

        [Column(TypeName = "date")]
        public DateTime AppointmentDate { get; set; }

        public TimeSpan AppointmentTime { get; set; }

        public int ReceptionTypeId { get; set; }

        public int ProcedureId { get; set; }

        public int AppointmentStatusId { get; set; }

        public DateTime CreatedDateTime { get; set; }

        public bool IsPaid { get; set; }

        public virtual AppointmentStatus AppointmentStatus { get; set; }

        public virtual Client Client { get; set; }

        public virtual Doctor Doctor { get; set; }

        public virtual Procedure Procedure { get; set; }

        public virtual ReceptionType ReceptionType { get; set; }
    }
}
