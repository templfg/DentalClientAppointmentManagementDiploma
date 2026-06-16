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
    public partial class FormSelectTimeSlot : Form
    {
        private DateTime Date;
        private int DoctorId;
        private int ProcedureId;

        private List<TimeSlot> TimeSlots;

        private TimeSpan curTime;
        public TimeSpan pickedTime = TimeSpan.Zero;

        public FormSelectTimeSlot(DateTime date, int doctorId, int procedureId)
        {
            InitializeComponent();

            Date = date;
            DoctorId = doctorId;
            ProcedureId = procedureId;
        }

        private void ConfigureDataGridView()
        {
            dataGridViewTimeSlots.AutoGenerateColumns = false;
            dataGridViewTimeSlots.RowHeadersVisible = false;
            dataGridViewTimeSlots.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTimeSlots.MultiSelect = false;
            dataGridViewTimeSlots.AllowUserToAddRows = false;
            dataGridViewTimeSlots.ReadOnly = true;

            dataGridViewTimeSlots.Columns.Clear();

            dataGridViewTimeSlots.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StartTime",
                HeaderText = "Время начала"
            });

            dataGridViewTimeSlots.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EndTime",
                HeaderText = "Время окончания"
            });

            dataGridViewTimeSlots.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Duration",
                HeaderText = "Длительность"
            });

            dataGridViewTimeSlots.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "Статус"
            });

            dataGridViewTimeSlots.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PatientName",
                HeaderText = "Пациент"
            });

            dataGridViewTimeSlots.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProcedureName",
                HeaderText = "Процедура"
            });

            dataGridViewTimeSlots.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            dataGridViewTimeSlots.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            dataGridViewTimeSlots.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTimeSlots.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void FormSelectTimeSlot_Load(object sender, EventArgs e)
        {
            TimeSlots = new TimeSlotManager().GetListReadyToViewTimeSlots(Date, DoctorId, ProcedureId);

            ConfigureDataGridView();

            foreach (var slot in TimeSlots)
            {
                string status;
                string patientName;
                string procedureName;

                if (Date.Date ==  DateTime.Today && slot.StartTime.TimeOfDay < DateTime.Now.TimeOfDay)
                {
                    continue;
                }

                if (slot.IsBooked)
                {
                    status = "❌ ЗАНЯТ";
                    patientName = slot.BookedPatientName;
                    procedureName = slot.BookedProcedureName;
                }
                else
                {
                    status = "✅ СВОБОДЕН";
                    patientName = "—";
                    procedureName = "—";
                }

                int rowIndex = dataGridViewTimeSlots.Rows.Add(
                    slot.StartTime.ToString("HH:mm"),
                    slot.EndTime.ToString("HH:mm"),
                    $"{slot.DurationMinutes} мин",
                    status,
                    patientName,
                    procedureName
                );

                DataGridViewRow row = dataGridViewTimeSlots.Rows[rowIndex];
                if (slot.IsBooked)
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkRed;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkGreen;
                }

                row.Tag = slot;
            }
        }

        private void dataGridViewAppointements_SelectionChanged(object sender, EventArgs e)
        {
            TimeSlot timeSlot = dataGridViewTimeSlots.CurrentRow.Tag as TimeSlot;

            if ( timeSlot != null)
            {
                curTime = timeSlot.StartTime.TimeOfDay;
                buttonConfirm.Enabled = !timeSlot.IsBooked;
            }
        }

        private void buttonConfirm_Click(object sender, EventArgs e)
        {
            pickedTime = curTime;
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
