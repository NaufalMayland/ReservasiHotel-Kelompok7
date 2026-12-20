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
    public partial class FormDataReservasiAdmin : Form
    {
        private DataTable _dtReservasi;

        public FormDataReservasiAdmin()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();

            this.Load += FormDataReservasiAdmin_Load;
            txtCari.TextChanged += txtCari_TextChanged;
        }

        private void btnFormDataReservasi_Click(object sender, EventArgs e)
        {

        }

        private void btnFormDataPetugas_Click(object sender, EventArgs e)
        {
            new FormDataPetugasAdmin().Show();
            this.Hide();
        }

        private void btnFormDataKamar_Click(object sender, EventArgs e)
        {
            new FormDataKamarAdmin().Show();
            this.Hide();
        }

        private void FormDataReservasiAdmin_Load(object sender, EventArgs e)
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
                MessageBox.Show("Error MySQL saat memuat riwayat reservasi: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            var kolomTarget = new[]
            {
                "No. Reservasi",
                "Kamar",
                "Nama Pelanggan",
                "Nama Petugas",
                "Status"
            };

            var parts = new List<string>();
            foreach (string col in kolomTarget)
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
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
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

        private void dgvReservasi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}