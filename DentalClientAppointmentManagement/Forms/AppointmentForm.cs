using DentalClientAppointmentManagement.ModelDB;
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

namespace DentalClientAppointmentManagement.Forms
{
    public partial class AppointmentForm : Form
    {
        private Model1 Model = new Model1();
        private Appointment curAppointment;
        private Client ShowClient;
        private Doctor ShowDoctor;
         
        public AppointmentForm()
        {
            InitializeComponent();
        }

        public AppointmentForm( Client client = null )
        {
            InitializeComponent();

            ShowClient = client;
        }

        public AppointmentForm( Doctor doctor = null)
        {
            InitializeComponent();

            ShowDoctor = doctor;
        }

        private void LoadData()
        {
            if (ShowClient == null && ShowDoctor == null)
            {
                var data = from appointment in Model.Appointment
                        join procedure in Model.Procedure on appointment.ProcedureId equals procedure.ProcedureId
                        join client in Model.Client on appointment.ClientId equals client.ClientId
                        join receptionType in Model.ReceptionType on appointment.ReceptionTypeId equals receptionType.ReceptionTypeId
                        join doctor in Model.Doctor on appointment.DoctorId equals doctor.DoctorId
                        join status in Model.AppointmentStatus on appointment.AppointmentStatusId equals status.AppointmentStatusId
                        orderby appointment.AppointmentDate descending, appointment.AppointmentTime descending
                        select new
                        {
                            ID = appointment.AppointmentId,
                            Клиент = client.MiddleName + " " + client.FirstName + " " + client.LastName,
                            Тип = receptionType.ReceptionType1,
                            Процедура = procedure.ProcedureName,
                            Врач = doctor.MiddleName + " " + doctor.FirstName + " " + doctor.LastName,
                            Статус = status.AppointmentStatus1,
                            Дата = appointment.AppointmentDate,
                            Время = appointment.AppointmentTime,
                            Оплачено = appointment.IsPaid
                        };
                
                dataGridViewAppointements.DataSource = data.ToList();
            }
            else if (ShowDoctor != null)
            {
                var data = from appointment in Model.Appointment
                           join procedure in Model.Procedure on appointment.ProcedureId equals procedure.ProcedureId
                           join client in Model.Client on appointment.ClientId equals client.ClientId
                           join receptionType in Model.ReceptionType on appointment.ReceptionTypeId equals receptionType.ReceptionTypeId
                           join doctor in Model.Doctor on appointment.DoctorId equals doctor.DoctorId
                           join status in Model.AppointmentStatus on appointment.AppointmentStatusId equals status.AppointmentStatusId
                           where doctor.DoctorId == ShowDoctor.DoctorId
                           orderby appointment.AppointmentDate descending, appointment.AppointmentTime descending
                           select new
                           {
                               ID = appointment.AppointmentId,
                               Клиент = client.MiddleName + " " + client.FirstName + " " + client.LastName,
                               Тип = receptionType.ReceptionType1,
                               Процедура = procedure.ProcedureName,
                               Врач = doctor.MiddleName + " " + doctor.FirstName + " " + doctor.LastName,
                               Статус = status.AppointmentStatus1,
                               Дата = appointment.AppointmentDate,
                               Время = appointment.AppointmentTime,
                               Оплачено = appointment.IsPaid
                           };

                dataGridViewAppointements.DataSource = data.ToList();
            }
            else if (ShowClient != null)
            {
                var data = from appointment in Model.Appointment
                           join procedure in Model.Procedure on appointment.ProcedureId equals procedure.ProcedureId
                           join client in Model.Client on appointment.ClientId equals client.ClientId
                           join receptionType in Model.ReceptionType on appointment.ReceptionTypeId equals receptionType.ReceptionTypeId
                           join doctor in Model.Doctor on appointment.DoctorId equals doctor.DoctorId
                           join status in Model.AppointmentStatus on appointment.AppointmentStatusId equals status.AppointmentStatusId
                           where client.ClientId == ShowClient.ClientId
                           orderby appointment.AppointmentDate descending, appointment.AppointmentTime descending
                           select new
                           {
                               ID = appointment.AppointmentId,
                               Клиент = client.MiddleName + " " + client.FirstName + " " + client.LastName,
                               Тип = receptionType.ReceptionType1,
                               Процедура = procedure.ProcedureName,
                               Врач = doctor.MiddleName + " " + doctor.FirstName + " " + doctor.LastName,
                               Статус = status.AppointmentStatus1,
                               Дата = appointment.AppointmentDate,
                               Время = appointment.AppointmentTime,
                               Оплачено = appointment.IsPaid
                           };

                dataGridViewAppointements.DataSource = data.ToList();

                dataGridViewAppointements.Columns[8].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            }
        }

        private void AppointmentForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult dres = MessageBox.Show($"Запись №{curAppointment.AppointmentId} будет отменена. Продолжить?", "Подтвердите действие", MessageBoxButtons.YesNo);

            if (dres == DialogResult.Yes)
            {
                curAppointment.AppointmentStatusId = 2;

                try
                {
                    Model.Appointment.AddOrUpdate(curAppointment);
                    Model.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                curAppointment = null;
                LoadData();
            }
        }

        private void dataGridViewAppointements_SelectionChanged(object sender, EventArgs e)
        {
            int curId = Convert.ToInt32(dataGridViewAppointements.CurrentRow.Cells[0].Value);

            if (curAppointment == null || curId != curAppointment.AppointmentId)
            {
                curAppointment = Model.Appointment.FirstOrDefault(x => x.AppointmentId == curId);
            }

            if (curAppointment != null)
            {
                buttonCancel.Enabled = curAppointment.AppointmentStatusId == 1;
                buttonFinish.Enabled = curAppointment.AppointmentStatusId == 1;
            }
        }

        private void buttonFinish_Click(object sender, EventArgs e)
        {
            DialogResult dres = MessageBox.Show($"Запись №{curAppointment.AppointmentId} будет проведена. Продолжить?", "Подтвердите действие", MessageBoxButtons.YesNo);

            if (dres == DialogResult.Yes)
            {
                curAppointment.AppointmentStatusId = 3;

                try
                {
                    Model.Appointment.AddOrUpdate(curAppointment);
                    Model.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                curAppointment = null;
                LoadData();
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            FormEditAppointment form = new FormEditAppointment(curAppointment);
            DialogResult dr = form.ShowDialog();

            LoadData();
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            FormCreateAppointment form = new FormCreateAppointment();

            form.ShowDialog();

            LoadData();
        }
    }
}
