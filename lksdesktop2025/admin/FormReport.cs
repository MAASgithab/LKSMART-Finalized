using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lksdesktop2025.admin
{
    public partial class FormReport : Form
    {
        public FormReport()
        {
            InitializeComponent();
        }

        private void loadTransactionData(DateTime? startDate = null, DateTime? endDate = null)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-P1BNP8B\\SQLEXPRESS;Initial Catalog=db_lksdesktop;Integrated Security=True;TrustServerCertificate=True"))
            {
                con.Open();
                string query = @"
                    SELECT 
                        t.no_transaksi, 
                        t.tgl_transaksi, 
                        t.total_bayar, 
                        t.Nama_kasir,
                        p.nama AS nama_pelanggan
                    FROM 
                        tbl_transaksi t
                    INNER JOIN 
                        tbl_pelanggan p ON t.id_pelanggan = p.id_pelanggan
                    WHERE (@startDate IS NULL OR t.tgl_transaksi >= @startDate) AND (@endDate IS NULL OR t.tgl_transaksi <= @endDate)";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@startDate", (object)startDate ?? DBNull.Value);
                da.SelectCommand.Parameters.AddWithValue("@endDate", (object)endDate ?? DBNull.Value);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DataTable customDt = new DataTable();
                customDt.Columns.Add("No Transaksi", typeof(string));
                customDt.Columns.Add("Tanggal Transaksi", typeof(string));
                customDt.Columns.Add("Total Penjualan", typeof(int));
                customDt.Columns.Add("Nama Kasir", typeof(string));
                customDt.Columns.Add("Nama Pelanggan", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    customDt.Rows.Add(
                        row["no_transaksi"],
                        row["tgl_transaksi"],
                        row["total_bayar"],
                        row["Nama_kasir"],
                        row["nama_pelanggan"]
                    );
                }

                tableReport.DataSource = customDt;
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            DateTime startDate = dateFrom.Value.Date;
            DateTime endDate = dateUntil.Value.Date.AddDays(1).AddTicks(-1);
            loadTransactionData(startDate, endDate);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            var culture = new System.Globalization.CultureInfo("id-ID");
            string date = now.ToString("dddd, dd MMMM yyyy", culture);

            string hour = now.ToString("HH:mm:ss");

            txtDate.Text = date;
            txtHour.Text = hour;
        }

        private void showDate()
        {
            var culture = new System.Globalization.CultureInfo("id-ID");
            DateTime now = DateTime.Now;

            txtDate.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo
                .ToTitleCase(now.ToString("dddd, dd MMMM yyyy", culture));

            txtHour.Text = now.ToString("HH:mm:ss");
        }

        private void FormReport_Load(object sender, EventArgs e)
        {
            loadTransactionData();
            showDate();
        }
    }
}
