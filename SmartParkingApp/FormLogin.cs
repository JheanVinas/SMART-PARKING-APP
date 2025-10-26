using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace SmartParkingApp
{
    public partial class FormLogin : Form
    {
        string connStr = "server=localhost;user=root;database=rfid_db;port=3306;password=;";
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            var user = textBoxUsername.Text.Trim();
            var pass = textBoxPassword.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                labelMessage.ForeColor = Color.Red;
                labelMessage.Text = "Enter both username and password.";
                return;
            }

            // Example: validate against a simple users table:
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = @"SELECT COUNT(*) FROM users 
                       WHERE username = @username AND password = @password";
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@username", user);
                cmd.Parameters.AddWithValue("@password", pass);

                int matches = Convert.ToInt32(cmd.ExecuteScalar());
                if (matches == 1)
                {
                    // Success → Open Register form
                    this.Hide();
                    using (var reg = new FormRegister())
                        reg.ShowDialog();
                    this.Close();
                }
                else
                {
                    labelMessage.ForeColor = Color.Red;
                    labelMessage.Text = "Invalid credentials.";
                }
            }
        }
    }
 }
