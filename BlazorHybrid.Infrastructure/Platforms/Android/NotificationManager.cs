using BlazorHybrid.Infrastructure.Services.Notification;
using Plugin.LocalNotification;
using Plugin.LocalNotification.AndroidOption;

namespace BlazorHybrid.Infrastructure.Platforms.Android;

internal class NotificationService : INotificationManager
{
    public async Task Send(string title, string message)
    {
        if (!LocalNotificationCenter.Current.IsSupported)
            return;


        if (!await LocalNotificationCenter.Current.AreNotificationsEnabled(new NotificationPermission
        {
            AskPermission = true,
            Android = new AndroidNotificationPermission { RequestPermissionToScheduleExactAlarm = true }
        }))
        {

            var test = await LocalNotificationCenter.Current.RequestNotificationPermission(new NotificationPermission
            {
                AskPermission = true,
                Android = new AndroidNotificationPermission { RequestPermissionToScheduleExactAlarm = true }
            });



        }

        var notification = new Plugin.LocalNotification.NotificationRequest
        {
            NotificationId = 100,
            Title = "Recurring Alert",
            Description = "This will repeat!",
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = DateTime.Now.AddSeconds(10),
                NotifyRepeatInterval = TimeSpan.FromSeconds(20), // Repeat every 15 min
                RepeatType = NotificationRepeat.TimeInterval,
            }
        };

        var success = await LocalNotificationCenter.Current.Show(notification);
    }

    public void Cancel(int notificationId)
    {
        LocalNotificationCenter.Current.Cancel(notificationId);
    }

}
