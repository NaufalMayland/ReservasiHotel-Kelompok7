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
    public partial class FormDataPetugasAdmin : Form
    {
        private DataTable _dtPetugas;

        public FormDataPetugasAdmin()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();

            this.Load += FormDataPetugasAdmin_Load;
            txtCari.TextChanged += txtCari_TextChanged;
        }

        private void btnFormDataReservasi_Click(object sender, EventArgs e)
        {
            new FormDataReservasiAdmin().Show();
            this.Hide();
        }

        private void btnFormDataPetugas_Click(object sender, EventArgs e)
        {

        }

        private void btnFormDataKamar_Click(object sender, EventArgs e)
        {
            new FormDataKamarAdmin().Show();
            this.Hide();
        }

        private void FormDataPetugasAdmin_Load(object sender, EventArgs e)
        {
            ListDataPetugas();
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

        private void ListDataPetugas()
        {
            try
            {
                using (var conn = Koneksi.GetConn())
                using (var da = new MySqlDataAdapter(
                    "SELECT id_petugas AS 'ID', nama AS 'Nama', jenis_kelamin AS 'Jenis Kelamin', no_telepon AS 'Telepon', role AS 'Role' FROM tbpetugas ORDER BY id_petugas ASC",
                    conn))
                {
                    _dtPetugas = new DataTable();
                    da.Fill(_dtPetugas);

                    dgvPetugas.DataSource = null;
                    dgvPetugas.DataSource = _dtPetugas.DefaultView;
                    dgvPetugas.RowHeadersVisible = false;
                    dgvPetugas.AllowUserToAddRows = false;
                    dgvPetugas.ReadOnly = true;
                    dgvPetugas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvPetugas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    TerapkanFilterPetugas();
                    AturStatusTombolAksiPetugas();
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error MySQL saat memuat petugas: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            TerapkanFilterPetugas();
        }

        private void TerapkanFilterPetugas()
        {
            if (_dtPetugas == null) return;

            string raw = txtCari.Text.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                _dtPetugas.DefaultView.RowFilter = string.Empty;
                AturStatusTombolAksiPetugas();
                return;
            }

            string escaped = EscapeLikeValue(raw);

            var parts = new List<string>();
            foreach (DataColumn col in _dtPetugas.Columns)
            {
                string colName = col.ColumnName;
                if (col.DataType == typeof(string))
                    parts.Add($"[{colName}] LIKE '%{escaped}%'");
                else
                    parts.Add($"Convert([{colName}], 'System.String') LIKE '%{escaped}%'");
            }

            _dtPetugas.DefaultView.RowFilter = string.Join(" OR ", parts);
            AturStatusTombolAksiPetugas();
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

        private void btnTambahDataPetugas_Click(object sender, EventArgs e)
        {
            using (FormTambahPetugas formTambah = new FormTambahPetugas())
            {
                if (formTambah.ShowDialog() == DialogResult.OK)
                {
                    ListDataPetugas();
                }
            }
        }

        private void dgvPetugas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private string AmbilIdPetugasTerpilih()
        {
            if (dgvPetugas.CurrentRow == null || dgvPetugas.CurrentRow.IsNewRow)
                return null;

            if (dgvPetugas.Columns.Contains("ID"))
                return dgvPetugas.CurrentRow.Cells["ID"].Value?.ToString();

            if (dgvPetugas.Columns.Contains("ID Petugas"))
                return dgvPetugas.CurrentRow.Cells["ID Petugas"].Value?.ToString();

            if (dgvPetugas.Columns.Contains("id_petugas"))
                return dgvPetugas.CurrentRow.Cells["id_petugas"].Value?.ToString();

            return dgvPetugas.CurrentRow.Cells[0].Value?.ToString();
        }

        private void AturStatusTombolAksiPetugas()
        {
            bool adaBaris = !string.IsNullOrWhiteSpace(AmbilIdPetugasTerpilih());
            btnEdit.Enabled = adaBaris;
        }

        private void dgvPetugas_SelectionChanged(object sender, EventArgs e)
        {
            AturStatusTombolAksiPetugas();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            string idPetugas = AmbilIdPetugasTerpilih();
            if (string.IsNullOrWhiteSpace(idPetugas))
            {
                MessageBox.Show("Pilih data petugas yang ingin dihapus terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(Session.IdPetugas) &&
                string.Equals(idPetugas.Trim(), Session.IdPetugas.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Akun yang sedang login tidak bisa dihapus.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                $"Yakin ingin menghapus petugas dengan ID {idPetugas}?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (konfirmasi != DialogResult.Yes)
                return;

            const string query = "DELETE FROM tbpetugas WHERE id_petugas = @id_petugas";

            try
            {
                using (var conn = Koneksi.GetConn())
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_petugas", idPetugas);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Data petugas berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ListDataPetugas();
                        AturStatusTombolAksiPetugas();
                    }
                    else
                    {
                        MessageBox.Show("Data petugas tidak ditemukan atau sudah terhapus.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ListDataPetugas();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show(
                    "Petugas tidak bisa dihapus karena sudah tercatat pada data reservasi.",
                    "Gagal Hapus",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Gagal menghapus data petugas: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            string idPetugas = AmbilIdPetugasTerpilih();
            if (string.IsNullOrWhiteSpace(idPetugas))
            {
                MessageBox.Show("Pilih data petugas yang ingin diedit terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var formEdit = new FormEditPetugas(idPetugas))
            {
                if (formEdit.ShowDialog() == DialogResult.OK)
                {
                    ListDataPetugas();
                }
            }
        }

        private void dgvPetugas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdit_Click(sender, EventArgs.Empty);
            }
        }
    }
}