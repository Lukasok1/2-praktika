namespace WinFormsApp2
{
    partial class StudentForm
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
            dgvMyGrades = new DataGridView();
            cmbSubjects = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvMyGrades).BeginInit();
            SuspendLayout();
            // 
            // dgvMyGrades
            // 
            dgvMyGrades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMyGrades.Location = new Point(12, 41);
            dgvMyGrades.Name = "dgvMyGrades";
            dgvMyGrades.Size = new Size(442, 150);
            dgvMyGrades.TabIndex = 0;
            // 
            // cmbSubjects
            // 
            cmbSubjects.FormattingEnabled = true;
            cmbSubjects.Location = new Point(12, 12);
            cmbSubjects.Name = "cmbSubjects";
            cmbSubjects.Size = new Size(121, 23);
            cmbSubjects.TabIndex = 1;
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(475, 310);
            Controls.Add(cmbSubjects);
            Controls.Add(dgvMyGrades);
            Name = "StudentForm";
            Text = "StudentForm";
            ((System.ComponentModel.ISupportInitialize)dgvMyGrades).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvMyGrades;
        private ComboBox cmbSubjects;
    }
}