using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FpAplikasiHotel
{
    public partial class FormTambahReservasi : Form
    {
        private readonly string _idPetugasLogin;
        private readonly string _namaPetugasLogin;

        public FormTambahReservasi(string idPetugasLogin = "", string namaPetugasLogin = "")
        {
            InitializeComponent();
            _idPetugasLogin = idPetugasLogin;
            _namaPetugasLogin = namaPetugasLogin;
        }

        private void AturKontrolAwal()
        {
            txtPetugas.ReadOnly = true;
            txtPetugas.Text = string.IsNullOrWhiteSpace(_namaPetugasLogin)
                ? _idPetugasLogin
                : $"{_idPetugasLogin} - {_namaPetugasLogin}";

            txtKembalian.ReadOnly = true;
            txtKembalian.Text = "0";

            dtpCheckIn.Value = DateTime.Today;
            dtpCheckIn.Enabled = false;

            dtpCheckOut.MinDate = DateTime.Today.AddDays(1);
            dtpCheckOut.Value = DateTime.Today.AddDays(1);

            txtTotalHarga.ReadOnly = true;
            txtTotalHarga.Text = "0";
        }

        private void MuatComboPelanggan()
        {
            string query = @"
                SELECT
                    nik,
                    CONCAT(nik, ' - ', nama_lengkap) AS tampilan
                FROM tbpelanggan
                ORDER BY nama_lengkap ASC";

            try
            {
                using (var conn = Koneksi.GetConn())
                using (var da = new MySqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbPelanggan.DataSource = dt;
                    cmbPelanggan.DisplayMember = "tampilan";
                    cmbPelanggan.ValueMember = "nik";
                    cmbPelanggan.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    cmbPelanggan.AutoCompleteSource = AutoCompleteSource.ListItems;
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Gagal memuat data pelanggan: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MuatComboKamar()
        {
            string query = @"
                SELECT
                    no_kamar,
                    harga,
                    CONCAT('Kamar ', no_kamar, ' (Rp ', FORMAT(harga, 0), '/malam)') AS tampilan
                FROM tbkamar
                WHERE no_kamar NOT IN (
                    SELECT no_kamar
                    FROM tbreservasi
                    WHERE status = 'Aktif'
                )
                ORDER BY no_kamar ASC";

            try
            {
                using (var conn = Koneksi.GetConn())
                using (var da = new MySqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbNomorKamar.DataSource = dt;
                    cmbNomorKamar.DisplayMember = "tampilan";
                    cmbNomorKamar.ValueMember = "no_kamar";

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Saat ini semua kamar sedang terisi.", "Info Kamar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Gagal memuat data kamar: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int HitungMalam()
        {
            int malam = (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days;
            return malam < 1 ? 1 : malam;
        }

        private decimal AmbilHargaKamarTerpilih()
        {
            if (cmbNomorKamar.SelectedItem is DataRowView row && row["harga"] != DBNull.Value)
            {
                return Convert.ToDecimal(row["harga"], CultureInfo.InvariantCulture);
            }
            return 0m;
        }

        private decimal HitungTotalHarga()
        {
            return AmbilHargaKamarTerpilih() * HitungMalam();
        }

        private void HitungKembalian()
        {
            decimal totalTagihan = HitungTotalHarga();
            txtTotalHarga.Text = totalTagihan.ToString("N0");

            if (!decimal.TryParse(txtBayar.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal bayar))
            {
                txtKembalian.Text = "0";
                return;
            }

            decimal kembalian = bayar - totalTagihan;
            txtKembalian.Text = kembalian.ToString("0.##");
        }

        private void PasangEvent()
        {
            cmbNomorKamar.SelectedIndexChanged -= cmbNoKamar_SelectedIndexChanged;
            cmbNomorKamar.SelectedIndexChanged += cmbNoKamar_SelectedIndexChanged;

            dtpCheckIn.ValueChanged -= dtpCheckIn_ValueChanged;
            dtpCheckIn.ValueChanged += dtpCheckIn_ValueChanged;

            dtpCheckOut.ValueChanged -= dtpCheckOut_ValueChanged;
            dtpCheckOut.ValueChanged += dtpCheckOut_ValueChanged;

            txtBayar.TextChanged -= txtBayar_TextChanged;
            txtBayar.TextChanged += txtBayar_TextChanged;
        }

        private void txtBayar_TextChanged(object sender, EventArgs e)
        {
            HitungKembalian();
        }

        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
            {
                dtpCheckOut.Value = dtpCheckIn.Value.Date.AddDays(1);
            }
            HitungKembalian();
        }

        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {
            HitungKembalian();
        }

        private void cmbNoKamar_SelectedIndexChanged(object sender, EventArgs e)
        {
            HitungKembalian();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string nikPelanggan = cmbPelanggan.SelectedValue?.ToString() ?? string.Empty;
            object noKamar = cmbNomorKamar.SelectedValue;

            if (string.IsNullOrWhiteSpace(nikPelanggan))
            {
                MessageBox.Show("Pilih pelanggan terlebih dahulu atau klik + Baru.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPelanggan.Focus();
                return;
            }

            if (noKamar == null || noKamar == DBNull.Value)
            {
                MessageBox.Show("Pilih nomor kamar terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbNomorKamar.Focus();
                return;
            }

            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
            {
                MessageBox.Show("Tanggal check-out harus setelah tanggal check-in.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpCheckOut.Focus();
                return;
            }

            if (!decimal.TryParse(txtBayar.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal bayar))
            {
                MessageBox.Show("Nominal bayar tidak valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBayar.Focus();
                return;
            }

            decimal totalTagihan = HitungTotalHarga();
            if (bayar < totalTagihan)
            {
                MessageBox.Show($"Nominal bayar kurang. Total tagihan: Rp {totalTagihan:N0}", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBayar.Focus();
                return;
            }

            decimal kembalian = bayar - totalTagihan;
            string idPetugas = string.IsNullOrWhiteSpace(_idPetugasLogin) ? "PH001" : _idPetugasLogin;

            string queryInsert = @"
                INSERT INTO tbreservasi
                    (id_reservasi, id_pelanggan, no_kamar, id_petugas, checkin, checkout, total_harga, bayar, kembalian, status)
                VALUES
                    (@id_reservasi, @id_pelanggan, @no_kamar, @id_petugas, @checkin, @checkout, @total_harga, @bayar, @kembalian, 'Aktif')";

            try
            {
                using (var conn = Koneksi.GetConn())
                {
                    conn.Open();
                    using (var trx = conn.BeginTransaction())
                    {
                        try
                        {
                            string idBaru = GenerateIdReservasiOtomatis(conn, trx);

                            using (var cmd = new MySqlCommand(queryInsert, conn, trx))
                            {
                                cmd.Parameters.AddWithValue("@id_reservasi", idBaru);
                                cmd.Parameters.AddWithValue("@id_pelanggan", nikPelanggan);
                                cmd.Parameters.AddWithValue("@no_kamar", noKamar);
                                cmd.Parameters.AddWithValue("@id_petugas", idPetugas);
                                cmd.Parameters.AddWithValue("@checkin", dtpCheckIn.Value.Date);
                                cmd.Parameters.AddWithValue("@checkout", dtpCheckOut.Value.Date);
                                cmd.Parameters.AddWithValue("@total_harga", totalTagihan);
                                cmd.Parameters.AddWithValue("@bayar", bayar);
                                cmd.Parameters.AddWithValue("@kembalian", kembalian);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected <= 0)
                                {
                                    trx.Rollback();
                                    MessageBox.Show("Reservasi gagal disimpan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    return;
                                }
                            }

                            trx.Commit();
                            MessageBox.Show($"Reservasi tersimpan dengan ID: {idBaru}", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Gagal menyimpan reservasi: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormTambahReservasi_Load(object sender, EventArgs e)
        {
            AturKontrolAwal();
            PasangEvent();
            MuatComboPelanggan();
            MuatComboKamar();
            HitungKembalian();
        }

        private void btnBaru_Click(object sender, EventArgs e)
        {
            using (var formTambah = new FormTambahPelanggan())
            {
                if (formTambah.ShowDialog() == DialogResult.OK)
                {
                    MuatComboPelanggan();
                    if (!string.IsNullOrWhiteSpace(formTambah.NikTersimpan))
                    {
                        cmbPelanggan.SelectedValue = formTambah.NikTersimpan;
                    }
                }
            }
        }

        private string GenerateIdReservasiOtomatis(MySqlConnection conn, MySqlTransaction trx)
        {
            string query = @"
                SELECT id_reservasi
                FROM tbreservasi
                WHERE id_reservasi LIKE 'RES%'
                ORDER BY CAST(SUBSTRING(id_reservasi, 4) AS UNSIGNED) DESC
                LIMIT 1";

            using (var cmd = new MySqlCommand(query, conn, trx))
            {
                object result = cmd.ExecuteScalar();
                int nomorBerikutnya = 1;

                if (result != null && result != DBNull.Value)
                {
                    string idTerakhir = result.ToString().Trim();
                    if (idTerakhir.Length > 3 && int.TryParse(idTerakhir.Substring(3), out int angka))
                    {
                        nomorBerikutnya = angka + 1;
                    }
                }

                return "RES" + nomorBerikutnya.ToString("D3");
            }
        }
    }
}
