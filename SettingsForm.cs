using System;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace UdpChat
{
    public class SettingsForm : Form
    {
        public string Host { get; private set; }
        public int LocalPort { get; private set; }
        public int RemotePort { get; private set; }
        public int TTL { get; private set; }
        public Font ChatFont { get; private set; }

        private TextBox txtHost, txtLocalPort, txtRemotePort, txtTTL;
        private Label lblFontPreview;
        private Font selectedFont;

        public SettingsForm(string host, int localPort, int remotePort, int ttl, Font currentFont)
        {
            Host = host;
            LocalPort = localPort;
            RemotePort = remotePort;
            TTL = ttl;
            ChatFont = currentFont;
            selectedFont = currentFont;

            BuildUI(host, localPort, remotePort, ttl, currentFont);
        }

        private void BuildUI(string host, int localPort, int remotePort, int ttl, Font currentFont)
        {
            this.Text = "Налаштування чату";
            this.Size = new Size(380, 340);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            int labelX = 20, inputX = 160, y = 20, rowH = 40;

            // Helper
            Label MakeLabel(string text, int row) =>
                new Label { Text = text, Location = new Point(labelX, row * rowH + y + 3),
                    AutoSize = true, Font = new Font("Segoe UI", 9.5f) };

            TextBox MakeText(string val, int row) =>
                new TextBox { Text = val, Location = new Point(inputX, row * rowH + y),
                    Size = new Size(180, 26), Font = new Font("Segoe UI", 10f) };

            // Host
            this.Controls.Add(MakeLabel("Multicast адреса:", 0));
            txtHost = MakeText(host, 0);
            this.Controls.Add(txtHost);

            // LocalPort
            this.Controls.Add(MakeLabel("Порт прийому:", 1));
            txtLocalPort = MakeText(localPort.ToString(), 1);
            this.Controls.Add(txtLocalPort);

            // RemotePort
            this.Controls.Add(MakeLabel("Порт відправки:", 2));
            txtRemotePort = MakeText(remotePort.ToString(), 2);
            this.Controls.Add(txtRemotePort);

            // TTL
            this.Controls.Add(MakeLabel("TTL:", 3));
            txtTTL = MakeText(ttl.ToString(), 3);
            this.Controls.Add(txtTTL);

            // Font
            this.Controls.Add(MakeLabel("Шрифт чату:", 4));
            lblFontPreview = new Label
            {
                Text = $"{currentFont.Name}, {(int)currentFont.Size}pt",
                Location = new Point(inputX, 4 * rowH + y),
                Size = new Size(130, 26),
                Font = new Font("Segoe UI", 9f),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(4, 0, 0, 0)
            };
            this.Controls.Add(lblFontPreview);

            var btnFont = new Button
            {
                Text = "...",
                Location = new Point(inputX + 135, 4 * rowH + y),
                Size = new Size(45, 26),
                FlatStyle = FlatStyle.Flat
            };
            btnFont.Click += (s, e) =>
            {
                using (var fd = new FontDialog { Font = selectedFont, ShowEffects = false })
                {
                    if (fd.ShowDialog() == DialogResult.OK)
                    {
                        selectedFont = fd.Font;
                        lblFontPreview.Text = $"{selectedFont.Name}, {(int)selectedFont.Size}pt";
                    }
                }
            };
            this.Controls.Add(btnFont);

            // OK / Cancel
            var btnOK = new Button
            {
                Text = "OK", DialogResult = DialogResult.OK,
                Location = new Point(inputX, 5 * rowH + y + 15),
                Size = new Size(85, 30),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOK.Click += BtnOK_Click;
            this.Controls.Add(btnOK);

            var btnCancel = new Button
            {
                Text = "Скасувати", DialogResult = DialogResult.Cancel,
                Location = new Point(inputX + 95, 5 * rowH + y + 15),
                Size = new Size(85, 30),
                FlatStyle = FlatStyle.Flat
            };
            this.Controls.Add(btnCancel);
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            // Validate IP
            if (!IPAddress.TryParse(txtHost.Text.Trim(), out _))
            {
                MessageBox.Show("Невірна IP-адреса.", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            if (!int.TryParse(txtLocalPort.Text, out int lp) || lp < 1024 || lp > 65535 ||
                !int.TryParse(txtRemotePort.Text, out int rp) || rp < 1024 || rp > 65535 ||
                !int.TryParse(txtTTL.Text, out int t) || t < 1 || t > 255)
            {
                MessageBox.Show("Перевірте значення портів (1024–65535) та TTL (1–255).",
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            Host = txtHost.Text.Trim();
            LocalPort = lp;
            RemotePort = rp;
            TTL = t;
            ChatFont = selectedFont;
        }
    }
}
