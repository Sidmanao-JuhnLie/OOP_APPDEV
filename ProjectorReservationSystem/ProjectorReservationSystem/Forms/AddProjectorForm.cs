using Microsoft.Data.SqlClient;
using ProjectorReservationSystem.DataAccess;
using ProjectorReservationSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace ProjectorReservationSystem.Forms
{
    public partial class AddProjectorForm : Form
    {
        private readonly Projector? _editing;           // null = adding a new projector

        public AddProjectorForm() : this(null) { }      // needed for the designer and for Add

        public AddProjectorForm(Projector? editing)
        {
            InitializeComponent();
            _editing = editing;

            cboCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCondition.Items.AddRange(new object[] { "Available", "Under Repair", "Broken" });
            cboCondition.SelectedIndex = 0;
            numQty.Minimum = 1;
            numQty.Maximum = 999;
            numQty.Value = 1;

            if (_editing != null)                       // edit mode: show the current values
            {
                Text = "Edit projector";
                btnSave.Text = "Save changes";
                txtCode.Text = _editing.Code;
                txtModel.Text = _editing.Model;
                txtLocation.Text = _editing.Location;
                cboCondition.SelectedItem = _editing.Condition;
                numQty.Value = _editing.TotalQty;
            }
        }
      
        

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Please enter the projector code and model.");
                return;
            }

            try
            {
                var repo = new ProjectorRepository();

                if (_editing == null)
                {
                    repo.Add(new Projector(txtCode.Text.Trim(), txtModel.Text.Trim(),
                                           txtLocation.Text.Trim(), cboCondition.Text, (int)numQty.Value));
                }
                else
                {
                    _editing.Code = txtCode.Text.Trim();
                    _editing.Model = txtModel.Text.Trim();
                    _editing.Location = txtLocation.Text.Trim();
                    _editing.Condition = cboCondition.Text;
                    _editing.TotalQty = (int)numQty.Value;
                    repo.Update(_editing);
                }

                DialogResult = DialogResult.OK;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A projector with that code already exists.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}

