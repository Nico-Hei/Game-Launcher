namespace Project
{
    partial class Game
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
            lblGameTitle = new Label();
            SuspendLayout();
            // 
            // lblGameTitle
            // 
            lblGameTitle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblGameTitle.BackColor = Color.Black;
            lblGameTitle.BorderStyle = BorderStyle.FixedSingle;
            lblGameTitle.ForeColor = Color.White;
            lblGameTitle.Location = new Point(6, 6);
            lblGameTitle.Margin = new Padding(6);
            lblGameTitle.Name = "lblGameTitle";
            lblGameTitle.Size = new Size(274, 188);
            lblGameTitle.TabIndex = 0;
            lblGameTitle.Text = "Name";
            lblGameTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblGameTitle.Click += lblGameTitle_Click;
            // 
            // Game
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Blue;
            Controls.Add(lblGameTitle);
            Name = "Game";
            Size = new Size(286, 200);
            Load += Game_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label lblGameTitle;
    }
}
