namespace DentalClientAppointmentManagement.Forms
{
    partial class FormSelectTimeSlot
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
            this.dataGridViewTimeSlots = new System.Windows.Forms.DataGridView();
            this.buttonConfirm = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTimeSlots)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewTimeSlots
            // 
            this.dataGridViewTimeSlots.AllowUserToAddRows = false;
            this.dataGridViewTimeSlots.AllowUserToDeleteRows = false;
            this.dataGridViewTimeSlots.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader;
            this.dataGridViewTimeSlots.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTimeSlots.Location = new System.Drawing.Point(12, 12);
            this.dataGridViewTimeSlots.Name = "dataGridViewTimeSlots";
            this.dataGridViewTimeSlots.ReadOnly = true;
            this.dataGridViewTimeSlots.RowHeadersVisible = false;
            this.dataGridViewTimeSlots.Size = new System.Drawing.Size(688, 320);
            this.dataGridViewTimeSlots.TabIndex = 7;
            this.dataGridViewTimeSlots.SelectionChanged += new System.EventHandler(this.dataGridViewAppointements_SelectionChanged);
            // 
            // buttonConfirm
            // 
            this.buttonConfirm.Font = new System.Drawing.Font("Arial Black", 11F);
            this.buttonConfirm.Location = new System.Drawing.Point(448, 338);
            this.buttonConfirm.Name = "buttonConfirm";
            this.buttonConfirm.Size = new System.Drawing.Size(123, 30);
            this.buttonConfirm.TabIndex = 40;
            this.buttonConfirm.Text = "Выбрать";
            this.buttonConfirm.UseVisualStyleBackColor = true;
            this.buttonConfirm.Click += new System.EventHandler(this.buttonConfirm_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Font = new System.Drawing.Font("Arial Black", 11F);
            this.buttonCancel.Location = new System.Drawing.Point(577, 338);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(107, 30);
            this.buttonCancel.TabIndex = 41;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // FormSelectTimeSlot
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(712, 380);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonConfirm);
            this.Controls.Add(this.dataGridViewTimeSlots);
            this.Name = "FormSelectTimeSlot";
            this.Text = "FormSelectTimeSlot";
            this.Load += new System.EventHandler(this.FormSelectTimeSlot_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTimeSlots)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewTimeSlots;
        private System.Windows.Forms.Button buttonConfirm;
        private System.Windows.Forms.Button buttonCancel;
    }
}