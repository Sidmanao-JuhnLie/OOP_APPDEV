using ProjectorReservationSystem.DataAccess;
using ProjectorReservationSystem.Forms;
using ProjectorReservationSystem.Helpers;
using ProjectorReservationSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjectorReservationSystem.Pages
{   

    public partial class EquipmentPage : UserControl
    {
        /// <summary>
        /// Raised when the user clicks "Update condition". The project has no equipment-update
        /// functionality yet, so the page only announces the click; whoever owns that logic
        /// subscribes and reads <see cref="SelectedProjector"/> to know which projector is meant.
        /// </summary>
        public event EventHandler? UpdateConditionRequested;

        /// <summary>Raised when the user clicks "Log repair" (same idea as above).</summary>
        public event EventHandler? LogRepairRequested;

        public EquipmentPage()
        {
            InitializeComponent();
            UiHelper.StyleGrid(dgvProjectors);
            UiHelper.StyleGrid(dgvRepairLogs);

            // The project has no data layer yet, so show the mockup's sample rows.
            // TODO: delete this call and fill the tables with AddProjectorRow / AddRepairLogRow from real data.
            LoadProjectors();
            AppEvents.DataChanged += LoadProjectors;
            Disposed += (s, e) => AppEvents.DataChanged -= LoadProjectors;
            bool isAdmin = Session.CurrentUser != null && Session.CurrentUser.IsAdmin();

            LoadRepairLogs();
            AppEvents.DataChanged += LoadRepairLogs;
            Disposed += (s, e) => AppEvents.DataChanged -= LoadRepairLogs;

            // only the admin logs repairs and changes their status
            //bool isAdmin = Session.CurrentUser != null && Session.CurrentUser.IsAdmin();
            btnLogRepair.Visible = isAdmin;
            btnDeleteProjector.Visible = isAdmin;
            btnUpdateCondition.Visible = isAdmin;
            if (isAdmin) SetupRepairMenu();
            //LoadSampleData();
        }

        // ---------------------------------------------------------------------
        // Public API: call these with real data when it exists.
        // ---------------------------------------------------------------------

        /// <summary>Projector ID (e.g. "PJ-03") of the selected row in the projector table, or null if none.</summary>
        public string? SelectedProjector
        {
            get
            {
                var row = dgvProjectors.CurrentRow;
                return row == null ? null : Convert.ToString(row.Cells[colProjector.Index].Value);
            }
        }

        private void LoadRepairLogs()
        {
            ClearRepairLogs();                                          // existing helper

            foreach (RepairLog l in new RepairRepository().GetAll())
            {
                AddRepairLogRow(l.LoggedDate.ToString("MMM dd"), l.ProjectorCode, l.Issue, l.Technician, l.Status);
                dgvRepairLogs.Rows[dgvRepairLogs.Rows.Count - 1].Tag = l.Id;   // remember the database Id of this row
            }
        }

        // right-click a repair log to change it
        private void SetupRepairMenu()
        {
            var menu = new ContextMenuStrip();
            menu.Items.Add("Mark as completed", null, (s, e) => ChangeRepairStatus("Completed"));
            menu.Items.Add("Mark as under repair", null, (s, e) => ChangeRepairStatus("Under Repair"));
            menu.Items.Add("Delete log", null, (s, e) => DeleteRepairLog());
            dgvRepairLogs.ContextMenuStrip = menu;

            // a right-click should also select the row under the mouse
            dgvRepairLogs.CellMouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                    dgvRepairLogs.CurrentCell = dgvRepairLogs.Rows[e.RowIndex].Cells[0];
            };
        }

        private void ChangeRepairStatus(string status)
        {
            if (dgvRepairLogs.CurrentRow?.Tag is not int logId)
            {
                MessageBox.Show("Select a repair log first.");
                return;
            }
            new RepairRepository().UpdateStatus(logId, status);
            AppEvents.NotifyDataChanged();           // refreshes the tables and the Overview
        }

        private void DeleteRepairLog()
        {
            if (dgvRepairLogs.CurrentRow?.Tag is not int logId)
            {
                MessageBox.Show("Select a repair log first.");
                return;
            }
            if (MessageBox.Show("Delete this repair log?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            new RepairRepository().Delete(logId);
            AppEvents.NotifyDataChanged();
        }

        public void ClearProjectors() => dgvProjectors.Rows.Clear();

        /// <summary>Condition should be one of: Available, In Use, Under Repair, Broken.</summary>
        public void AddProjectorRow(string projector, string model, string condition, string lastChecked, string location)
        {
            dgvProjectors.Rows.Add(projector, model, condition, lastChecked, location);
        }

        public void ClearRepairLogs() => dgvRepairLogs.Rows.Clear();

        /// <summary>Status should be e.g. "Under Repair" or "Completed".</summary>
        public void AddRepairLogRow(string date, string projector, string issue, string technician, string status)
        {
            dgvRepairLogs.Rows.Add(date, projector, issue, technician, status);
        }

        // ---------------------------------------------------------------------
        // Behavior
        // ---------------------------------------------------------------------

        private void btnUpdateCondition_Click(object sender, EventArgs e)
        {
            UpdateConditionRequested?.Invoke(this, EventArgs.Empty);      // keep this existing line

            if (Session.CurrentUser == null || !Session.CurrentUser.IsAdmin())
            {
                MessageBox.Show("Only the admin can update a projector's condition.");
                return;
            }

            if (SelectedProjector == null)
            {
                MessageBox.Show("Select a projector in the table first.");
                return;
            }

            Projector? projector = new ProjectorRepository().GetAll().FirstOrDefault(p => p.Code == SelectedProjector);
            if (projector == null) return;

            using var form = new UpdateConditionForm(projector);     // use AddProjectorForm(projector) if you kept that one
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                AppEvents.NotifyDataChanged();
            }
        }

        private void btnLogRepair_Click(object sender, EventArgs e)
        {
            LogRepairRequested?.Invoke(this, EventArgs.Empty);      // keep this existing line

            using var form = new LogRepairForm(SelectedProjector);  // SelectedProjector = highlighted row's code
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                AppEvents.NotifyDataChanged();
            }
        }

        /// <summary>Paints the Condition column as a colored pill.</summary>
        private void dgvProjectors_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            PaintPillCell(sender, e, colCondition.Index);
        }

        /// <summary>Paints the repair Status column as a colored pill.</summary>
        private void dgvRepairLogs_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            PaintPillCell(sender, e, colRepairStatus.Index);
        }

        private static void PaintPillCell(object? sender, DataGridViewCellPaintingEventArgs e, int pillColumn)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != pillColumn || e.Graphics == null) return;

            // background, selection color and the row's bottom hairline, but not the text
            e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
            float scale = ((sender as DataGridView)?.DeviceDpi ?? 96) / 96f;
            UiHelper.DrawStatusPill(e.Graphics, e.CellBounds, Convert.ToString(e.Value), (int)Math.Round(12 * scale), scale);
            e.Handled = true;
        }

        /*private void LoadSampleData()
        {
            AddProjectorRow("PJ-01", "Mini M1", "In Use",       "Nov 10", "AV Room");
            AddProjectorRow("PJ-02", "Mini M1", "Available",    "Nov 12", "AV Room");
            AddProjectorRow("PJ-03", "Mini M2", "Available",    "Nov 09", "AV Room");
            AddProjectorRow("PJ-06", "Mini M2", "Under Repair", "Nov 12", "Repair desk");
            AddProjectorRow("PJ-07", "Mini M1", "Broken",       "Nov 05", "Repair desk");

            AddRepairLogRow("Nov 12", "PJ-06", "Lamp not turning on", "Ramon D.", "Under Repair");
            AddRepairLogRow("Oct 28", "PJ-02", "Cracked lens cover",  "Ramon D.", "Completed");
            AddRepairLogRow("Oct 05", "PJ-04", "Loose HDMI port",     "Ramon D.", "Completed");

            // The mockup shows no highlighted row in either table.
            dgvProjectors.CurrentCell = null;
            dgvRepairLogs.CurrentCell = null;
        }*/

        private void LoadProjectors()
        {
            ClearProjectors();                                  // helper that already exists in this file

            foreach (Projector p in new ProjectorRepository().GetAll())
            {
                // show "In Use" when every unit is reserved
                string condition = (p.Condition == "Available" && p.AvailableQty == 0) ? "In Use" : p.Condition;

                AddProjectorRow(p.Code, p.Model, condition,
                                p.LastChecked.ToString("MMM dd"), p.Location);   // existing helper, 5 columns
            }
        }

        private void btnAddProjector_Click(object sender, EventArgs e)
        {
            using var form = new AddProjectorForm();

            if (form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                LoadProjectors();      // refresh the grid so the new projector appears
            }
        }

        private void btnDeleteProjector_Click(object sender, EventArgs e)
        {
            if (SelectedProjector == null)
            {
                MessageBox.Show("Select a projector in the table first.");
                return;
            }

            Projector? projector = new ProjectorRepository().GetAll().FirstOrDefault(p => p.Code == SelectedProjector);
            if (projector == null) return;

            DialogResult answer = MessageBox.Show(
                "Delete projector " + projector.Code + " (" + projector.Model + ")?\nIts repair logs will be deleted too.",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            try
            {
                new ProjectorRepository().Delete(projector.Id);
                AppEvents.NotifyDataChanged();          // refreshes Equipment, Overview, History and the reserve list
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cannot delete");
            }
        }
    }
}
