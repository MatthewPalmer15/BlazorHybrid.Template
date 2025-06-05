using BlazorHybrid.Infrastructure.Services.Notification;
using Microsoft.AspNetCore.Components;

namespace BlazorHybrid.App.Components.Pages;

public partial class Counter : CustomComponentBase
{
    private int currentCount;

    [Inject] public INotificationEngine NotificationEngine { get; set; } = null!;

    private void IncrementCount()
    {
        currentCount++;
    }
    private void DecreaseCount()
    {
        NotificationEngine.Cancel(100);
        currentCount--;
    }

}