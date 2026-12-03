using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ProjectorReservationSystem.DataAccess;
using ProjectorReservationSystem.Models;

namespace ProjectorReservationSystem.Forms
{
    public partial class UpdateConditionForm : Form
    {
        private readonly Projector? _projector;

        public UpdateConditionForm() : this(null) { }          // needed so the designer can open the form

        public UpdateConditionForm(Projector? projector)
        {
            InitializeComponent();
            _projector = projector;

            cboCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCondition.Items.AddRange(new object[] { "Available", "Under Repair", "Broken" });

            if (_projector != null)
            {
                lblProjector.Text = _projector.Code + " - " + _projector.Model;
                lblCurrent.Text = "Current condition: " + _projector.Condition;
                cboCondition.SelectedItem = _projector.Condition;
            }
            else
            {
                cboCondition.SelectedIndex = 0;
            }
        }


        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (_projector == null) return;

            if (cboCondition.Text == _projector.Condition)
            {
                MessageBox.Show("The projector is already " + _projector.Condition + ".");
                return;
            }

            try
            {
                new ProjectorRepository().UpdateCondition(_projector.Id, cboCondition.Text);
                DialogResult = DialogResult.OK;                 // closes only this dialog
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
