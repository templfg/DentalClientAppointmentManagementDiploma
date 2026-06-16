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
    public partial class FormClients : Form
    {
        private Model1 Model = new Model1();
        private Client curClient;

        public FormClients()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            var data = from client in Model.Client
                       select new
                       {
                           ID = client.ClientId,
                           ФИО = client.MiddleName + " " + client.FirstName + " " + client.LastName,
                           Дата = client.BirthDate,
                           Номер = "+7 " + client.PhoneNumber,
                           Почта = client.Email
                       };

            dataGridViewClients.DataSource = data.ToList();

            dataGridViewClients.Columns[2].HeaderText = "Дата рождения";
            dataGridViewClients.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            dataGridViewClients.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void FormClients_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonShowAppointments_Click(object sender, EventArgs e)
        {
            AppointmentForm form = new AppointmentForm(curClient);
            form.ShowDialog();

            LoadData();
        }

        private void dataGridViewClients_SelectionChanged(object sender, EventArgs e)
        {
            int curId = Convert.ToInt32(dataGridViewClients.CurrentRow.Cells[0].Value);

            if (curClient == null || curId != curClient.ClientId)
            {
                curClient = Model.Client.FirstOrDefault(x => x.ClientId == curId);
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            FormEditClient form = new FormEditClient(curClient);
            form.ShowDialog();

            LoadData();
        }
    }
}
