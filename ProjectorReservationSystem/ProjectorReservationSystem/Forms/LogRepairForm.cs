using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ProjectorReservationSystem.DataAccess;
using ProjectorReservationSystem.Models;
using ProjectorReservationSystem.Forms;

namespace ProjectorReservationSystem.Forms
{
    public partial class LogRepairForm : Form
    {
        private List<Projector> _projectors = new List<Projector>();

        public LogRepairForm() : this(null) { }               // needed so the designer can open the form

        public LogRepairForm(string? selectedCode)
        {
            InitializeComponent();

            cboProjector.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Under Repair", "Completed" });
            cboStatus.SelectedIndex = 0;

            _projectors = new ProjectorRepository().GetAll();
            foreach (Projector p in _projectors)
            {
                cboProjector.Items.Add(p.Code + " - " + p.Model);
            }

            // pre-select the projector that is highlighted in the Equipment table
            int index = _projectors.FindIndex(p => p.Code == selectedCode);
            if (cboProjector.Items.Count > 0) cboProjector.SelectedIndex = Math.Max(0, index);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboProjector.SelectedIndex < 0 ||
                string.IsNullOrWhiteSpace(txtIssue.Text) ||
                string.IsNullOrWhiteSpace(txtTechnician.Text))
            {
                MessageBox.Show("Please choose a projector and fill in the issue and technician.");
                return;
            }

            try
            {
                var log = new RepairLog
                {
                    ProjectorId = _projectors[cboProjector.SelectedIndex].Id,
                    Issue = txtIssue.Text.Trim(),
                    Technician = txtTechnician.Text.Trim(),
                    Status = cboStatus.Text
                };

                new RepairRepository().Add(log);
                DialogResult = DialogResult.OK;               // closes only this dialog
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
