namespace WinFormsApp2
{
    partial class AdminForm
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
            dgvUsers = new DataGridView();
            btnAddUser = new Button();
            btnEditUser = new Button();
            btnDeleteUser = new Button();
            dgvSubjects = new DataGridView();
            btnAddSubject = new Button();
            btnDeleteSubject = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).BeginInit();
            SuspendLayout();
            // 
            // dgvUsers
            // 
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(12, 12);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.Size = new Size(408, 201);
            dgvUsers.TabIndex = 0;
            // 
            // btnAddUser
            // 
            btnAddUser.Location = new Point(12, 219);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(140, 59);
            btnAddUser.TabIndex = 1;
            btnAddUser.Text = "Pridėti";
            btnAddUser.UseVisualStyleBackColor = true;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // btnEditUser
            // 
            btnEditUser.Location = new Point(158, 219);
            btnEditUser.Name = "btnEditUser";
            btnEditUser.Size = new Size(128, 59);
            btnEditUser.TabIndex = 2;
            btnEditUser.Text = "Keisti";
            btnEditUser.UseVisualStyleBackColor = true;
            btnEditUser.Click += btnEditUser_Click;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.Location = new Point(292, 219);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(128, 59);
            btnDeleteUser.TabIndex = 3;
            btnDeleteUser.Text = "ištrinti";
            btnDeleteUser.UseVisualStyleBackColor = true;
            btnDeleteUser.Click += btnDeleteUser_Click;
            // 
            // dgvSubjects
            // 
            dgvSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSubjects.Location = new Point(426, 12);
            dgvSubjects.Name = "dgvSubjects";
            dgvSubjects.Size = new Size(362, 201);
            dgvSubjects.TabIndex = 4;
            // 
            // btnAddSubject
            // 
            btnAddSubject.Location = new Point(426, 219);
            btnAddSubject.Name = "btnAddSubject";
            btnAddSubject.Size = new Size(140, 59);
            btnAddSubject.TabIndex = 5;
            btnAddSubject.Text = "Pridėti";
            btnAddSubject.UseVisualStyleBackColor = true;
            btnAddSubject.Click += btnAddSubject_Click;
            // 
            // btnDeleteSubject
            // 
            btnDeleteSubject.Location = new Point(572, 219);
            btnDeleteSubject.Name = "btnDeleteSubject";
            btnDeleteSubject.Size = new Size(128, 59);
            btnDeleteSubject.TabIndex = 6;
            btnDeleteSubject.Text = "ištrinti";
            btnDeleteSubject.UseVisualStyleBackColor = true;
            btnDeleteSubject.Click += btnDeleteSubject_Click;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDeleteSubject);
            Controls.Add(btnAddSubject);
            Controls.Add(dgvSubjects);
            Controls.Add(btnDeleteUser);
            Controls.Add(btnEditUser);
            Controls.Add(btnAddUser);
            Controls.Add(dgvUsers);
            Name = "AdminForm";
            Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvUsers;
        private Button btnAddUser;
        private Button btnEditUser;
        private Button btnDeleteUser;
        private DataGridView dgvSubjects;
        private Button btnAddSubject;
        private Button btnDeleteSubject;
    }
}