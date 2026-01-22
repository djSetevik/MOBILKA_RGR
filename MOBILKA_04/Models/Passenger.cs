using SQLite;

namespace MOBILKA_04.Models
{
    /// <summary>
    /// Модель пассажира для регистрации на рейс.
    /// </summary>
    public class Passenger
    {
        /// <summary>
        /// Уникальный идентификатор пассажира.
        /// </summary>
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// ФИО пассажира.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Номер рейса (например: "SU-1234", "Поезд 045А", "Автобус 112").
        /// </summary>
        public string FlightNumber { get; set; } = string.Empty;

        /// <summary>
        /// Номер места.
        /// </summary>
        public string SeatNumber { get; set; } = string.Empty;

        /// <summary>
        /// Отметка о прохождении регистрации (посадки).
        /// </summary>
        public bool IsBoarded { get; set; }
    }
}