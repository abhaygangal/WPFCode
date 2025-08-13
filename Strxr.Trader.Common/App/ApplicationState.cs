using Strxr.Trader.Common.Interfaces;
using Strxr.Trader.Common.ExcelServices;
using Strxr.Trader.Interfaces.FileServices;
using System.Security.Claims;
using Microsoft.Extensions.Logging;

namespace Strxr.Trader.Common.App
{
    public class ApplicationState : IApplicationState
    {
        public required AppSettings AppSettings { get; set; }
        public object? MainDockLayoutManager { get; set; }
        public int MaxMenuLevel { get; set; }
        public Dictionary<string, Type> TemplateBasePathToTypeMap { get; set; } = [];
        public object? HomeLayoutGroup { get; set; }
        public CsvDataService? CsvDataService { get; set; }
        public IFileDialogService? FileDialogService { get; set; }

        public string ToastProviderName =>
            AppSettings.NavStyle == NavStyle.Desktop ? LocalToastProviderName : HomeToastProviderName;

        public string LocalToastProviderName => "LocalProvider";
        public string HomeToastProviderName => "HomeProvider";

        public string? User { get; set; }
        public string? JwtTokenString { get; set; }
        public required ApiConfig ApiConfig { get; set; }
        public required ILogger<Global> GlobalLogger { get; init; }
        public string? TwsConnectionId { get; set; }
        public string? KafkaBootstrapServer { get; set; }
        public string? KafkaUser { get; set; }
        public string? KafkaPassword { get; set; }
        public double MarketDataRefreshInterval { get; set; } = 1;
        public bool LoggedInToApp { get; set; } = false;
        public string KafkaGroupId { get; set; } = "GroupId";
        public string? TwsConnectionName { get; set; }
        public string? TwsConnectionHost { get; set; }
        public string? TwsConnectionPort { get; set; }
        public string? TwsConnectionAccount { get; set; }
        public string? TwsConnectionStatus { get; set; } = "Disconnected";
    }
}
