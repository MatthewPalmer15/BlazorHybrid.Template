namespace BlazorHybrid.App.Components.Pages;

public partial class Home : CustomComponentBase
{
    protected override Task OnInitializedAsync()
    {
        Thread.Sleep(1000); // 3-second delay

        return base.OnInitializedAsync();
    }
}