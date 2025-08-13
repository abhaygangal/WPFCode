using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Strxr.Trader.Common.Interfaces
{
    public interface IServicesHelper
    {
        IServiceProvider ServiceProvider { get; }
        ILoggerFactory LoggerFactory { get; }
        IServiceCollection AppServiceCollection { get; }
        void UpdateServiceProvider();
    }
}
