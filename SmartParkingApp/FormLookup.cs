using System;
using System.IO.Ports;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Drawing;


namespace SmartParkingApp
{
    public partial class FormLookup : Form
    {
        SerialPort serialPort = SerialManager.Instance.Port;
        string connStr = "server=localhost;user=root;database=rfid_db;port=3306;password=;";

        public FormLookup()
        {
            InitializeComponent();

            this.Load += FormLookup_Load;
            this.FormClosed += FormLookup_FormClosed;

            try
            {
                serialPort.DataReceived += serialPort_DataReceived;
                SerialManager.Instance.OpenPort(); // Open shared port
                SerialManager.Instance.Send("MODE:LOOKUP");
            }
            catch (Exception ex)
            {
                labelStatus.Text = "Error opening serial port: " + ex.Message;
            }
        }

        private void serialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string uid = serialPort.ReadLine().Trim().ToUpper(); // Force UID to uppercase
                this.Invoke(new MethodInvoker(delegate
                {
                    AppendLog($"Received raw UID line: {uid}");
                    if (uid.StartsWith("EXIT:"))
                    {
                        string exitUid = uid.Substring(5).Trim();

                        if (!string.IsNullOrEmpty(exitUid))
                        {
                            LogExit(exitUid);
                        }
                        else
                        {
                            AppendLog("Received EXIT command without UID. Ignored.");
                        }
                    }
                    else
                    {
                        LookupUser(uid); // This function handles responding
                    }
                }));
            }
            catch (Exception ex)
            {
                this.Invoke(new MethodInvoker(delegate
                {
                    AppendLog($"Error in DataReceived: {ex.Message}");
                }));
            }
        }


        private string GetRFIDStatus(string uid)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT status FROM rfid_users WHERE uid = @uid LIMIT 1";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", uid);
                var result = cmd.ExecuteScalar();
                return result?.ToString() ?? "Unknown";
            }
        }



        private void LookupUser(string uid)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "SELECT * FROM rfid_users WHERE UPPER(uid) = UPPER(@uid)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@uid", uid.ToUpper());
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string lastName = reader["lastname"].ToString();
                            string firstName = reader["firstname"].ToString();
                            string middleName = reader["middlename"].ToString();
                            string address = reader["address"].ToString();
                            string status = reader["status"].ToString();
                            if (status.ToUpper() == "ACTIVE")

                            textBoxUID.Text = uid.ToUpper();

                            textBoxFullName.Text = $"{lastName}, {firstName} {middleName}";
                            textBoxAddress.Text = address;
                            textBoxStatus.Text = status;

                            if (status.ToUpper() == "ACTIVE")
                            {
                                labelStatus.Text = "Access Granted";
                                labelStatus.ForeColor = System.Drawing.Color.Green;
                                AppendLog("UID matched. Sending: Access Granted");
                                serialPort.WriteLine("Access Granted");
                                serialPort.BaseStream.Flush();  

                                // Log entry
                                LogEntry(uid, "Access Granted");
                            }
                            else
                            {
                                labelStatus.Text = "Access Denied";
                                labelStatus.ForeColor = System.Drawing.Color.Red;
                                serialPort.WriteLine("Access Denied");

                                // Log denied attempt
                                LogEntry(uid, "Access Denied");
                            }
                        }
                        else
                        {
                            textBoxFullName.Text = "";
                            textBoxAddress.Text = "";
                            textBoxStatus.Text = "";
                            labelStatus.Text = "RFID not registered.";
                            labelStatus.ForeColor = System.Drawing.Color.Red;
                            serialPort.WriteLine("Access Denied");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                labelStatus.Text = "Lookup failed: " + ex.Message;
                labelStatus.ForeColor = System.Drawing.Color.Red;
            }
        }


        private void LogEntry(string uid, string message)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "INSERT INTO entry_logs (uid, message) VALUES (@uid, @message)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@uid", uid);
                    cmd.Parameters.AddWithValue("@message", message);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                AppendLog("Entry logging failed: " + ex.Message);
            }
        }

        private void LogExit(string uid)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "INSERT INTO exit_logs (uid, timestamp) VALUES (@uid, NOW())";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@uid", uid);
                    cmd.ExecuteNonQuery();
                }
                AppendLog("Exit logged successfully for UID: " + uid);
            }
            catch (Exception ex)
            {
                AppendLog("Failed to log exit: " + ex.Message);
            }
        }

        private void AppendLog(string message)
        {
            // Add timestamped log entry, auto-scroll, and limit lines
            string timeStamped = $"[{DateTime.Now:HH:mm:ss}] {message}\r\n";
            textBoxLogs.AppendText(timeStamped);

            // Limit to last 100 lines
            string[] lines = textBoxLogs.Lines;
            if (lines.Length > 100)
            {
                string[] last100 = new string[100];
                Array.Copy(lines, lines.Length - 100, last100, 0, 100);
                textBoxLogs.Lines = last100;
            }

            textBoxLogs.SelectionStart = textBoxLogs.Text.Length;
            textBoxLogs.ScrollToCaret();
        }

        private void FormLookup_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void FormLookup_Load(object sender, EventArgs e)
        {
            labelStatus.ForeColor = Color.Black;
            labelStatus.BackColor = Color.Transparent;
            labelStatus.Visible = true;
        }

        private void textBoxLogs_TextChanged(object sender, EventArgs e)
        {
            // You can leave this empty if you don't want to handle the event.
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void labelStatus_Click(object sender, EventArgs e)
        {

        }


        private void buttonClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
