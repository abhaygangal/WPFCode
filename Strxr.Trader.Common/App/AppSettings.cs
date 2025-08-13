using DevExpress.Blazor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.App
{
    public class ToastProviderSettings
    {
        public ToastAnimationType AnimationType { get; set; }
        public ToastThemeMode ThemeMode { get; set; }
        public HorizontalAlignment HorizontalAlignment { get; set; }
        public VerticalEdge VerticalEdge { get; set; }
    }
    public enum AppType
    {
        AppStoreApp,
        DesktopApp,
        MobileApp
    }
    public enum NavStyle
    {
        Desktop,
        BrowserApp
    }

    public enum NotificationType
    {
        Information,
        Success,
        Error,
        Fatal
    }
    public enum NotificationStyle
    {
        AppDefault,
        Custom
    }

    public enum AppEnvironment
    {
        Development,
        Staging,
        Production
    }

    public class AppSettings
    {
        public AppEnvironment Environment { get; set; }
        public AppType AppType { get; set; }
        public NavStyle NavStyle { get; set; }
        public NotificationStyle NotificationStyle { get; set; } = NotificationStyle.AppDefault;

        public ToastProviderSettings ToastProviderSettings { get; set; } = new ToastProviderSettings()
        {
            AnimationType = ToastAnimationType.Slide,
            ThemeMode = ToastThemeMode.Auto,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalEdge = VerticalEdge.Bottom
        };

        public bool ShowContainerNavigation => NavStyle == NavStyle.Desktop;

        public bool ShowBlazorNavigation => NavStyle == NavStyle.BrowserApp;
    }
}
