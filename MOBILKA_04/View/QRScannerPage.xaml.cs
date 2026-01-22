using System.Text.Json;
using MOBILKA_04.Models;
using ZXing.Net.Maui;

namespace MOBILKA_04.Views
{
    public partial class QRScannerPage : ContentPage
    {
        /// <summary>
        /// Флаг для предотвращения повторного сканирования.
        /// </summary>
        private bool _isScanning = true;

        public QRScannerPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик события обнаружения штрих-кода/QR-кода.
        /// Десериализует JSON из QR-кода и передаёт данные на страницу добавления.
        /// </summary>
        private async void BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
        {
            // Предотвращаем повторное срабатывание
            if (!_isScanning)
                return;

            _isScanning = false;

            var barcode = e.Results?.FirstOrDefault();
            if (barcode == null)
            {
                _isScanning = true;
                return;
            }

            string qrContent = barcode.Value;

            try
            {
                // Десериализуем JSON в объект Passenger
                var passenger = JsonSerializer.Deserialize<Passenger>(qrContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (passenger == null)
                {
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        await DisplayAlert("Ошибка", "Не удалось распознать данные QR-кода", "OK");
                        _isScanning = true;
                    });
                    return;
                }

                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Shell.Current.GoToAsync($"..?Name={passenger.Name}&FlightNumber={passenger.FlightNumber}&SeatNumber={passenger.SeatNumber}");
                });
            }
            catch (JsonException)
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await DisplayAlert("Ошибка", "QR-код не содержит корректные данные JSON", "OK");
                    _isScanning = true;
                });
            }
            catch (Exception ex)
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await DisplayAlert("Ошибка", $"Произошла ошибка: {ex.Message}", "OK");
                    _isScanning = true;
                });
            }
        }

        /// <summary>
        /// Обработчик кнопки отмены.
        /// </summary>
        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }

        /// <summary>
        /// Включаем сканирование при появлении страницы.
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();
            _isScanning = true;
        }
    }
}