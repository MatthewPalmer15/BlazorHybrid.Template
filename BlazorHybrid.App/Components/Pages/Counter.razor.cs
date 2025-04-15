using BlazorHybrid.Infrastructure.Services.Notification;
using Microsoft.AspNetCore.Components;

namespace BlazorHybrid.App.Components.Pages;

public partial class Counter : CustomComponentBase
{
    private int currentCount;

    [Inject] public INotificationManager NotificationManager { get; set; } = null!;

    private void IncrementCount()
    {
        NotificationManager.Send("Authenticate Code", "Your authentication code is 569324. This will expire in 5 minutes.");
        currentCount++;
    }
    private void DecreaseCount()
    {
        NotificationManager.Cancel(100);
        currentCount--;
    }

}