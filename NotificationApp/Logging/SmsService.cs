using NotificationApp.Logging;
using System;

namespace NotificationApp.Services
{
    public class SmsService : INotificationService
    {
        private readonly ILogger _logger;
        private Random _rand = new Random();

        public string ServiceType
        {
            get { return "SMS"; }
        }

        public SmsService(ILogger logger)
        {
            _logger = logger;
        }

        public void Send(string message)
        {
            if (_rand.Next(1, 6) == 5)
                throw new Exception("SMS-шлюз не отвечает");

            _logger.LogInfo("SMS отправлено: " + message);
        }
    }
}