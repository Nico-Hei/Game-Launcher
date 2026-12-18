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
            components = new System.ComponentModel.Container();
            lblGameTitle = new Label();
            pbGameIcon = new PictureBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            startGameToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)pbGameIcon).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblGameTitle
            // 
            lblGameTitle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblGameTitle.BackColor = Color.Black;
            lblGameTitle.ForeColor = Color.White;
            lblGameTitle.Location = new Point(4, 88);
            lblGameTitle.Margin = new Padding(4);
            lblGameTitle.Name = "lblGameTitle";
            lblGameTitle.Size = new Size(192, 30);
            lblGameTitle.TabIndex = 0;
            lblGameTitle.Text = "Name";
            lblGameTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblGameTitle.Click += lblGameTitle_Click;
            // 
            // pbGameIcon
            // 
            pbGameIcon.BackColor = Color.Transparent;
            pbGameIcon.Location = new Point(4, 4);
            pbGameIcon.Name = "pbGameIcon";
            pbGameIcon.Size = new Size(192, 30);
            pbGameIcon.SizeMode = PictureBoxSizeMode.Zoom;
            pbGameIcon.TabIndex = 1;
            pbGameIcon.TabStop = false;
            pbGameIcon.Click += pbGameIcon_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { startGameToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(133, 26);
            // 
            // startGameToolStripMenuItem
            // 
            startGameToolStripMenuItem.Name = "startGameToolStripMenuItem";
            startGameToolStripMenuItem.Size = new Size(132, 22);
            startGameToolStripMenuItem.Text = "Start Game";
            // 
            // Game
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Blue;
            ContextMenuStrip = contextMenuStrip1;
            Controls.Add(pbGameIcon);
            Controls.Add(lblGameTitle);
            Margin = new Padding(2);
            Name = "Game";
            Size = new Size(200, 120);
            Load += Game_Load;
            DoubleClick += Game_DoubleClick;
            ((System.ComponentModel.ISupportInitialize)pbGameIcon).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblGameTitle;
        private PictureBox pbGameIcon;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem startGameToolStripMenuItem;
    }
}
