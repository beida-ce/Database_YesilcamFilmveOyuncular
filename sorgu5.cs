using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace bil203FinalOdevi
{
    public partial class sorgu5 : Form
    {
        public sorgu5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userInput = textBox1.Text;

            NpgsqlConnection connection = new NpgsqlConnection("Server=localhost;Port=5432;Database=postgres;User Id=postgres;Password=1234");

            string sqlQuery = "SELECT Filmler.ad, Filmler.rating, Yonetmenler.gercek_adi AS yonetmen_adi, Oyuncular.gercek_adi AS oyuncu_adi\r\n" +
                "FROM Filmler\r\n" +
                "JOIN FilmYonetmenleri ON Filmler.film_id = FilmYonetmenleri.film_id\r\n" +
                "JOIN Yonetmenler ON FilmYonetmenleri.yonetmen_id = Yonetmenler.yonetmen_id\r\n" +
                "JOIN FilmOyunculari ON Filmler.film_id = FilmOyunculari.film_id\r\n" +
                "JOIN Oyuncular ON FilmOyunculari.oyuncu_id = Oyuncular.oyuncu_id\r\n" +
                "WHERE Filmler.tur = @UserInput \r\n" +
                "ORDER BY Filmler.rating DESC\r\n" +
                "LIMIT 10;\r\n";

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
                    MessageBox.Show("Sorgu hatası: " + ex.ToString());
                }
                finally
                {
                    connection.Close();
                }
            }
        }
    }
}