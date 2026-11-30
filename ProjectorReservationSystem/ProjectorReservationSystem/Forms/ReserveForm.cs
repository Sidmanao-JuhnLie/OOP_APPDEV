using ProjectorReservationSystem.DataAccess;
using ProjectorReservationSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace ProjectorReservationSystem.Forms
{
    public partial class ReserveForm : Form
    {
        private List<Projector> _projectors = new List<Projector>();
        public ReserveForm()
        {
            InitializeComponent();
            cboProjector.DropDownStyle = ComboBoxStyle.DropDownList;

            // only projectors that are working AND still have a free unit
            _projectors = new ProjectorRepository().GetAll().Where(p => p.CanBeReserved()).ToList();
            foreach (Projector p in _projectors)
            {
                cboProjector.Items.Add(p.Code + " - " + p.Model + " (" + p.AvailableQty + " left)");
            }
            if (cboProjector.Items.Count > 0) cboProjector.SelectedIndex = 0;

            dtpDate.MinDate = DateTime.Today;
            dtpStart.Value = DateTime.Today.AddHours(9);
            dtpEnd.Value = DateTime.Today.AddHours(11);
        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            if (cboProjector.SelectedIndex < 0)
            {
                MessageBox.Show("No projector is available right now.");
                return;
            }
            if (dtpEnd.Value.TimeOfDay <= dtpStart.Value.TimeOfDay)
            {
                MessageBox.Show("The end time must be after the start time.");
                return;
            }

            try
            {
                var reservation = new Reservation
                {
                    UserId = Session.CurrentUser!.Id,
                    ProjectorId = _projectors[cboProjector.SelectedIndex].Id,
                    ReservedDate = dtpDate.Value.Date,
                    StartTime = dtpStart.Value.ToString("h:mm tt"),
                    EndTime = dtpEnd.Value.ToString("h:mm tt")
                };

                if (new ReservationRepository().Create(reservation))
                {
                    MessageBox.Show("Reservation sent! Status: Pending.");
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("That projector is no longer available.");
                }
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
