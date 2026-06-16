using DentalClientAppointmentManagement.Classes;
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
    public partial class FormAddUser : Form
    {
        private ModelAuth modelAuth = new ModelAuth();

        public FormAddUser()
        {
            InitializeComponent();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxLogin.Text) || string.IsNullOrEmpty(textBoxPassword.Text))
            {
                MessageBox.Show("Заполните логин и пароль");
                return;
            }

            if (modelAuth.User.FirstOrDefault(x => x.Login == textBoxLogin.Text) != null)
            {
                MessageBox.Show($"Пользователь с логином {textBoxLogin.Text} уже существует");
                return;
            }

            if (textBoxPassword.Text.Length < 6 || textBoxPassword.Text.Any("!@#$%^&*()-+=?/|\\".Contains))
            {
                MessageBox.Show("Пароль должен состоять минимум из 6 символов и не должен содержать символы !@#$%^&*()-+=?/|\\");
                return;
            }

            User user = new User();
            user.Login = textBoxLogin.Text;
            user.Password = SHABuilder.ConvertToHash(textBoxPassword.Text);
            user.RoleId = (int)comboBoxRole.SelectedValue;

            try
            {
                modelAuth.User.Add(user);
                modelAuth.SaveChanges();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FormAddUser_Load(object sender, EventArgs e)
        {
            comboBoxRole.DataSource = modelAuth.Role.ToList();
            comboBoxRole.ValueMember = "RoleId";
            comboBoxRole.DisplayMember = "RoleName";
        }
    }
}
