using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace FpAplikasiHotel
{
    public partial class FormEditReservasi : Form
    {
        private readonly string _idReservasi;
        private int _noKamarAsli;
        private DateTime _checkinAsli;
        private DateTime _checkoutAsli;
        private decimal _bayarSebelumnya;
        private bool _isLoading = false;
        private decimal _kembalianAwal = 0m;
        private decimal _totalHargaAwal;
        private decimal _kekuranganSaatIni = 0m;

        public FormEditReservasi(string idReservasi)
        {
            InitializeComponent();
            _idReservasi = idReservasi;

            this.Load += FormEditReservasi_Load;
            cmbNomorKamar.SelectedIndexChanged += cmbNomorKamar_SelectedIndexChanged;
            dtpCheckOut.ValueChanged += dtpCheckOut_ValueChanged;
            txtBayar.TextChanged += txtBayar_TextChanged;
        }

        private void FormEditReservasi_Load(object sender, EventArgs e)
        {
            _isLoading = true;

            cmbPelanggan.Enabled = false;
            txtPetugas.ReadOnly = true;
            dtpCheckIn.Enabled = false;

            txtTotalHarga.ReadOnly = true;
            txtKembalian.ReadOnly = true;

            btnBatal.DialogResult = DialogResult.Cancel;

            LoadPelanggan();
            LoadKamar();
            LoadDataReservasi();

            _isLoading = false;
            HitungUlangPembayaran();
        }

        private void LoadPelanggan()
        {
            const string q = "SELECT nik, nama_lengkap FROM tbpelanggan ORDER BY nama_lengkap ASC";
            using (var conn = Koneksi.GetConn())
            using (var da = new MySqlDataAdapter(q, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbPelanggan.DisplayMember = "nama_lengkap";
                cmbPelanggan.ValueMember = "nik";
                cmbPelanggan.DataSource = dt;
            }
        }

        private void LoadKamar()
        {
            const string q = "SELECT no_kamar, harga FROM tbkamar ORDER BY no_kamar ASC";
            using (var conn = Koneksi.GetConn())
            using (var da = new MySqlDataAdapter(q, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbNomorKamar.DisplayMember = "no_kamar";
                cmbNomorKamar.ValueMember = "no_kamar";
                cmbNomorKamar.DataSource = dt;
            }
        }

        private void LoadDataReservasi()
        {
            const string q = @"
        SELECT tbreservasi.id_pelanggan,
               tbreservasi.no_kamar,
               tbreservasi.checkin,
               tbreservasi.checkout,
               tbreservasi.total_harga,
               tbreservasi.bayar,
               tbreservasi.kembalian,
               tbreservasi.status,
               tbpetugas.nama AS nama_petugas
        FROM tbreservasi
        LEFT JOIN tbpetugas ON tbreservasi.id_petugas = tbpetugas.id_petugas
        WHERE tbreservasi.id_reservasi = @id
        LIMIT 1";

            try
            {
                using (var conn = Koneksi.GetConn())
                using (var cmd = new MySqlCommand(q, conn))
                {
                    cmd.Parameters.Add("@id", MySqlDbType.VarChar).Value = _idReservasi;
                    conn.Open();

                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read())
                        {
                            MessageBox.Show("Data reservasi tidak ditemukan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DialogResult = DialogResult.Cancel;
                            Close();
                            return;
                        }

                        if (!string.Equals(r["status"]?.ToString(), "Aktif", StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show("Hanya reservasi berstatus Aktif yang bisa diedit.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            DialogResult = DialogResult.Cancel;
                            Close();
                            return;
                        }

                        cmbPelanggan.SelectedValue = r["id_pelanggan"].ToString();
                        _noKamarAsli = Convert.ToInt32(r["no_kamar"]);
                        cmbNomorKamar.SelectedValue = _noKamarAsli;

                        txtPetugas.Text = r["nama_petugas"] == DBNull.Value ? "-" : r["nama_petugas"].ToString();

                        _checkinAsli = Convert.ToDateTime(r["checkin"]).Date;
                        _checkoutAsli = Convert.ToDateTime(r["checkout"]).Date;

                        _totalHargaAwal = r["total_harga"] == DBNull.Value ? 0m : Convert.ToDecimal(r["total_harga"]);
                        decimal bayarDb = r["bayar"] == DBNull.Value ? 0m : Convert.ToDecimal(r["bayar"]);
                        decimal kembalianDb = r["kembalian"] == DBNull.Value ? 0m : Convert.ToDecimal(r["kembalian"]);

                        _kembalianAwal = kembalianDb;
                        _bayarSebelumnya = bayarDb > _totalHargaAwal
                            ? Math.Max(0m, bayarDb - kembalianDb)
                            : bayarDb;

                        dtpCheckIn.Value = _checkinAsli;
                        DateTime minCheckout = _checkinAsli.AddDays(1);
                        dtpCheckOut.MinDate = minCheckout;
                        dtpCheckOut.Value = _checkoutAsli < minCheckout ? minCheckout : _checkoutAsli;

                        txtBayar.Text = "0";
                        txtKembalian.Text = _kembalianAwal.ToString("N0");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data reservasi: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private decimal AmbilHargaKamar()
        {
            return cmbNomorKamar.SelectedItem is DataRowView row ? Convert.ToDecimal(row["harga"]) : 0m;
        }

        private bool CobaParseAngka(string text, out decimal nilai)
        {
            string bersih = (text ?? "").Replace(".", "").Replace(",", "").Trim();
            if (string.IsNullOrEmpty(bersih))
            {
                nilai = 0m;
                return true;
            }
            return decimal.TryParse(bersih, NumberStyles.Any, CultureInfo.InvariantCulture, out nilai) && nilai >= 0m;
        }

        private void HitungUlangPembayaran()
        {
            if (_isLoading) return;

            int malam = Math.Max(1, (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days);
            decimal totalBaru = malam * AmbilHargaKamar();

            txtTotalHarga.Text = totalBaru.ToString("N0");

            CobaParseAngka(txtBayar.Text, out decimal bayarTambahan);
            decimal totalBayar = _bayarSebelumnya + bayarTambahan;
            decimal selisih = totalBayar - totalBaru;

            if (selisih < 0)
            {
                _kekuranganSaatIni = Math.Abs(selisih);
                txtKembalian.Text = "0";
                lblInfoTagihan.ForeColor = System.Drawing.Color.Crimson;
                lblInfoTagihan.Text = $"(Kurang: Rp {_kekuranganSaatIni:N0})";
            }
            else
            {
                _kekuranganSaatIni = 0m;
                txtKembalian.Text = selisih.ToString("N0");
                lblInfoTagihan.ForeColor = System.Drawing.Color.SeaGreen;
                lblInfoTagihan.Text = selisih > 0
                    ? $"(Lunas, Kembali: Rp {selisih:N0})"
                    : "(Lunas / Pas)";
            }
        }

        private void cmbNomorKamar_SelectedIndexChanged(object sender, EventArgs e) => HitungUlangPembayaran();
        private void dtpCheckOut_ValueChanged(object sender, EventArgs e) => HitungUlangPembayaran();
        private void txtBayar_TextChanged(object sender, EventArgs e) => HitungUlangPembayaran();

        private bool CekKamarTersedia(MySqlConnection conn, int noKamar, DateTime checkin, DateTime checkout)
        {
            const string q = @"
                SELECT COUNT(*)
                FROM tbreservasi
                WHERE no_kamar = @no_kamar
                  AND id_reservasi <> @id
                  AND status = 'Aktif'
                  AND (@checkin < checkout AND @checkout > checkin)";

            using (var cmd = new MySqlCommand(q, conn))
            {
                cmd.Parameters.Add("@no_kamar", MySqlDbType.Int32).Value = noKamar;
                cmd.Parameters.Add("@id", MySqlDbType.VarChar).Value = _idReservasi;
                cmd.Parameters.Add("@checkin", MySqlDbType.Date).Value = checkin.Date;
                cmd.Parameters.Add("@checkout", MySqlDbType.Date).Value = checkout.Date;
                return Convert.ToInt32(cmd.ExecuteScalar()) == 0;
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (cmbNomorKamar.SelectedValue == null)
            {
                MessageBox.Show("Pilih nomor kamar terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime checkin = dtpCheckIn.Value.Date;
            DateTime checkoutBaru = dtpCheckOut.Value.Date;
            if (checkoutBaru <= checkin)
            {
                MessageBox.Show("Tanggal check-out harus lebih besar dari check-in.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!CobaParseAngka(txtBayar.Text, out decimal bayarTambahan))
            {
                MessageBox.Show("Nominal bayar tidak valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int noKamarBaru = Convert.ToInt32(cmbNomorKamar.SelectedValue);
            int malam = (checkoutBaru - checkin).Days;
            decimal totalBaru = malam * AmbilHargaKamar();
            decimal bayarTotalBaru = _bayarSebelumnya + bayarTambahan;

            if (bayarTotalBaru < totalBaru)
            {
                decimal kurang = totalBaru - bayarTotalBaru;
                MessageBox.Show($"Pembayaran masih kurang Rp {kurang:N0}.", "Validasi Pembayaran", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal kembalianBaru = Math.Max(0m, bayarTotalBaru - totalBaru);
            decimal bayarSimpan = kembalianBaru > 0m ? bayarTotalBaru : totalBaru;

            try
            {
                using (var conn = Koneksi.GetConn())
                {
                    conn.Open();

                    if (!CekKamarTersedia(conn, noKamarBaru, checkin, checkoutBaru))
                    {
                        MessageBox.Show($"Kamar {noKamarBaru} bentrok dengan reservasi aktif lain.", "Jadwal Bentrok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    const string qUpdate = @"
                        UPDATE tbreservasi
                        SET no_kamar = @no_kamar,
                            checkout = @checkout,
                            total_harga = @total_harga,
                            bayar = @bayar,
                            kembalian = @kembalian
                        WHERE id_reservasi = @id
                          AND status = 'Aktif'";

                    using (var cmd = new MySqlCommand(qUpdate, conn))
                    {
                        cmd.Parameters.Add("@no_kamar", MySqlDbType.Int32).Value = noKamarBaru;
                        cmd.Parameters.Add("@checkout", MySqlDbType.Date).Value = checkoutBaru;
                        cmd.Parameters.Add("@total_harga", MySqlDbType.Decimal).Value = totalBaru;
                        cmd.Parameters.Add("@bayar", MySqlDbType.Decimal).Value = bayarSimpan;
                        cmd.Parameters.Add("@kembalian", MySqlDbType.Decimal).Value = kembalianBaru;
                        cmd.Parameters.Add("@id", MySqlDbType.VarChar).Value = _idReservasi;

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Reservasi berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DialogResult = DialogResult.OK;
                            Close();
                        }
                        else
                        {
                            MessageBox.Show("Reservasi tidak dapat diperbarui (status mungkin sudah tidak Aktif).", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memperbarui reservasi: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormEditReservasi_Load_1(object sender, EventArgs e)
        {

        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}