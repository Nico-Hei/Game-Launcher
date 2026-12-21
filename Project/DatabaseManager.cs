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
        string _dbLogin = "server=localhost;user id=root;password=12345;database=game_launcher";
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
            using (MySqlConnection connection = new MySqlConnection("server=localhost;user id=root;password=12345"))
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

        void createTable() // Create the games table if it does not exist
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

        public void loadGames(int _userID, List<Game> _gamesList) 	// Load all games belonging to the current user
        {
            using (MySqlConnection connection = new MySqlConnection(_dbLogin))
            {
                try
                {
                    connection.Open();
                    string _selectCommand = """
                    SELECT * FROM Games
                    WHERE user = @user
                    ORDER BY favourite DESC, title ASC;
                    """;

                    using (MySqlCommand selectCommand = new MySqlCommand(_selectCommand, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@user", _userID);

                        using (MySqlDataReader reader = selectCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Game newGame = new Game(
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
                                newGame.Id = reader.GetInt32("id");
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
        public bool addGame(Game game) // Add a new game and prevent duplicate entries
        {
            using (MySqlConnection connection = new MySqlConnection(_dbLogin))
            {
                try
                {
                    connection.Open();

                    string insertCommand = """
                INSERT INTO Games
                    (title, instDate, lastPlayed, path, categorie,
                     publisher, USK, favourite, user)
                SELECT
                    @title, @instDate, @lastPlayed, @path, @categorie,
                    @publisher, @usk, @favourite, @user
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM Games
                    WHERE title = @title
                    AND user = @user
                );
                """;

                    using (MySqlCommand command = new MySqlCommand(insertCommand, connection))
                    {
                        command.Parameters.AddWithValue("@title", game.GameTitle);
                        command.Parameters.AddWithValue("@instDate", game.InstDate);
                        command.Parameters.AddWithValue("@lastPlayed", game.LastPlayed);
                        command.Parameters.AddWithValue("@path", game.Path);
                        command.Parameters.AddWithValue("@categorie", game.Categorie);
                        command.Parameters.AddWithValue("@publisher", game.Publisher);
                        command.Parameters.AddWithValue("@usk", game.Usk);
                        command.Parameters.AddWithValue("@favourite", game.Favourite);
                        command.Parameters.AddWithValue("@user", game.UserID);

                        int result = command.ExecuteNonQuery();

                        if (result == 1)
                        {
                            game.Id = (int)command.LastInsertedId;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show($"Fehler beim Hinzufügen des Spiels: {e.Message}");
                    return false;
                }
            }
        }
        public bool addFavourite(int gameID, int userID) // Update the favourite status in the database
        {
            using (MySqlConnection connection = new MySqlConnection(_dbLogin))
            {
                try
                {
                    connection.Open();

                    string updateCommand = """
                UPDATE Games
                SET favourite = TRUE
                WHERE id = @id AND user = @user;
                """;

                    using (MySqlCommand command = new MySqlCommand(updateCommand, connection))
                    {
                        command.Parameters.AddWithValue("@id", gameID);
                        command.Parameters.AddWithValue("@user", userID);

                        return command.ExecuteNonQuery() == 1;
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message);
                    return false;
                }
            }
        }
    
        
        public bool removeGame(int gameId, int userID)
        {
            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(_dbLogin))
                {
                    connection.Open();

                    string deleteCommand = """
                DELETE FROM Games
                WHERE id = @id AND `user` = @user;
                """;

                    using (MySqlCommand command =
                        new MySqlCommand(deleteCommand, connection))
                    {
                        command.Parameters.AddWithValue("@id", gameId);
                        command.Parameters.AddWithValue("@user", userID);

                        int result = command.ExecuteNonQuery();

                        if (result == 1)
                        {
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Spiel nicht gefunden.");
                            return false;
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Datenbankfehler. Bitte lade die Bibliothek erneut.");

                return false;
            }
        }
        public bool removeFavourite(int gameId, int userID)
        {
            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(_dbLogin))
                {
                    connection.Open();

                    string updateCommand = """
                UPDATE Games
                SET favourite = 0
                WHERE id = @id AND `user` = @user
                AND favourite = 1;
                """;

                    using (MySqlCommand command =
                        new MySqlCommand(updateCommand, connection))
                    {
                        command.Parameters.AddWithValue("@id", gameId);
                        command.Parameters.AddWithValue("@user", userID);

                        int result = command.ExecuteNonQuery();

                        if (result == 1)
                        {
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Favorit konnte nicht entfernt werden.");
                            return false;
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Datenbankfehler. Bitte lade die Bibliothek erneut.");
                return false;
            }
        }

    }
}
