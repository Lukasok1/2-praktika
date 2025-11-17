namespace WinFormsApp2
{
    partial class LecturerForm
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
            cmbSubjects = new ComboBox();
            dgvGrades = new DataGridView();
            btnAddGrade = new Button();
            btnEditGrade = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGrades).BeginInit();
            SuspendLayout();
            // 
            // cmbSubjects
            // 
            cmbSubjects.FormattingEnabled = true;
            cmbSubjects.Location = new Point(12, 12);
            cmbSubjects.Name = "cmbSubjects";
            cmbSubjects.Size = new Size(121, 23);
            cmbSubjects.TabIndex = 0;
            // 
            // dgvGrades
            // 
            dgvGrades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGrades.Location = new Point(12, 51);
            dgvGrades.Name = "dgvGrades";
            dgvGrades.Size = new Size(300, 150);
            dgvGrades.TabIndex = 1;
            // 
            // btnAddGrade
            // 
            btnAddGrade.Location = new Point(150, 207);
            btnAddGrade.Name = "btnAddGrade";
            btnAddGrade.Size = new Size(75, 23);
            btnAddGrade.TabIndex = 2;
            btnAddGrade.Text = "Pridėti pažimį";
            btnAddGrade.UseVisualStyleBackColor = true;
            // 
            // btnEditGrade
            // 
            btnEditGrade.Location = new Point(231, 207);
            btnEditGrade.Name = "btnEditGrade";
            btnEditGrade.Size = new Size(75, 23);
            btnEditGrade.TabIndex = 3;
            btnEditGrade.Text = "Keisti pažimį";
            btnEditGrade.UseVisualStyleBackColor = true;
            // 
            // LecturerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(326, 251);
            Controls.Add(btnEditGrade);
            Controls.Add(btnAddGrade);
            Controls.Add(dgvGrades);
            Controls.Add(cmbSubjects);
            Name = "LecturerForm";
            Text = "LecturerForm";
            ((System.ComponentModel.ISupportInitialize)dgvGrades).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbSubjects;
        private DataGridView dgvGrades;
        private Button btnAddGrade;
        private Button btnEditGrade;
    }
}