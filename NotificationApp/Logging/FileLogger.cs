using System;
using System.IO;

namespace NotificationApp.Logging
{
    public class FileLogger : ILogger
    {
        private readonly string _filePath = "app_log.txt";

        public void LogInfo(string message)
        {
            var logEntry = $"[INFO] {DateTime.Now}: {message}";
            File.AppendAllText(_filePath, logEntry + Environment.NewLine);
        }

        public void LogError(string message)
        {
            var logEntry = $"[ERROR] {DateTime.Now}: {message}";
            File.AppendAllText(_filePath, logEntry + Environment.NewLine);
        }
    }
}