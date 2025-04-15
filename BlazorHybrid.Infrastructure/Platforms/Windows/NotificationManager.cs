using BlazorHybrid.Infrastructure.Services.Notification;
using Microsoft.Toolkit.Uwp.Notifications;
using Windows.UI.Notifications;

namespace BlazorHybrid.Infrastructure.Platforms.Windows;

internal class NotificationService : INotificationManager
{
    public async Task Send(string title, string message)
    {
        new ToastContentBuilder()
            .AddText(title)
            .AddText(message)
            .Show();
    }

    public void ScheduleNotification(string title, string content, DateTime scheduleTime)
    {
        var toastContent = new ToastContentBuilder()
            .AddText(title)
            .AddText(content)
            .GetToastContent();

        var scheduledToast = new ScheduledToastNotification(toastContent.GetXml(), new DateTimeOffset(scheduleTime));
        ToastNotificationManager.CreateToastNotifier().AddToSchedule(scheduledToast);
    }

    public void ScheduleRecurringNotification(string title, string content, TimeSpan interval, int repeatCount)
    {
        var notifier = ToastNotificationManager.CreateToastNotifier();

        for (int i = 1; i <= repeatCount; i++)
        {
            DateTime futureTime = DateTime.Now.Add(interval * i);

            var toastContent = new ToastContentBuilder()
                .AddText(title)
                .AddText(content)
                .GetToastContent();

            var scheduledToast = new ScheduledToastNotification(toastContent.GetXml(), new DateTimeOffset(futureTime));
            notifier.AddToSchedule(scheduledToast);
        }
    }

    public void Cancel(int notificationId)
    {
        throw new NotSupportedException("Not supported with Windows");
    }
}
