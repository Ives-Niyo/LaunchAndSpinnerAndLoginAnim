namespace Animation_in_Emu;

public partial class LaunchScreen : ContentPage
{
    private static bool _hasAppLaunched = false;

    public LaunchScreen()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_hasAppLaunched)
            return;

        _hasAppLaunched = true;

        // Show logo for 2 seconds, then navigate
        await Task.Delay(8000);
        await Navigation.PushAsync(new LoginPage());
        Navigation.RemovePage(this);
    }
}