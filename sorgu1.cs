using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bil203FinalOdevi
{
    public partial class sorgu1 : Form
    {
        public sorgu1()
        {
            InitializeComponent();
        }

        private void sorgu1_Load(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userInput = textBox1.Text;
            NpgsqlConnection connection = new NpgsqlConnection("Server=localhost;Port=5432;Database=postgres;User Id=postgres;Password=1234");

            string sqlQuery = "SELECT Filmler.ad\r\n" +
                "FROM Filmler\r\n" +
                "JOIN FilmOyunculari ON Filmler.film_id = FilmOyunculari.film_id\r\n" +
                "JOIN Oyuncular ON FilmOyunculari.oyuncu_id = Oyuncular.oyuncu_id\r\n" +
                "WHERE Oyuncular.gercek_adi = @UserInput;";

            using (NpgsqlCommand command = new NpgsqlCommand(sqlQuery, connection))
            {
                try
                {
                    command.Parameters.AddWithValue("@UserInput", NpgsqlTypes.NpgsqlDbType.Text, userInput);

                    connection.Open();

                    NpgsqlDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        DataTable dataTable = new DataTable();
                        dataTable.Load(dataReader);
                        dataGridView1.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Sorgu hatası: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }
        }
    }
}
    
