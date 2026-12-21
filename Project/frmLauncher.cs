using System.ComponentModel;

namespace Project
{
    public partial class frmLauncher : Form
    {
        public List<Game> gamesList = new List<Game>();

        int _userID = 0;

        DatabaseManager database;

        // NEU
        private GamesOverview? _overview;

        // NEU
        private int _selectedGameId = -1;

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public int selectedGameId
        {
            get
            {
                return _selectedGameId;
            }

            set
            {
                _selectedGameId = value;

                if (_overview != null)
                {
                    _overview.ShowSelectedGame(_selectedGameId);
                }
            }
        }

        public frmLauncher()
        {
            InitializeComponent();
            database = new DatabaseManager();
        }

        private void frmLauncher_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                _userID = Convert.ToInt32(tbxLoginInput.Text);

                tbxLoginInput.Hide();
                btnLogin.Hide();

                database.loadGames(_userID, gamesList);

                GamesOverview _gamesOverview =
                    new GamesOverview(gamesList, database, _userID);

                this.Controls.Add(_gamesOverview);

                
                _overview = _gamesOverview;

                this.ClientSize = new System.Drawing.Size(
    _gamesOverview.Width + 10,
    _gamesOverview.Height + 10);

            }
            catch
            {
                MessageBox.Show(
                    "Bitte gebe eine Valide User ID (Eine einstellige Zahl) an!");
            }
        }
    }
}