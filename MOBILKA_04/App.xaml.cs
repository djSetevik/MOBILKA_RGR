using Microsoft.Extensions.DependencyInjection;
using MOBILKA_04.Services;

namespace MOBILKA_04
{
    public partial class App : Application
    {
        /// <summary>
        /// Статический экземпляр сервиса базы данных для доступа из любой части приложения.
        /// </summary>
        public static DataBaseService Database { get; private set; } = null!;

        public App()
        {
            InitializeComponent();
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "passengers.db3");
            Database = new DataBaseService(dbPath);

            MainPage = new AppShell();
        }
    }
}