namespace DentalClientAppointmentManagement.ModelDB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Procedure")]
    public partial class Procedure
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Procedure()
        {
            Appointment = new HashSet<Appointment>();
            QualificationProcedure = new HashSet<QualificationProcedure>();
        }

        public int ProcedureId { get; set; }

        public int ReceptionTypeId { get; set; }

        [Required]
        [StringLength(50)]
        public string ProcedureName { get; set; }

        public decimal Price { get; set; }

        public int DurationMinutes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Appointment> Appointment { get; set; }

        public virtual ReceptionType ReceptionType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<QualificationProcedure> QualificationProcedure { get; set; }
    }
}
