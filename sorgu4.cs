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
    public partial class sorgu4 : Form
    {
        public sorgu4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            NpgsqlConnection connection = new NpgsqlConnection("Server=localhost;Port=5432;Database=postgres;User Id=postgres;Password=1234");

            string sqlQuery = "SELECT Oyuncular.gercek_adi, COUNT(Filmler.film_id) AS film_sayisi\r\n" +
                "FROM Oyuncular\r\n" +
                "JOIN FilmOyunculari AS fo1 ON Oyuncular.oyuncu_id = fo1.oyuncu_id\r\n" +
                "JOIN FilmOyunculari AS fo2 ON fo1.film_id = fo2.film_id AND fo1.oyuncu_id < fo2.oyuncu_id\r\n" +
                "JOIN Filmler ON fo1.film_id = Filmler.film_id\r\n" +
                "GROUP BY Oyuncular.gercek_adi\r\n" +
                "ORDER BY film_sayisi DESC;\r\n";
            
            using (NpgsqlCommand command = new NpgsqlCommand(sqlQuery, connection))
            {
                try
                {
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
