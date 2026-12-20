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
    public partial class FormTambahKamar : Form
    {
        public FormTambahKamar()
        {
            InitializeComponent();
            AturNumericUpDown();
        }

        private void AturNumericUpDown()
        {
            nudNomorKamar.Minimum = 1;
            nudNomorKamar.Maximum = 9999;
            nudNomorKamar.DecimalPlaces = 0;

            nudJumlahKasur.Minimum = 1;
            nudJumlahKasur.Maximum = 20;
            nudJumlahKasur.DecimalPlaces = 0;

            nudHarga.Minimum = 0;
            nudHarga.Maximum = 100000000;
            nudHarga.DecimalPlaces = 0;
            nudHarga.Increment = 50000;
            nudHarga.ThousandsSeparator = true;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            int noKamar = Convert.ToInt32(nudNomorKamar.Value);
            int jumlahKasur = Convert.ToInt32(nudJumlahKasur.Value);
            decimal harga = nudHarga.Value;

            if (noKamar <= 0)
            {
                MessageBox.Show("Nomor kamar harus lebih dari 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudNomorKamar.Focus();
                return;
            }

            if (jumlahKasur <= 0)
            {
                MessageBox.Show("Jumlah kasur minimal 1.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudJumlahKasur.Focus();
                return;
            }

            if (harga <= 0)
            {
                MessageBox.Show("Harga kamar harus lebih dari 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudHarga.Focus();
                return;
            }

            string query = @"
                INSERT INTO tbkamar (no_kamar, jumlah_kasur, harga)
                VALUES (@no_kamar, @jumlah_kasur, @harga)";

            try
            {
                using (MySqlConnection conn = Koneksi.GetConn())
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@no_kamar", noKamar);
                    cmd.Parameters.AddWithValue("@jumlah_kasur", jumlahKasur);
                    cmd.Parameters.AddWithValue("@harga", harga);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Data kamar berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show($"Nomor kamar {noKamar} sudah terdaftar.", "Duplikat Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Gagal menyimpan data kamar: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
