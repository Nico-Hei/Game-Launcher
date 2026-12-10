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
        string _gameName = string.Empty;

        public Game(string gameName)
        {
            InitializeComponent();

            _gameName = gameName;
        }

        private void Game_Load(object sender, EventArgs e)
        {
            lblGameName.Text = _gameName;
        }
    }
}
