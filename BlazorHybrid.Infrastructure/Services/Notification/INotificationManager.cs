namespace BlazorHybrid.Infrastructure.Services.Notification;

public interface INotificationManager
{
    Task Send(string title, string message);
    void Cancel(int notificationId);

}
