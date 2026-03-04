namespace Animation_in_Emu
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new  LaunchScreen());
        }
    }
}
