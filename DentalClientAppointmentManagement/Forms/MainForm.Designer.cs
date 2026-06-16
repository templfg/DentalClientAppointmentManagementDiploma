namespace DentalClientAppointmentManagement.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewAppointements = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonGoToAppointment = new System.Windows.Forms.Button();
            this.buttonSetPaid = new System.Windows.Forms.Button();
            this.buttonCancelAppointment = new System.Windows.Forms.Button();
            this.buttonAppointments = new System.Windows.Forms.Button();
            this.buttonFinishAppointment = new System.Windows.Forms.Button();
            this.buttonClients = new System.Windows.Forms.Button();
            this.buttonDoctors = new System.Windows.Forms.Button();
            this.buttonCreateAppoitment = new System.Windows.Forms.Button();
            this.buttonAddUser = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAppointements)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(-2, -6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1100, 84);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DentalClientAppointmentManagement.Properties.Resources.logo1;
            this.pictureBox1.Location = new System.Drawing.Point(23, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(118, 68);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Black", 20F);
            this.label1.Location = new System.Drawing.Point(431, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(239, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "Главное меню";
            // 
            // dataGridViewAppointements
            // 
            this.dataGridViewAppointements.AllowUserToAddRows = false;
            this.dataGridViewAppointements.AllowUserToDeleteRows = false;
            this.dataGridViewAppointements.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader;
            this.dataGridViewAppointements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAppointements.Location = new System.Drawing.Point(12, 110);
            this.dataGridViewAppointements.Name = "dataGridViewAppointements";
            this.dataGridViewAppointements.ReadOnly = true;
            this.dataGridViewAppointements.RowHeadersVisible = false;
            this.dataGridViewAppointements.Size = new System.Drawing.Size(819, 456);
            this.dataGridViewAppointements.TabIndex = 1;
            this.dataGridViewAppointements.SelectionChanged += new System.EventHandler(this.dataGridViewAppointements_SelectionChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(12, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(217, 27);
            this.label2.TabIndex = 2;
            this.label2.Text = "Записи на сегодня";
            // 
            // buttonGoToAppointment
            // 
            this.buttonGoToAppointment.Font = new System.Drawing.Font("Arial Black", 11F);
            this.buttonGoToAppointment.Location = new System.Drawing.Point(17, 586);
            this.buttonGoToAppointment.Name = "buttonGoToAppointment";
            this.buttonGoToAppointment.Size = new System.Drawing.Size(192, 30);
            this.buttonGoToAppointment.TabIndex = 3;
            this.buttonGoToAppointment.Text = "Изменить запись";
            this.buttonGoToAppointment.UseVisualStyleBackColor = true;
            this.buttonGoToAppointment.Click += new System.EventHandler(this.buttonGoToAppointment_Click);
            // 
            // buttonSetPaid
            // 
            this.buttonSetPaid.Font = new System.Drawing.Font("Arial Black", 11F);
            this.buttonSetPaid.Location = new System.Drawing.Point(496, 586);
            this.buttonSetPaid.Name = "buttonSetPaid";
            this.buttonSetPaid.Size = new System.Drawing.Size(105, 30);
            this.buttonSetPaid.TabIndex = 4;
            this.buttonSetPaid.Text = "Оплатить";
            this.buttonSetPaid.UseVisualStyleBackColor = true;
            this.buttonSetPaid.Click += new System.EventHandler(this.buttonSetPaid_Click);
            // 
            // buttonCancelAppointment
            // 
            this.buttonCancelAppointment.Font = new System.Drawing.Font("Arial Black", 11F);
            this.buttonCancelAppointment.Location = new System.Drawing.Point(722, 586);
            this.buttonCancelAppointment.Name = "buttonCancelAppointment";
            this.buttonCancelAppointment.Size = new System.Drawing.Size(109, 30);
            this.buttonCancelAppointment.TabIndex = 5;
            this.buttonCancelAppointment.Text = "Отменить запись";
            this.buttonCancelAppointment.UseVisualStyleBackColor = true;
            this.buttonCancelAppointment.Click += new System.EventHandler(this.buttonCancelAppointment_Click);
            // 
            // buttonAppointments
            // 
            this.buttonAppointments.Font = new System.Drawing.Font("Arial Black", 11F);
            this.buttonAppointments.Location = new System.Drawing.Point(850, 232);
            this.buttonAppointments.Name = "buttonAppointments";
            this.buttonAppointments.Size = new System.Drawing.Size(236, 30);
            this.buttonAppointments.TabIndex = 6;
            this.buttonAppointments.Text = "Все записи";
            this.buttonAppointments.UseVisualStyleBackColor = true;
            this.buttonAppointments.Click += new System.EventHandler(this.buttonAppointments_Click);
            // 
            // buttonFinishAppointment
            // 
            this.buttonFinishAppointment.Font = new System.Drawing.Font("Arial Black", 11F);
            this.buttonFinishAppointment.Location = new System.Drawing.Point(607, 586);
            this.buttonFinishAppointment.Name = "buttonFinishAppointment";
            this.buttonFinishAppointment.Size = new System.Drawing.Size(109, 30);
            this.buttonFinishAppointment.TabIndex = 8;
            this.buttonFinishAppointment.Text = "Провести";
            this.buttonFinishAppointment.UseVisualStyleBackColor = true;
            this.buttonFinishAppointment.Click += new System.EventHandler(this.buttonFinishAppointment_Click);
            // 
            // buttonClients
            // 
            this.buttonClients.Font = new System.Drawing.Font("Arial Black", 11F);
            this.buttonClients.Location = new System.Drawing.Point(850, 294);
            this.buttonClients.Name = "buttonClients";
            this.buttonClients.Size = new System.Drawing.Size(236, 30);
            this.buttonClients.TabIndex = 9;
            this.buttonClients.Text = "Клиенты";
            this.buttonClients.UseVisualStyleBackColor = true;
            this.buttonClients.Click += new System.EventHandler(this.buttonClients_Click);
            // 
            // buttonDoctors
            // 
            this.buttonDoctors.Font = new System.Drawing.Font("Arial Black", 11F);
            this.buttonDoctors.Location = new System.Drawing.Point(850, 330);
            this.buttonDoctors.Name = "buttonDoctors";
            this.buttonDoctors.Size = new System.Drawing.Size(236, 30);
            this.buttonDoctors.TabIndex = 10;
            this.buttonDoctors.Text = "Врачи";
            this.buttonDoctors.UseVisualStyleBackColor = true;
            this.buttonDoctors.Click += new System.EventHandler(this.buttonDoctors_Click);
            // 
            // buttonCreateAppoitment
            // 
            this.buttonCreateAppoitment.Font = new System.Drawing.Font("Arial Black", 11F);
            this.buttonCreateAppoitment.Location = new System.Drawing.Point(850, 171);
            this.buttonCreateAppoitment.Name = "buttonCreateAppoitment";
            this.buttonCreateAppoitment.Size = new System.Drawing.Size(236, 30);
            this.buttonCreateAppoitment.TabIndex = 11;
            this.buttonCreateAppoitment.Text = "Новая запись";
            this.buttonCreateAppoitment.UseVisualStyleBackColor = true;
            this.buttonCreateAppoitment.Click += new System.EventHandler(this.buttonCreateAppoitment_Click);
            // 
            // buttonAddUser
            // 
            this.buttonAddUser.Font = new System.Drawing.Font("Arial Black", 11F);
            this.buttonAddUser.Location = new System.Drawing.Point(850, 394);
            this.buttonAddUser.Name = "buttonAddUser";
            this.buttonAddUser.Size = new System.Drawing.Size(236, 30);
            this.buttonAddUser.TabIndex = 12;
            this.buttonAddUser.Text = "Добавить пользователя";
            this.buttonAddUser.UseVisualStyleBackColor = true;
            this.buttonAddUser.Click += new System.EventHandler(this.buttonAddUser_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1098, 628);
            this.Controls.Add(this.buttonAddUser);
            this.Controls.Add(this.buttonCreateAppoitment);
            this.Controls.Add(this.buttonDoctors);
            this.Controls.Add(this.buttonClients);
            this.Controls.Add(this.buttonFinishAppointment);
            this.Controls.Add(this.buttonAppointments);
            this.Controls.Add(this.buttonCancelAppointment);
            this.Controls.Add(this.buttonSetPaid);
            this.Controls.Add(this.buttonGoToAppointment);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridViewAppointements);
            this.Controls.Add(this.groupBox1);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAppointements)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dataGridViewAppointements;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonGoToAppointment;
        private System.Windows.Forms.Button buttonSetPaid;
        private System.Windows.Forms.Button buttonCancelAppointment;
        private System.Windows.Forms.Button buttonAppointments;
        private System.Windows.Forms.Button buttonFinishAppointment;
        private System.Windows.Forms.Button buttonClients;
        private System.Windows.Forms.Button buttonDoctors;
        private System.Windows.Forms.Button buttonCreateAppoitment;
        private System.Windows.Forms.Button buttonAddUser;
    }
}