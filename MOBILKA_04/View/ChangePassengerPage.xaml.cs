using MOBILKA_04.ViewModels;

namespace MOBILKA_04.Views
{
    public partial class ChangePassengerPage : ContentPage
    {
        public ChangePassengerPage()
        {
            InitializeComponent();
            BindingContext = new ChangePassengerPageViewModel();
        }
    }
}