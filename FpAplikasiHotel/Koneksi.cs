using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FpAplikasiHotel
{
    internal class Koneksi
    {
        private static readonly string connString = "server=localhost;port=3306;database=db_hotel;uid=root;pwd=;";

        public static MySqlConnection GetConn()
        {
            return new MySqlConnection(connString);
        }

        public static bool CekKoneksi()
        {
            try
            {
                using (MySqlConnection conn = GetConn())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi database gagal: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
