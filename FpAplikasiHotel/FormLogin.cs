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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string idPetugas = txtIdPetugas.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(idPetugas))
            {
                MessageBox.Show("ID Petugas harus diisi");
                txtIdPetugas.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Password harus diisi");
                txtPassword.Focus();
                return;
            }

            try
            {
                using (MySqlConnection conn = Koneksi.GetConn())
                {
                    conn.Open();

                    string query = @"
                        SELECT id_petugas, nama, role
                        FROM tbpetugas
                        WHERE id_petugas = @id_petugas AND password = @password
                        LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@id_petugas", MySqlDbType.VarChar).Value = idPetugas;
                        cmd.Parameters.Add("@password", MySqlDbType.VarChar).Value = password;

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("ID Petugas atau password salah.");
                                return;
                            }

                            Session.IdPetugas = reader["id_petugas"].ToString();
                            Session.NamaPetugas = reader["nama"].ToString();
                            Session.Role = reader["role"].ToString();
                        }
                    }

                    string role = (Session.Role ?? string.Empty).ToLower();

                    if (role == "admin")
                    {
                        new FormDataReservasiAdmin().Show();
                        this.Hide();
                    }
                    else if (role == "petugas")
                    {
                        new FormDataReservasiPetugas().Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Role tidak dikenali.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal terhubung ke database: " + ex.Message);
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
        }
    }
}