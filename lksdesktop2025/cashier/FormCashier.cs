using Microsoft.VisualBasic.Logging;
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

namespace lksdesktop2025.cashier
{
    public partial class FormCashier : Form
    {

        private string cashierName;
        private DataTable cart;

        public FormCashier(string CashierName)
        {
            InitializeComponent();
            this.cashierName = CashierName;
            InitializationCartTable();
        }

        private void InitializationCartTable()
        {
            cart = new DataTable();
            cart.Columns.Add("ID Barang", typeof(int));
            cart.Columns.Add("Kode Barang", typeof(string));
            cart.Columns.Add("Nama Barang", typeof(string));
            cart.Columns.Add("Harga Satuan", typeof(int));
            cart.Columns.Add("Quantitas", typeof(int));
            cart.Columns.Add("Total Harga", typeof(int));
            tableCart.DataSource = cart;
        }

        private void SaveTransaction()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Silahkan masukan nama pelanggan dan nomor telepon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(guna2TextBox1.Text, out decimal cash) || cash < decimal.Parse(txtTotalPriceCart.Text))
            {
                MessageBox.Show("Jumlah tunai tidak mencukupi!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-P1BNP8B\\SQLEXPRESS;Initial Catalog=db_lksdesktop;Integrated Security=True;TrustServerCertificate=True"))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    string insertCustomerQuery = "INSERT INTO tbl_pelanggan (nama, telepon) OUTPUT INSERTED.id_pelanggan VALUES (@nama, @telepon)";
                    SqlCommand insertCustomerCmd = new SqlCommand(insertCustomerQuery, con, transaction);
                    insertCustomerCmd.Parameters.AddWithValue("@nama", txtName.Text);
                    insertCustomerCmd.Parameters.AddWithValue("@telepon", txtPhone.Text);
                    int customerId = (int)insertCustomerCmd.ExecuteScalar();

                    string insertTransactionQuery = "INSERT INTO tbl_transaksi (no_transaksi, tgl_transaksi, Nama_kasir, total_bayar, id_user, id_pelanggan, id_barang) VALUES (@no_transaksi, @tgl_transaksi, @Nama_kasir, @total_bayar, @id_user, @id_pelanggan, @id_barang)";
                    foreach (DataRow row in cart.Rows)
                    {
                        SqlCommand insertTransactionCmd = new SqlCommand(insertTransactionQuery, con, transaction);
                        string tanggal = DateTime.Now.ToString("ddMMyy");
                        string noTransaksi = "TRS" + tanggal;
                        insertTransactionCmd.Parameters.AddWithValue("@no_transaksi", noTransaksi);
                        insertTransactionCmd.Parameters.AddWithValue("@tgl_transaksi", DateTime.Now);
                        insertTransactionCmd.Parameters.AddWithValue("@Nama_kasir", cashierName);
                        insertTransactionCmd.Parameters.AddWithValue("@total_bayar", row["Total Harga"]);
                        insertTransactionCmd.Parameters.AddWithValue("@id_user", FormLogin.UserId);
                        insertTransactionCmd.Parameters.AddWithValue("@id_pelanggan", customerId);
                        insertTransactionCmd.Parameters.AddWithValue("@id_barang", row["ID Barang"]);
                        insertTransactionCmd.ExecuteNonQuery();
                    }

                    string updateStockQuery = "UPDATE tbl_barang SET jumlah_barang = jumlah_barang - @qty WHERE id_barang = @id_barang";
                    foreach (DataRow row in cart.Rows)
                    {
                        SqlCommand updateStockCmd = new SqlCommand(updateStockQuery, con, transaction);
                        updateStockCmd.Parameters.AddWithValue("@qty", row["Quantitas"]);
                        updateStockCmd.Parameters.AddWithValue("@id_barang", row["ID Barang"]);
                        updateStockCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    MessageBox.Show("Transaksi berhasil disimpan!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cart.Clear();
                    CalculateTotalCart();
                    ClearInputFields();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Terjadi kesalahan saat menyimpan transaksi: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void loadCashierName()
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-P1BNP8B\\SQLEXPRESS;Initial Catalog=db_lksdesktop;Integrated Security=True;TrustServerCertificate=True"))
            {
                con.Open();
                string query = "SELECT nama FROM tbl_user WHERE id_user = @id_user";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id_user", FormLogin.UserId);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtCashierName.Text = reader["nama"].ToString();
                }
            }
        }

        private void loadProductData()
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-P1BNP8B\\SQLEXPRESS;Initial Catalog=db_lksdesktop;Integrated Security=True;TrustServerCertificate=True"))
            {
                con.Open();
                string query = "SELECT id_barang, kode_barang, nama_barang FROM tbl_barang";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dt.Columns.Add("DisplayText", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    row["DisplayText"] = row["kode_barang"] + " - " + row["nama_barang"];
                }

                cmbProduct.DataSource = dt;
                cmbProduct.DisplayMember = "DisplayText";
                cmbProduct.ValueMember = "id_barang";
                cmbProduct.SelectedIndex = -1;
            }
        }

        private void LoadProductPrice(int productId)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-P1BNP8B\\SQLEXPRESS;Initial Catalog=db_lksdesktop;Integrated Security=True;TrustServerCertificate=True"))
            {
                con.Open();
                string query = "SELECT harga_satuan FROM tbl_barang WHERE id_barang = @id_barang";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id_barang", productId);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    txtPrice.Text = result.ToString();
                    CalculateTotalPrice();
                }
            }
        }

        private void CalculateTotalPrice()
        {
            if (int.TryParse(txtQuantity.Text, out int qty) && decimal.TryParse(txtPrice.Text, out decimal price))
            {
                txtTotalPrice.Text = (qty * price).ToString("N2");
            }
            else
            {
                txtTotalPrice.Text = string.Empty;
            }
        }

        private void CalculateTotalCart()
        {
            decimal totalCart = 0;
            foreach (DataRow row in cart.Rows)
            {
                totalCart += Convert.ToDecimal(row["Total Harga"]);
            }
            txtTotalPriceCart.Text = totalCart.ToString("N2");
        }

        private void CalculateChange()
        {
            if (decimal.TryParse(guna2TextBox1.Text, out decimal cash) && decimal.TryParse(txtTotalPriceCart.Text, out decimal totalCart))
            {
                decimal change = cash - totalCart;
                txtChange.Text = change >= 0 ? change.ToString("N2") : "0.00";
            }
            else
            {
                txtChange.Text = "0.00";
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

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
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
            if (cmbProduct.SelectedValue == null || !(cmbProduct.SelectedValue is int))
            {
                MessageBox.Show("Silahkan pilih produk terlebih dahulu!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtQuantity.Text) || !int.TryParse(txtQuantity.Text, out _))
            {
                MessageBox.Show("Silahkan masukan jumlah barang yang valid!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtPrice.Text) || !decimal.TryParse(txtPrice.Text, out _))
            {
                MessageBox.Show("Harga satuan tidak valid!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idBarang = (int)cmbProduct.SelectedValue;
            string kodeBarang = cmbProduct.Text.Split('-')[0].Trim();
            string namaBarang = cmbProduct.Text.Split('-')[1].Trim();
            int qty = int.Parse(txtQuantity.Text);
            decimal price = decimal.Parse(txtPrice.Text);
            decimal totalHarga = qty * price;

            DataRow existingRow = cart.AsEnumerable().FirstOrDefault(row => row.Field<int>("ID Barang") == idBarang);

            if (existingRow != null)
            {
                int existingQty = existingRow.Field<int>("Quantitas");
                existingRow["Quantitas"] = existingQty + qty;
                existingRow["Total Harga"] = (existingQty + qty) * price;
            }
            else
            {
                DataRow row = cart.NewRow();
                row["ID Barang"] = idBarang;
                row["Kode Barang"] = kodeBarang;
                row["Nama Barang"] = namaBarang;
                row["Harga Satuan"] = price;
                row["Quantitas"] = qty;
                row["Total Harga"] = totalHarga;
                cart.Rows.Add(row);
            }

            CalculateTotalCart();
            ClearInputFields();
        }

        private void ClearInputFields()
        {
            cmbProduct.SelectedIndex = -1;
            txtPrice.Text = string.Empty;
            txtQuantity.Text = string.Empty;
            txtTotalPrice.Text = string.Empty;
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FormCashier_Load(object sender, EventArgs e)
        {
            loadProductData();
            loadCashierName();
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue != null && cmbProduct.SelectedValue is int)
            {
                LoadProductPrice((int)cmbProduct.SelectedValue);
            }
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalPrice();
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void guna2TextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apa Kamu Yakin Akan Mereset Keranjang?", "Info", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                cart.Clear();
                CalculateTotalCart();
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apa Kamu Yakin Akan Melakukan Transaksi?", "Konfirmasi Transaksi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                SaveTransaction();
            }
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            CalculateChange();
        }
    }
}
