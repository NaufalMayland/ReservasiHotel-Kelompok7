using MySql.Data.MySqlClient;
using System;
using System.Linq;
using System.Windows.Forms;

namespace FpAplikasiHotel
{
    public partial class FormTambahPetugas : Form
    {
        public FormTambahPetugas()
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

            if (cmbRole.Items.Count == 0)
            {
                cmbRole.Items.AddRange(new object[] { "Admin", "Petugas" });
            }
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private static bool IsValidNamaPetugas(string nama)
        {
            if (string.IsNullOrWhiteSpace(nama))
                return false;

            return nama.All(c => char.IsLetter(c) || c == ' ');
        }

        private string GenerateIdPetugasOtomatis(MySqlConnection conn, MySqlTransaction trx)
        {
            string query = @"
                SELECT id_petugas
                FROM tbpetugas
                WHERE id_petugas LIKE 'PH%'
                ORDER BY CAST(SUBSTRING(id_petugas, 3) AS UNSIGNED) DESC
                LIMIT 1";

            using (var cmd = new MySqlCommand(query, conn, trx))
            {
                object result = cmd.ExecuteScalar();
                int nomorBerikutnya = 1;

                if (result != null && result != DBNull.Value)
                {
                    string idTerakhir = result.ToString().Trim();
                    if (idTerakhir.Length > 2 && int.TryParse(idTerakhir.Substring(2), out int angka))
                    {
                        nomorBerikutnya = angka + 1;
                    }
                }

                return "PH" + nomorBerikutnya.ToString("D3");
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text.Trim();
            string jenisKelamin = cmbJenisKelamin.SelectedItem?.ToString() ?? string.Empty;
            string noTelepon = txtNomorTelepon.Text.Trim();
            string password = txtPassword.Text;
            string role = cmbRole.SelectedItem?.ToString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nama))
            {
                MessageBox.Show("Nama petugas wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNama.Focus();
                return;
            }

            if (!IsValidNamaPetugas(nama))
            {
                MessageBox.Show("Nama petugas hanya boleh berisi huruf dan spasi (tidak boleh ada angka atau karakter khusus).", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNama.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(jenisKelamin))
            {
                MessageBox.Show("Pilih jenis kelamin terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbJenisKelamin.Focus();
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
                MessageBox.Show("Nomor telepon harus berupa angka (8–15 digit, tidak boleh ada huruf atau karakter).", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomorTelepon.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Password wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(role))
            {
                MessageBox.Show("Pilih role terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return;
            }

            string query = @"
                INSERT INTO tbpetugas (id_petugas, nama, jenis_kelamin, no_telepon, password, role)
                VALUES (@id_petugas, @nama, @jenis_kelamin, @no_telepon, @password, @role)";

            try
            {
                using (MySqlConnection conn = Koneksi.GetConn())
                {
                    conn.Open();
                    using (MySqlTransaction trx = conn.BeginTransaction())
                    {
                        try
                        {
                            string idBaru = GenerateIdPetugasOtomatis(conn, trx);

                            using (MySqlCommand cmd = new MySqlCommand(query, conn, trx))
                            {
                                cmd.Parameters.AddWithValue("@id_petugas", idBaru);
                                cmd.Parameters.AddWithValue("@nama", nama);
                                cmd.Parameters.AddWithValue("@jenis_kelamin", jenisKelamin);
                                cmd.Parameters.AddWithValue("@no_telepon", noTelepon);
                                cmd.Parameters.AddWithValue("@password", password);
                                cmd.Parameters.AddWithValue("@role", role);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected <= 0)
                                {
                                    trx.Rollback();
                                    MessageBox.Show("Data petugas tidak tersimpan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    return;
                                }
                            }

                            trx.Commit();
                            MessageBox.Show($"Data petugas berhasil disimpan dengan ID: {idBaru}", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        catch
                        {
                            trx.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Gagal menyimpan data petugas: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}