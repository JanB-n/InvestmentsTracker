using InvestmentsTracker.DbConnectors;
using InvestmentsTracker.Repositories;
using InvestmentsTracker.Services;
using InvestmentsTracker.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace InvestmentsTracker
{
    public partial class App : Application
    {
        private IServiceProvider _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            _serviceProvider = serviceCollection.BuildServiceProvider();

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IDbConnector, DbConnector>();

            services.AddSingleton<IPurchaseRepository, PurchaseRepository>();

            services.AddSingleton<IHistoryService, HistoryService>();
            services.AddSingleton<ICalculationService, CalculationService>();

            services.AddTransient<MainWindowViewModel>();

            services.AddSingleton<MainWindow>();
        }

        private void OnExit(object sender, ExitEventArgs e)
        {
            if (_serviceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }

}
