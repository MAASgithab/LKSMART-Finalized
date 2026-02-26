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

namespace lksdesktop2025.stuff
{
    public partial class FormStuffEdit : Form
    {

        private int stuffId;

        public FormStuffEdit(int stuffId, string code, string name, string expired, int qty, int price, string satuan)
        {
            InitializeComponent();
            this.stuffId = stuffId;
            txtCodeProduct.Text = code;
            txtName.Text = name;
            dateExp.Text = expired;
            txtStock.Text = qty.ToString();
            txtPrice.Text = price.ToString();
            cmbType.Text = satuan;
        }

        private void btnEdit_Click(object sender, EventArgs e)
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
                string query = "UPDATE tbl_barang SET kode_barang = @stuff_code, nama_barang = @name, expired_date = @expired, jumlah_barang = @qty, satuan = @type, harga_satuan = @price WHERE id_barang = @id_barang";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@stuff_code", txtCodeProduct.Text);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@expired", DateTime.Parse(dateExp.Text));
                cmd.Parameters.AddWithValue("@qty", int.Parse(txtStock.Text));
                cmd.Parameters.AddWithValue("@type", cmbType.Text);
                cmd.Parameters.AddWithValue("@price", int.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@id_barang", stuffId);

                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Update Barang Ini?", "Error", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Barang Berhasil Diupdate!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Barang Gagal Ditambahkan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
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
    }
}
