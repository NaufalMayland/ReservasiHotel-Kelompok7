using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace FpAplikasiHotel
{
    public partial class FormDataPelangganPetugAS : Form
    {
        private DataTable _dtPelanggan;

        public FormDataPelangganPetugAS()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();

            this.Load += FormDataPelangganPetugAS_Load;
            txtCari.TextChanged += txtCari_TextChanged;
        }

        private void FormDataPelangganPetugAS_Load(object sender, EventArgs e)
        {
            ListDataPelanggan();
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

        private void ListDataPelanggan()
        {
            try
            {
                using (var conn = Koneksi.GetConn())
                using (var da = new MySqlDataAdapter(
                    "SELECT nik AS 'NIK', nama_lengkap AS 'Nama', jenis_kelamin AS 'Jenis Kelamin', alamat AS 'Alamat', no_telepon AS 'Telepon', email AS 'Email' FROM tbpelanggan ORDER BY nama_lengkap ASC",
                    conn))
                {
                    _dtPelanggan = new DataTable();
                    da.Fill(_dtPelanggan);

                    dgvPelanggan.DataSource = null;
                    dgvPelanggan.DataSource = _dtPelanggan.DefaultView;
                    dgvPelanggan.RowHeadersVisible = false;
                    dgvPelanggan.AllowUserToAddRows = false;
                    dgvPelanggan.ReadOnly = true;
                    dgvPelanggan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvPelanggan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    TerapkanFilterPelanggan();
                    AturStatusTombolAksi();
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error MySQL saat memuat pelanggan: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            TerapkanFilterPelanggan();
        }

        private void TerapkanFilterPelanggan()
        {
            if (_dtPelanggan == null) return;

            string raw = txtCari.Text.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                _dtPelanggan.DefaultView.RowFilter = string.Empty;
                AturStatusTombolAksi();
                return;
            }

            string escaped = EscapeLikeValue(raw);

            var parts = new List<string>();
            foreach (DataColumn col in _dtPelanggan.Columns)
            {
                string colName = col.ColumnName;
                if (col.DataType == typeof(string))
                    parts.Add($"[{colName}] LIKE '%{escaped}%'");
                else
                    parts.Add($"Convert([{colName}], 'System.String') LIKE '%{escaped}%'");
            }

            _dtPelanggan.DefaultView.RowFilter = string.Join(" OR ", parts);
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnFormDataReservasi_Click(object sender, EventArgs e)
        {
            new FormDataReservasiPetugas().Show();
            this.Hide();
        }

        private void btnFormDataRiwayat_Click(object sender, EventArgs e)
        {
            new FormDataRiwayatPetugas().Show();
            this.Hide();
        }

        private void btnTambahDataReservasi_Click(object sender, EventArgs e)
        {
            using (FormTambahPelanggan formTambah = new FormTambahPelanggan())
            {
                if (formTambah.ShowDialog() == DialogResult.OK)
                {
                    ListDataPelanggan();
                }
            }
        }

        private string AmbilNikPelangganTerpilih()
        {
            if (dgvPelanggan.CurrentRow == null || dgvPelanggan.CurrentRow.IsNewRow)
                return null;

            if (dgvPelanggan.Columns.Contains("NIK"))
                return dgvPelanggan.CurrentRow.Cells["NIK"].Value?.ToString();

            return dgvPelanggan.CurrentRow.Cells[0].Value?.ToString();
        }

        private void AturStatusTombolAksi()
        {
            bool adaBaris = !string.IsNullOrWhiteSpace(AmbilNikPelangganTerpilih());
            btnEdit.Enabled = adaBaris;
        }

        private void dgvPelanggan_SelectionChanged(object sender, EventArgs e)
        {
            AturStatusTombolAksi();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            string nik = AmbilNikPelangganTerpilih();
            if (string.IsNullOrWhiteSpace(nik))
            {
                MessageBox.Show("Pilih data pelanggan yang ingin diedit terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var formEdit = new FormEditPelanggan(nik))
            {
                if (formEdit.ShowDialog() == DialogResult.OK)
                {
                    ListDataPelanggan();
                }
            }
        }

        private void dgvPelanggan_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdit_Click(sender, EventArgs.Empty);
            }
        }
    }
}