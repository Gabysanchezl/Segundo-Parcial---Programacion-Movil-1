using System.Collections.Generic;
using System.Data;
using Mono.Data.Sqlite;
using System.Linq;
using UnityEngine;

public class DatabaseManager
{
    string connectionString;

    public DatabaseManager()
    {
        string path = Application.streamingAssetsPath + "/Scores.db";
        connectionString = "URI=file:" + path;
    }

    public void SaveScore(ScoreData score)
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText =
            "INSERT INTO Score (PlayerName, Time, Date) VALUES (@name,@time,@date)";

            command.Parameters.Add(new SqliteParameter("@name", score.PlayerName));
            command.Parameters.Add(new SqliteParameter("@time", score.Time));
            command.Parameters.Add(new SqliteParameter("@date", score.Date));

            command.ExecuteNonQuery();
        }
    }

    public List<ScoreData> GetTopScores() // usa LINQ (OrderBy, Take) para filtrar y ordenar los datos.s
    {
        List<ScoreData> scores = new List<ScoreData>();

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Score";

            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                scores.Add(new ScoreData
                {
                    Id = reader.GetInt32(0),
                    PlayerName = reader.GetString(1),
                    Time = reader.GetFloat(2),
                    Date = reader.GetString(3)
                });
            }
        }

        return scores
            .OrderBy(s => s.Time)
            .Take(10)
            .ToList();
    }

    public void InitializeDatabase()
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Score (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PlayerName TEXT NOT NULL,
                Time REAL NOT NULL,
                Date TEXT NOT NULL
            );";
            command.ExecuteNonQuery();
        }
    }


}



