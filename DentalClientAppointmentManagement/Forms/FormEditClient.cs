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
    public partial class FormEditClient : Form
    {
        private Model1 Model = new Model1();
        private Client Client;

        public FormEditClient(Client client)
        {
            InitializeComponent();

            Client = client;
        }

        private void FormEditClient_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            label1.Text = $"Клиент №{Client.ClientId} {Client.MiddleName} {Client.FirstName[0]}. {Client.LastName[0]}.";

            textBoxMiddleName.Text = Client.MiddleName;
            textBoxFirstName.Text = Client.FirstName;
            textBoxLastName.Text = Client.LastName;

            datePickerBirthDate.Value = Client.BirthDate;
            textBoxNumber.Text = Client.PhoneNumber;
            textBoxEmail.Text = Client.Email;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            Client.FirstName = textBoxFirstName.Text;
            Client.LastName = textBoxLastName.Text;
            Client.MiddleName = textBoxMiddleName.Text;

            Client.Email = textBoxEmail.Text;
            Client.PhoneNumber = textBoxNumber.Text;
            Client.BirthDate = datePickerBirthDate.Value;

            try
            {
                Model.Client.AddOrUpdate(Client);
                Model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show( ex.Message );
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
