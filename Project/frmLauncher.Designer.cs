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
            tbxLoginInput.Location = new Point(362, 259);
            tbxLoginInput.Margin = new Padding(4, 5, 4, 5);
            tbxLoginInput.MaxLength = 1;
            tbxLoginInput.Name = "tbxLoginInput";
            tbxLoginInput.Size = new Size(154, 31);
            tbxLoginInput.TabIndex = 0;
            tbxLoginInput.Text = "Input your UserID";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(391, 300);
            btnLogin.Margin = new Padding(4, 5, 4, 5);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(107, 38);
            btnLogin.TabIndex = 1;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // frmLauncher
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(36, 36, 36);
            ClientSize = new Size(875, 768);
            Controls.Add(btnLogin);
            Controls.Add(tbxLoginInput);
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
