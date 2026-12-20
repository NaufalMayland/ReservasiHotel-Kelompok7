using MySql.Data.MySqlClient;
using System;
using System.Linq;
using System.Net.Mail;
using System.Windows.Forms;

namespace FpAplikasiHotel
{
    public partial class FormTambahPelanggan : Form
    {
        public string NikTersimpan { get; private set; }

        public FormTambahPelanggan()
        {
            InitializeComponent();
            AturFormAwal();
        }

        private void AturFormAwal()
        {
            if (cmbJenisKelamin.Items.Count == 0)
            {
                cmbJenisKelamin.Items.AddRange(new object[] { "Laki-laki", "Perempuan" });
            }
            cmbJenisKelamin.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private static bool IsValidNama(string nama)
        {
            if (string.IsNullOrWhiteSpace(nama))
                return false;

            return nama.All(c => char.IsLetter(c) || c == ' ' || c == '.' || c == '\'' || c == '-');
        }

        private static bool IsValidEmail(string email)
        {
            if (!email.Contains("@"))
                return false;

            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email && addr.Host.Contains(".");
            }
            catch
            {
                return false;
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string nik = txtNik.Text.Trim();
            string namaLengkap = txtNama.Text.Trim();
            string jenisKelamin = cmbJenisKelamin.SelectedItem?.ToString() ?? string.Empty;
            string alamat = txtAlamat.Text.Trim();
            string noTelepon = txtNomorTelepon.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(nik))
            {
                MessageBox.Show("NIK wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNik.Focus();
                return;
            }

            if (nik.Length != 16 || !nik.All(char.IsDigit))
            {
                MessageBox.Show("NIK harus terdiri dari 16 digit angka (tidak boleh ada huruf).", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNik.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(namaLengkap))
            {
                MessageBox.Show("Nama lengkap wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNama.Focus();
                return;
            }

            if (!IsValidNama(namaLengkap))
            {
                MessageBox.Show("Nama lengkap hanya boleh berisi huruf (tidak boleh ada angka atau simbol aneh).", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNama.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(jenisKelamin))
            {
                MessageBox.Show("Pilih jenis kelamin terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbJenisKelamin.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(alamat))
            {
                MessageBox.Show("Alamat wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAlamat.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(noTelepon))
            {
                MessageBox.Show("Nomor telepon wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomorTelepon.Focus();
                return;
            }

            if (!noTelepon.All(char.IsDigit) || noTelepon.Length < 8 || noTelepon.Length > 15)
            {
                MessageBox.Show("Nomor telepon harus berupa angka (8–15 digit, tidak boleh ada huruf).", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomorTelepon.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(email) && !IsValidEmail(email))
            {
                MessageBox.Show("Format email tidak valid dan harus menggunakan karakter '@'.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            string query = @"
                INSERT INTO tbpelanggan (nik, nama_lengkap, jenis_kelamin, alamat, no_telepon, email)
                VALUES (@nik, @nama_lengkap, @jenis_kelamin, @alamat, @no_telepon, @email)";

            try
            {
                using (MySqlConnection conn = Koneksi.GetConn())
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nik", nik);
                    cmd.Parameters.AddWithValue("@nama_lengkap", namaLengkap);
                    cmd.Parameters.AddWithValue("@jenis_kelamin", jenisKelamin);
                    cmd.Parameters.AddWithValue("@alamat", alamat);
                    cmd.Parameters.AddWithValue("@no_telepon", noTelepon);
                    cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        NikTersimpan = nik;
                        MessageBox.Show("Data pelanggan berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show($"NIK {nik} sudah terdaftar.", "Duplikat Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Gagal menyimpan data pelanggan: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}