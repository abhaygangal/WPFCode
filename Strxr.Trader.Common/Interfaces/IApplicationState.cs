using System.Security.Claims;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Common.App;
using Strxr.Trader.Common.ExcelServices;
using Strxr.Trader.Common.Utils;
using Strxr.Trader.Interfaces.FileServices;

namespace Strxr.Trader.Common.Interfaces
{
    public interface IApplicationState
    {
        AppSettings AppSettings { get; set; }
        object? MainDockLayoutManager { get; set; }
        object? HomeLayoutGroup { get; set; }
        Dictionary<string,Type> TemplateBasePathToTypeMap { get; set; }
        int MaxMenuLevel { get; set; }
        CsvDataService? CsvDataService { get; set; }
        IFileDialogService? FileDialogService { get; set; }
        string ToastProviderName { get; }

        string LocalToastProviderName { get; }
        string HomeToastProviderName { get; }
        string? User { get; set; }
        string? JwtTokenString { get; set; }
        ApiConfig ApiConfig { get; set; }

        ILogger<Global> GlobalLogger { get; }
        string? TwsConnectionId { get; set; }
        string? TwsConnectionName { get; set; }
        string? TwsConnectionHost { get; set; }
        string? TwsConnectionPort { get; set; }
        string? TwsConnectionAccount { get; set; }
        string? TwsConnectionStatus { get; set; }
        string? KafkaBootstrapServer { get; set; }
        string? KafkaUser { get; set; }
        string? KafkaPassword { get; set; }
        double MarketDataRefreshInterval { get; set; }
        bool LoggedInToApp { get; set; }

        string KafkaGroupId { get; set; }
    }
}
