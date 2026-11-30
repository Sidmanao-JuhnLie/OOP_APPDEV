using ProjectorReservationSystem.DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using ProjectorReservationSystem.DataAccess;
using ProjectorReservationSystem.Models;

namespace ProjectorReservationSystem.Forms
{
    public partial class RegisterForm : Form
    {

        public RegisterForm()
        {
            InitializeComponent();
            if (this.Visible)
            {
                txtRegisteredFullname.Focus();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            var user = new User { FullName = txtRegisteredFullname.Text, Email = txtRegisteredEmail.Text, Password = txtRegisteredPassword.Text };
            if (new UserRepository().Register(user)) MessageBox.Show("Account created!");
            else MessageBox.Show("Email already registered.");
        }

        private void btnCancelAccount_Click(object sender, EventArgs e)
        {
            Close();
           
        }
    }
}
