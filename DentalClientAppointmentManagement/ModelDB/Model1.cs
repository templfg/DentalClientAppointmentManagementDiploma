using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace DentalClientAppointmentManagement.ModelDB
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model1")
        {
        }

        public virtual DbSet<Appointment> Appointment { get; set; }
        public virtual DbSet<AppointmentStatus> AppointmentStatus { get; set; }
        public virtual DbSet<Client> Client { get; set; }
        public virtual DbSet<Doctor> Doctor { get; set; }
        public virtual DbSet<DoctorQualification> DoctorQualification { get; set; }
        public virtual DbSet<Procedure> Procedure { get; set; }
        public virtual DbSet<Qualification> Qualification { get; set; }
        public virtual DbSet<QualificationProcedure> QualificationProcedure { get; set; }
        public virtual DbSet<ReceptionType> ReceptionType { get; set; }
        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppointmentStatus>()
                .HasMany(e => e.Appointment)
                .WithRequired(e => e.AppointmentStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Client>()
                .HasMany(e => e.Appointment)
                .WithRequired(e => e.Client)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Doctor>()
                .Property(e => e.Salary)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Doctor>()
                .HasMany(e => e.Appointment)
                .WithRequired(e => e.Doctor)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Doctor>()
                .HasMany(e => e.DoctorQualification)
                .WithRequired(e => e.Doctor)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Procedure>()
                .Property(e => e.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Procedure>()
                .HasMany(e => e.Appointment)
                .WithRequired(e => e.Procedure)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Procedure>()
                .HasMany(e => e.QualificationProcedure)
                .WithRequired(e => e.Procedure)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Qualification>()
                .HasMany(e => e.DoctorQualification)
                .WithRequired(e => e.Qualification)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Qualification>()
                .HasMany(e => e.QualificationProcedure)
                .WithRequired(e => e.Qualification)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ReceptionType>()
                .HasMany(e => e.Appointment)
                .WithRequired(e => e.ReceptionType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ReceptionType>()
                .HasMany(e => e.Procedure)
                .WithRequired(e => e.ReceptionType)
                .WillCascadeOnDelete(false);
        }
    }
}
