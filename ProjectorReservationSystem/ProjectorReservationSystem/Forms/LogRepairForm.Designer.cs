namespace ProjectorReservationSystem.Forms
{
    partial class LogRepairForm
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
            label1 = new Label();
            cboProjector = new ComboBox();
            txtIssue = new TextBox();
            txtTechnician = new TextBox();
            cboStatus = new ComboBox();
            btnCancel = new Button();
            btnSave = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(90, 9);
            label1.Name = "label1";
            label1.Size = new Size(118, 30);
            label1.TabIndex = 0;
            label1.Text = "Log Repair";
            // 
            // cboProjector
            // 
            cboProjector.FormattingEnabled = true;
            cboProjector.Location = new Point(64, 81);
            cboProjector.Name = "cboProjector";
            cboProjector.Size = new Size(189, 23);
            cboProjector.TabIndex = 1;
            // 
            // txtIssue
            // 
            txtIssue.Location = new Point(64, 138);
            txtIssue.Name = "txtIssue";
            txtIssue.Size = new Size(189, 23);
            txtIssue.TabIndex = 2;
            // 
            // txtTechnician
            // 
            txtTechnician.Location = new Point(64, 202);
            txtTechnician.Name = "txtTechnician";
            txtTechnician.Size = new Size(189, 23);
            txtTechnician.TabIndex = 3;
            // 
            // cboStatus
            // 
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(64, 264);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(189, 23);
            cboStatus.TabIndex = 4;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnCancel.Location = new Point(64, 316);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 33);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnSave.Location = new Point(178, 316);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 33);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(67, 62);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 7;
            label2.Text = "Projector";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(67, 120);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 8;
            label3.Text = "Issue";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(64, 184);
            label4.Name = "label4";
            label4.Size = new Size(64, 15);
            label4.TabIndex = 9;
            label4.Text = "Technician";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(67, 246);
            label5.Name = "label5";
            label5.Size = new Size(39, 15);
            label5.TabIndex = 10;
            label5.Text = "Status";
            // 
            // LogRepairForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(329, 405);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(cboStatus);
            Controls.Add(txtTechnician);
            Controls.Add(txtIssue);
            Controls.Add(cboProjector);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "LogRepairForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "LogRepairForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboProjector;
        private TextBox txtIssue;
        private TextBox txtTechnician;
        private ComboBox cboStatus;
        private Button btnCancel;
        private Button btnSave;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}