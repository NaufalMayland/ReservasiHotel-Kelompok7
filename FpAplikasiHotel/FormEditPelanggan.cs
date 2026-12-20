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

namespace FpAplikasiHotel
{
    public partial class FormEditPelanggan : Form
    {
        private readonly string _nik;

        public FormEditPelanggan(string nik)
        {
            InitializeComponent();
            _nik = nik;
        }

        private void FormEditPelanggan_Load(object sender, EventArgs e)
        {
            txtNik.ReadOnly = true;
            LoadDataPelanggan();
        }

        private static bool IsValidNama(string nama)
        {
            if (string.IsNullOrWhiteSpace(nama))
                return false;

            return nama.All(c => char.IsLetter(c) || c == ' ' || c == '.' || c == '\'' || c == '-');
        }

        private void LoadDataPelanggan()
        {
            const string query = @"
                SELECT nik, nama_lengkap, jenis_kelamin, alamat, no_telepon, email
                FROM tbpelanggan
                WHERE nik = @nik
                LIMIT 1";

            try
            {
                using (var conn = Koneksi.GetConn())
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@nik", MySqlDbType.VarChar).Value = _nik;
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtNik.Text = reader["nik"].ToString();
                            txtNama.Text = reader["nama_lengkap"].ToString();
                            txtAlamat.Text = reader["alamat"].ToString();
                            txtNomorTelepon.Text = reader["no_telepon"].ToString();
                            txtEmail.Text = reader["email"].ToString();

                            string jk = reader["jenis_kelamin"]?.ToString();
                            if (!string.IsNullOrWhiteSpace(jk))
                            {
                                int idx = cmbJenisKelamin.FindStringExact(jk);
                                if (idx >= 0)
                                    cmbJenisKelamin.SelectedIndex = idx;
                                else
                                    cmbJenisKelamin.Text = jk;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Data pelanggan tidak ditemukan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DialogResult = DialogResult.Cancel;
                            Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data pelanggan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text.Trim();
            string jk = cmbJenisKelamin.Text.Trim();
            string alamat = txtAlamat.Text.Trim();
            string telepon = txtNomorTelepon.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(nama))
            {
                MessageBox.Show("Nama lengkap wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNama.Focus();
                return;
            }

            if (!IsValidNama(nama))
            {
                MessageBox.Show("Nama lengkap hanya boleh berisi huruf (tidak boleh ada angka atau simbol aneh).", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNama.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(jk))
            {
                MessageBox.Show("Jenis kelamin wajib dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbJenisKelamin.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(telepon))
            {
                MessageBox.Show("Nomor telepon wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomorTelepon.Focus();
                return;
            }

            if (!telepon.All(char.IsDigit) || telepon.Length < 8 || telepon.Length > 15)
            {
                MessageBox.Show("Nomor telepon harus berupa angka (8–15 digit, tidak boleh ada huruf).", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomorTelepon.Focus();
                return;
            }

            const string query = @"
                UPDATE tbpelanggan
                SET nama_lengkap = @nama_lengkap,
                    jenis_kelamin = @jenis_kelamin,
                    alamat = @alamat,
                    no_telepon = @no_telepon,
                    email = @email
                WHERE nik = @nik";

            try
            {
                using (var conn = Koneksi.GetConn())
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@nik", MySqlDbType.VarChar).Value = _nik;
                    cmd.Parameters.Add("@nama_lengkap", MySqlDbType.VarChar).Value = nama;
                    cmd.Parameters.Add("@jenis_kelamin", MySqlDbType.VarChar).Value = jk;
                    cmd.Parameters.Add("@alamat", MySqlDbType.Text).Value = alamat;
                    cmd.Parameters.Add("@no_telepon", MySqlDbType.VarChar).Value = telepon;
                    cmd.Parameters.Add("@email", MySqlDbType.VarChar).Value = string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email;

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Data pelanggan berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Tidak ada perubahan data yang disimpan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memperbarui data pelanggan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}