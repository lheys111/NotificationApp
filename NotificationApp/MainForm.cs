using System;
using System.Drawing;
using System.Windows.Forms;
using NotificationApp.Logging;
using NotificationApp.Services;

namespace NotificationApp
{
    public partial class MainForm : Form
    {
        private readonly ILogger _logger;
        private readonly Func<string, INotificationService> _serviceFactory;
        private Random _random = new Random();

        public MainForm(ILogger logger, Func<string, INotificationService> serviceFactory)
        {
            InitializeComponent();
            _logger = logger;
            _serviceFactory = serviceFactory;

            cmbChannel.Items.AddRange(new object[] { "Email", "SMS", "Push" });
            cmbChannel.SelectedIndex = 0;

            btnSend.Click += btnSend_Click;
            btnClear.Click += btnClear_Click;
            btnExit.Click += btnExit_Click;
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string message = txtMessage.Text.Trim();
            string selectedChannel = cmbChannel.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show("Введите сообщение!", "Ошибка");
                return;
            }

            try
            {
                var service = _serviceFactory(selectedChannel);
                var notificationSender = new NotificationSender(service);
                notificationSender.SendNotification(message);
                LogToUi($"Отправлено: {message}");
            }
            catch (Exception ex)
            {
                LogToUi($"Ошибка: {ex.Message}");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtMessage.Clear();
            LogToUi("Поле очищено");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            int noCount = 0;
            bool exitConfirmed = false;

            while (!exitConfirmed)
            {
                var dialog = new ExitDialogForm();
                dialog.NoClickCount = noCount;
                dialog.MoveToRandomPosition();

                var result = dialog.ShowDialog();
                dialog.Dispose();

                if (result == DialogResult.Yes)
                {
                    _logger.LogInfo("Пользователь подтвердил выход");
                    LogToUi("Программа закрыта");
                    exitConfirmed = true;
                    Application.Exit();
                }
                else
                {
                    noCount++;
                    _logger.LogInfo($"Пользователь нажал 'Нет' ({noCount} раз)");
                    LogToUi($"Пасхалка: 'Нет' нажат {noCount} раз(а)! Окно убегает...");
                }
            }
        }

        private void LogToUi(string logMessage)
        {
            if (lstLogs.InvokeRequired)
            {
                lstLogs.Invoke(new Action(() => lstLogs.Items.Insert(0, $"{DateTime.Now:HH:mm:ss} - {logMessage}")));
            }
            else
            {
                lstLogs.Items.Insert(0, $"{DateTime.Now:HH:mm:ss} - {logMessage}");
            }
        }
    }
}