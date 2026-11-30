namespace ProjectorReservationSystem.Forms
{
    partial class RegisterForm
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
            RegisteredConfirmPassword = new TextBox();
            lblCreateAccount = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnCancelAccount = new Button();
            btnSignUp = new Button();
            txtRegisteredFullname = new TextBox();
            txtRegisteredEmail = new TextBox();
            txtRegisteredPassword = new TextBox();
            SuspendLayout();
            // 
            // RegisteredConfirmPassword
            // 
            RegisteredConfirmPassword.Location = new Point(34, 332);
            RegisteredConfirmPassword.Name = "RegisteredConfirmPassword";
            RegisteredConfirmPassword.PlaceholderText = "Re-enter your password";
            RegisteredConfirmPassword.Size = new Size(310, 23);
            RegisteredConfirmPassword.TabIndex = 4;
            RegisteredConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblCreateAccount
            // 
            lblCreateAccount.AutoSize = true;
            lblCreateAccount.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCreateAccount.Location = new Point(34, 30);
            lblCreateAccount.Name = "lblCreateAccount";
            lblCreateAccount.Size = new Size(189, 32);
            lblCreateAccount.TabIndex = 4;
            lblCreateAccount.Text = "Create Account";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 102);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 5;
            label1.Text = "Full name";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 175);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 6;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 244);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 7;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 314);
            label4.Name = "label4";
            label4.Size = new Size(104, 15);
            label4.TabIndex = 8;
            label4.Text = "Confirm Password";
            // 
            // btnCancelAccount
            // 
            btnCancelAccount.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            btnCancelAccount.Location = new Point(146, 377);
            btnCancelAccount.Name = "btnCancelAccount";
            btnCancelAccount.Size = new Size(95, 35);
            btnCancelAccount.TabIndex = 9;
            btnCancelAccount.Text = "Cancel";
            btnCancelAccount.UseVisualStyleBackColor = true;
            btnCancelAccount.Click += btnCancelAccount_Click;
            // 
            // btnSignUp
            // 
            btnSignUp.BackColor = SystemColors.MenuHighlight;
            btnSignUp.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            btnSignUp.ForeColor = Color.White;
            btnSignUp.Location = new Point(249, 377);
            btnSignUp.Name = "btnSignUp";
            btnSignUp.Size = new Size(95, 35);
            btnSignUp.TabIndex = 10;
            btnSignUp.Text = "Sign Up";
            btnSignUp.UseVisualStyleBackColor = false;
            btnSignUp.Click += btnSignUp_Click;
            // 
            // txtRegisteredFullname
            // 
            txtRegisteredFullname.Location = new Point(34, 120);
            txtRegisteredFullname.Name = "txtRegisteredFullname";
            txtRegisteredFullname.PlaceholderText = "John Ralph Ramirez";
            txtRegisteredFullname.Size = new Size(310, 23);
            txtRegisteredFullname.TabIndex = 1;
            // 
            // txtRegisteredEmail
            // 
            txtRegisteredEmail.Location = new Point(34, 193);
            txtRegisteredEmail.Name = "txtRegisteredEmail";
            txtRegisteredEmail.PlaceholderText = "JohnRalph@plv.edu.ph";
            txtRegisteredEmail.Size = new Size(310, 23);
            txtRegisteredEmail.TabIndex = 2;
            // 
            // txtRegisteredPassword
            // 
            txtRegisteredPassword.Location = new Point(34, 262);
            txtRegisteredPassword.Name = "txtRegisteredPassword";
            txtRegisteredPassword.PlaceholderText = "Password";
            txtRegisteredPassword.Size = new Size(310, 23);
            txtRegisteredPassword.TabIndex = 3;
            txtRegisteredPassword.UseSystemPasswordChar = true;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(402, 450);
            Controls.Add(txtRegisteredPassword);
            Controls.Add(txtRegisteredEmail);
            Controls.Add(txtRegisteredFullname);
            Controls.Add(btnSignUp);
            Controls.Add(btnCancelAccount);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblCreateAccount);
            Controls.Add(RegisteredConfirmPassword);
            Name = "RegisterForm";
            Text = "Create Account";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox RegisteredConfirmPassword;
        private Label lblCreateAccount;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnCancelAccount;
        private Button btnSignUp;
        private TextBox txtRegisteredFullname;
        private TextBox txtRegisteredEmail;
        private TextBox txtRegisteredPassword;
    }
}