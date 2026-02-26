namespace lksdesktop2025.admin
{
    partial class FormReport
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
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnFilter = new Guna.UI2.WinForms.Guna2Button();
            guna2HtmlLabel6 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            dateUntil = new Guna.UI2.WinForms.Guna2DateTimePicker();
            dateFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
            txtHour = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtDate = new Guna.UI2.WinForms.Guna2HtmlLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            tableReport = new Guna.UI2.WinForms.Guna2DataGridView();
            ((System.ComponentModel.ISupportInitialize)tableReport).BeginInit();
            SuspendLayout();
            // 
            // guna2HtmlLabel3
            // 
            guna2HtmlLabel3.BackColor = Color.Transparent;
            guna2HtmlLabel3.Font = new Font("Microsoft Tai Le", 20F);
            guna2HtmlLabel3.ForeColor = Color.DarkGray;
            guna2HtmlLabel3.Location = new Point(13, 12);
            guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            guna2HtmlLabel3.Size = new Size(228, 36);
            guna2HtmlLabel3.TabIndex = 10;
            guna2HtmlLabel3.Text = "Pages / Dashboard";
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Microsoft Tai Le", 50F, FontStyle.Bold);
            guna2HtmlLabel2.ForeColor = Color.Black;
            guna2HtmlLabel2.Location = new Point(11, 37);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(588, 87);
            guna2HtmlLabel2.TabIndex = 11;
            guna2HtmlLabel2.Text = "Laporan Penjualan";
            // 
            // btnFilter
            // 
            btnFilter.BorderRadius = 16;
            btnFilter.CustomizableEdges = customizableEdges1;
            btnFilter.DisabledState.BorderColor = Color.DarkGray;
            btnFilter.DisabledState.CustomBorderColor = Color.DarkGray;
            btnFilter.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnFilter.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnFilter.Font = new Font("Microsoft Sans Serif", 16F);
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(749, 168);
            btnFilter.Name = "btnFilter";
            btnFilter.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnFilter.Size = new Size(233, 59);
            btnFilter.TabIndex = 16;
            btnFilter.Text = "Filter";
            btnFilter.Click += btnFilter_Click;
            // 
            // guna2HtmlLabel6
            // 
            guna2HtmlLabel6.BackColor = Color.Transparent;
            guna2HtmlLabel6.Font = new Font("Microsoft Tai Le", 18F);
            guna2HtmlLabel6.ForeColor = Color.Black;
            guna2HtmlLabel6.Location = new Point(384, 130);
            guna2HtmlLabel6.Name = "guna2HtmlLabel6";
            guna2HtmlLabel6.Size = new Size(173, 32);
            guna2HtmlLabel6.TabIndex = 14;
            guna2HtmlLabel6.Text = "Sampai Tanggal";
            // 
            // guna2HtmlLabel5
            // 
            guna2HtmlLabel5.BackColor = Color.Transparent;
            guna2HtmlLabel5.Font = new Font("Microsoft Tai Le", 18F);
            guna2HtmlLabel5.ForeColor = Color.Black;
            guna2HtmlLabel5.Location = new Point(13, 130);
            guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            guna2HtmlLabel5.Size = new Size(138, 32);
            guna2HtmlLabel5.TabIndex = 15;
            guna2HtmlLabel5.Text = "Dari Tanggal";
            // 
            // dateUntil
            // 
            dateUntil.BorderRadius = 16;
            dateUntil.Checked = true;
            dateUntil.CustomizableEdges = customizableEdges3;
            dateUntil.FillColor = Color.White;
            dateUntil.Font = new Font("Microsoft Sans Serif", 12F);
            dateUntil.ForeColor = Color.Black;
            dateUntil.Format = DateTimePickerFormat.Long;
            dateUntil.Location = new Point(384, 168);
            dateUntil.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dateUntil.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dateUntil.Name = "dateUntil";
            dateUntil.ShadowDecoration.CustomizableEdges = customizableEdges4;
            dateUntil.Size = new Size(350, 59);
            dateUntil.TabIndex = 12;
            dateUntil.Value = new DateTime(2025, 6, 11, 8, 33, 13, 658);
            // 
            // dateFrom
            // 
            dateFrom.BorderRadius = 16;
            dateFrom.Checked = true;
            dateFrom.CustomizableEdges = customizableEdges5;
            dateFrom.FillColor = Color.White;
            dateFrom.Font = new Font("Microsoft Sans Serif", 12F);
            dateFrom.ForeColor = Color.Black;
            dateFrom.Format = DateTimePickerFormat.Long;
            dateFrom.Location = new Point(13, 168);
            dateFrom.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dateFrom.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dateFrom.Name = "dateFrom";
            dateFrom.ShadowDecoration.CustomizableEdges = customizableEdges6;
            dateFrom.Size = new Size(350, 59);
            dateFrom.TabIndex = 13;
            dateFrom.Value = new DateTime(2025, 6, 11, 8, 33, 13, 658);
            // 
            // txtHour
            // 
            txtHour.BackColor = Color.Transparent;
            txtHour.Font = new Font("Microsoft Tai Le", 20F);
            txtHour.ForeColor = Color.Black;
            txtHour.Location = new Point(1353, 54);
            txtHour.Name = "txtHour";
            txtHour.Size = new Size(50, 36);
            txtHour.TabIndex = 18;
            txtHour.Text = "Jam";
            // 
            // txtDate
            // 
            txtDate.BackColor = Color.Transparent;
            txtDate.Font = new Font("Microsoft Tai Le", 20F);
            txtDate.ForeColor = Color.Black;
            txtDate.Location = new Point(1230, 12);
            txtDate.Name = "txtDate";
            txtDate.Size = new Size(161, 36);
            txtDate.TabIndex = 19;
            txtDate.Text = "Hari, Tanggal";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // tableReport
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            tableReport.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            tableReport.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(232, 234, 237);
            dataGridViewCellStyle2.Font = new Font("Microsoft Tai Le", 12F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            tableReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            tableReport.ColumnHeadersHeight = 35;
            tableReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft Tai Le", 12F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(239, 241, 243);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            tableReport.DefaultCellStyle = dataGridViewCellStyle3;
            tableReport.GridColor = Color.FromArgb(239, 241, 243);
            tableReport.Location = new Point(13, 251);
            tableReport.Name = "tableReport";
            tableReport.RowHeadersVisible = false;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new Font("Microsoft Tai Le", 12F);
            tableReport.RowsDefaultCellStyle = dataGridViewCellStyle4;
            tableReport.Size = new Size(1446, 433);
            tableReport.TabIndex = 36;
            tableReport.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.LightGrid;
            tableReport.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            tableReport.ThemeStyle.AlternatingRowsStyle.Font = null;
            tableReport.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            tableReport.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            tableReport.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            tableReport.ThemeStyle.BackColor = Color.WhiteSmoke;
            tableReport.ThemeStyle.GridColor = Color.FromArgb(239, 241, 243);
            tableReport.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(232, 234, 237);
            tableReport.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            tableReport.ThemeStyle.HeaderStyle.Font = new Font("Microsoft Tai Le", 12F);
            tableReport.ThemeStyle.HeaderStyle.ForeColor = Color.Black;
            tableReport.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            tableReport.ThemeStyle.HeaderStyle.Height = 35;
            tableReport.ThemeStyle.ReadOnly = false;
            tableReport.ThemeStyle.RowsStyle.BackColor = Color.White;
            tableReport.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tableReport.ThemeStyle.RowsStyle.Font = new Font("Microsoft Tai Le", 12F);
            tableReport.ThemeStyle.RowsStyle.ForeColor = Color.Black;
            tableReport.ThemeStyle.RowsStyle.Height = 25;
            tableReport.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(239, 241, 243);
            tableReport.ThemeStyle.RowsStyle.SelectionForeColor = Color.Black;
            // 
            // FormReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1471, 1080);
            Controls.Add(tableReport);
            Controls.Add(txtHour);
            Controls.Add(txtDate);
            Controls.Add(btnFilter);
            Controls.Add(guna2HtmlLabel6);
            Controls.Add(guna2HtmlLabel5);
            Controls.Add(dateUntil);
            Controls.Add(dateFrom);
            Controls.Add(guna2HtmlLabel3);
            Controls.Add(guna2HtmlLabel2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormReport";
            Text = "FormReport";
            Load += FormReport_Load;
            ((System.ComponentModel.ISupportInitialize)tableReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2Button btnFilter;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel6;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2DateTimePicker dateUntil;
        private Guna.UI2.WinForms.Guna2DateTimePicker dateFrom;
        private Guna.UI2.WinForms.Guna2HtmlLabel txtHour;
        private Guna.UI2.WinForms.Guna2HtmlLabel txtDate;
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2DataGridView tableReport;
    }
}