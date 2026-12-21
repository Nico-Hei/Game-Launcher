
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Project
{
    public partial class frmLauncher
    {
        private GamesOverview? _overview;

        private Panel detailsPanel = new Panel();
        private TextBox gameDetails = new TextBox();

        private void InitializeGameDetails(GamesOverview overview)
        {
            _overview = overview;

            this.ClientSize = new Size(
                Math.Max(this.ClientSize.Width, overview.Width + 340),
                Math.Max(this.ClientSize.Height, overview.Height));

            TableLayoutPanel layout = new TableLayoutPanel();

            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 1;
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 340));

            detailsPanel.Dock = DockStyle.Fill;
            detailsPanel.AutoSize = false;

            gameDetails.Multiline = true;
            gameDetails.ReadOnly = true;
            gameDetails.ScrollBars = ScrollBars.Vertical;
            gameDetails.Dock = DockStyle.Fill;

            gameDetails.Text = "Bitte wähle ein Spiel aus.";

            detailsPanel.Controls.Add(gameDetails);

            Button btnRemoveGame = new Button();

            btnRemoveGame.Text = "Remove Game";
            btnRemoveGame.Dock = DockStyle.Bottom;

            btnRemoveGame.BackColor = Color.Red;       
            btnRemoveGame.ForeColor = Color.White;     
            btnRemoveGame.UseVisualStyleBackColor = false; 

            btnRemoveGame.Click += BtnRemoveGame_Click;

            detailsPanel.Controls.Add(btnRemoveGame);

            Button btnRemoveFavourite = new Button();

            btnRemoveFavourite.Text = "★ Remove Favourite";
            btnRemoveFavourite.Dock = DockStyle.Bottom;

            btnRemoveFavourite.Click += BtnRemoveFavourite_Click;

            detailsPanel.Controls.Add(btnRemoveFavourite);
            gameDetails.SendToBack();

            overview.Dock = DockStyle.Fill;

            layout.Controls.Add(overview, 0, 0);
            layout.Controls.Add(detailsPanel, 1, 0);

            this.Controls.Add(layout);
            layout.BringToFront();
        }

        private Game? GetSelectedGame()
        {
            foreach (Game game in gamesList)
            {
                if (game.Id == selectedGameId
                    && game.UserID == _userID
                    && game.Id > 0)
                {
                    return game;
                }
            }

            return null;
        }

        public void ShowGameDetails()
        {
            Game? game = GetSelectedGame();

            if (game == null)
            {
                gameDetails.Text = "Bitte wähle ein Spiel aus.";
                return;
            }

            string lastPlayed = game.LastPlayed.ToString("dd.MM.yyyy");

            if (game.LastPlayed == new DateTime(1000, 1, 1)
                || game.LastPlayed == DateTime.MinValue)
            {
                lastPlayed = "Noch nie gespielt";
            }

            string instDate = game.InstDate.ToString("dd.MM.yyyy");

            if (game.InstDate == DateTime.MinValue)
            {
                instDate = "Nicht angegeben";
            }

            gameDetails.Text =
                "Titel: " + game.GameTitle + "\r\n\r\n" +
                "Installationsdatum: " + instDate + "\r\n\r\n" +
                "Zuletzt gespielt: " + lastPlayed + "\r\n\r\n" +
                "Installationspfad: " + game.Path + "\r\n\r\n" +
                "Kategorie: " + game.Categorie + "\r\n\r\n" +
                "Publisher: " + game.Publisher + "\r\n\r\n" +
                "USK: " + game.Usk;
        }
        private void BtnRemoveGame_Click(object? sender, EventArgs e)
        {
            Game? game = GetSelectedGame();

            if (game == null)
            {
                MessageBox.Show("Bitte wähle ein Spiel aus.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Möchtest du " + game.GameTitle + " wirklich entfernen?",
                "Spiel entfernen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            if (database.removeGame(game.Id, _userID))
            {
                selectedGameId = -1;

                gamesList.Remove(game);

                if (_overview != null)
                {
                    _overview.RemoveGameControl(game);
                }

                game.Dispose();

                ShowGameDetails();

                MessageBox.Show("Spiel erfolgreich entfernt.");
            }
        }
        private void BtnRemoveFavourite_Click(object? sender, EventArgs e)
        {
            Game? game = GetSelectedGame();

            if (game == null)
            {
                MessageBox.Show("Bitte wähle ein Spiel aus.");
                return;
            }

            if (game.Favourite == false)
            {
                MessageBox.Show("Dieses Spiel ist kein Favorit.");
                return;
            }

            if (database.removeFavourite(game.Id, _userID))
            {
                game.SetFavourite(false);

                if (_overview != null)
                {
                    _overview.RefreshGameOrder();
                }

                ShowGameDetails();
            }
        }
    }
}