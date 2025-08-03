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

namespace bil203FinalOdevi
{
    public partial class sorgu3 : Form
    {
        public sorgu3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string inpput = maskedTextBox1.Text;
            int userInput = int.Parse(inpput);
            NpgsqlConnection connection = new NpgsqlConnection("Server=localhost;Port=5432;Database=postgres;User Id=postgres;Password=1234");

                string sqlQuery = "SELECT Oyuncular.gercek_adi,COUNT(Filmler.film_id) AS film_sayisi\r\n" +
                "FROM Oyuncular\r\n" +
                "JOIN FilmOyunculari ON Oyuncular.oyuncu_id = FilmOyunculari.oyuncu_id\r\n" +
                "JOIN Filmler ON FilmOyunculari.film_id = Filmler.film_id\r\n" +
                "JOIN FilmYonetmenleri ON Filmler.film_id = FilmYonetmenleri.film_id\r\n" +
                "WHERE FilmYonetmenleri.yonetmen_id = @UserInput\r\n" +
                "GROUP BY Oyuncular.gercek_adi;\r\n";

                using (NpgsqlCommand command = new NpgsqlCommand(sqlQuery, connection))
                {
                    try
                    {
                        command.Parameters.AddWithValue("@UserInput", NpgsqlTypes.NpgsqlDbType.Integer, userInput);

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
