namespace ProjectorReservationSystem.Forms
{
    partial class ReserveForm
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
            cboProjector = new ComboBox();
            dtpDate = new DateTimePicker();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnReserve = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // cboProjector
            // 
            cboProjector.FormattingEnabled = true;
            cboProjector.Location = new Point(35, 88);
            cboProjector.Name = "cboProjector";
            cboProjector.Size = new Size(200, 23);
            cboProjector.TabIndex = 0;
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(35, 146);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(200, 23);
            dtpDate.TabIndex = 1;
            // 
            // dtpStart
            // 
            dtpStart.Format = DateTimePickerFormat.Time;
            dtpStart.Location = new Point(35, 204);
            dtpStart.Name = "dtpStart";
            dtpStart.ShowUpDown = true;
            dtpStart.Size = new Size(200, 23);
            dtpStart.TabIndex = 2;
            // 
            // dtpEnd
            // 
            dtpEnd.Format = DateTimePickerFormat.Time;
            dtpEnd.Location = new Point(35, 268);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.ShowUpDown = true;
            dtpEnd.Size = new Size(200, 23);
            dtpEnd.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(35, 64);
            label1.Name = "label1";
            label1.Size = new Size(78, 21);
            label1.TabIndex = 4;
            label1.Text = "Projector";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(35, 122);
            label2.Name = "label2";
            label2.Size = new Size(44, 21);
            label2.TabIndex = 5;
            label2.Text = "Date";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(35, 180);
            label3.Name = "label3";
            label3.Size = new Size(85, 21);
            label3.TabIndex = 6;
            label3.Text = "Start Time";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label4.Location = new Point(35, 244);
            label4.Name = "label4";
            label4.Size = new Size(77, 21);
            label4.TabIndex = 7;
            label4.Text = "End Time";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(35, 20);
            label5.Name = "label5";
            label5.Size = new Size(224, 30);
            label5.TabIndex = 8;
            label5.Text = "Projector Reservation";
            // 
            // btnReserve
            // 
            btnReserve.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnReserve.Location = new Point(137, 319);
            btnReserve.Name = "btnReserve";
            btnReserve.Size = new Size(94, 31);
            btnReserve.TabIndex = 9;
            btnReserve.Text = "Reserve";
            btnReserve.UseVisualStyleBackColor = true;
            btnReserve.Click += btnReserve_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnCancel.Location = new Point(34, 319);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 31);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // ReserveForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(278, 424);
            Controls.Add(btnCancel);
            Controls.Add(btnReserve);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtpEnd);
            Controls.Add(dtpStart);
            Controls.Add(dtpDate);
            Controls.Add(cboProjector);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "ReserveForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ReserveForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboProjector;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnReserve;
        private Button btnCancel;
    }
}