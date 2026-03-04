namespace Animation_in_Emu;

public partial class LoginPage : ContentPage
{
    private CancellationTokenSource _spinnerCts;
    public LoginPage()
	{
		InitializeComponent();
	}

    private void OnStartLoadingClicked(object sender, EventArgs e)
    {
         StartSpinnerAsync();
    }

    private void OnStopLoadingClicked(object sender, EventArgs e)
    {
        StopSpinner();
    }
    private async Task StartSpinnerAsync()
    {
        _spinnerCts = new CancellationTokenSource();
        LabelLoad.IsVisible = true;

        try
        {
            while (!_spinnerCts.IsCancellationRequested)
            {
                await LabelLoad.RotateTo(360, 800, Easing.Linear);
                LabelLoad.Rotation = 0;
            }
        }
        catch (TaskCanceledException)
        {
            LabelLoad.Rotation = 0;
        }
    }

    private void StopSpinner()
    {
        _spinnerCts?.Cancel();
        LabelLoad.IsVisible = false;
    }

}