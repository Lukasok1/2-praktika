using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class LecturerForm : Form
    {
        private string connectionString = "server=localhost;user=root;database=new_schema;password=admin;";
        private int lecturerUserId;

        public LecturerForm(int lecturerUserId)
        {
            InitializeComponent();
            this.lecturerUserId = lecturerUserId;
            LoadSubjects();
            cmbSubjects.SelectedIndexChanged += cmbSubjects_SelectedIndexChanged;
            btnAddGrade.Click += btnAddGrade_Click;
            btnEditGrade.Click += btnEditGrade_Click;
        }

        private void LoadSubjects()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT s.id, s.name
                                 FROM lecturer_subjects ls
                                 JOIN lecturers l ON ls.lecturer_id = l.id
                                 JOIN users u ON l.user_id = u.id
                                 JOIN subjects s ON ls.subject_id = s.id
                                 WHERE u.id = @uid";
                var adapter = new MySqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@uid", lecturerUserId);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                cmbSubjects.DataSource = dt;
                cmbSubjects.DisplayMember = "name";
                cmbSubjects.ValueMember = "id";
                cmbSubjects.SelectedIndex = -1;
            }
        }

        private void cmbSubjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrades();
        }

        private void LoadGrades()
        {
            if (cmbSubjects.SelectedValue == null) return;
            int subjectId = Convert.ToInt32(cmbSubjects.SelectedValue);

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT g.id, u.first_name, u.last_name, g.grade, g.date
                                 FROM grades g
                                 JOIN students s ON g.student_id = s.id
                                 JOIN users u ON s.user_id = u.id
                                 WHERE g.subject_id = @sid AND g.lecturer_id = (
                                    SELECT id FROM lecturers WHERE user_id = @uid
                                 )";
                var adapter = new MySqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@sid", subjectId);
                adapter.SelectCommand.Parameters.AddWithValue("@uid", lecturerUserId);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvGrades.DataSource = dt;
            }
        }

        private void btnAddGrade_Click(object sender, EventArgs e)
        {
            if (cmbSubjects.SelectedValue == null) return;
            int subjectId = Convert.ToInt32(cmbSubjects.SelectedValue);

            var dialog = new GradeDialog(connectionString, lecturerUserId, subjectId);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadGrades();
            }
        }

        private void btnEditGrade_Click(object sender, EventArgs e)
        {
            if (dgvGrades.CurrentRow == null) return;
            int gradeId = Convert.ToInt32(dgvGrades.CurrentRow.Cells["id"].Value);

            var dialog = new GradeDialog(connectionString, lecturerUserId, null, gradeId);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadGrades();
            }
        }
    }
}
