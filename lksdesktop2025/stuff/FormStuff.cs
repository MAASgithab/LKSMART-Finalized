using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace lksdesktop2025.stuff
{
    public partial class FormStuff : Form
    {
        public FormStuff()
        {
            InitializeComponent();
        }

        private void loadStuffData(string searchQuery = "")
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-P1BNP8B\\SQLEXPRESS;Initial Catalog=db_lksdesktop;Integrated Security=True;TrustServerCertificate=True"))
            {
                con.Open();
                string query = "SELECT * FROM tbl_barang";
                if (!string.IsNullOrWhiteSpace(searchQuery))
                {
                    query += " WHERE (kode_barang LIKE @searchQuery OR nama_barang LIKE @searchQuery OR jumlah_barang LIKE @searchQuery OR satuan LIKE @searchQuery OR harga_satuan LIKE @searchQuery)";
                }
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                if (!string.IsNullOrWhiteSpace(searchQuery))
                {
                    da.SelectCommand.Parameters.AddWithValue("@searchQuery", "%" + searchQuery + "%");
                }
                SqlDataReader dr = da.SelectCommand.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Columns.Add("ID Barang", typeof(int));
                dt.Columns.Add("Kode Barang", typeof(string));
                dt.Columns.Add("Nama Barang", typeof(string));
                dt.Columns.Add("Expired Date", typeof(string));
                dt.Columns.Add("Qty", typeof(int));
                dt.Columns.Add("Satuan", typeof(string));
                dt.Columns.Add("Harga Satuan", typeof(int));

                int i = 1;
                while (dr.Read())
                {
                    dt.Rows.Add(dr["id_barang"], dr["kode_barang"], dr["nama_barang"], dr["expired_date"], dr["jumlah_barang"], dr["satuan"], dr["harga_satuan"]);
                    i++;
                }

                tableStuff.DataSource = dt;
            }
        }

        private void LogActivity(int UserId, string Activity)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-P1BNP8B\\SQLEXPRESS;Initial Catalog=db_lksdesktop;Integrated Security=True;TrustServerCertificate=True"))
            {
                con.Open();
                string query = "INSERT INTO tbl_log (waktu, aktivitas, id_user) VALUES (@waktu, @aktivitas, @id_user)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@waktu", DateTime.Now);
                cmd.Parameters.AddWithValue("@aktivitas", Activity);
                cmd.Parameters.AddWithValue("@id_user", UserId);
                cmd.ExecuteNonQuery();
            }
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apa Kamu Yakin Akan Logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LogActivity(FormLogin.UserId, "Logout");
                this.Close();
                FormLogin loginForm = new FormLogin();
                loginForm.Show();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodeProduct.Text))
            {
                MessageBox.Show("Silahkan Masukan Kode Barang Terlebih Dahulu!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtStock.Text) || !int.TryParse(txtStock.Text, out _))
            {
                MessageBox.Show("Silahkan Masukan Jumlah Barang Yang Valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Silahkan Masukan Nama Barang Terlebih Dahulu!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Silahkan Masukan Tipe Barang Terlebih Dahulu!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(dateExp.Text) || !DateTime.TryParse(dateExp.Text, out _))
            {
                MessageBox.Show("Silahkan Masukan Tanggal Kadaluarsa Yang Valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-P1BNP8B\\SQLEXPRESS;Initial Catalog=db_lksdesktop;Integrated Security=True;TrustServerCertificate=True"))
            {
                con.Open();
                string query = "INSERT INTO tbl_barang (kode_barang, nama_barang, expired_date, jumlah_barang, satuan, harga_satuan) VALUES (@stuff_code, @name, @expired, @qty, @type, @price)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@stuff_code", txtCodeProduct.Text);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@expired", DateTime.Parse(dateExp.Text));
                cmd.Parameters.AddWithValue("@qty", int.Parse(txtStock.Text));
                cmd.Parameters.AddWithValue("@type", cmbType.Text);
                cmd.Parameters.AddWithValue("@price", int.Parse(txtPrice.Text));
                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Menambahkan Barang Ini?", "Error", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    cmd.ExecuteNonQuery();
                    txtCodeProduct.Text = string.Empty;
                    txtStock.Text = string.Empty;
                    txtName.Text = string.Empty;
                    cmbType.Text = string.Empty;
                    dateExp.Text = string.Empty;
                    txtPrice.Text = string.Empty;
                    MessageBox.Show("Barang Berhasil Ditambahkan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadStuffData();
                }
                else
                {
                    MessageBox.Show("Barang Gagal Ditambahkan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void FormStuff_Load(object sender, EventArgs e)
        {
            loadStuffData();
            showDate();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (tableStuff.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = tableStuff.SelectedRows[0];
                int stuffId = Convert.ToInt32(selectedRow.Cells["ID Barang"].Value);
                string stuffCode = selectedRow.Cells["Kode Barang"].Value.ToString();
                string stuffName = selectedRow.Cells["Nama Barang"].Value.ToString();
                string stuffExpired = selectedRow.Cells["Expired Date"].Value.ToString();
                int stuffQty = Convert.ToInt32(selectedRow.Cells["Qty"].Value);
                string stuffSatuan = selectedRow.Cells["Satuan"].Value.ToString();
                int stuffPrice = Convert.ToInt32(selectedRow.Cells["Harga Satuan"].Value);

                FormStuffEdit formStuffEdit = new FormStuffEdit(stuffId, stuffCode, stuffName, stuffExpired, stuffQty, stuffPrice, stuffSatuan);
                formStuffEdit.ShowDialog();
                loadStuffData();
            }
            else
            {
                MessageBox.Show("Silahkan pilih user yang ingin diupdate.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            loadStuffData(txtSearch.Text);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (tableStuff.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = tableStuff.SelectedRows[0];
                int stuffId = Convert.ToInt32(selectedRow.Cells["ID Barang"].Value);

                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Menghapus Barang Ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-P1BNP8B\\SQLEXPRESS;Initial Catalog=db_lksdesktop;Integrated Security=True;TrustServerCertificate=True"))
                    {
                        con.Open();
                        string deleteUserQuery = "DELETE FROM tbl_barang WHERE id_barang = @id_barang";
                        SqlCommand deleteUserCmd = new SqlCommand(deleteUserQuery, con);
                        deleteUserCmd.Parameters.AddWithValue("@id_barang", stuffId);
                        deleteUserCmd.ExecuteNonQuery();

                        MessageBox.Show("Barang Berhasil Dihapus!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        loadStuffData();
                    }
                }
            }
            else
            {
                MessageBox.Show("Silahkan pilih user yang ingin dihapus.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tableStuff_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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
    }
}
