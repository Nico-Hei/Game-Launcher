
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

        private GameDetails _gameDetails = new GameDetails();
        private Game? _selectedGame;

        bool _searching = false;

        internal GamesOverview(List<Game> gamesList,
                         DatabaseManager database,
                         int userID)
        {
            InitializeComponent();

            _gamesList = gamesList;
            _database = database;
            _userID = userID;

            // NEU: Detailbereich rechts hinzufügen
            int oldWidth = this.Width;

            this.Width = oldWidth + 330;

            _gameDetails.Location = new Point(oldWidth, 0);
            _gameDetails.Width = 320;
            _gameDetails.Height = this.Height;

            this.Controls.Add(_gameDetails);

            _gameDetails.BringToFront();
            _gameDetails.Visible = true;

            // NEU: Buttons verbinden
            _gameDetails.btnRemoveGame.Click +=
                BtnRemoveGame_Click;

            _gameDetails.btnRemoveFavourite.Click +=
                BtnRemoveFavourite_Click;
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

            RefreshGameOrder();
        }

        public void sortGames()
        {
            RefreshGameOrder();
        }
        // NEU: Ausgewähltes Spiel anzeigen
        public void ShowSelectedGame(int gameId)
        {
            _selectedGame = null;

            foreach (Game game in _gamesList)
            {
                if (game.Id == gameId &&
                    game.UserID == _userID &&
                    game.Id > 0)
                {
                    _selectedGame = game;
                    break;
                }
            }

            _gameDetails.ShowDetails(_selectedGame);
        }

        // Spiel aus der Übersicht entfernen
        public void RemoveGameControl(Game game)
        {
            flpGames.Controls.Remove(game);
        }

        // Favoriten und Spiele sortieren
       

        // NEU: Remove Game
        private void BtnRemoveGame_Click(
            object? sender, EventArgs e)
        {
            if (_selectedGame == null)
            {
                MessageBox.Show("Bitte wähle ein Spiel aus.");
                return;
            }

            Game game = _selectedGame;

            DialogResult answer = MessageBox.Show(
                "Möchtest du " + game.GameTitle +
                " wirklich entfernen?",
                "Spiel entfernen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            if (_database.removeGame(game.Id, _userID))
            {
                _gamesList.Remove(game);

                RemoveGameControl(game);

                _selectedGame = null;

                frmLauncher? form =
                    this.FindForm() as frmLauncher;

                if (form != null)
                {
                    form.selectedGameId = -1;
                }

                game.Dispose();

                _gameDetails.ShowDetails(null);

                MessageBox.Show(
                    "Spiel erfolgreich entfernt.");
            }
        }

        // NEU: Remove Favourite
        private void BtnRemoveFavourite_Click(
            object? sender, EventArgs e)
        {
            if (_selectedGame == null)
            {
                MessageBox.Show("Bitte wähle ein Spiel aus.");
                return;
            }

            if (_selectedGame.Favourite == false)
            {
                MessageBox.Show(
                    "Dieses Spiel ist kein Favorit.");

                return;
            }

            if (_database.removeFavourite(
                _selectedGame.Id, _userID))
            {
                _selectedGame.SetFavourite(false);

                RefreshGameOrder();

                _gameDetails.ShowDetails(_selectedGame);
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

                string title =
                    System.IO.Path.GetFileNameWithoutExtension(path);

                // Check if the file exists
                if (!System.IO.File.Exists(path))
                {
                    MessageBox.Show("The game does not exist.");
                    return;
                }

                // Check file extension
                if (System.IO.Path.GetExtension(path).ToLower()
                    != ".exe")
                {
                    MessageBox.Show(
                        "Please select an executable file.");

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
                    // Sort games alphabetically
                    _gamesList.Sort((a, b) =>
                        string.Compare(
                            a.GameTitle, b.GameTitle, true));


                    RefreshGameOrder();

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

        public void RemoveGameControl(Game game)
        {
            flpGames.Controls.Remove(game);
        }

        public void RefreshGameOrder()
        {
            _gamesList.Sort((a, b) =>
            {
                if (a.Favourite == true && b.Favourite == false)
                {
                    return -1;
                }

                if (a.Favourite == false && b.Favourite == true)
                {
                    return 1;
                }

                return string.Compare(a.GameTitle, b.GameTitle, true);
            });

            UpdateGamesOverview();
        }

        private void tbxSearch_TextChanged(object sender, EventArgs e)
        {
            UpdateGamesOverview();
        }

        private void UpdateGamesOverview()
        {
            flpGames.Controls.Clear();

            foreach (Game game in _gamesList)
            {
                if (game.GameTitle.Contains(tbxSearch.Text, StringComparison.OrdinalIgnoreCase))
                {
                    flpGames.Controls.Add(game);
                }
            }
        }

    }
}