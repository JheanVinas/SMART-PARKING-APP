using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.IO.Ports;
using MySql.Data.MySqlClient;
using System.IO;

namespace SmartParkingApp
{
    public partial class FormRegister : Form
    {
        string connStr = "server=localhost;user=root;database=rfid_db;port=3306;password=;";
        SerialPort serialPort = SerialManager.Instance.Port;

        public FormRegister()
        {
            InitializeComponent();

            comboBoxStatus.Items.Add("Active");
            comboBoxStatus.Items.Add("Inactive");

            this.Load += FormRegister_Load;
            this.FormClosed += FormRegister_FormClosed;

            try
            {
                serialPort = SerialManager.Instance.Port;

                if (!serialPort.IsOpen)
                    SerialManager.Instance.OpenPort();

                // Avoid double-adding the handler
                serialPort.DataReceived -= serialPort_DataReceived;
                serialPort.DataReceived += serialPort_DataReceived;

                SerialManager.Instance.Send("MODE:REGISTER");
            }
            catch (Exception ex)
            {
                labelStatus.Text = "Serial port error: " + ex.Message;
                labelStatus.ForeColor = Color.Red;
            }
        }

        private void serialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (serialPort.IsOpen)
                {
                    string line = serialPort.ReadLine().Trim();

                    if (this.IsHandleCreated && !this.IsDisposed)
                    {
                        this.Invoke(new MethodInvoker(() =>
                        {
                            textBoxUID.Text = line.ToUpper();
                        }));
                    }
                }
            }
            catch (IOException ex)
            {
                if (this.IsHandleCreated && !this.IsDisposed)
                {
                    this.Invoke(new MethodInvoker(() =>
                    {
                        labelStatus.Text = "Serial IO Error: " + ex.Message;
                        labelStatus.ForeColor = Color.Red;
                    }));
                }
            }
            catch (Exception ex)
            {
                if (this.IsHandleCreated && !this.IsDisposed)
                {
                    this.Invoke(new MethodInvoker(() =>
                    {
                        labelStatus.Text = "Unhandled Error: " + ex.Message;
                        labelStatus.ForeColor = Color.Red;
                    }));
                }
            }
        }


        // Helper method to check UID validity (simple hex check, length etc)
        private bool IsValidUid(string uid)
        {
            if (string.IsNullOrEmpty(uid)) return false;
            // Example: UID length between 4-10 chars, only hex digits
            if (uid.Length < 4 || uid.Length > 10) return false;

            foreach (char c in uid)
            {
                bool isHexDigit = (c >= '0' && c <= '9') || (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f');
                if (!isHexDigit) return false;
            }
            return true;
        }

        private void FormRegister_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.WriteLine("MODE:LOOKUP"); // Tell Arduino to switch to Lookup mode
                serialPort.Close();                  // Then close the port
            }
        }


        private void FormRegister_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            // Validate that a status has been selected
            if (comboBoxStatus.SelectedIndex == -1)
            {
                labelFeedback.ForeColor = Color.Red;
                labelFeedback.Text = "Please select a status.";
                return; // Exit the method to prevent saving
            }

            // Validate that all required fields are filled in
            if (string.IsNullOrWhiteSpace(textBoxUID.Text) ||
                string.IsNullOrWhiteSpace(textBoxLastName.Text) ||
                string.IsNullOrWhiteSpace(textBoxFirstName.Text))
            {
                labelFeedback.ForeColor = Color.Red;
                labelFeedback.Text = "Please complete all required fields.";
                return;
            }

            //Validate plate number format
            if (!System.Text.RegularExpressions.Regex.IsMatch(textBoxPlateNumber.Text, @"^[A-Z0-9\-]{4,10}$"))
            {
                labelFeedback.ForeColor = Color.Red;
                labelFeedback.Text = "Invalid plate number format. Use 4–10 letters/numbers (e.g., ABC-1234).";
                return;
            }


            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    // Check if UID already exists
                    string checkQuery = "SELECT COUNT(*) FROM rfid_users WHERE uid = @uid";
                    MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@uid", textBoxUID.Text);
                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                    string query;

                    if (exists > 0)
                    {
                        // UID exists → Update
                        query = @"UPDATE rfid_users SET 
                    lastname = @lname, firstname = @fname, 
                    middlename = @mname, address = @addr, status = @status, plate_number = @plate 
                    WHERE uid = @uid";
                    }
                    else
                    {
                        // UID does not exist → Insert
                        query = @"INSERT INTO rfid_users 
                    (uid, lastname, firstname, middlename, address, status, plate_number) 
                    VALUES (@uid, @lname, @fname, @mname, @addr, @status, @plate)";
                    }

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@uid", textBoxUID.Text);
                    cmd.Parameters.AddWithValue("@lname", textBoxLastName.Text);
                    cmd.Parameters.AddWithValue("@fname", textBoxFirstName.Text);
                    cmd.Parameters.AddWithValue("@mname", textBoxMiddleName.Text);
                    cmd.Parameters.AddWithValue("@addr", textBoxAddress.Text);
                    cmd.Parameters.AddWithValue("@plate", textBoxPlateNumber.Text);
                    cmd.Parameters.AddWithValue("@status", comboBoxStatus.Text);

                    cmd.ExecuteNonQuery();

                    labelFeedback.ForeColor = Color.Green;
                    labelFeedback.Text = exists > 0 ? "User updated." : "User registered.";
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                labelFeedback.ForeColor = Color.Red; // On error
                labelFeedback.Text = "Error: " + ex.Message;
            }
        }

        private void ClearFields()
       {
            textBoxUID.Clear();
            textBoxLastName.Clear();
            textBoxFirstName.Clear();
            textBoxMiddleName.Clear();
            textBoxAddress.Clear();
            textBoxPlateNumber.Clear();
            comboBoxStatus.SelectedIndex = 0;
        }

        // FOR DELETE USER
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxUID.Text))
            {
                labelFeedback.Text = "Please scan or enter UID to delete.";
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "DELETE FROM rfid_users WHERE uid = @uid";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@uid", textBoxUID.Text);
                    int rows = cmd.ExecuteNonQuery();
                    labelFeedback.Text = rows > 0 ? "User deleted." : "UID not found.";
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                labelFeedback.Text = "Delete failed: " + ex.Message;
            }
        }

        private void labelFeedback_Click(object sender, EventArgs e)
        {

        }

        /*
        private void ButtonGotoLookup_Click(object sender, EventArgs e)
        {
            // Close serial port if it's open
            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    serialPort.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error closing serial port: " + ex.Message);
                }
            } 

            // Open the lookup form
            FormLookup formLookup = new FormLookup();
            formLookup.Show();

            // Close the current form (instead of just hiding it)
            this.Close();
        } */

        private void dataGridViewUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewUsers.Rows[e.RowIndex];
                textBoxUID.Text = row.Cells["uid"].Value.ToString();
                textBoxLastName.Text = row.Cells["lastname"].Value.ToString();
                textBoxFirstName.Text = row.Cells["firstname"].Value.ToString();
                textBoxMiddleName.Text = row.Cells["middlename"].Value.ToString();
                textBoxAddress.Text = row.Cells["address"].Value.ToString();
                textBoxPlateNumber.Text = row.Cells["plate_number"].Value.ToString();
                comboBoxStatus.Text = row.Cells["status"].Value.ToString();
            }
        }

        private void LoadUsers(string search = "")
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    string query = @"SELECT uid, lastname, firstname, middlename, address, plate_number, status 
                             FROM rfid_users";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        query += @" WHERE uid LIKE @search 
                            OR lastname LIKE @search 
                            OR firstname LIKE @search";
                    }

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + search + "%");
                    }

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewUsers.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading users: " + ex.Message);
                }
            }
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string keyword = textBoxSearch.Text.Trim();
            LoadUsers(keyword);
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnViewlogs_Click(object sender, EventArgs e)
        {
            this.Hide(); // Keep the app running
            FormLogs logs = new FormLogs();
            logs.ShowDialog(); // Show logs form
            this.Show(); // Show original form again after logs is closed
        }

        private void comboBoxStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void buttonLogout_Click(object sender, EventArgs e)
        {
            // Optional: Ask for confirmation
            var confirm = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                this.Hide(); // Hide current Register form
                FormLogin loginForm = new FormLogin();
                loginForm.Show(); // Show the login form again
            }
        }
    }
}
