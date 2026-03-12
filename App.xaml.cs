using Poot_Locker.Views;

namespace Poot_Locker
{
    public partial class App : Application
    {
        public static IServiceProvider? ServiceProvider { get; set; }

        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            ServiceProvider = serviceProvider;

            // Start with LoginPage wrapped in NavigationPage for back-navigation support
            MainPage = new NavigationPage(
                serviceProvider.GetRequiredService<LoginPage>());
        }
    }
}
