using NotificationApp.Logging;

namespace NotificationApp.Services
{
    public class PushNotificationService : INotificationService
    {
        private ILogger log;

        public string ServiceType
        {
            get { return "Push"; }
        }

        public PushNotificationService(ILogger logger)
        {
            log = logger;
        }

        public void Send(string message)
        {
            log.LogInfo("Push отправлено: " + message);
        }
    }
}