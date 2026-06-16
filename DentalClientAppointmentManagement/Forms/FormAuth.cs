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
using DentalClientAppointmentManagement.ModelDB;

namespace DentalClientAppointmentManagement.Forms
{
    public partial class FormAuth : Form
    {
        private ModelAuth modelAuth = new ModelAuth();
        private List<Image> images = new List<Image>();
        private int rotationCount = 0;

        public User user;
        public bool authComplete = false;

        public FormAuth()
        {
            InitializeComponent();

            images.Add(Properties.Resources.captcha1);
            images.Add(Properties.Resources.captcha2);
            images.Add(Properties.Resources.captcha3);
            images.Add(Properties.Resources.captcha4);
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxLogin.Text) || string.IsNullOrEmpty(textBoxPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            string passwordHash = SHABuilder.ConvertToHash(textBoxPassword.Text);
            user = modelAuth.User.FirstOrDefault(x => x.Login == textBoxLogin.Text && x.Password == passwordHash);

            if (user != null)
            {
                groupBoxCaptcha.Visible = true;
                RandomizeBoxes();
            }
        }

        private void Rotate()
        {
            List<Image> newImages = new List<Image>();

            newImages.Add(images[1]);
            newImages.Add(images[2]);
            newImages.Add(images[3]);
            newImages.Add(images[0]);

            images = newImages;
            rotationCount++;
        }

        private void Draw()
        {
            pictureBox2.Image = images[0];
            pictureBox3.Image = images[1];
            pictureBox5.Image = images[2];
            pictureBox4.Image = images[3];
        }

        private void RandomizeBoxes()
        {
            for (int i = 0; i < new Random().Next(1, 3); i++)
            {
                Rotate();
            }
            Draw();
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            if (rotationCount % 4 == 0)
            {
                authComplete = true;
                Close();
            }
            else
            {
                MessageBox.Show("Пазл собран неверно");
            }
        }

        private void buttonRotate_Click(object sender, EventArgs e)
        {
            Rotate();
            Draw();
        }
    }
}
