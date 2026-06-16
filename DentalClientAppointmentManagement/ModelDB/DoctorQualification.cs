namespace DentalClientAppointmentManagement.ModelDB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DoctorQualification")]
    public partial class DoctorQualification
    {
        public int Id { get; set; }

        public int QualificationId { get; set; }

        public int DoctorId { get; set; }

        public virtual Doctor Doctor { get; set; }

        public virtual Qualification Qualification { get; set; }
    }
}
