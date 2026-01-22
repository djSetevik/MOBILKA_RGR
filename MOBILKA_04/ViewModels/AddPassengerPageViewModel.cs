using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MOBILKA_04.Models;
using MOBILKA_04.Services;

namespace MOBILKA_04.ViewModels
{
    /// <summary>
    /// ViewModel страницы добавления нового пассажира.
    /// Поддерживает получение данных из QR-кода.
    /// </summary>
    [QueryProperty(nameof(Name), "Name")]
    [QueryProperty(nameof(FlightNumber), "FlightNumber")]
    [QueryProperty(nameof(SeatNumber), "SeatNumber")]
    public partial class AddPassengerPageViewModel : ObservableObject
    {
        /// <summary>
        /// Переход на страницу сканирования QR-кода.
        /// </summary>
        [RelayCommand]
        public async Task OpenQRScannerAsync()
        {
            await Shell.Current.GoToAsync(nameof(Views.QRScannerPage));
        }

        /// <summary>
        /// ФИО пассажира.
        /// </summary>
        [ObservableProperty]
        private string name = string.Empty;

        /// <summary>
        /// Номер рейса.
        /// </summary>
        [ObservableProperty]
        private string flightNumber = string.Empty;

        /// <summary>
        /// Номер места.
        /// </summary>
        [ObservableProperty]
        private string seatNumber = string.Empty;

        /// <summary>
        /// Сохраняет нового пассажира в базу данных.
        /// </summary>
        [RelayCommand]
        public async Task SavePassengerAsync()
        {
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(FlightNumber) ||
                string.IsNullOrWhiteSpace(SeatNumber))
            {
                await Shell.Current.DisplayAlert("Ошибка", "Заполните все поля", "OK");
                return;
            }

            var passenger = new Passenger
            {
                Name = Name,
                FlightNumber = FlightNumber,
                SeatNumber = SeatNumber,
                IsBoarded = false
            };

            await App.Database.SavePassengerAsync(passenger);

            DataUpdater.NotifyDataUpdated();

            Name = string.Empty;
            FlightNumber = string.Empty;
            SeatNumber = string.Empty;

            await Shell.Current.DisplayAlert("Успешно", "Пассажир добавлен", "OK");
        }
    }
}