using System;
using System.Drawing;
using System.Windows.Forms;

namespace Project
{
    public partial class GameDetails : UserControl
    {
        private TextBox tbxGameDetails = new TextBox();

        internal Button btnRemoveGame = new Button();
        internal Button btnRemoveFavourite = new Button();

        public GameDetails()
        {
            InitializeComponent();

            this.Width = 320;
            this.Height = 400;

            // Detailanzeige
            tbxGameDetails.Multiline = true;
            tbxGameDetails.ReadOnly = true;
            tbxGameDetails.Dock = DockStyle.Fill;
            tbxGameDetails.ScrollBars = ScrollBars.Vertical;

            tbxGameDetails.Text = "Bitte wähle ein Spiel aus.";

            // Remove Game Button
            btnRemoveGame.Text = "Remove Game";
            btnRemoveGame.BackColor = Color.Red;
            btnRemoveGame.ForeColor = Color.White;
            btnRemoveGame.UseVisualStyleBackColor = false;
            btnRemoveGame.Dock = DockStyle.Bottom;
            btnRemoveGame.Height = 35;
            btnRemoveGame.Enabled = false;

            // Remove Favourite Button
            btnRemoveFavourite.Text = "★ Remove Favourite";
            btnRemoveFavourite.BackColor = Color.Yellow;
            btnRemoveFavourite.ForeColor = Color.White;
            btnRemoveFavourite.UseVisualStyleBackColor = false;
            btnRemoveFavourite.Dock = DockStyle.Bottom;
            btnRemoveFavourite.Height = 35;
            btnRemoveFavourite.Enabled = false;

            // Steuerelemente hinzufügen
            this.Controls.Add(tbxGameDetails);
            this.Controls.Add(btnRemoveFavourite);
            this.Controls.Add(btnRemoveGame);
        }

        private void GameDetails_Load(object sender, EventArgs e)
        {

        }

        // Details des ausgewählten Spiels anzeigen
        public void ShowDetails(Game? game)
        {
            if (game == null)
            {
                tbxGameDetails.Text =
                    "Bitte wähle ein Spiel aus.";

                btnRemoveGame.Enabled = false;
                btnRemoveFavourite.Enabled = false;

                return;
            }

            btnRemoveGame.Enabled = true;
            btnRemoveFavourite.Enabled = game.Favourite;

            string lastPlayed =
                game.LastPlayed.ToString("dd.MM.yyyy");

            if (game.LastPlayed == new DateTime(1000, 1, 1)
                || game.LastPlayed == DateTime.MinValue)
            {
                lastPlayed = "Noch nie gespielt";
            }

            string instDate =
                game.InstDate.ToString("dd.MM.yyyy");

            if (game.InstDate == DateTime.MinValue)
            {
                instDate = "Nicht angegeben";
            }

            tbxGameDetails.Text =
                "Titel: " + game.GameTitle + "\r\n\r\n" +
                "Installationsdatum: " + instDate + "\r\n\r\n" +
                "Zuletzt gespielt: " + lastPlayed + "\r\n\r\n" +
                "Installationspfad: " + game.Path + "\r\n\r\n" +
                "Kategorie: " + game.Categorie + "\r\n\r\n" +
                "Publisher: " + game.Publisher + "\r\n\r\n" +
                "USK: " + game.Usk;
        }
    }
}