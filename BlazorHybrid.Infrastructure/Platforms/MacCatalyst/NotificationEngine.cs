using BlazorHybrid.Infrastructure.Services.Notification;
using UserNotifications;



namespace BlazorHybrid.Infrastructure.Platforms.MacCatalyst;

internal class NotificationEngine : INotificationEngine
{
    public async Task Send(string title, string message)
    {
        await RequestAuthorization();

        var content = new UNMutableNotificationContent
        {
            Title = title,
            Body = message,
            Sound = UNNotificationSound.Default
        };

        var trigger = UNTimeIntervalNotificationTrigger.CreateTrigger(1, false); // Fire after 1 second

        var request = UNNotificationRequest.FromIdentifier(Guid.NewGuid().ToString(), content, trigger);

        UNUserNotificationCenter.Current.AddNotificationRequest(request, (err) =>
        {
            if (err != null)
            {
                Console.WriteLine($"Notification error: {err}");
            }
        });
    }

    public async Task ScheduleNotification(string title, string content, DateTime scheduleTime)
    {
        await RequestAuthorization();

        var notifContent = new UNMutableNotificationContent
        {
            Title = title,
            Body = content,
            Sound = UNNotificationSound.Default
        };

        var timeInterval = (scheduleTime - DateTime.Now).TotalSeconds;
        if (timeInterval < 0) timeInterval = 1;

        var trigger = UNTimeIntervalNotificationTrigger.CreateTrigger(timeInterval, false);
        var request = UNNotificationRequest.FromIdentifier(Guid.NewGuid().ToString(), notifContent, trigger);

        UNUserNotificationCenter.Current.AddNotificationRequest(request, (err) =>
        {
            if (err != null)
            {
                Console.WriteLine($"Scheduling error: {err}");
            }
        });
    }

    public async Task ScheduleRecurringNotification(string title, string content, TimeSpan interval, int repeatCount)
    {
        await RequestAuthorization();

        for (int i = 0; i < repeatCount; i++)
        {
            var notifContent = new UNMutableNotificationContent
            {
                Title = title,
                Body = content,
                Sound = UNNotificationSound.Default
            };

            var trigger = UNTimeIntervalNotificationTrigger.CreateTrigger(interval.TotalSeconds * (i + 1), false);
            var request = UNNotificationRequest.FromIdentifier(Guid.NewGuid().ToString(), notifContent, trigger);

            UNUserNotificationCenter.Current.AddNotificationRequest(request, (err) =>
            {
                if (err != null)
                {
                    Console.WriteLine($"Recurring notification error: {err}");
                }
            });
        }
    }

    public void Cancel(int notificationId)
    {
        var id = notificationId.ToString();
        UNUserNotificationCenter.Current.RemovePendingNotificationRequests(new[] { id });
        UNUserNotificationCenter.Current.RemoveDeliveredNotifications(new[] { id });
    }

    private async Task RequestAuthorization()
    {
        var (granted, _) = await UNUserNotificationCenter.Current.RequestAuthorizationAsync(
            UNAuthorizationOptions.Alert | UNAuthorizationOptions.Sound | UNAuthorizationOptions.Badge
        );

        if (!granted)
        {
            Console.WriteLine("Notification permission not granted.");
        }
    }
}
