namespace Project
{
    partial class frmLauncher
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tbxLoginInput = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // tbxLoginInput
            // 
            tbxLoginInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tbxLoginInput.Location = new Point(432, 197);
            tbxLoginInput.MaxLength = 1;
            tbxLoginInput.Name = "tbxLoginInput";
            tbxLoginInput.Size = new Size(100, 23);
            tbxLoginInput.TabIndex = 0;
            tbxLoginInput.Text = "Input your UserID";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(444, 226);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(75, 23);
            btnLogin.TabIndex = 1;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // frmLauncher
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 611);
            Controls.Add(btnLogin);
            Controls.Add(tbxLoginInput);
            Margin = new Padding(2);
            Name = "frmLauncher";
            Text = "Game Launcher";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbxLoginInput;
        private Button btnLogin;
    }
}
