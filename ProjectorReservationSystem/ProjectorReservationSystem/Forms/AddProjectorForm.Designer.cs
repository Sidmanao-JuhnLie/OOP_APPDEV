namespace ProjectorReservationSystem.Forms
{
    partial class AddProjectorForm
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtCode = new TextBox();
            txtModel = new TextBox();
            txtLocation = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            cboCondition = new ComboBox();
            numQty = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(36, 25);
            label1.Name = "label1";
            label1.Size = new Size(150, 30);
            label1.TabIndex = 0;
            label1.Text = "Add Projector";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12.25F, FontStyle.Bold);
            label2.Location = new Point(41, 91);
            label2.Name = "label2";
            label2.Size = new Size(124, 23);
            label2.TabIndex = 1;
            label2.Text = "Projector Code";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12.25F, FontStyle.Bold);
            label3.Location = new Point(41, 163);
            label3.Name = "label3";
            label3.Size = new Size(59, 23);
            label3.TabIndex = 2;
            label3.Text = "Model";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12.25F, FontStyle.Bold);
            label4.Location = new Point(41, 231);
            label4.Name = "label4";
            label4.Size = new Size(75, 23);
            label4.TabIndex = 3;
            label4.Text = "Location";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12.25F, FontStyle.Bold);
            label5.Location = new Point(274, 91);
            label5.Name = "label5";
            label5.Size = new Size(85, 23);
            label5.TabIndex = 4;
            label5.Text = "Condition";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12.25F, FontStyle.Bold);
            label6.Location = new Point(274, 163);
            label6.Name = "label6";
            label6.Size = new Size(77, 23);
            label6.TabIndex = 5;
            label6.Text = "Quantity";
            // 
            // txtCode
            // 
            txtCode.Location = new Point(41, 117);
            txtCode.Name = "txtCode";
            txtCode.PlaceholderText = "PJ-01";
            txtCode.Size = new Size(161, 23);
            txtCode.TabIndex = 6;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(41, 189);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(161, 23);
            txtModel.TabIndex = 7;
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(41, 257);
            txtLocation.Name = "txtLocation";
            txtLocation.PlaceholderText = "Help Desk, AV Room";
            txtLocation.Size = new Size(161, 23);
            txtLocation.TabIndex = 8;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 12F);
            btnCancel.Location = new Point(254, 257);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(97, 36);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += button1_Click;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 12F);
            btnSave.Location = new Point(360, 257);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(97, 36);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += button2_Click;
            // 
            // cboCondition
            // 
            cboCondition.FormattingEnabled = true;
            cboCondition.Location = new Point(274, 117);
            cboCondition.Name = "cboCondition";
            cboCondition.Size = new Size(161, 23);
            cboCondition.TabIndex = 13;
            // 
            // numQty
            // 
            numQty.Location = new Point(274, 190);
            numQty.Name = "numQty";
            numQty.Size = new Size(161, 23);
            numQty.TabIndex = 14;
            // 
            // AddProjectorForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(504, 395);
            Controls.Add(numQty);
            Controls.Add(cboCondition);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(txtLocation);
            Controls.Add(txtModel);
            Controls.Add(txtCode);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddProjectorForm";
            Text = "Add Projector";
            ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtCode;
        private TextBox txtModel;
        private TextBox txtLocation;
        private Button btnCancel;
        private Button btnSave;
        private ComboBox cboCondition;
        private NumericUpDown numQty;
    }
}