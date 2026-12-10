using Project;

namespace Project
{
    public partial class frmLauncher : Form
    {
        List<Game> _userGames = new List<Game>();

        int _userID = 0;

        DatabaseManager database;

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

                GamesOverview _gamesOverview = new GamesOverview();
                this.Controls.Add(_gamesOverview);

            } catch
            {
                MessageBox.Show("Bitte gebe eine Valide User ID (Eine einstellige Zahl) an!");
            }
        }
    }
}
