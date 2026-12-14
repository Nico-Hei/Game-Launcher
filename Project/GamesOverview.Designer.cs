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
            SuspendLayout();
            // 
            // flpGames
            // 
            flpGames.Location = new Point(0, 0);
            flpGames.Margin = new Padding(4, 5, 4, 5);
            flpGames.Name = "flpGames";
            flpGames.Size = new Size(1120, 833);
            flpGames.TabIndex = 0;
            // 
            // GamesOverview
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 36, 36);
            Controls.Add(flpGames);
            Margin = new Padding(4, 5, 4, 5);
            Name = "GamesOverview";
            Size = new Size(1120, 833);
            Load += GamesOverview_Load;
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpGames;
    }
}
