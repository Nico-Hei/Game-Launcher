using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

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

            if (_favourite == true)
            {
                lblGameTitle.Text = "★ " + _gameTitle;
            }
            else
            {
                lblGameTitle.Text = _gameTitle;
            }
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

            this.BackColor = Color.Black;
        }

        private void Game_Load(object sender, EventArgs e)
        {
            lblGameTitle.Text = _gameTitle;

            SetFavourite(_favourite);
        }

        private async void lblGameTitle_Click(
            object sender, EventArgs e)
        {
            frmLauncher? form = this.FindForm() as frmLauncher;

            if (form == null)
            {
                return;
            }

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
    }
}