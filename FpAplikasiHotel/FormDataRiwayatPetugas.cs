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
    public partial class FormDataRiwayatPetugas : Form
    {
        private DataTable _dtRiwayat;

        public FormDataRiwayatPetugas()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();

            this.Load += FormDataRiwayatPetugas_Load;
            txtCari.TextChanged += txtCari_TextChanged;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormDataRiwayatPetugas_Load(object sender, EventArgs e)
        {
            ListDataRiwayatReservasi();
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

        private void btnFormDataReservasi_Click(object sender, EventArgs e)
        {
            new FormDataReservasiPetugas().Show();
            this.Hide();
        }

        private void btnFormDataPelanggan_Click(object sender, EventArgs e)
        {
            new FormDataPelangganPetugAS().Show();
            this.Hide();
        }

        private void ListDataRiwayatReservasi()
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
            WHERE tbreservasi.status = 'Selesai'
            ORDER BY tbreservasi.checkout DESC, tbreservasi.id_reservasi DESC";

            try
            {
                using (var conn = Koneksi.GetConn())
                using (var da = new MySqlDataAdapter(query, conn))
                {
                    _dtRiwayat = new DataTable();
                    da.Fill(_dtRiwayat);

                    dgvRiwayat.DataSource = null;
                    dgvRiwayat.DataSource = _dtRiwayat.DefaultView;

                    TerapkanFilterRiwayat();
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
            TerapkanFilterRiwayat();
        }

        private void TerapkanFilterRiwayat()
        {
            if (_dtRiwayat == null) return;

            string raw = txtCari.Text.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                _dtRiwayat.DefaultView.RowFilter = string.Empty;
                return;
            }

            string escaped = EscapeLikeValue(raw);

            var kolomTarget = new[]
            {
                "No. Reservasi",
                "Kamar",
                "Nama Pelanggan",
                "Nama Petugas"
            };

            var parts = new List<string>();
            foreach (string col in kolomTarget)
            {
                if (_dtRiwayat.Columns.Contains(col))
                {
                    parts.Add($"ISNULL(Convert([{col}], 'System.String'), '') LIKE '%{escaped}%'");
                }
            }

            if (_dtRiwayat.Columns.Contains("Check-in"))
            {
                parts.Add($"ISNULL(Convert([Check-in], 'System.String'), '') LIKE '%{escaped}%'");

                string rawTanggal = raw.Replace("-", "/");
                if (DateTime.TryParseExact(
                    rawTanggal,
                    new[] { "d/M/yyyy", "dd/MM/yyyy", "yyyy/M/d", "yyyy/MM/dd" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime tglCari))
                {
                    DateTime awalHari = tglCari.Date;
                    DateTime akhirHari = awalHari.AddDays(1);
                    parts.Add($"([Check-in] >= #{awalHari:MM/dd/yyyy}# AND [Check-in] < #{akhirHari:MM/dd/yyyy}#)");
                }
            }

            _dtRiwayat.DefaultView.RowFilter = string.Join(" OR ", parts);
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
    }
}