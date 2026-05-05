using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationApp.Services
{
    public interface INotificationService
    {
        void Send(string message);
        string ServiceType { get; }
    }
}