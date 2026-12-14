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
            flpGames.SuspendLayout();
            SuspendLayout();
            // 
            // flpGames
            // 
            flpGames.Controls.Add(btnAddGame);
            flpGames.Location = new Point(0, 0);
            flpGames.Name = "flpGames";
            flpGames.Size = new Size(784, 500);
            flpGames.TabIndex = 0;
            // 
            // btnAddGame
            // 
            btnAddGame.Cursor = Cursors.Hand;
            btnAddGame.Location = new Point(3, 3);
            btnAddGame.Name = "btnAddGame";
            btnAddGame.Size = new Size(150, 40);
            btnAddGame.TabIndex = 0;
            btnAddGame.Text = "+ Add Game";
            btnAddGame.UseVisualStyleBackColor = true;
            btnAddGame.Click += btnAddGame_Click;
            // 
            // GamesOverview
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flpGames);
            Name = "GamesOverview";
            Size = new Size(784, 500);
            Load += GamesOverview_Load;
            flpGames.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpGames;
        private Button btnAddGame;
    }
}
