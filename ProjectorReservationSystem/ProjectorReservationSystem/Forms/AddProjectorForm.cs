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
        public AddProjectorForm()
        {
            InitializeComponent();
            cboCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCondition.Items.AddRange(new object[] { "Available", "Under Repair", "Broken" });
            cboCondition.SelectedIndex = 0;

            numQty.Minimum = 1;
            numQty.Value = 1;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Please enter the projector code and model.");
                return;
            }

            try
            {
                var projector = new Projector(txtCode.Text.Trim(), txtModel.Text.Trim(),
                                              txtLocation.Text.Trim(), cboCondition.Text, (int)numQty.Value);

                new ProjectorRepository().Add(projector);   // INSERT into tbl_projector

                DialogResult = DialogResult.OK;             // closes the form and tells the caller it saved
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A projector with that code already exists.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}

