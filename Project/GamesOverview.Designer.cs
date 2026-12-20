namespace Project
{
    partial class GamesOverview
    {
        /// <summary> 
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Komponenten-Designer generierter Code

        /// <summary> 
        /// Erforderliche Methode für die Designerunterstützung. 
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            flpGames = new FlowLayoutPanel();
            btnAddGame = new Button();
            btnStartGame = new Button();
            SuspendLayout();
            // 
            // flpGames
            // 
            flpGames.Location = new Point(0, 29);
            flpGames.Margin = new Padding(2);
            flpGames.Name = "flpGames";
            flpGames.Size = new Size(549, 271);
            // 
            // btnAddGame
            // 
            btnAddGame.Cursor = Cursors.Hand;
            btnAddGame.Location = new Point(2, 2);
            btnAddGame.Margin = new Padding(2);
            btnAddGame.Name = "btnAddGame";
            btnAddGame.Size = new Size(105, 24);
            btnAddGame.TabIndex = 0;
            btnAddGame.Text = "+ Add Game";
            btnAddGame.UseVisualStyleBackColor = true;
            btnAddGame.Click += btnAddGame_Click;
            // 
            // btnStartGame
            // 
            btnStartGame.Location = new Point(112, 3);
            btnStartGame.Name = "btnStartGame";
            btnStartGame.Size = new Size(75, 23);
            btnStartGame.TabIndex = 1;
            btnStartGame.Text = "Start Game";
            btnStartGame.UseVisualStyleBackColor = true;
            btnStartGame.Click += btnStartGame_Click;
            // 
            // GamesOverview
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 36, 36);
            Controls.Add(btnStartGame);
            Controls.Add(btnAddGame);
            Controls.Add(flpGames);
            Name = "GamesOverview";
            Size = new Size(784, 500);
            Load += GamesOverview_Load;
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpGames;
        private Button btnAddGame;
        private Button btnStartGame;
    }
}
