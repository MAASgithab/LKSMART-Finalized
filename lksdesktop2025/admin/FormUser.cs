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
    public partial class FormUser : Form
    {
        public FormUser()
        {
            InitializeComponent();
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            loadUserData(guna2TextBox1.Text);
        }

        private void loadUserData(string searchQuery = "")
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-P1BNP8B\\SQLEXPRESS;Initial Catalog=db_lksdesktop;Integrated Security=True;TrustServerCertificate=True"))
            {
                con.Open();
                string query = "SELECT id_user, tipe_user, nama, alamat, telepon, username, password FROM tbl_user WHERE tipe_user != 'admin'";
                if (!string.IsNullOrWhiteSpace(searchQuery))
                {
                    query += " AND (nama LIKE @searchQuery OR alamat LIKE @searchQuery OR telepon LIKE @searchQuery OR username LIKE @searchQuery)";
                }
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                if (!string.IsNullOrWhiteSpace(searchQuery))
                {
                    da.SelectCommand.Parameters.AddWithValue("@searchQuery", "%" + searchQuery + "%");
                }
                SqlDataReader dr = da.SelectCommand.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Columns.Add("No", typeof(int));
                dt.Columns.Add("ID User", typeof(int));
                dt.Columns.Add("Tipe User", typeof(string));
                dt.Columns.Add("Nama User", typeof(string));
                dt.Columns.Add("Alamat", typeof(string));
                dt.Columns.Add("Telepon", typeof(string));
                dt.Columns.Add("Username", typeof(string));
                dt.Columns.Add("Password", typeof(string));

                int i = 1;
                while (dr.Read())
                {
                    dt.Rows.Add(i, dr["id_user"], dr["tipe_user"], dr["nama"], dr["alamat"], dr["telepon"], dr["username"], dr["password"]);
                    i++;
                }

                tableUser.DataSource = dt;
                tableUser.Columns["ID User"].Visible = false;
                tableUser.Columns["Username"].Visible = false;
                tableUser.Columns["Password"].Visible = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) && string.IsNullOrWhiteSpace(txtAddress.Text) &&
                string.IsNullOrWhiteSpace(txtUsername.Text) && string.IsNullOrWhiteSpace(txtPhone.Text) &&
                string.IsNullOrWhiteSpace(txtPassword.Text) && cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Silahkan Masukan Data User Yang Valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Silahkan Masukan Nama Terlebih Dahulu!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Silahkan Masukan Alamat Terlebih Dahulu!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Silahkan Masukan Username Terlebih Dahulu!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Silahkan Masukan Nomor Telepon Terlebih Dahulu!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Silahkan Masukan Password Terlebih Dahulu!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Silahkan Pilih Tipe User Terlebih Dahulu!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-P1BNP8B\\SQLEXPRESS;Initial Catalog=db_lksdesktop;Integrated Security=True;TrustServerCertificate=True"))
            {
                con.Open();
                string query = "INSERT INTO tbl_user (tipe_user, nama, alamat, username, telepon, password) VALUES (@user_type, @name, @address, @username, @phone_number, @password)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@user_type", cmbType.Text);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@phone_number", txtPhone.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Menambahkan User Ini?", "Info", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    cmd.ExecuteNonQuery();
                    txtName.Text = string.Empty;
                    txtAddress.Text = string.Empty;
                    txtUsername.Text = string.Empty;
                    txtPhone.Text = string.Empty;
                    txtPassword.Text = string.Empty;
                    cmbType.SelectedIndex = -1;
                    MessageBox.Show("User Berhasil Ditambahkan!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadUserData();
                }
                else
                {
                    MessageBox.Show("User Gagal Ditambahkan!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void checkPassword_CheckedChanged(object sender, EventArgs e)
        {

            txtPassword.PasswordChar = checkPassword.Checked ? '\0' : '*';
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void FormUser_Load(object sender, EventArgs e)
        {
            loadUserData();
            showDate();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (tableUser.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = tableUser.SelectedRows[0];
                int userId = Convert.ToInt32(selectedRow.Cells["ID User"].Value);

                DialogResult result = MessageBox.Show("Apakah Anda Yakin Ingin Menghapus User Ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-P1BNP8B\\SQLEXPRESS;Initial Catalog=db_lksdesktop;Integrated Security=True;TrustServerCertificate=True"))
                    {
                        con.Open();
                        string deleteUserQuery = "DELETE FROM tbl_user WHERE id_user = @id_user";
                        SqlCommand deleteUserCmd = new SqlCommand(deleteUserQuery, con);
                        deleteUserCmd.Parameters.AddWithValue("@id_user", userId);
                        deleteUserCmd.ExecuteNonQuery();

                        MessageBox.Show("User Berhasil Dihapus!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        loadUserData();
                    }
                }
            }
            else
            {
                MessageBox.Show("Silahkan pilih user yang ingin dihapus.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (tableUser.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = tableUser.SelectedRows[0];
                int userId = Convert.ToInt32(selectedRow.Cells["ID User"].Value);
                string userType = selectedRow.Cells["Tipe User"].Value.ToString();
                string userName = selectedRow.Cells["Nama User"].Value.ToString();
                string userAddress = selectedRow.Cells["Alamat"].Value.ToString();
                string userPhone = selectedRow.Cells["Telepon"].Value.ToString();
                string username = selectedRow.Cells["Username"].Value.ToString();
                string userPassword = selectedRow.Cells["Password"].Value.ToString();

                FormUserEdit updateUserForm = new FormUserEdit(userId, userType, userName, userAddress, userPhone, userPassword, username);
                updateUserForm.ShowDialog();
                loadUserData();
            }
            else
            {
                MessageBox.Show("Silahkan pilih user yang ingin diupdate.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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
