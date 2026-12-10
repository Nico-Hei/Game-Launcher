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

        public GamesOverview(List<Game> gamesList)
        {
            InitializeComponent();
            _gamesList = gamesList;
        }

        private void GamesOverview_Load(object sender, EventArgs e)
        {
            foreach(Game game in _gamesList)
            {
                flpGames.Controls.Add(game);
            }
        }
    }
}
