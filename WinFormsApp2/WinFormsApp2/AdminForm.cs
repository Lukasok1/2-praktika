using WinFormsApp2;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Utilities;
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
    public partial class AdminForm : Form
    {
        string connectionString = "server=localhost;user=root;database=new_schema;password=admin;";

        public AdminForm()
        {
            InitializeComponent();
            LoadUsers();
        }
        private void LoadUsers()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT u.id, u.first_name, u.last_name, u.username, r.name AS role,
                                    IFNULL(g.name, '') AS group_name
                             FROM users u
                             JOIN roles r ON u.role_id = r.id
                             LEFT JOIN students s ON u.id = s.user_id
                             LEFT JOIN student_groups g ON s.group_id = g.id";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvUsers.DataSource = dt; // Svarbu: DataGridView pavadink dgvUsers
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Klaida kraunant naudotojus: " + ex.Message);
                }
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            var dialog = new UserDialog(connectionString);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["id"].Value);
                var dialog = new UserDialog(connectionString, userId); // Sukurk UserDialog, jei nori redaguoti visus naudotojus
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["id"].Value);
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM users WHERE id=@id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", userId);
                        cmd.ExecuteNonQuery();
                        LoadUsers();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Klaida šalinant naudotoją: " + ex.Message);
                    }
                }
            }
        }
        private void LoadSubjects()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id, name FROM subjects";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvSubjects.DataSource = dt; // DataGridView pavadink dgvSubjects
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Klaida kraunant dalykus: " + ex.Message);
                }
            }
        }
        private void btnAddSubject_Click(object sender, EventArgs e)
        {
            string subjectName = Microsoft.VisualBasic.Interaction.InputBox("Įveskite naujo dalyko pavadinimą:", "Pridėti dalyką", "");
            if (!string.IsNullOrWhiteSpace(subjectName))
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "INSERT INTO subjects (name) VALUES (@name)";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@name", subjectName);
                        cmd.ExecuteNonQuery();
                        LoadSubjects();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Klaida pridedant dalyką: " + ex.Message);
                    }
                }
            }
        }
        private void btnDeleteSubject_Click(object sender, EventArgs e)
        {
            if (dgvSubjects.CurrentRow != null)
            {
                int subjectId = Convert.ToInt32(dgvSubjects.CurrentRow.Cells["id"].Value);
                var confirm = MessageBox.Show("Ar tikrai norite pašalinti šį dalyką?", "Patvirtinti", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        try
                        {
                            conn.Open();
                            string query = "DELETE FROM subjects WHERE id=@id";
                            MySqlCommand cmd = new MySqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@id", subjectId);
                            cmd.ExecuteNonQuery();
                            LoadSubjects();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Klaida šalinant dalyką: " + ex.Message);
                        }
                    }
                }
            }
        }
    }
}

