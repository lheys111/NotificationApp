using Microsoft.Extensions.DependencyInjection;
using NotificationApp.Logging;
using NotificationApp.Services;
using System;
using System.Windows.Forms;

namespace NotificationApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();

            services.AddSingleton<ILogger, FileLogger>();

            services.AddSingleton<EmailService>();
            services.AddSingleton<SmsService>();
            services.AddSingleton<PushNotificationService>();

            services.AddSingleton<Func<string, INotificationService>>(provider =>
            {
                return (string key) =>
                {
                    if (key == "Email")
                        return provider.GetRequiredService<EmailService>();
                    if (key == "SMS")
                        return provider.GetRequiredService<SmsService>();
                    if (key == "Push")
                        return provider.GetRequiredService<PushNotificationService>();

                    throw new ArgumentException("Неизвестный тип канала");
                };
            });

            services.AddSingleton<MainForm>();

            var serviceProvider = services.BuildServiceProvider();
            var mainForm = serviceProvider.GetRequiredService<MainForm>();

            Application.Run(mainForm);
        }
    }
}