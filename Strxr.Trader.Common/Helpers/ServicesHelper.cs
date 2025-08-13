using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Common.Interfaces;

namespace Strxr.Trader.Common.Helpers
{
    public class ServicesHelper : IServicesHelper
    {
        public IServiceProvider ServiceProvider { get; private set; }
        public ILoggerFactory LoggerFactory { get; }

        public IServiceCollection AppServiceCollection { get; }

        public ServicesHelper(IServiceCollection appServices)
        {
            ServiceProvider = appServices.BuildServiceProvider();
            AppServiceCollection = appServices;
            LoggerFactory = ServiceProvider.GetRequiredService<ILoggerFactory>();
        }

        public void UpdateServiceProvider()
        {
            ServiceProvider = AppServiceCollection.BuildServiceProvider();
        }
    }
}
