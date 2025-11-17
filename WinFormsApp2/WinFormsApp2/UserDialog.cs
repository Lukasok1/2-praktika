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
    public partial class UserDialog : Form
    {
        private string connectionString;
        private int? userId = null;

        public UserDialog(string connStr, int? id = null)
        {
            InitializeComponent();
            connectionString = connStr;
            userId = id;
            LoadRoles();
            LoadGroups();
            cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
            if (userId.HasValue)
                LoadUserData();
            UpdateGroupVisibility();
        }

        private void LoadRoles()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id, name FROM roles";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                cmbRole.DataSource = dt;
                cmbRole.DisplayMember = "name";
                cmbRole.ValueMember = "id";
            }
        }

        private void LoadGroups()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id, name FROM student_groups";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                cmbGroup.DataSource = dt;
                cmbGroup.DisplayMember = "name";
                cmbGroup.ValueMember = "id";
            }
        }

        private void LoadUserData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT u.first_name, u.last_name, u.username, u.role_id, s.group_id
                                 FROM users u
                                 LEFT JOIN students s ON u.id = s.user_id
                                 WHERE u.id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", userId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtFirstName.Text = reader.GetString("first_name");
                        txtLastName.Text = reader.GetString("last_name");
                        txtUsername.Text = reader.GetString("username");
                        cmbRole.SelectedValue = reader.GetInt32("role_id");
                        if (!reader.IsDBNull(reader.GetOrdinal("group_id")))
                            cmbGroup.SelectedValue = reader.GetInt32("group_id");
                    }
                }
            }
            UpdateGroupVisibility();
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateGroupVisibility();
        }

        private void UpdateGroupVisibility()
        {
            // Rodyk grupės lauką tik jei pasirinkta rolė yra studentas (pvz., role_id == 3)
            if (cmbRole.SelectedValue != null && Convert.ToInt32(cmbRole.SelectedValue) == 3)
            {
                cmbGroup.Enabled = true;
                lblGroup.Enabled = true;
                cmbGroup.Visible = true;
                lblGroup.Visible = true;
            }
            else
            {
                cmbGroup.Enabled = false;
                lblGroup.Enabled = false;
                cmbGroup.Visible = false;
                lblGroup.Visible = false;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string username = txtUsername.Text.Trim();
            int roleId = Convert.ToInt32(cmbRole.SelectedValue);

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                if (userId.HasValue)
                {
                    // Redaguoti naudotoją
                    string query = @"UPDATE users SET first_name=@fn, last_name=@ln, username=@un, role_id=@roleid WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@fn", firstName);
                    cmd.Parameters.AddWithValue("@ln", lastName);
                    cmd.Parameters.AddWithValue("@un", username);
                    cmd.Parameters.AddWithValue("@roleid", roleId);
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();

                    // Jei rolė studentas, atnaujink arba sukurk studentą
                    if (roleId == 3)
                    {
                        int groupId = Convert.ToInt32(cmbGroup.SelectedValue);
                        // Patikrink ar jau yra studento įrašas
                        string checkQuery = "SELECT COUNT(*) FROM students WHERE user_id=@uid";
                        MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                        checkCmd.Parameters.AddWithValue("@uid", userId);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            string updateStudent = "UPDATE students SET group_id=@gid WHERE user_id=@uid";
                            MySqlCommand cmdStudent = new MySqlCommand(updateStudent, conn);
                            cmdStudent.Parameters.AddWithValue("@gid", groupId);
                            cmdStudent.Parameters.AddWithValue("@uid", userId);
                            cmdStudent.ExecuteNonQuery();
                        }
                        else
                        {
                            string insertStudent = "INSERT INTO students (user_id, group_id) VALUES (@uid, @gid)";
                            MySqlCommand cmdStudent = new MySqlCommand(insertStudent, conn);
                            cmdStudent.Parameters.AddWithValue("@uid", userId);
                            cmdStudent.Parameters.AddWithValue("@gid", groupId);
                            cmdStudent.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Jei rolė ne studentas, ištrink studento įrašą jei buvo
                        string deleteStudent = "DELETE FROM students WHERE user_id=@uid";
                        MySqlCommand cmdStudent = new MySqlCommand(deleteStudent, conn);
                        cmdStudent.Parameters.AddWithValue("@uid", userId);
                        cmdStudent.ExecuteNonQuery();
                    }
                }
                else
                {
                    // Pridėti naują naudotoją
                    string insertUser = "INSERT INTO users (username, password, first_name, last_name, role_id) VALUES (@un, @pw, @fn, @ln, @roleid)";
                    MySqlCommand cmdUser = new MySqlCommand(insertUser, conn);
                    cmdUser.Parameters.AddWithValue("@un", username);
                    cmdUser.Parameters.AddWithValue("@pw", lastName); // pvz., slaptažodis = pavardė
                    cmdUser.Parameters.AddWithValue("@fn", firstName);
                    cmdUser.Parameters.AddWithValue("@ln", lastName);
                    cmdUser.Parameters.AddWithValue("@roleid", roleId);
                    cmdUser.ExecuteNonQuery();
                    long newUserId = cmdUser.LastInsertedId;

                    // Jei rolė studentas, sukurk studento įrašą
                    if (roleId == 3)
                    {
                        int groupId = Convert.ToInt32(cmbGroup.SelectedValue);
                        string insertStudent = "INSERT INTO students (user_id, group_id) VALUES (@uid, @gid)";
                        MySqlCommand cmdStudent = new MySqlCommand(insertStudent, conn);
                        cmdStudent.Parameters.AddWithValue("@uid", newUserId);
                        cmdStudent.Parameters.AddWithValue("@gid", groupId);
                        cmdStudent.ExecuteNonQuery();
                    }
                }
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
