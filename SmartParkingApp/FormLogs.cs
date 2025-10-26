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
using ClosedXML.Excel;
using System.IO;


namespace SmartParkingApp
{
    public partial class FormLogs : Form
    {
        string connStr = "server=localhost;user=root;database=rfid_db;port=3306;password=;";

        public FormLogs()
        {
            InitializeComponent();
        }

        private void FormLogs_Load(object sender, EventArgs e)
        {
            dateTimePickerStart.Value = DateTime.Now.Date.AddDays(-7); // Default to one week ago
            dateTimePickerEnd.Value = DateTime.Now.Date;

            // Set timer interval to 10 seconds (10000 milliseconds)
            timer1.Interval = 10000;

            LoadEntryLogs();
            LoadExitLogs();
            timer1.Start();
        }


        private void LoadEntryLogs(string uidFilter = "", DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    StringBuilder queryBuilder = new StringBuilder("SELECT id, entry_time, uid, message FROM entry_logs WHERE 1=1");

                    if (!string.IsNullOrEmpty(uidFilter))
                        queryBuilder.Append(" AND uid = @uid");

                    if (startDate.HasValue && endDate.HasValue)
                        queryBuilder.Append(" AND entry_time BETWEEN @startDate AND @endDate");

                    queryBuilder.Append(" ORDER BY entry_time DESC LIMIT 50");

                    MySqlCommand cmd = new MySqlCommand(queryBuilder.ToString(), conn);

                    if (!string.IsNullOrEmpty(uidFilter))
                        cmd.Parameters.AddWithValue("@uid", uidFilter);

                    if (startDate.HasValue && endDate.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@startDate", startDate.Value);
                        cmd.Parameters.AddWithValue("@endDate", endDate.Value);
                    }

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewEntryLogs.DataSource = dt;

                    // Optional: Disable column auto-fill for scrolling test
                    dataGridViewEntryLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                    // Optional: Adjust column widths manually if needed
                    foreach (DataGridViewColumn col in dataGridViewEntryLogs.Columns)
                    {
                        col.Width = 150; // or any width that causes overflow
                    }

                    // Ensure scrollbars are shown
                    dataGridViewEntryLogs.ScrollBars = ScrollBars.Both;

                    // Scroll to top
                    if (dataGridViewEntryLogs.Rows.Count > 0)
                    {
                        dataGridViewEntryLogs.ClearSelection();
                        dataGridViewEntryLogs.FirstDisplayedScrollingRowIndex = 0;
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load entry logs: " + ex.Message);
            }
        }

        private void LoadExitLogs(string uidFilter = "", DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    StringBuilder queryBuilder = new StringBuilder("SELECT id, exit_time, uid, message FROM exit_logs WHERE 1=1");

                    if (!string.IsNullOrEmpty(uidFilter))
                        queryBuilder.Append(" AND uid = @uid");

                    if (startDate.HasValue && endDate.HasValue)
                        queryBuilder.Append(" AND exit_time BETWEEN @startDate AND @endDate");

                    queryBuilder.Append(" ORDER BY exit_time DESC LIMIT 50");

                    MySqlCommand cmd = new MySqlCommand(queryBuilder.ToString(), conn);

                    if (!string.IsNullOrEmpty(uidFilter))
                        cmd.Parameters.AddWithValue("@uid", uidFilter);

                    if (startDate.HasValue && endDate.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@startDate", startDate.Value);
                        cmd.Parameters.AddWithValue("@endDate", endDate.Value);
                    }

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewExitLogs.DataSource = dt;
                    dataGridViewExitLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                    foreach (DataGridViewColumn col in dataGridViewExitLogs.Columns)
                    {
                        col.Width = 150;
                    }

                    dataGridViewExitLogs.ScrollBars = ScrollBars.Both;

                    if (dataGridViewExitLogs.Rows.Count > 0)
                    {
                        dataGridViewExitLogs.ClearSelection();
                        dataGridViewExitLogs.FirstDisplayedScrollingRowIndex = 0;
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load exit logs: " + ex.Message);
            }
        }


        private void ExportDataGridViewToExcel(DataGridView dgv, string fileName)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", FileName = fileName })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (XLWorkbook workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Logs");

                        // Add column headers
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            worksheet.Cell(1, i + 1).Value = dgv.Columns[i].HeaderText;
                        }

                        // Add rows
                        for (int i = 0; i < dgv.Rows.Count; i++)
                        {
                            for (int j = 0; j < dgv.Columns.Count; j++)
                            {
                                worksheet.Cell(i + 2, j + 1).Value = dgv.Rows[i].Cells[j].Value?.ToString() ?? string.Empty;
                            }
                        }

                        // ✅ Add formatting here
                        worksheet.Row(1).Style.Font.Bold = true;            // Make header bold
                        worksheet.Columns().AdjustToContents();             // Auto-fit column width

                        workbook.SaveAs(sfd.FileName);
                        MessageBox.Show("Data exported successfully.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadEntryLogs();
            LoadExitLogs();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (this.Focused)
            {
                LoadEntryLogs();
                LoadExitLogs();
            }
        }

        private void buttonApplyFilters_Click(object sender, EventArgs e)
        {
            string uidFilter = textBoxUIDFilter.Text.Trim();
            DateTime? startDate = dateTimePickerStart.Value.Date;
            DateTime? endDate = dateTimePickerEnd.Value.Date;

            // Ensure endDate includes the entire day
            endDate = endDate?.AddDays(1).AddTicks(-1);

            LoadEntryLogs(uidFilter, startDate, endDate);
            LoadExitLogs(uidFilter, startDate, endDate);
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            FormRegister registerform = new FormRegister();
            registerform.Show();
            this.Hide();
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonExportEntryLogs_Click(object sender, EventArgs e)
        {
            ExportDataGridViewToExcel(dataGridViewEntryLogs, "EntryLogs.xlsx");
        }

        private void buttonExportExitLogs_Click(object sender, EventArgs e)
        {
            ExportDataGridViewToExcel(dataGridViewExitLogs, "ExitLogs.xlsx");
        }

        private void dataGridViewEntryLogs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
