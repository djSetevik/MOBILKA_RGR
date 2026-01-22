using MOBILKA_04.Models;
using MOBILKA_04.ViewModels;

namespace MOBILKA_04.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Вызывается при появлении страницы. Загружает данные.
        /// </summary>
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is MainPageViewModel viewModel)
            {
                await viewModel.LoadPassengersAsync();
            }
        }

        /// <summary>
        /// Обработчик изменения статуса посадки.
        /// </summary>
        private async void OnBoardingStatusChanged(object sender, CheckedChangedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.BindingContext is Passenger passenger)
            {
                await App.Database.SavePassengerAsync(passenger);
            }
        }
    }
}