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
    public partial class sorgu2 : Form
    {
        public sorgu2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inpput = maskedTextBox1.Text;
            int userInput = int.Parse(inpput);
            NpgsqlConnection connection = new NpgsqlConnection("Server=localhost;Port=5432;Database=postgres;User Id=postgres;Password=1234");

            string sqlQuery = "SELECT Filmler.ad, FilmOyunculari.odul_sayisi\r\n" +
                "FROM Filmler\r\n" +
                "JOIN FilmYonetmenleri ON Filmler.film_id = FilmYonetmenleri.film_id\r\n" +
                "LEFT JOIN FilmOyunculari ON Filmler.film_id = FilmOyunculari.film_id\r\n" +
                "WHERE FilmYonetmenleri.yonetmen_id = @UserInput;\r\n";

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
