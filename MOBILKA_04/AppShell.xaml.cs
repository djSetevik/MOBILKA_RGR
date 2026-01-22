namespace MOBILKA_04
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Регистрация маршрутов
            Routing.RegisterRoute(nameof(Views.ChangePassengerPage), typeof(Views.ChangePassengerPage));
            Routing.RegisterRoute(nameof(Views.QRScannerPage), typeof(Views.QRScannerPage));
        }
    }
}