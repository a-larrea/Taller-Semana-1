using alarreaT1.Views;

namespace alarreaT1;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new NavigationPage(new vLogin());
    }
}