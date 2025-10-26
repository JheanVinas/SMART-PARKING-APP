namespace SmartParkingApp
{
    partial class FormLogs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridViewEntryLogs = new System.Windows.Forms.DataGridView();
            this.dataGridViewExitLogs = new System.Windows.Forms.DataGridView();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.EntryLogs = new System.Windows.Forms.Label();
            this.ExitLogs = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.labelUID = new System.Windows.Forms.Label();
            this.textBoxUIDFilter = new System.Windows.Forms.TextBox();
            this.labelStartDate = new System.Windows.Forms.Label();
            this.dateTimePickerStart = new System.Windows.Forms.DateTimePicker();
            this.labelEndDate = new System.Windows.Forms.Label();
            this.dateTimePickerEnd = new System.Windows.Forms.DateTimePicker();
            this.buttonApplyFilters = new System.Windows.Forms.Button();
            this.buttonBack = new System.Windows.Forms.Button();
            this.buttonExportEntryLogs = new System.Windows.Forms.Button();
            this.buttonExportExitLogs = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEntryLogs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewExitLogs)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewEntryLogs
            // 
            this.dataGridViewEntryLogs.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridViewEntryLogs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewEntryLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEntryLogs.GridColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridViewEntryLogs.Location = new System.Drawing.Point(52, 348);
            this.dataGridViewEntryLogs.Name = "dataGridViewEntryLogs";
            this.dataGridViewEntryLogs.RowTemplate.Height = 24;
            this.dataGridViewEntryLogs.Size = new System.Drawing.Size(635, 150);
            this.dataGridViewEntryLogs.TabIndex = 0;
            this.dataGridViewEntryLogs.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewEntryLogs_CellContentClick);
            // 
            // dataGridViewExitLogs
            // 
            this.dataGridViewExitLogs.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridViewExitLogs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewExitLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewExitLogs.GridColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridViewExitLogs.Location = new System.Drawing.Point(52, 598);
            this.dataGridViewExitLogs.Name = "dataGridViewExitLogs";
            this.dataGridViewExitLogs.RowTemplate.Height = 24;
            this.dataGridViewExitLogs.Size = new System.Drawing.Size(635, 150);
            this.dataGridViewExitLogs.TabIndex = 1;
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.buttonRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRefresh.ForeColor = System.Drawing.Color.White;
            this.buttonRefresh.Location = new System.Drawing.Point(593, 254);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(94, 28);
            this.buttonRefresh.TabIndex = 33;
            this.buttonRefresh.Text = "Refresh";
            this.buttonRefresh.UseVisualStyleBackColor = false;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            // 
            // EntryLogs
            // 
            this.EntryLogs.AutoSize = true;
            this.EntryLogs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EntryLogs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(112)))));
            this.EntryLogs.Location = new System.Drawing.Point(48, 313);
            this.EntryLogs.Name = "EntryLogs";
            this.EntryLogs.Size = new System.Drawing.Size(100, 20);
            this.EntryLogs.TabIndex = 34;
            this.EntryLogs.Text = "Entry Logs";
            // 
            // ExitLogs
            // 
            this.ExitLogs.AutoSize = true;
            this.ExitLogs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExitLogs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(112)))));
            this.ExitLogs.Location = new System.Drawing.Point(48, 564);
            this.ExitLogs.Name = "ExitLogs";
            this.ExitLogs.Size = new System.Drawing.Size(88, 20);
            this.ExitLogs.TabIndex = 35;
            this.ExitLogs.Text = "Exit Logs";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // labelUID
            // 
            this.labelUID.AutoSize = true;
            this.labelUID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(112)))));
            this.labelUID.Location = new System.Drawing.Point(43, 108);
            this.labelUID.Name = "labelUID";
            this.labelUID.Size = new System.Drawing.Size(47, 20);
            this.labelUID.TabIndex = 36;
            this.labelUID.Text = "UID:";
            // 
            // textBoxUIDFilter
            // 
            this.textBoxUIDFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxUIDFilter.Location = new System.Drawing.Point(193, 105);
            this.textBoxUIDFilter.Name = "textBoxUIDFilter";
            this.textBoxUIDFilter.Size = new System.Drawing.Size(200, 27);
            this.textBoxUIDFilter.TabIndex = 37;
            // 
            // labelStartDate
            // 
            this.labelStartDate.AutoSize = true;
            this.labelStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(112)))));
            this.labelStartDate.Location = new System.Drawing.Point(43, 154);
            this.labelStartDate.Name = "labelStartDate";
            this.labelStartDate.Size = new System.Drawing.Size(102, 20);
            this.labelStartDate.TabIndex = 38;
            this.labelStartDate.Text = "Start Date:";
            // 
            // dateTimePickerStart
            // 
            this.dateTimePickerStart.Location = new System.Drawing.Point(193, 154);
            this.dateTimePickerStart.Name = "dateTimePickerStart";
            this.dateTimePickerStart.Size = new System.Drawing.Size(200, 22);
            this.dateTimePickerStart.TabIndex = 39;
            // 
            // labelEndDate
            // 
            this.labelEndDate.AutoSize = true;
            this.labelEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEndDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(112)))));
            this.labelEndDate.Location = new System.Drawing.Point(43, 204);
            this.labelEndDate.Name = "labelEndDate";
            this.labelEndDate.Size = new System.Drawing.Size(93, 20);
            this.labelEndDate.TabIndex = 40;
            this.labelEndDate.Text = "End Date:";
            // 
            // dateTimePickerEnd
            // 
            this.dateTimePickerEnd.Location = new System.Drawing.Point(193, 202);
            this.dateTimePickerEnd.Name = "dateTimePickerEnd";
            this.dateTimePickerEnd.Size = new System.Drawing.Size(200, 22);
            this.dateTimePickerEnd.TabIndex = 41;
            // 
            // buttonApplyFilters
            // 
            this.buttonApplyFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.buttonApplyFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonApplyFilters.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonApplyFilters.ForeColor = System.Drawing.Color.White;
            this.buttonApplyFilters.Location = new System.Drawing.Point(43, 254);
            this.buttonApplyFilters.Name = "buttonApplyFilters";
            this.buttonApplyFilters.Size = new System.Drawing.Size(116, 28);
            this.buttonApplyFilters.TabIndex = 42;
            this.buttonApplyFilters.Text = " Apply Filters";
            this.buttonApplyFilters.UseVisualStyleBackColor = false;
            this.buttonApplyFilters.Click += new System.EventHandler(this.buttonApplyFilters_Click);
            // 
            // buttonBack
            // 
            this.buttonBack.BackColor = System.Drawing.Color.Red;
            this.buttonBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBack.ForeColor = System.Drawing.Color.White;
            this.buttonBack.Location = new System.Drawing.Point(608, 806);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(79, 35);
            this.buttonBack.TabIndex = 43;
            this.buttonBack.Text = "Back";
            this.buttonBack.UseVisualStyleBackColor = false;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // buttonExportEntryLogs
            // 
            this.buttonExportEntryLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.buttonExportEntryLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonExportEntryLogs.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonExportEntryLogs.ForeColor = System.Drawing.Color.White;
            this.buttonExportEntryLogs.Location = new System.Drawing.Point(529, 506);
            this.buttonExportEntryLogs.Name = "buttonExportEntryLogs";
            this.buttonExportEntryLogs.Size = new System.Drawing.Size(158, 34);
            this.buttonExportEntryLogs.TabIndex = 44;
            this.buttonExportEntryLogs.Text = "Export Entry Logs";
            this.buttonExportEntryLogs.UseVisualStyleBackColor = false;
            this.buttonExportEntryLogs.Click += new System.EventHandler(this.buttonExportEntryLogs_Click);
            // 
            // buttonExportExitLogs
            // 
            this.buttonExportExitLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.buttonExportExitLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonExportExitLogs.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonExportExitLogs.ForeColor = System.Drawing.Color.White;
            this.buttonExportExitLogs.Location = new System.Drawing.Point(539, 755);
            this.buttonExportExitLogs.Name = "buttonExportExitLogs";
            this.buttonExportExitLogs.Size = new System.Drawing.Size(148, 33);
            this.buttonExportExitLogs.TabIndex = 45;
            this.buttonExportExitLogs.Text = "Export Exit Logs";
            this.buttonExportExitLogs.UseVisualStyleBackColor = false;
            this.buttonExportExitLogs.Click += new System.EventHandler(this.buttonExportExitLogs_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.BackColor = System.Drawing.Color.Red;
            this.buttonClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonClose.ForeColor = System.Drawing.Color.White;
            this.buttonClose.Location = new System.Drawing.Point(728, 0);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(45, 32);
            this.buttonClose.TabIndex = 46;
            this.buttonClose.Text = "X";
            this.buttonClose.UseVisualStyleBackColor = false;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.buttonClose);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(-18, -2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(776, 80);
            this.panel1.TabIndex = 47;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(112)))));
            this.label2.Location = new System.Drawing.Point(281, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(212, 24);
            this.label2.TabIndex = 46;
            this.label2.Text = "Smart Parking System";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(239, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(293, 25);
            this.label1.TabIndex = 45;
            this.label1.Text = "QUEZON CITY UNIVERSITY";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::SmartParkingApp.Properties.Resources._1000003541_removebg_preview;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.InitialImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(157, 11);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(66, 61);
            this.pictureBox1.TabIndex = 40;
            this.pictureBox1.TabStop = false;
            // 
            // FormLogs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(750, 936);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.buttonExportExitLogs);
            this.Controls.Add(this.buttonExportEntryLogs);
            this.Controls.Add(this.buttonBack);
            this.Controls.Add(this.buttonApplyFilters);
            this.Controls.Add(this.dateTimePickerEnd);
            this.Controls.Add(this.labelEndDate);
            this.Controls.Add(this.dateTimePickerStart);
            this.Controls.Add(this.labelStartDate);
            this.Controls.Add(this.textBoxUIDFilter);
            this.Controls.Add(this.labelUID);
            this.Controls.Add(this.ExitLogs);
            this.Controls.Add(this.EntryLogs);
            this.Controls.Add(this.buttonRefresh);
            this.Controls.Add(this.dataGridViewExitLogs);
            this.Controls.Add(this.dataGridViewEntryLogs);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(112)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormLogs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormLogs";
            this.Load += new System.EventHandler(this.FormLogs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEntryLogs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewExitLogs)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewEntryLogs;
        private System.Windows.Forms.DataGridView dataGridViewExitLogs;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Label EntryLogs;
        private System.Windows.Forms.Label ExitLogs;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label labelUID;
        private System.Windows.Forms.TextBox textBoxUIDFilter;
        private System.Windows.Forms.Label labelStartDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerStart;
        private System.Windows.Forms.Label labelEndDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerEnd;
        private System.Windows.Forms.Button buttonApplyFilters;
        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.Button buttonExportEntryLogs;
        private System.Windows.Forms.Button buttonExportExitLogs;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}