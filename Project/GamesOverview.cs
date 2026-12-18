using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Project
{
    public partial class GamesOverview : UserControl
    {
        List<Game> _gamesList;
        DatabaseManager _database;
        int _userID;

        internal GamesOverview(List<Game> gamesList,
                         DatabaseManager database,
                         int userID)
        {
            InitializeComponent();

            _gamesList = gamesList;
            _database = database;
            _userID = userID;
        }

        private void GamesOverview_Load(object sender, EventArgs e)
        {
            foreach (Game game in _gamesList)
            {
                flpGames.Controls.Add(game);
            }
        }
        public void sortGames()
        {
            // Sort favourites first and then alphabetically
            _gamesList.Sort((a, b) =>
            {
                int result = b.Favourite.CompareTo(a.Favourite);

                if (result == 0)
                {
                    return string.Compare(a.GameTitle, b.GameTitle, true);
                }

                return result;
            });

            // Update the game overview
            flpGames.Controls.Clear();

            foreach (Game game in _gamesList)
            {
                flpGames.Controls.Add(game);
            }
        }

        private void btnAddGame_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Select a game";
                dialog.Filter = "Executable files (*.exe)|*.exe";
                dialog.CheckFileExists = true;
                dialog.Multiselect = false;

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                string path = dialog.FileName;
                string title = System.IO.Path.GetFileNameWithoutExtension(path);

                // Check if the file exists
                if (!System.IO.File.Exists(path))
                {
                    MessageBox.Show("The game does not exist.");
                    return;
                }

                // Check file extension
                if (System.IO.Path.GetExtension(path).ToLower() != ".exe")
                {
                    MessageBox.Show("Please select an executable file.");
                    return;
                }

                // Create a new game
                Game newGame = new Game(
                    title,
                    DateTime.Today,
                    new DateTime(1000, 1, 1),
                    path,
                    "",
                    "",
                    0,
                    false,
                    _userID
                );

                // Save game in database
                if (_database.addGame(newGame))
                {
                    _gamesList.Add(newGame);

                    sortGames();

                    MessageBox.Show("Game added successfully.");
                }
            }
        }

        private void flpGames_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flpGames_DoubleClick(object sender, EventArgs e)
        {

        }
    }
}
