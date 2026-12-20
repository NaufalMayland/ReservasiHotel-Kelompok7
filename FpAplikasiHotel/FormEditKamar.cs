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
    public partial class FormEditKamar : Form
    {
        private readonly int _noKamar;

        public FormEditKamar(int noKamar)
        {
            InitializeComponent();
            _noKamar = noKamar;
        }

        private void FormEditKamar_Load(object sender, EventArgs e)
        {
            nudNomorKamar.Enabled = false;

            nudHarga.Maximum = Math.Max(nudHarga.Maximum, 100000000m);
            nudJumlahKasur.Maximum = Math.Max(nudJumlahKasur.Maximum, 100m);
            nudNomorKamar.Maximum = Math.Max(nudNomorKamar.Maximum, 999999m);

            LoadDataKamar();
        }

        private void SetNumericValueAman(NumericUpDown nud, decimal value)
        {
            if (value < nud.Minimum)
                nud.Minimum = value;
            if (value > nud.Maximum)
                nud.Maximum = value;

            nud.Value = value;
        }

        private void LoadDataKamar()
        {
            const string query = @"
                SELECT no_kamar, jumlah_kasur, harga
                FROM tbkamar
                WHERE no_kamar = @no_kamar
                LIMIT 1";

            try
            {
                using (var conn = Koneksi.GetConn())
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@no_kamar", MySqlDbType.Int32).Value = _noKamar;
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int noKamar = Convert.ToInt32(reader["no_kamar"]);
                            int jumlahKasur = Convert.ToInt32(reader["jumlah_kasur"]);
                            decimal harga = Convert.ToDecimal(reader["harga"]);

                            SetNumericValueAman(nudNomorKamar, noKamar);
                            SetNumericValueAman(nudJumlahKasur, jumlahKasur);
                            SetNumericValueAman(nudHarga, harga);
                        }
                        else
                        {
                            MessageBox.Show("Data kamar tidak ditemukan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DialogResult = DialogResult.Cancel;
                            Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data kamar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            int jumlahKasur = Convert.ToInt32(nudJumlahKasur.Value);
            decimal harga = nudHarga.Value;

            if (jumlahKasur <= 0)
            {
                MessageBox.Show("Jumlah kasur harus lebih dari 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudJumlahKasur.Focus();
                return;
            }

            if (harga <= 0)
            {
                MessageBox.Show("Harga kamar harus lebih dari 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudHarga.Focus();
                return;
            }

            const string query = @"
                UPDATE tbkamar
                SET jumlah_kasur = @jumlah_kasur,
                    harga = @harga
                WHERE no_kamar = @no_kamar";

            try
            {
                using (var conn = Koneksi.GetConn())
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@no_kamar", MySqlDbType.Int32).Value = _noKamar;
                    cmd.Parameters.Add("@jumlah_kasur", MySqlDbType.Int32).Value = jumlahKasur;
                    cmd.Parameters.Add("@harga", MySqlDbType.Decimal).Value = harga;

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Data kamar berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Gagal memperbarui data kamar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
