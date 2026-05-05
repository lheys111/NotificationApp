using System;
using NotificationApp.Logging;

namespace NotificationApp.Services
{
    public class EmailService : INotificationService
    {
        private readonly ILogger _logger;
        private Random _rnd = new Random();

        public string ServiceType
        {
            get { return "Email"; }
        }

        public EmailService(ILogger logger)
        {
            _logger = logger;
        }

        public void Send(string message)
        {
            _logger.LogInfo("Email отправлен: " + message);
        }
    }
}