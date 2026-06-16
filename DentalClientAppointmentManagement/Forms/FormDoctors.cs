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

namespace DentalClientAppointmentManagement.Forms
{
    public partial class FormDoctors : Form
    {
        Model1 Model = new Model1();
        Doctor curDoctor;

        public FormDoctors()
        {
            InitializeComponent();
        }

        private void FormDoctors_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            var data = from doctor in Model.Doctor
                       select new
                       {
                           ID = doctor.DoctorId,
                           ФИО = doctor.MiddleName + " " + doctor.FirstName + " " + doctor.LastName,
                           Стаж = doctor.ExperienceYears + " лет",
                           Оклад = doctor.Salary,
                           Дата1 = doctor.HireDate,
                           Дата = doctor.BirthDate,
                           Номер = "+7 " + doctor.PhoneNumber,
                           Адрес = doctor.Address
                       };

            dataGridViewDoctors.DataSource = data.ToList();

            dataGridViewDoctors.Columns[4].HeaderText = "Дата найма";
            dataGridViewDoctors.Columns[5].HeaderText = "Дата рождения";
            dataGridViewDoctors.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            dataGridViewDoctors.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            dataGridViewDoctors.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            dataGridViewDoctors.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dataGridViewDoctors_SelectionChanged(object sender, EventArgs e)
        {
            int curId = Convert.ToInt32(dataGridViewDoctors.CurrentRow.Cells[0].Value);

            if (curDoctor == null || curId != curDoctor.DoctorId)
            {
                curDoctor = Model.Doctor.FirstOrDefault(x => x.DoctorId == curId);
            }
        }

        private void buttonShowAppointments_Click(object sender, EventArgs e)
        {
            AppointmentForm appointmentForm = new AppointmentForm( curDoctor );
            appointmentForm.ShowDialog();

            LoadData();
        }
    }
}
