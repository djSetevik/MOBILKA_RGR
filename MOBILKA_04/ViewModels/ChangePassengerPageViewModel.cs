using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MOBILKA_04.Models;
using MOBILKA_04.Services;

namespace MOBILKA_04.ViewModels
{
    /// <summary>
    /// ViewModel страницы редактирования данных пассажира.
    /// </summary>
    [QueryProperty(nameof(PassengerParam), "Passenger")]
    public partial class ChangePassengerPageViewModel : ObservableObject
    {
        /// <summary>
        /// Редактируемый пассажир.
        /// </summary>
        private Passenger _passenger = new();

        /// <summary>
        /// Свойство для получения пассажира через навигацию.
        /// </summary>
        public Passenger PassengerParam
        {
            get => _passenger;
            set
            {
                _passenger = value;
                if (value != null)
                {
                    Name = value.Name;
                    FlightNumber = value.FlightNumber;
                    SeatNumber = value.SeatNumber;
                    IsBoarded = value.IsBoarded;
                }
                OnPropertyChanged();
                OnPropertyChanged(nameof(PassengerId));
            }
        }

        /// <summary>
        /// ID пассажира для отображения.
        /// </summary>
        public int PassengerId => _passenger?.Id ?? 0;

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
        /// Статус регистрации (посадки).
        /// </summary>
        [ObservableProperty]
        private bool isBoarded;

        /// <summary>
        /// Сохраняет изменения в базу данных.
        /// </summary>
        [RelayCommand]
        public async Task SaveChangesAsync()
        {
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(FlightNumber) ||
                string.IsNullOrWhiteSpace(SeatNumber))
            {
                await Shell.Current.DisplayAlert("Ошибка", "Заполните все поля", "OK");
                return;
            }

            _passenger.Name = Name;
            _passenger.FlightNumber = FlightNumber;
            _passenger.SeatNumber = SeatNumber;
            _passenger.IsBoarded = IsBoarded;

            await App.Database.SavePassengerAsync(_passenger);

            DataUpdater.NotifyDataUpdated();

            await Shell.Current.DisplayAlert("Успешно", "Данные пассажира обновлены", "OK");
            await Shell.Current.GoToAsync("..");
        }

        /// <summary>
        /// Удаляет пассажира из базы данных.
        /// </summary>
        [RelayCommand]
        public async Task DeletePassengerAsync()
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Подтверждение",
                $"Удалить пассажира {_passenger.Name}?",
                "Да", "Нет");

            if (confirm)
            {
                await App.Database.DeletePassengerAsync(_passenger);
                DataUpdater.NotifyDataUpdated();
                await Shell.Current.GoToAsync("..");
            }
        }

        /// <summary>
        /// Отменяет редактирование и возвращается назад.
        /// </summary>
        [RelayCommand]
        public async Task CancelAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}