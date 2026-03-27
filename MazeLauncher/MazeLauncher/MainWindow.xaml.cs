|using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Data.SQLite;


namespace MazeLauncher
{
    public partial class MainWindow : Window
    {
        string connectionString = "Data Source=Scores.db";

        public MainWindow()
        {
            InitializeComponent();
            LoadScores();
            ScoreList.Items.Add("PRUEBA DIRECTA");
        }

        void LoadScores()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT PlayerName, Time, Date FROM Score ORDER BY Time ASC LIMIT 10";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string player = reader.GetString(0);
                        float time = reader.GetFloat(1);
                        string date = reader.GetString(2);

                        ScoreList.Items.Add($"{player} | {time:F2} | {date}");
                    }
                }
            }
        }


        private void PlayGame(object sender, RoutedEventArgs e)
        {
            Process.Start(@"C:\Users\Gaby\Desktop\UNICDA\2026 - 1S\Programacion I\LABERINTO\JUEGO EXE\Laberinto.exe");
        }
    }

    public class ScoreData
    {
        public string PlayerName { get; set; } = "";

        public float Time { get; set; }
    }
}
