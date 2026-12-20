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
            flpGames.AutoScroll = true;
            flpGames.WrapContents = true;
            flpGames.FlowDirection = FlowDirection.LeftToRight;

            // Adjust the game overview to the available space
            flpGames.Location = new Point(4, 30);

            flpGames.Size = new Size(
                this.ClientSize.Width - 8,
                this.ClientSize.Height - 34
            );

            flpGames.Anchor = AnchorStyles.Top | AnchorStyles.Bottom
                            | AnchorStyles.Left | AnchorStyles.Right;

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

        private void btnAddGame_Click(object sender, EventArgs e) // Select and add a new game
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
                else
                {
                    MessageBox.Show("Game already exists or could not be added.");
                }
            }
        }


        private void btnStartGame_Click(object sender, EventArgs e) 
        {
            frmLauncher form = (frmLauncher)this.FindForm();

            // Find and start the selected game
            foreach (Game game in _gamesList)
            {
                if (game.Id == form.selectedGameId)
                {
                    game.startGame();
                    return;
                }
            }

            MessageBox.Show("Please select a game first.");
        }
    }
}
