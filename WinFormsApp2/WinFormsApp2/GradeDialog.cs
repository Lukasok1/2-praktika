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
    public partial class GradeDialog : Form
    {
        private string connectionString;
        private int lecturerUserId;
        private int? subjectId;
        private int? gradeId;

        public GradeDialog(string connStr, int lecturerUserId, int? subjectId = null, int? gradeId = null)
        {
            InitializeComponent();
            connectionString = connStr;
            this.lecturerUserId = lecturerUserId;
            this.subjectId = subjectId;
            this.gradeId = gradeId;

            if (gradeId.HasValue)
                LoadGradeData();
            else
                LoadStudents();
        }

        private void LoadStudents()
        {
            if (!subjectId.HasValue) return;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT s.id, u.first_name, u.last_name
                                 FROM students s
                                 JOIN users u ON s.user_id = u.id
                                 JOIN group_subjects gs ON s.group_id = gs.group_id
                                 WHERE gs.subject_id = @sid";
                var adapter = new MySqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@sid", subjectId);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                cmbStudents.DataSource = dt;
                cmbStudents.DisplayMember = "first_name";
                cmbStudents.ValueMember = "id";
            }
        }

        private void LoadGradeData()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT g.student_id, g.grade, g.date
                                 FROM grades g
                                 WHERE g.id = @gid";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@gid", gradeId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtGrade.Text = reader.GetInt32("grade").ToString();
                        dtpDate.Value = reader.GetDateTime("date");
                        // Jei reikia, užkrauk studentą į ComboBox (nebūtina redaguojant)
                    }
                }
            }
            cmbStudents.Enabled = false; // Redaguojant studento keisti negalima
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            int gradeValue;
            if (!int.TryParse(txtGrade.Text, out gradeValue))
            {
                MessageBox.Show("Įveskite teisingą pažymį!");
                return;
            }
            DateTime date = dtpDate.Value;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                if (gradeId.HasValue)
                {
                    // Redaguoti pažymį
                    string query = @"UPDATE grades SET grade=@grade, date=@date WHERE id=@gid";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@grade", gradeValue);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@gid", gradeId);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    // Pridėti naują pažymį
                    int studentId = Convert.ToInt32(cmbStudents.SelectedValue);
                    int lecturerId = GetLecturerId(conn, lecturerUserId);
                    string query = @"INSERT INTO grades (student_id, subject_id, lecturer_id, grade, date)
                                     VALUES (@sid, @subid, @lid, @grade, @date)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@sid", studentId);
                    cmd.Parameters.AddWithValue("@subid", subjectId);
                    cmd.Parameters.AddWithValue("@lid", lecturerId);
                    cmd.Parameters.AddWithValue("@grade", gradeValue);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.ExecuteNonQuery();
                }
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private int GetLecturerId(MySqlConnection conn, int userId)
        {
            string query = "SELECT id FROM lecturers WHERE user_id = @uid";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@uid", userId);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
