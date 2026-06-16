namespace DentalClientAppointmentManagement.ModelDB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("QualificationProcedure")]
    public partial class QualificationProcedure
    {
        public int Id { get; set; }

        public int ProcedureId { get; set; }

        public int QualificationId { get; set; }

        public virtual Procedure Procedure { get; set; }

        public virtual Qualification Qualification { get; set; }
    }
}
