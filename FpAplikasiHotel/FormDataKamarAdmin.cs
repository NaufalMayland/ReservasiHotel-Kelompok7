using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace FpAplikasiHotel
{
    public partial class FormDataKamarAdmin : Form
    {
        private DataTable _dtKamar;

        public FormDataKamarAdmin()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();

            this.Load += FormDataKamarAdmin_Load;
            txtCari.TextChanged += txtCari_TextChanged;
        }

        private void btnFormDataReservasi_Click(object sender, EventArgs e)
        {
            new FormDataReservasiAdmin().Show();
            this.Hide();
        }

        private void btnFormDataPetugas_Click(object sender, EventArgs e)
        {
            new FormDataPetugasAdmin().Show();
            this.Hide();
        }

        private void btnFormDataKamar_Click(object sender, EventArgs e)
        {

        }

        private void FormDataKamarAdmin_Load(object sender, EventArgs e)
        {
            ListDataKamar();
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

        private void ListDataKamar()
        {
            try
            {
                using (var conn = Koneksi.GetConn())
                using (var da = new MySqlDataAdapter(
                    "SELECT no_kamar AS 'No. Kamar', jumlah_kasur AS 'Jumlah Kasur', harga AS 'Harga' FROM tbkamar ORDER BY no_kamar ASC",
                    conn))
                {
                    _dtKamar = new DataTable();
                    da.Fill(_dtKamar);

                    dgvKamar.DataSource = null;
                    dgvKamar.DataSource = _dtKamar.DefaultView;
                    dgvKamar.RowHeadersVisible = false;
                    dgvKamar.AllowUserToAddRows = false;
                    dgvKamar.ReadOnly = true;
                    dgvKamar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvKamar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    TerapkanFilterKamar();
                    AturStatusTombolAksi();
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error MySQL saat memuat kamar: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTambahData_Click(object sender, EventArgs e)
        {
            using (FormTambahKamar formTambah = new FormTambahKamar())
            {
                if (formTambah.ShowDialog() == DialogResult.OK)
                {
                    ListDataKamar();
                }
            }
        }

        private string AmbilNoKamarTerpilih()
        {
            if (dgvKamar.CurrentRow == null || dgvKamar.CurrentRow.IsNewRow)
                return null;

            if (dgvKamar.Columns.Contains("No. Kamar"))
                return dgvKamar.CurrentRow.Cells["No. Kamar"].Value?.ToString();

            return dgvKamar.CurrentRow.Cells[0].Value?.ToString();
        }

        private void AturStatusTombolAksi()
        {
            bool adaBaris = !string.IsNullOrWhiteSpace(AmbilNoKamarTerpilih());
            btnEdit.Enabled = adaBaris;
            btnHapus.Enabled = adaBaris;
        }

        private void dgvKamar_SelectionChanged(object sender, EventArgs e)
        {
            AturStatusTombolAksi();
        }

        private void dgvKamar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            string noKamar = AmbilNoKamarTerpilih();
            if (string.IsNullOrWhiteSpace(noKamar))
            {
                MessageBox.Show("Pilih data kamar yang ingin dihapus terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                $"Yakin ingin menghapus Kamar {noKamar}?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (konfirmasi != DialogResult.Yes)
                return;

            const string query = "DELETE FROM tbkamar WHERE no_kamar = @no_kamar";

            try
            {
                using (var conn = Koneksi.GetConn())
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@no_kamar", noKamar);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Kamar {noKamar} berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ListDataKamar();
                    }
                    else
                    {
                        MessageBox.Show("Data kamar tidak ditemukan atau sudah terhapus.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ListDataKamar();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show(
                    "Kamar tidak bisa dihapus karena sudah tercatat pada data reservasi.",
                    "Gagal Hapus",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Gagal menghapus data kamar: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            string noKamarText = AmbilNoKamarTerpilih();
            if (!int.TryParse(noKamarText, out int noKamar))
            {
                MessageBox.Show("Pilih data kamar yang ingin diedit terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var formEdit = new FormEditKamar(noKamar))
            {
                if (formEdit.ShowDialog() == DialogResult.OK)
                {
                    ListDataKamar();
                }
            }
        }

        private void TerapkanFilterKamar()
        {
            if (_dtKamar == null) return;

            string raw = txtCari.Text.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                _dtKamar.DefaultView.RowFilter = string.Empty;
                AturStatusTombolAksi();
                return;
            }

            string escaped = EscapeLikeValue(raw);
            _dtKamar.DefaultView.RowFilter = $"Convert([No. Kamar], 'System.String') LIKE '%{escaped}%'";
            AturStatusTombolAksi();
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

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            TerapkanFilterKamar();
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            TerapkanFilterKamar();
        }
    }
}