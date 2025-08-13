using Strxr.Trader.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Common.App;

namespace Strxr.Trader.Common.Helpers
{
    public static class CommonStaticHelper
    {
        private static IServicesHelper? _servicesHelper;
        private static IApplicationState? _applicationState;
        private static ILogger<Global>? _globalLogger;
        private static bool _isInitialized = false;

        public static IServicesHelper ServicesHelper
        {
            get
            {
                if (_servicesHelper == null)
                {
                    throw new InvalidOperationException("CommonStaticHelper not initialized properly");
                }
                return _servicesHelper;
            }
        }
        public static ILogger<Global> GlobalLogger
        {
            get
            {
                if (_globalLogger == null)
                {
                    throw new InvalidOperationException("CommonStaticHelper not initialized properly");
                }
                return _globalLogger;
            }
        }
        public static IApplicationState ApplicationState
        {
            get
            {
                if (_applicationState == null)
                {
                    throw new InvalidOperationException("CommonStaticHelper not initialized properly");
                }
                return _applicationState;
            }
        }

        public static void Initialize(IServicesHelper servicesHelper, IApplicationState applicationState)
        {
            if (!_isInitialized)
            {
                _servicesHelper = servicesHelper;
                _applicationState = applicationState;
                _globalLogger = _applicationState.GlobalLogger;
                _isInitialized = true;
            }
            else
            {
                _globalLogger?.LogInformation("CommonStaticHelper is already initialized");
            }
        }
    }
}
