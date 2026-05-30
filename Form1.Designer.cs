namespace UdpChat
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.userNameTextBox = new System.Windows.Forms.TextBox();
            this.loginButton = new System.Windows.Forms.Button();
            this.logoutButton = new System.Windows.Forms.Button();
            this.chatTextBox = new System.Windows.Forms.RichTextBox();
            this.messageTextBox = new System.Windows.Forms.TextBox();
            this.sendButton = new System.Windows.Forms.Button();
            this.settingsButton = new System.Windows.Forms.Button();
            this.openLogButton = new System.Windows.Forms.Button();
            this.clearLogButton = new System.Windows.Forms.Button();
            this.labelName = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();

            // labelName
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.labelName.Location = new System.Drawing.Point(10, 14);
            this.labelName.Text = "Ім'я:";

            // userNameTextBox
            this.userNameTextBox.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.userNameTextBox.Location = new System.Drawing.Point(55, 10);
            this.userNameTextBox.Size = new System.Drawing.Size(180, 26);

            // loginButton
            this.loginButton.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.loginButton.Location = new System.Drawing.Point(245, 9);
            this.loginButton.Size = new System.Drawing.Size(75, 28);
            this.loginButton.Text = "Увійти";
            this.loginButton.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.loginButton.ForeColor = System.Drawing.Color.White;
            this.loginButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);

            // logoutButton
            this.logoutButton.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.logoutButton.Location = new System.Drawing.Point(325, 9);
            this.logoutButton.Size = new System.Drawing.Size(75, 28);
            this.logoutButton.Text = "Вийти";
            this.logoutButton.BackColor = System.Drawing.Color.FromArgb(200, 60, 60);
            this.logoutButton.ForeColor = System.Drawing.Color.White;
            this.logoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logoutButton.Click += new System.EventHandler(this.logoutButton_Click);

            // settingsButton
            this.settingsButton.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.settingsButton.Location = new System.Drawing.Point(405, 9);
            this.settingsButton.Size = new System.Drawing.Size(110, 28);
            this.settingsButton.Text = "⚙ Налаштування";
            this.settingsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.settingsButton.Click += new System.EventHandler(this.settingsButton_Click);

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTop.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.labelName, this.userNameTextBox,
                this.loginButton, this.logoutButton, this.settingsButton });
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 48;

            // chatTextBox
            this.chatTextBox.BackColor = System.Drawing.Color.FromArgb(250, 250, 255);
            this.chatTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.chatTextBox.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.chatTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chatTextBox.ReadOnly = true;
            this.chatTextBox.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;

            // messageTextBox
            this.messageTextBox.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.messageTextBox.Location = new System.Drawing.Point(10, 10);
            this.messageTextBox.Size = new System.Drawing.Size(380, 28);
            this.messageTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.messageTextBox_KeyDown);

            // sendButton
            this.sendButton.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.sendButton.Location = new System.Drawing.Point(396, 9);
            this.sendButton.Size = new System.Drawing.Size(85, 30);
            this.sendButton.Text = "Надіслати";
            this.sendButton.BackColor = System.Drawing.Color.FromArgb(0, 150, 100);
            this.sendButton.ForeColor = System.Drawing.Color.White;
            this.sendButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sendButton.Click += new System.EventHandler(this.sendButton_Click);

            // openLogButton
            this.openLogButton.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            this.openLogButton.Location = new System.Drawing.Point(490, 9);
            this.openLogButton.Size = new System.Drawing.Size(80, 30);
            this.openLogButton.Text = "📄 Лог";
            this.openLogButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.openLogButton.Click += new System.EventHandler(this.openLogButton_Click);

            // clearLogButton
            this.clearLogButton.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            this.clearLogButton.Location = new System.Drawing.Point(575, 9);
            this.clearLogButton.Size = new System.Drawing.Size(90, 30);
            this.clearLogButton.Text = "🗑 Очистити";
            this.clearLogButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearLogButton.Click += new System.EventHandler(this.clearLogButton_Click);

            // panelBottom
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.panelBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBottom.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.messageTextBox, this.sendButton,
                this.openLogButton, this.clearLogButton });
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Height = 50;

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 500);
            this.Controls.Add(this.chatTextBox);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Text = "UDP Чат";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TextBox userNameTextBox;
        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.RichTextBox chatTextBox;
        private System.Windows.Forms.TextBox messageTextBox;
        private System.Windows.Forms.Button sendButton;
        private System.Windows.Forms.Button settingsButton;
        private System.Windows.Forms.Button openLogButton;
        private System.Windows.Forms.Button clearLogButton;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelBottom;
    }
}
