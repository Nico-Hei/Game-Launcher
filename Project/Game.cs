using System.ComponentModel;

namespace Project
{
    public partial class Game : UserControl
    {
        int _id = 0;
        string _gameTitle = string.Empty;
        DateTime _instDate = DateTime.MinValue;
        DateTime _lastPlayed = DateTime.MinValue;
        string _path = string.Empty;
        string _categorie = string.Empty;
        string _publisher = string.Empty;
        int _usk = 0;
        bool _favourite = false;
        int _userID;

        DatabaseManager database = new DatabaseManager();

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string GameTitle => _gameTitle;
        public DateTime InstDate => _instDate;
        public DateTime LastPlayed => _lastPlayed;
        public string Path => _path;
        public string Categorie => _categorie;
        public string Publisher => _publisher;
        public int Usk => _usk;
        public bool Favourite => _favourite;
        public int UserID => _userID;

        public void SetFavourite(bool favourite)
        {
            _favourite = favourite;
            showFavourite();
        }

        public Game(string gameTitle, DateTime instDate,
            DateTime lastPlayed, string path, string categorie,
            string publisher, int usk, bool favourite, int userID)
        {
            InitializeComponent();

            _gameTitle = gameTitle;
            _instDate = instDate;
            _lastPlayed = lastPlayed;
            _path = path;
            _categorie = categorie;
            _publisher = publisher;
            _usk = usk;
            _favourite = favourite;
            _userID = userID;
            pbGameIcon.Click += lblGameTitle_Click;
            pbGameIcon.Disposed += (s, e) => pbGameIcon.Image?.Dispose();
            this.BackColor = Color.Black;
            lblGameTitle.BringToFront();
            pbGameIcon.DoubleClick += Game_DoubleClick;
            lblGameTitle.DoubleClick += Game_DoubleClick;
        }

        private void Game_Load(object sender, EventArgs e) // Set up the game tile and load its icon
        {
            this.Padding = new Padding(3);

            pbGameIcon.Dock = DockStyle.Fill;
            pbGameIcon.SizeMode = PictureBoxSizeMode.StretchImage;

            lblGameTitle.Parent = pbGameIcon;
            lblGameTitle.AutoSize = false;
            lblGameTitle.Dock = DockStyle.Bottom;
            lblGameTitle.Height = 28;
            lblGameTitle.Text = _gameTitle;
            lblGameTitle.BackColor = Color.FromArgb(20, 28, 42);
            lblGameTitle.ForeColor = Color.White;
            lblGameTitle.BorderStyle = BorderStyle.None;
            lblGameTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblGameTitle.BringToFront();
            lblFavourite.Parent = pbGameIcon;
            lblFavourite.Location = new Point(
                pbGameIcon.Width - lblFavourite.Width - 5, 5);
            lblFavourite.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFavourite.BringToFront();
            if (System.IO.File.Exists(_path))
            {
                using var icon = Icon.ExtractIcon(_path, 0, 256)
                    ?? Icon.ExtractAssociatedIcon(_path);

                if (icon != null)
                {
                    using var bitmap = icon.ToBitmap();

                    float scale = Math.Max(
                        (float)pbGameIcon.Width / bitmap.Width,
                        (float)pbGameIcon.Height / bitmap.Height);

                    int w = (int)(pbGameIcon.Width / scale);
                    int h = (int)(pbGameIcon.Height / scale);

                    Rectangle crop = new Rectangle(
                        (bitmap.Width - w) / 2,
                        (bitmap.Height - h) / 2,
                        w, h);

                    pbGameIcon.Image?.Dispose();
                    pbGameIcon.Image = bitmap.Clone(crop, bitmap.PixelFormat);
                }
            }
            showFavourite();
        }
        private async void lblGameTitle_Click(object sender, EventArgs e)
        {
            frmLauncher? form = this.FindForm() as frmLauncher;

            if (form == null)
            {
                return;
            }

            // Deselect the game if it is already selected
            if (form.selectedGameId == _id)
            {
                form.selectedGameId = -1;
                this.BackColor = Color.Black;
                return;
            }

            // Select the game
            form.selectedGameId = _id;

            this.BackColor = Color.Red;

            while (form.selectedGameId == _id)
            {
                await Task.Delay(50);

                if (IsDisposed || form.IsDisposed)
                {
                    return;
                }
            }

            this.BackColor = Color.Black;
        }


        public void startGame() // Start the game using its executable file
        {
            if (System.IO.File.Exists(_path))
            {
                try
                {
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = _path,
                            WorkingDirectory = System.IO.Path.GetDirectoryName(_path),
                            UseShellExecute = true
                        });
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message);
                }
            }
            else
            {
                MessageBox.Show("Game not found.");
            }
        }

       

        private void Game_DoubleClick(object sender, EventArgs e)
        {
            startGame();
        }
        private void showFavourite() // Update the favourite star icon
        {
            if (_favourite)
            {
                lblFavourite.Text = "★";
            }
            else
            {
                lblFavourite.Text = "☆";
            }
        }

        // Add or remove a game from favourites
        private void lblFavourite_Click(object sender, EventArgs e)
        {
            frmLauncher? form = this.FindForm() as frmLauncher;

            if (form == null)
            {
                return;
            }

            if (_favourite)
            {
                if (!database.removeFavourite(_id, _userID))
                {
                    return;
                }

                SetFavourite(false);
            }
            else
            {
                if (!database.addFavourite(_id, _userID))
                {
                    return;
                }

                SetFavourite(true);
            }

            GamesOverview overview = this.Parent.Parent as GamesOverview;

            if (overview != null)
            {
                overview.sortGames();
            }
        }
    }
}