using DentalClientAppointmentManagement.ModelDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DentalClientAppointmentManagement.Classes;

namespace DentalClientAppointmentManagement.Forms
{
    public partial class FormCreateAppointment : Form
    {
        private Model1 Model = new Model1();
        private TimeSlotManager Manager = new TimeSlotManager();

        public FormCreateAppointment()
        {
            InitializeComponent();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            var slots = new TimeSlotManager().GetListReadyToViewTimeSlots(datePickerAppoinment.Value.Date,
                                                                        Convert.ToInt32(comboBoxDoctor.SelectedValue),
                                                                        Convert.ToInt32(comboBoxProcedure.SelectedValue));

            if (slots.FirstOrDefault(x => x.StartTime.TimeOfDay == timePickerAppoinment.Value.TimeOfDay
                                            && x.IsBooked == true) != null)
            {
                MessageBox.Show("Выбранный временной слот занят!");
                return;
            }


            Appointment appointment = new Appointment();

            appointment.CreatedDateTime = DateTime.Now;
            appointment.ClientId = Convert.ToInt32( comboBoxClient.SelectedValue);
            appointment.DoctorId = Convert.ToInt32(comboBoxDoctor.SelectedValue);
            appointment.ProcedureId = Convert.ToInt32(comboBoxProcedure.SelectedValue);
            appointment.ReceptionTypeId = Convert.ToInt32(comboBoxReceptionType.SelectedValue);

            appointment.AppointmentStatusId = 1;
            appointment.AppointmentDate = datePickerAppoinment.Value.Date;
            appointment.AppointmentTime = timePickerAppoinment.Value - timePickerAppoinment.Value.Date;

            try
            {
                Model.Appointment.Add(appointment);
                Model.SaveChanges();
                Close();
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FormCreateAppointment_Load(object sender, EventArgs e)
        {
            DateTime curDateTime = DateTime.Now;

            var data = from client in Model.Client
                       select new
                       {
                           ID = client.ClientId,
                           Name = client.MiddleName + " " + client.FirstName + " " + client.LastName
                       };
            comboBoxClient.DataSource = data.ToList();
            comboBoxClient.DisplayMember = "Name";
            comboBoxClient.ValueMember = "ID";

            data = from doctor in Model.Doctor
                   select new
                   {
                       ID = doctor.DoctorId,
                       Name = doctor.MiddleName + " " + doctor.FirstName + " " + doctor.LastName
                   };
            comboBoxDoctor.DataSource = data.ToList();
            comboBoxDoctor.DisplayMember = "Name";
            comboBoxDoctor.ValueMember = "ID";

            comboBoxReceptionType.DataSource = Model.ReceptionType.ToList();
            comboBoxReceptionType.DisplayMember = "ReceptionType1";
            comboBoxReceptionType.ValueMember = "ReceptionTypeId";

            comboBoxProcedure.DataSource = Model.Procedure.ToList();
            comboBoxProcedure.DisplayMember = "ProcedureName";
            comboBoxProcedure.ValueMember = "ProcedureId";

            datePickerAppoinment.Value = curDateTime.Date;
        }

        private void buttonPickTime_Click(object sender, EventArgs e)
        {
            FormSelectTimeSlot form = new FormSelectTimeSlot(datePickerAppoinment.Value.Date, 
                                                            Convert.ToInt32(comboBoxDoctor.SelectedValue), 
                                                            Convert.ToInt32(comboBoxProcedure.SelectedValue));

            var dr = form.ShowDialog();
            
            if (form.pickedTime != TimeSpan.Zero)
            {
                timePickerAppoinment.Value = DateTime.Now.Date + form.pickedTime;
            }
        }

        private void datePickerAppoinment_ValueChanged(object sender, EventArgs e)
        {
            if (datePickerAppoinment.Value.Date < DateTime.Today)
            {
                datePickerAppoinment.Value = DateTime.Today;
            }

            UpdateTime();
        }

        private void UpdateTime()
        {
            try
            {
                timePickerAppoinment.Value = datePickerAppoinment.Value.Date == DateTime.Today ?
                   Manager.GetFirstEmptySlot(DateTime.Today, DateTime.Now - DateTime.Today, Convert.ToInt32(comboBoxDoctor.SelectedValue), Convert.ToInt32(comboBoxProcedure.SelectedValue)) :
                   Manager.GetFirstEmptySlot(datePickerAppoinment.Value.Date, Convert.ToInt32(comboBoxDoctor.SelectedValue), Convert.ToInt32(comboBoxProcedure.SelectedValue));
            }
            catch 
            {
                timePickerAppoinment.Value = DateTime.Today;
            }

            buttonCreate.Enabled = timePickerAppoinment.Value.TimeOfDay != TimeSpan.Zero;
        }

        private void comboBoxProcedure_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTime();
        }

        private void comboBoxDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTime();
        }
    }
}
