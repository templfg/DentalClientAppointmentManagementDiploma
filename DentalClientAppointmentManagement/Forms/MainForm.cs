using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Data.Entity.SqlServer;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DentalClientAppointmentManagement.ModelDB;

namespace DentalClientAppointmentManagement.Forms
{
    public partial class MainForm : Form
    {
        private Model1 model = new Model1();
        private ModelAuth modelAuth = new ModelAuth();
        public User curUser = null;

        Appointment curAppointment;

        public MainForm()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            var data = from appointment in model.Appointment
                       join procedure in model.Procedure on appointment.ProcedureId equals procedure.ProcedureId
                       join client in model.Client on appointment.ClientId equals client.ClientId
                       join receptionType in model.ReceptionType on appointment.ReceptionTypeId equals receptionType.ReceptionTypeId
                       join doctor in model.Doctor on appointment.DoctorId equals doctor.DoctorId
                       join status in model.AppointmentStatus on appointment.AppointmentStatusId equals status.AppointmentStatusId
                       where status.AppointmentStatus1 == "Создано" && appointment.AppointmentDate == DateTime.Today
                       orderby appointment.AppointmentTime ascending
                       select new
                       {
                           ID = appointment.AppointmentId,
                           Клиент = client.LastName + " " + client.FirstName,
                           Тип = receptionType.ReceptionType1,
                           Процедура = procedure.ProcedureName,
                           Врач = doctor.LastName + " " + doctor.FirstName,
                           Время = appointment.AppointmentTime,
                           Оплачено = appointment.IsPaid
                       };

            dataGridViewAppointements.DataSource = data.ToList();

            dataGridViewAppointements.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewAppointements.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (curUser == null)
            {
                FormAuth form = new FormAuth();
                form.ShowDialog();

                if (!form.authComplete || form.user == null)
                {
                    Close();
                    return;
                }

                curUser = form.user;
            }

            buttonAddUser.Visible = curUser.RoleId == 2;

            label2.Text = label2.Text + ", " + DateTime.Today.ToShortDateString();
            LoadData();
        }

        private void buttonGoToAppointment_Click(object sender, EventArgs e)
        {
            FormEditAppointment form = new FormEditAppointment(curAppointment);
            form.ShowDialog();
        }

        private void buttonCancelAppointment_Click(object sender, EventArgs e)
        {
            DialogResult dres = MessageBox.Show($"Запись №{curAppointment.AppointmentId} будет отменена. Продолжить?", "Подтвердите действие", MessageBoxButtons.YesNo );

            if ( dres == DialogResult.Yes )
            {
                curAppointment.AppointmentStatusId = 2;

                try
                {
                    model.Appointment.AddOrUpdate(curAppointment);
                    model.SaveChanges();
                }
                catch ( Exception ex )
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
                curAppointment = model.Appointment.FirstOrDefault(x => x.AppointmentId == curId);
            }

            if (curAppointment != null)
            {
                buttonSetPaid.Enabled = !curAppointment.IsPaid;
                buttonCancelAppointment.Enabled = curAppointment.AppointmentStatusId == 1;
                buttonFinishAppointment.Enabled = curAppointment.AppointmentStatusId == 1;
            }
        }

        private void buttonSetPaid_Click(object sender, EventArgs e)
        {
            curAppointment.IsPaid = true;

            try
            {
                model.Appointment.AddOrUpdate(curAppointment);
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            curAppointment = null;
            LoadData();
        }

        private void buttonAppointments_Click(object sender, EventArgs e)
        {
            AppointmentForm appointmentForm = new AppointmentForm();
            appointmentForm.ShowDialog();

            LoadData();
        }

        private void buttonFinishAppointment_Click(object sender, EventArgs e)
        {
            DialogResult dres = MessageBox.Show($"Запись №{curAppointment.AppointmentId} будет проведена. Продолжить?", "Подтвердите действие", MessageBoxButtons.YesNo);

            if (dres == DialogResult.Yes)
            {
                curAppointment.AppointmentStatusId = 3;

                try
                {
                    model.Appointment.AddOrUpdate(curAppointment);
                    model.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                curAppointment = null;
                LoadData();
            }
        }

        private void buttonClients_Click(object sender, EventArgs e)
        {
            FormClients form = new FormClients();
            form.ShowDialog();

            LoadData();
        }

        private void buttonDoctors_Click(object sender, EventArgs e)
        {
            FormDoctors form = new FormDoctors();
            form.ShowDialog();

            LoadData();
        }

        private void buttonCreateAppoitment_Click(object sender, EventArgs e)
        {
            FormCreateAppointment form = new FormCreateAppointment();

            form.ShowDialog();

            LoadData();
        }

        private void buttonAddUser_Click(object sender, EventArgs e)
        {
            FormAddUser form = new FormAddUser();
            form.ShowDialog();
        }
    }
}
