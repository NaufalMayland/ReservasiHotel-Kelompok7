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
    public partial class FormDataReservasiPetugas : Form
    {
        private DataTable _dtReservasi;

        public FormDataReservasiPetugas()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();

            this.Load += FormDataReservasiPetugas_Load;
            txtCari.TextChanged += txtCari_TextChanged;
        }

        private void FormDataReservasiPetugas_Load(object sender, EventArgs e)
        {
            ListDataReservasi();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult konfirmasi = MessageBox.Show("Yakin ingin logout?", "Logout",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (konfirmasi == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void btnFormDataRiwayat_Click(object sender, EventArgs e)
        {
            new FormDataRiwayatPetugas().Show();
            this.Hide();
        }

        private void btnFormDataPelanggan_Click(object sender, EventArgs e)
        {
            new FormDataPelangganPetugAS().Show();
            this.Hide();
        }

        private void ListDataReservasi()
        {
            string query = @"
            SELECT
                tbreservasi.id_reservasi AS 'No. Reservasi',
                tbreservasi.no_kamar AS 'Kamar',
                tbpelanggan.nama_lengkap AS 'Nama Pelanggan',
                tbpetugas.nama AS 'Nama Petugas',
                tbreservasi.checkin AS 'Check-in',
                tbreservasi.checkout AS 'Check-out',
                tbreservasi.bayar AS 'Bayar',
                tbreservasi.kembalian AS 'Kembalian',
                tbreservasi.status AS 'Status'
            FROM tbreservasi
            LEFT JOIN tbpelanggan ON tbreservasi.id_pelanggan = tbpelanggan.nik
            LEFT JOIN tbpetugas ON tbreservasi.id_petugas = tbpetugas.id_petugas
            WHERE tbreservasi.status = 'Aktif'
            ORDER BY tbreservasi.id_reservasi DESC";

            try
            {
                using (var conn = Koneksi.GetConn())
                using (var da = new MySqlDataAdapter(query, conn))
                {
                    _dtReservasi = new DataTable();
                    da.Fill(_dtReservasi);

                    dgvReservasi.DataSource = null;
                    dgvReservasi.DataSource = _dtReservasi.DefaultView;

                    TerapkanFilterReservasi();
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error MySQL saat memuat reservasi: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            TerapkanFilterReservasi();
        }

        private void TerapkanFilterReservasi()
        {
            if (_dtReservasi == null) return;

            string raw = txtCari.Text.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                _dtReservasi.DefaultView.RowFilter = string.Empty;
                return;
            }

            string escaped = EscapeLikeValue(raw);

            var kolomTeks = new[]
            {
                "No. Reservasi",
                "Kamar",
                "Nama Pelanggan",
                "Nama Petugas"
            };

            var parts = new List<string>();
            foreach (string col in kolomTeks)
            {
                if (_dtReservasi.Columns.Contains(col))
                {
                    parts.Add($"ISNULL(Convert([{col}], 'System.String'), '') LIKE '%{escaped}%'");
                }
            }

            if (_dtReservasi.Columns.Contains("Check-in"))
            {
                parts.Add($"ISNULL(Convert([Check-in], 'System.String'), '') LIKE '%{escaped}%'");

                string rawTanggal = raw.Replace("-", "/");
                if (DateTime.TryParseExact(
                    rawTanggal,
                    new[] { "d/M/yyyy", "dd/MM/yyyy", "yyyy/M/d", "yyyy/MM/dd" },
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime tglCari))
                {
                    DateTime awalHari = tglCari.Date;
                    DateTime akhirHari = awalHari.AddDays(1);
                    parts.Add($"([Check-in] >= #{awalHari:MM/dd/yyyy}# AND [Check-in] < #{akhirHari:MM/dd/yyyy}#)");
                }
            }

            _dtReservasi.DefaultView.RowFilter = string.Join(" OR ", parts);
        }

        private static string EscapeLikeValue(string value)
        {
            var sb = new StringBuilder(value.Length);
            foreach (char c in value)
            {
                switch (c)
                {
                    case '\'':
                        sb.Append("''");
                        break;
                    case '[':
                    case ']':
                    case '*':
                    case '%':
                        sb.Append('[').Append(c).Append(']');
                        break;
                    default:
                        sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }

        private void btnTambahDataReservasi_Click(object sender, EventArgs e)
        {
            using (var formTambah = new FormTambahReservasi(Session.IdPetugas, Session.NamaPetugas))
            {
                if (formTambah.ShowDialog() == DialogResult.OK)
                {
                    ListDataReservasi();
                }
            }
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (dgvReservasi.CurrentRow == null || dgvReservasi.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Pilih data reservasi yang ingin di-check-out.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string idReservasi = dgvReservasi.CurrentRow.Cells["No. Reservasi"].Value?.ToString();
            string statusSaatIni = dgvReservasi.CurrentRow.Cells["Status"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(idReservasi))
                return;

            if (string.Equals(statusSaatIni, "Selesai", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Reservasi ini sudah berstatus Selesai.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime hariIni = DateTime.Today;

            try
            {
                using (var conn = Koneksi.GetConn())
                {
                    conn.Open();

                    DateTime checkinDb;
                    DateTime checkoutDb;

                    const string qAmbil = "SELECT checkin, checkout FROM tbreservasi WHERE id_reservasi = @id LIMIT 1";
                    using (var cmdAmbil = new MySqlCommand(qAmbil, conn))
                    {
                        cmdAmbil.Parameters.AddWithValue("@id", idReservasi);
                        using (var reader = cmdAmbil.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Data reservasi tidak ditemukan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ListDataReservasi();
                                return;
                            }

                            checkinDb = Convert.ToDateTime(reader["checkin"]).Date;
                            checkoutDb = Convert.ToDateTime(reader["checkout"]).Date;
                        }
                    }

                    DateTime checkoutAktual = hariIni < checkinDb ? checkinDb : hariIni;

                    string pesanKonfirmasi = checkoutAktual < checkoutDb
                        ? $"Jadwal check-out masih {(checkoutDb - checkoutAktual).Days} hari lagi ({checkoutDb:dd/MM/yyyy}).\nTetap proses check-out lebih awal hari ini?"
                        : $"Proses check-out untuk reservasi {idReservasi} hari ini?";

                    var konfirmasi = MessageBox.Show(pesanKonfirmasi, "Konfirmasi Check-out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (konfirmasi != DialogResult.Yes)
                        return;

                    using (var trx = conn.BeginTransaction())
                    {
                        try
                        {
                            const string qUpdate = @"
                        UPDATE tbreservasi
                        SET status = 'Selesai',
                            checkout = @checkout
                        WHERE id_reservasi = @id
                          AND status <> 'Selesai'";

                            using (var cmdUpdate = new MySqlCommand(qUpdate, conn, trx))
                            {
                                cmdUpdate.Parameters.AddWithValue("@checkout", checkoutAktual);
                                cmdUpdate.Parameters.AddWithValue("@id", idReservasi);
                                cmdUpdate.ExecuteNonQuery();
                            }

                            trx.Commit();
                        }
                        catch
                        {
                            trx.Rollback();
                            throw;
                        }
                    }

                    MessageBox.Show("Check-out berhasil diproses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ListDataReservasi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memproses check-out: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvReservasi.CurrentRow == null || dgvReservasi.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Pilih data reservasi yang ingin diedit terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string idReservasi = dgvReservasi.CurrentRow.Cells["No. Reservasi"].Value?.ToString();
            string status = dgvReservasi.CurrentRow.Cells["Status"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(idReservasi))
                return;

            if (!string.Equals(status, "Aktif", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Hanya reservasi berstatus Aktif yang bisa diedit.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var formEdit = new FormEditReservasi(idReservasi))
            {
                if (formEdit.ShowDialog() == DialogResult.OK)
                {
                    ListDataReservasi();
                }
            }
        }
    }
}