using BlazorHybrid.Infrastructure.Services.Notification;
using Plugin.LocalNotification;
using Plugin.LocalNotification.iOSOption;

namespace BlazorHybrid.Infrastructure.Platforms.iOS;

internal class NotificationService : INotificationManager
{
    public async Task Send(string title, string message)
    {
        if (!LocalNotificationCenter.Current.IsSupported)
            return;


        if (!await LocalNotificationCenter.Current.AreNotificationsEnabled(new NotificationPermission
        {
            AskPermission = true,
            IOS = new iOSNotificationPermission { NotificationAuthorization = iOSAuthorizationOptions.Alert, LocationAuthorization = iOSLocationAuthorization.No }
        }))
        {
            var test = await LocalNotificationCenter.Current.RequestNotificationPermission(new NotificationPermission
            {
                AskPermission = true,
                IOS = new iOSNotificationPermission { NotificationAuthorization = iOSAuthorizationOptions.Alert, LocationAuthorization = iOSLocationAuthorization.No }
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
                NotifyRepeatInterval = TimeSpan.FromMinutes(1), // required to be 1min or more.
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
