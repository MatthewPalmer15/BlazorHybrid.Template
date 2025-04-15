namespace BlazorHybrid.Infrastructure.Services.Notification;

public interface INotificationEngine
{
    Task Send(string title, string message);
    void Cancel(int notificationId);

}
