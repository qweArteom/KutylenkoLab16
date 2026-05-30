using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Drawing;

namespace UdpChat
{
    public partial class Form1 : Form
    {
        bool alive = false;
        UdpClient client;

        // Параметри (можна змінити через Settings)
        int localPort = 8001;
        int remotePort = 8001;
        int ttl = 20;
        string host = "235.5.5.1";
        Font chatFont = new Font("Segoe UI", 10f);

        IPAddress groupAddress;
        string userName;
        string logFilePath;

        public Form1()
        {
            InitializeComponent();
            groupAddress = IPAddress.Parse(host);

            loginButton.Enabled = true;
            logoutButton.Enabled = false;
            sendButton.Enabled = false;
            chatTextBox.ReadOnly = true;
            chatTextBox.Font = chatFont;

            // Лог-файл поруч з exe
            logFilePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "chat_log.txt");
        }

        // ──────────────── ВХІД ────────────────
        private void loginButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(userNameTextBox.Text))
            {
                MessageBox.Show("Введіть ім'я користувача!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            userName = userNameTextBox.Text.Trim();
            userNameTextBox.ReadOnly = true;

            try
            {
                groupAddress = IPAddress.Parse(host);
                client = new UdpClient(localPort);
                client.JoinMulticastGroup(groupAddress, ttl);

                alive = true;
                Task.Run(() => ReceiveMessages());

                SendMessage(userName + " приєднався до чату 👋");

                loginButton.Enabled = false;
                logoutButton.Enabled = true;
                sendButton.Enabled = true;
                messageTextBox.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення:\n" + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ──────────────── ОТРИМАННЯ ────────────────
        private void ReceiveMessages()
        {
            try
            {
                while (alive)
                {
                    IPEndPoint remoteIp = null;
                    byte[] data = client.Receive(ref remoteIp);
                    string message = Encoding.Unicode.GetString(data);
                    string time = DateTime.Now.ToString("HH:mm:ss");
                    string line = $"[{time}] {message}";

                    // Записати в лог
                    AppendToLog(line);

                    // Оновити UI
                    this.Invoke(new MethodInvoker(() =>
                    {
                        chatTextBox.AppendText(line + Environment.NewLine);
                        chatTextBox.ScrollToCaret();
                    }));
                }
            }
            catch (ObjectDisposedException)
            {
                // Очікується при закритті
            }
            catch (Exception ex)
            {
                if (alive)
                    this.Invoke(new MethodInvoker(() =>
                        MessageBox.Show(ex.Message, "Помилка отримання")));
            }
        }

        // ──────────────── НАДСИЛАННЯ ────────────────
        private void sendButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(messageTextBox.Text)) return;
            SendMessage($"{userName}: {messageTextBox.Text.Trim()}");
            messageTextBox.Clear();
            messageTextBox.Focus();
        }

        private void messageTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                sendButton_Click(sender, e);
            }
        }

        private void SendMessage(string message)
        {
            try
            {
                byte[] data = Encoding.Unicode.GetBytes(message);
                client.Send(data, data.Length, host, remotePort);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка надсилання:\n" + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ──────────────── ВИХІД ────────────────
        private void logoutButton_Click(object sender, EventArgs e) => ExitChat();

        private void ExitChat()
        {
            if (!alive) return;
            try
            {
                SendMessage(userName + " покинув чат 👋");
                client.DropMulticastGroup(groupAddress);
            }
            catch { }
            finally
            {
                alive = false;
                client?.Close();
                client = null;

                this.Invoke(new MethodInvoker(() =>
                {
                    loginButton.Enabled = true;
                    logoutButton.Enabled = false;
                    sendButton.Enabled = false;
                    userNameTextBox.ReadOnly = false;
                }));
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (alive) ExitChat();
        }

        // ──────────────── ЛОГ ────────────────
        private void AppendToLog(string line)
        {
            try
            {
                File.AppendAllText(logFilePath,
                    line + Environment.NewLine,
                    Encoding.UTF8);
            }
            catch { /* не блокувати чат через помилку файлу */ }
        }

        private void openLogButton_Click(object sender, EventArgs e)
        {
            if (!File.Exists(logFilePath))
            {
                MessageBox.Show("Лог-файл ще порожній.", "Лог чату",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Відкрити лог у блокноті
            System.Diagnostics.Process.Start("notepad.exe", logFilePath);
        }

        private void clearLogButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Очистити лог-файл?", "Підтвердження",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try { File.Delete(logFilePath); }
                catch (Exception ex)
                {
                    MessageBox.Show("Не вдалося очистити лог:\n" + ex.Message);
                }
            }
        }

        // ──────────────── НАЛАШТУВАННЯ ────────────────
        private void settingsButton_Click(object sender, EventArgs e)
        {
            using (var dlg = new SettingsForm(host, localPort, remotePort, ttl, chatFont))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    host = dlg.Host;
                    localPort = dlg.LocalPort;
                    remotePort = dlg.RemotePort;
                    ttl = dlg.TTL;
                    chatFont = dlg.ChatFont;
                    chatTextBox.Font = chatFont;
                    messageTextBox.Font = chatFont;
                }
            }
        }
    }
}
