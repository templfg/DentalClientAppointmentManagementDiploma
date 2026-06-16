using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DentalClientAppointmentManagement.ModelDB;

namespace DentalClientAppointmentManagement.Forms
{
    public partial class FormEditAppointment : Form
    {
        private Model1 Model = new Model1();
        private Appointment Appointment;

        public FormEditAppointment( Appointment appointment )
        {
            InitializeComponent();
            Appointment = appointment;
        }

        private void FormEditAppointment1_Load(object sender, EventArgs e)
        {
            label1.Text = $"Запись №{Appointment.AppointmentId} от {Appointment.AppointmentDate.ToShortDateString()}";

            datePickerAppoinment.Value = Appointment.AppointmentDate;
            timePickerAppoinment.Value = DateTime.Now.Date.Add( Appointment.AppointmentTime );

            comboBoxStatus.DataSource = Model.AppointmentStatus.ToList();
            comboBoxStatus.DisplayMember = "AppointmentStatus1";
            comboBoxStatus.ValueMember = "AppointmentStatusId";
            comboBoxStatus.SelectedValue = Appointment.AppointmentStatusId;

            comboBoxProcedure.DataSource = Model.Procedure.ToList();
            comboBoxProcedure.DisplayMember = "ProcedureName";
            comboBoxProcedure.ValueMember = "ProcedureId";
            comboBoxProcedure.SelectedValue = Appointment.ProcedureId;

            comboBoxReceptionType.DataSource = Model.ReceptionType.ToList();
            comboBoxReceptionType.DisplayMember = "ReceptionType1";
            comboBoxReceptionType.ValueMember = "ReceptionTypeId";
            comboBoxReceptionType.SelectedValue = Appointment.ReceptionTypeId;

            comboBoxIsPaid.SelectedIndex = Appointment.IsPaid ? 1 : 0;

            var data = from client in Model.Client
                       select new
                       {
                           ID = client.ClientId,
                           Name = client.MiddleName + " " + client.FirstName + " " + client.LastName
                       };
            comboBoxClient.DataSource = data.ToList();
            comboBoxClient.DisplayMember = "Name";
            comboBoxClient.ValueMember = "ID";
            comboBoxClient.SelectedValue = Appointment.ClientId;

            data = from doctor in Model.Doctor
                       select new
                       {
                           ID = doctor.DoctorId,
                           Name = doctor.MiddleName + " " + doctor.FirstName + " " + doctor.LastName
                       };
            comboBoxDoctor.DataSource = data.ToList();
            comboBoxDoctor.DisplayMember = "Name";
            comboBoxDoctor.ValueMember = "ID";
            comboBoxDoctor.SelectedValue = Appointment.DoctorId;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            Appointment.AppointmentDate = datePickerAppoinment.Value;
            Appointment.AppointmentTime = timePickerAppoinment.Value.TimeOfDay;
            Appointment.AppointmentStatusId = (int)comboBoxStatus.SelectedValue;
            Appointment.ProcedureId = (int)comboBoxProcedure.SelectedValue;
            Appointment.ReceptionTypeId = (int)comboBoxReceptionType.SelectedValue;
            Appointment.IsPaid = comboBoxIsPaid.SelectedText == "Да" ? true : false;
            Appointment.ClientId = (int)comboBoxClient.SelectedValue;
            Appointment.DoctorId = (int)comboBoxDoctor.SelectedValue;

            try
            {
                Model.Appointment.AddOrUpdate(Appointment);
                Model.SaveChanges();

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
