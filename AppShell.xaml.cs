namespace Reproduction;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        Routing.RegisterRoute("subpage", typeof(SubPage));
    }
}