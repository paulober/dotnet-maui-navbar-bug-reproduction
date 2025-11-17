namespace Reproduction;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }
    
    /* Workaround:
    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
           
        MainThread.BeginInvokeOnMainThread(async void () =>
        {
           Shell.SetNavBarIsVisible(this, true);
           await Task.Delay(10);
           Shell.SetNavBarIsVisible(this, false);
        });
    }
    */

    private void Button_OnClicked(object? sender, EventArgs e)
    {
        Shell.Current.GoToAsync("subpage");
    }
}