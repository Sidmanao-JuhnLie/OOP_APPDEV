namespace ProjectorReservationSystem.Forms
{
    partial class UpdateConditionForm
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
            lblCurrent = new Label();
            cboCondition = new ComboBox();
            btnCancel = new Button();
            btnSave = new Button();
            label2 = new Label();
            lblProjector = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(115, 28);
            label1.Name = "label1";
            label1.Size = new Size(184, 30);
            label1.TabIndex = 0;
            label1.Text = "Update Condition";
            // 
            // lblCurrent
            // 
            lblCurrent.AutoSize = true;
            lblCurrent.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblCurrent.Location = new Point(109, 151);
            lblCurrent.Name = "lblCurrent";
            lblCurrent.Size = new Size(141, 21);
            lblCurrent.TabIndex = 2;
            lblCurrent.Text = "Current Condition";
            // 
            // cboCondition
            // 
            cboCondition.FormattingEnabled = true;
            cboCondition.Location = new Point(109, 231);
            cboCondition.Name = "cboCondition";
            cboCondition.Size = new Size(177, 23);
            cboCondition.TabIndex = 3;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnCancel.Location = new Point(105, 274);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(93, 31);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click_1;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnSave.Location = new Point(206, 274);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(93, 31);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(109, 207);
            label2.Name = "label2";
            label2.Size = new Size(115, 21);
            label2.TabIndex = 6;
            label2.Text = "New Conditon";
            // 
            // lblProjector
            // 
            lblProjector.AutoSize = true;
            lblProjector.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProjector.Location = new Point(109, 103);
            lblProjector.Name = "lblProjector";
            lblProjector.Size = new Size(78, 21);
            lblProjector.TabIndex = 7;
            lblProjector.Text = "Projector";
            // 
            // UpdateConditionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 409);
            Controls.Add(lblProjector);
            Controls.Add(label2);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(cboCondition);
            Controls.Add(lblCurrent);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "UpdateConditionForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "UpdateConditionForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblCurrent;
        private ComboBox cboCondition;
        private Button btnCancel;
        private Button btnSave;
        private Label label2;
        private Label lblProjector;
    }
}