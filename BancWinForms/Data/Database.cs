using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BancoWinForms.Data;

namespace BancoWinForms.Data
{
    public class Database
    {
        private string connectionString =
            "server=localhost;user=root;password=root;database=Banco_DB";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public void TestConnection()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    MessageBox.Show("Conexão bem sucedida!");
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar: " + ex.Message);
            }
        }
    }
}
