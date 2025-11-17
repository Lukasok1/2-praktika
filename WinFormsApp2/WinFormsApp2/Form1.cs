using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        string connectionString = "server=localhost;user=root;database=new_schema;password=admin;";

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = Vardas.Text.Trim();
            string password = Slaptazodis.Text.Trim();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id, role_id FROM users WHERE username=@username AND password=@password";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int roleId = reader.GetInt32("role_id");
                            int userId = reader.GetInt32("id"); // jei reikia perduoti userId

                            if (roleId == 1) // Administratorius
                            {
                                AdminForm adminForm = new AdminForm();
                                adminForm.Show();
                                this.Hide();
                            }
                            else if (roleId == 2) // Dėstytojas
                            {
                                LecturerForm lecturerForm = new LecturerForm(userId);
                                lecturerForm.Show();
                                this.Hide();
                            }
                            else if (roleId == 3) // Studentas
                            {
                                StudentForm studentForm = new StudentForm(userId);
                                studentForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Nežinoma rolė!");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Neteisingi prisijungimo duomenys!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Klaida jungiantis prie duomenų bazės: " + ex.Message);
                }
            }
        }
    }
}
