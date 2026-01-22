using MOBILKA_04.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MOBILKA_04.Services
{
    /// <summary>
    /// Сервис для работы с базой данных SQLite.
    /// Выполняет CRUD-операции с таблицей пассажиров.
    /// </summary>
    public class DataBaseService
    {
        private readonly SQLiteAsyncConnection _database;

        /// <summary>
        /// Инициализирует подключение к базе данных и создаёт таблицу.
        /// </summary>
        /// <param name="dbPath">Путь к файлу базы данных</param>
        public DataBaseService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Passenger>().Wait();
        }

        /// <summary>
        /// Получает список всех пассажиров.
        /// </summary>
        /// <returns>Список пассажиров</returns>
        public Task<List<Passenger>> GetPassengersAsync()
        {
            return _database.Table<Passenger>().ToListAsync();
        }

        /// <summary>
        /// Получает список пассажиров по номеру рейса.
        /// </summary>
        /// <param name="flightNumber">Номер рейса</param>
        /// <returns>Список пассажиров на рейс</returns>
        public Task<List<Passenger>> GetPassengersByFlightAsync(string flightNumber)
        {
            return _database.Table<Passenger>()
                .Where(p => p.FlightNumber == flightNumber)
                .ToListAsync();
        }

        /// <summary>
        /// Сохраняет пассажира (добавляет нового или обновляет существующего).
        /// </summary>
        /// <param name="passenger">Данные пассажира</param>
        /// <returns>Количество затронутых строк</returns>
        public Task<int> SavePassengerAsync(Passenger passenger)
        {
            if (passenger.Id != 0)
                return _database.UpdateAsync(passenger);
            else
                return _database.InsertAsync(passenger);
        }

        /// <summary>
        /// Изменяет данные пассажира из базы данных.
        /// </summary>
        /// <param name="passenger">Пассажир для редактирования</param>
        /// <returns>Количество затронутых строк</returns>
        public Task<int> UpdatePassengerAsync(Passenger passenger)
        {
            return _database.UpdateAsync(passenger);
        }

        /// <summary>
        /// Удаляет пассажира из базы данных.
        /// </summary>
        /// <param name="passenger">Пассажир для удаления</param>
        /// <returns>Количество затронутых строк</returns>
        public Task<int> DeletePassengerAsync(Passenger passenger)
        {
            return _database.DeleteAsync(passenger);
        }
    }
}
