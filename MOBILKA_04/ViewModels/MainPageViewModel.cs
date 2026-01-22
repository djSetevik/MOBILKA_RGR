using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MOBILKA_04.Models;
using MOBILKA_04.Services;
using System.Collections.ObjectModel;

namespace MOBILKA_04.ViewModels
{
    /// <summary>
    /// ViewModel главной страницы со списком пассажиров.
    /// Содержит логику загрузки данных, поиска и фильтрации.
    /// </summary>
    public partial class MainPageViewModel : ObservableObject
    {
        /// <summary>
        /// Полный список пассажиров из базы данных.
        /// </summary>
        private List<Passenger> _allPassengers = new();

        /// <summary>
        /// Коллекция пассажиров для отображения в списке (с учётом фильтров).
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<Passenger> passengers = new();

        /// <summary>
        /// Флаг загрузки данных.
        /// </summary>
        [ObservableProperty]
        private bool isLoading;

        #region Поиск и фильтрация

        /// <summary>
        /// Строка поиска по имени или номеру рейса.
        /// </summary>
        private string _searchPassengerString = string.Empty;
        public string SearchPassengerString
        {
            get => _searchPassengerString;
            set
            {
                _searchPassengerString = value;
                OnPropertyChanged();
                SearchByName();
            }
        }

        /// <summary>
        /// Фильтр по статусу регистрации (null - все, true - зарегистрированные, false - не зарегистрированные).
        /// </summary>
        private bool? _isCompleteFilter = null;
        public bool? IsCompleteFilter
        {
            get => _isCompleteFilter;
            set
            {
                _isCompleteFilter = value;
                OnPropertyChanged();
                FilterByComplete();
            }
        }

        /// <summary>
        /// Флаг использования фильтров.
        /// </summary>
        private bool _isUsingFilter = false;
        public bool IsUsingFilter
        {
            get => _isUsingFilter;
            set
            {
                _isUsingFilter = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsEnabledForFilters));

                if (!value)
                {
                    ResetFilters();
                }
            }
        }

        /// <summary>
        /// Видимость элементов фильтрации.
        /// </summary>
        public bool IsEnabledForFilters => IsUsingFilter;

        #endregion

        /// <summary>
        /// Конструктор. Подписывается на событие обновления данных.
        /// </summary>
        public MainPageViewModel()
        {
            DataUpdater.OnDataUpdated += async () => await LoadPassengersAsync();
        }

        /// <summary>
        /// Асинхронно загружает список пассажиров из базы данных.
        /// </summary>
        [RelayCommand]
        public async Task LoadPassengersAsync()
        {
            IsLoading = true;

            _allPassengers = await App.Database.GetPassengersAsync();
            ApplyFilters();

            IsLoading = false;
        }

        /// <summary>
        /// Поиск пассажиров по имени или номеру рейса.
        /// </summary>
        private void SearchByName()
        {
            ApplyFilters();
        }

        /// <summary>
        /// Фильтрация по статусу регистрации.
        /// </summary>
        private void FilterByComplete()
        {
            ApplyFilters();
        }

        /// <summary>
        /// Применяет все активные фильтры к списку пассажиров.
        /// </summary>
        private void ApplyFilters()
        {
            var filtered = _allPassengers.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchPassengerString))
            {
                var searchLower = SearchPassengerString.ToLower();
                filtered = filtered.Where(p =>
                    p.Name.ToLower().Contains(searchLower) ||
                    p.FlightNumber.ToLower().Contains(searchLower) ||
                    p.SeatNumber.ToLower().Contains(searchLower));
            }

            if (IsUsingFilter && IsCompleteFilter.HasValue)
            {
                filtered = filtered.Where(p => p.IsBoarded == IsCompleteFilter.Value);
            }

            Passengers.Clear();
            foreach (var passenger in filtered)
            {
                Passengers.Add(passenger);
            }
        }

        /// <summary>
        /// Сбрасывает все фильтры.
        /// </summary>
        [RelayCommand]
        public void ResetFilters()
        {
            _searchPassengerString = string.Empty;
            OnPropertyChanged(nameof(SearchPassengerString));

            _isCompleteFilter = null;
            OnPropertyChanged(nameof(IsCompleteFilter));

            ApplyFilters();
        }

        /// <summary>
        /// Устанавливает фильтр "Все пассажиры".
        /// </summary>
        [RelayCommand]
        public void FilterAll()
        {
            IsCompleteFilter = null;
        }

        /// <summary>
        /// Устанавливает фильтр "Зарегистрированные".
        /// </summary>
        [RelayCommand]
        public void FilterBoarded()
        {
            IsCompleteFilter = true;
        }

        /// <summary>
        /// Устанавливает фильтр "Не зарегистрированные".
        /// </summary>
        [RelayCommand]
        public void FilterNotBoarded()
        {
            IsCompleteFilter = false;
        }

        /// <summary>
        /// Обновляет статус регистрации (посадки) пассажира.
        /// </summary>
        [RelayCommand]
        public async Task UpdateBoardingStatusAsync(Passenger passenger)
        {
            await App.Database.SavePassengerAsync(passenger);
        }

        /// <summary>
        /// Открывает страницу редактирования выбранного пассажира.
        /// </summary>
        [RelayCommand]
        public async Task EditPassengerAsync(Passenger passenger)
        {
            if (passenger == null)
                return;

            await Shell.Current.GoToAsync(nameof(Views.ChangePassengerPage), new Dictionary<string, object>
            {
                { "Passenger", passenger }
            });
        }

        /// <summary>
        /// Удаляет пассажира из базы данных.
        /// </summary>
        [RelayCommand]
        public async Task DeletePassengerAsync(Passenger passenger)
        {
            await App.Database.DeletePassengerAsync(passenger);
            _allPassengers.Remove(passenger);
            Passengers.Remove(passenger);
        }
    }
}