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
    public partial class StudentForm : Form
    {
        private string connectionString = "server=localhost;user=root;database=new_schema;password=admin;";
        private int studentUserId; // perduokite prisijungusio studento user_id

        public StudentForm(int studentUserId)
        {
            InitializeComponent();
            this.studentUserId = studentUserId;
            LoadSubjects();
            LoadGrades();
        }

        private void LoadSubjects()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT DISTINCT sub.id, sub.name
                                 FROM grades g
                                 JOIN students s ON g.student_id = s.id
                                 JOIN users u ON s.user_id = u.id
                                 JOIN subjects sub ON g.subject_id = sub.id
                                 WHERE u.id = @uid";
                var adapter = new MySqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@uid", studentUserId);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                cmbSubjects.DataSource = dt;
                cmbSubjects.DisplayMember = "name";
                cmbSubjects.ValueMember = "id";
                cmbSubjects.SelectedIndex = -1;
            }
        }

        private void LoadGrades()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT sub.name AS subject, g.grade, g.date
                                 FROM grades g
                                 JOIN students s ON g.student_id = s.id
                                 JOIN users u ON s.user_id = u.id
                                 JOIN subjects sub ON g.subject_id = sub.id
                                 WHERE u.id = @uid";
                if (cmbSubjects.SelectedValue != null)
                {
                    query += " AND sub.id = @sid";
                }
                var adapter = new MySqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@uid", studentUserId);
                if (cmbSubjects.SelectedValue != null)
                    adapter.SelectCommand.Parameters.AddWithValue("@sid", cmbSubjects.SelectedValue);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvMyGrades.DataSource = dt;
            }
        }

        private void cmbSubjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrades();
        }
    }
}
