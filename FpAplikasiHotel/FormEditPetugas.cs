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
    public partial class FormEditPetugas : Form
    {
        private readonly string _idPetugas;

        public FormEditPetugas(string idPetugas)
        {
            InitializeComponent();
            _idPetugas = idPetugas;
        }

        private void FormEditPetugas_Load(object sender, EventArgs e)
        {
            txtIdPetugas.ReadOnly = true;
            LoadDataPetugas();
        }

        private static bool IsValidNamaPetugas(string nama)
        {
            if (string.IsNullOrWhiteSpace(nama))
                return false;

            return nama.All(c => char.IsLetter(c) || c == ' ');
        }

        private void LoadDataPetugas()
        {
            const string query = @"
                SELECT id_petugas, nama, jenis_kelamin, no_telepon, role
                FROM tbpetugas
                WHERE id_petugas = @id_petugas
                LIMIT 1";

            try
            {
                using (var conn = Koneksi.GetConn())
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@id_petugas", MySqlDbType.VarChar).Value = _idPetugas;
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtIdPetugas.Text = reader["id_petugas"].ToString();
                            txtNama.Text = reader["nama"].ToString();
                            txtNomorTelepon.Text = reader["no_telepon"].ToString();

                            string jk = reader["jenis_kelamin"]?.ToString();
                            if (!string.IsNullOrWhiteSpace(jk))
                            {
                                int idxJk = cmbJenisKelamin.FindStringExact(jk);
                                if (idxJk >= 0)
                                    cmbJenisKelamin.SelectedIndex = idxJk;
                                else
                                    cmbJenisKelamin.Text = jk;
                            }

                            string role = reader["role"]?.ToString();
                            if (!string.IsNullOrWhiteSpace(role))
                            {
                                int idxRole = cmbRole.FindStringExact(role);
                                if (idxRole >= 0)
                                    cmbRole.SelectedIndex = idxRole;
                                else
                                    cmbRole.Text = role;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Data petugas tidak ditemukan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DialogResult = DialogResult.Cancel;
                            Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data petugas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text.Trim();
            string jk = cmbJenisKelamin.Text.Trim();
            string telepon = txtNomorTelepon.Text.Trim();
            string role = cmbRole.Text.Trim();
            string passwordBaru = txtPassword.Text;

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
                MessageBox.Show("Nomor telepon harus berupa angka (8–15 digit, tidak boleh ada huruf atau karakter).", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomorTelepon.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(role))
            {
                MessageBox.Show("Role wajib dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return;
            }

            bool gantiPassword = !string.IsNullOrWhiteSpace(passwordBaru);

            if (!string.IsNullOrWhiteSpace(Session.IdPetugas) &&
                string.Equals(_idPetugas.Trim(), Session.IdPetugas.Trim(), StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(Session.Role) &&
                !string.Equals(role, Session.Role, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Role akun yang sedang login tidak bisa diubah di sini.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = gantiPassword
                ? @"UPDATE tbpetugas
                    SET nama = @nama,
                        jenis_kelamin = @jenis_kelamin,
                        no_telepon = @no_telepon,
                        role = @role,
                        password = @password
                    WHERE id_petugas = @id_petugas"
                : @"UPDATE tbpetugas
                    SET nama = @nama,
                        jenis_kelamin = @jenis_kelamin,
                        no_telepon = @no_telepon,
                        role = @role
                    WHERE id_petugas = @id_petugas";

            try
            {
                using (var conn = Koneksi.GetConn())
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@id_petugas", MySqlDbType.VarChar).Value = _idPetugas;
                    cmd.Parameters.Add("@nama", MySqlDbType.VarChar).Value = nama;
                    cmd.Parameters.Add("@jenis_kelamin", MySqlDbType.VarChar).Value = jk;
                    cmd.Parameters.Add("@no_telepon", MySqlDbType.VarChar).Value = telepon;
                    cmd.Parameters.Add("@role", MySqlDbType.VarChar).Value = role;

                    if (gantiPassword)
                        cmd.Parameters.Add("@password", MySqlDbType.VarChar).Value = passwordBaru;

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Data petugas berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Gagal memperbarui data petugas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}