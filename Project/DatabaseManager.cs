using DotNetEnv;
using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Mozilla;
using System;
using System.Collections.Generic;
using System.Text;

namespace Project
{
    internal class DatabaseManager
    {
        string _dbLogin = "server=localhost;user id=root;password=123456;database=game_launcher";
        string _gamesTable = """
            CREATE TABLE IF NOT EXISTS Games (
            id INT AUTO_INCREMENT PRIMARY KEY,
            title VARCHAR(100) NOT NULL,
            instDate DATE,
            lastPlayed DATE,
            path TEXT NOT NULL,
            categorie VARCHAR(30),
            publisher VARCHAR(30),
            USK INT,
            favourite BOOL DEFAULT FALSE,
            user INT NOT NULL
            );
        """;


        public DatabaseManager()
        {
            createSchema();
            createTable();
        }

        void createSchema() // Creates the required database schema if not exists on local server yet
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;user id=root;password=123456"))
            {
                try
                {
                    connection.Open();
                    MySqlCommand createCmd = new MySqlCommand("CREATE SCHEMA IF NOT EXISTS game_launcher;", connection);
                    createCmd.ExecuteNonQuery();
                    connection.Close();
                }
                catch (Exception e)
                {
                    MessageBox.Show($"Fehler bei der Datenbankverbindung: {e}");
                }
            }
        }

        void createTable()
        {
            using (MySqlConnection connection = new MySqlConnection(_dbLogin))
            {
                try
                {
                    connection.Open();
                    MySqlCommand createCmd = new MySqlCommand(_gamesTable, connection);
                    createCmd.ExecuteNonQuery();
                    connection.Close();
                }
                catch (Exception e)
                {
                    MessageBox.Show($"Fehler bei der Datenbankverbindung: {e}");
                }
            }
        }

        public void loadGames(int _userID, List<Game> _gamesList)
        {
            using (MySqlConnection connection = new MySqlConnection(_dbLogin))
            {
                try
                {
                    connection.Open();
                    string _selectCommand = "SELECT * FROM Games WHERE user = @user ORDER BY title ASC";

                    using (MySqlCommand selectCommand = new MySqlCommand(_selectCommand, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@user", _userID);

                        using (MySqlDataReader reader = selectCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Game newGame = new Game(
                                    reader.GetInt32("id"),
                                    reader.GetString("title"),
                                    reader.GetDateTime("instDate"),
                                    reader.GetDateTime("lastPlayed"),
                                    reader.GetString("path"),
                                    reader.GetString("categorie"),
                                    reader.GetString("publisher"),
                                    reader.GetInt32("usk"),
                                    reader.GetBoolean("favourite"),
                                    reader.GetInt32("user")
                                 );
                                _gamesList.Add(newGame);
                            }
                        }
                    }
                    connection.Close();
                }
                catch (Exception e)
                {
                    MessageBox.Show($"Fehler bei der Datenbankverbindung: {e}");
                }
            }
        }
    }
}
