namespace WinFormsApp2
{
    partial class GradeDialog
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
            cmbStudents = new ComboBox();
            txtGrade = new TextBox();
            btnOK = new Button();
            dtpDate = new DateTimePicker();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // cmbStudents
            // 
            cmbStudents.FormattingEnabled = true;
            cmbStudents.Location = new Point(10, 12);
            cmbStudents.Name = "cmbStudents";
            cmbStudents.Size = new Size(121, 23);
            cmbStudents.TabIndex = 0;
            // 
            // txtGrade
            // 
            txtGrade.Location = new Point(10, 64);
            txtGrade.Name = "txtGrade";
            txtGrade.Size = new Size(100, 23);
            txtGrade.TabIndex = 1;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(10, 198);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 2;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(10, 123);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(200, 23);
            dtpDate.TabIndex = 3;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(91, 198);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Atšaukti";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // GradeDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(252, 261);
            Controls.Add(btnCancel);
            Controls.Add(dtpDate);
            Controls.Add(btnOK);
            Controls.Add(txtGrade);
            Controls.Add(cmbStudents);
            Name = "GradeDialog";
            Text = "GradeDialog";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbStudents;
        private TextBox txtGrade;
        private Button btnOK;
        private DateTimePicker dtpDate;
        private Button btnCancel;
    }
}