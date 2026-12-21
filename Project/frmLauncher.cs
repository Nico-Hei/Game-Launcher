using Project;

namespace Project
{
    public partial class frmLauncher : Form
    {
        public List<Game> gamesList = new List<Game>();

        int _userID = 0;

        public int selectedGameId = -1;

       internal DatabaseManager database;

        public frmLauncher()
        {
            InitializeComponent();
            database = new DatabaseManager();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                _userID = Convert.ToInt32(tbxLoginInput.Text);

                tbxLoginInput.Hide();
                btnLogin.Hide();

                database.loadGames(_userID, gamesList);

                GamesOverview _gamesOverview = new GamesOverview(gamesList, database, _userID);
                _gamesOverview.Dock = DockStyle.Fill;

                this.Controls.Add(_gamesOverview);
                InitializeGameDetails(_gamesOverview);

            } catch
            {
                MessageBox.Show("Bitte gebe eine Valide User ID (Eine einstellige Zahl) an!");
            }
        }
    }
}
