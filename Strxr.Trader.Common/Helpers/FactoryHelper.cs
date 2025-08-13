using Microsoft.Extensions.DependencyInjection;
using Strxr.Trader.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Helpers
{
    public class FactoryHelper(IServicesHelper serviceHelper)
    {
        public T CreateInstance<T>()
        {
            return ActivatorUtilities.CreateInstance<T>(serviceHelper.ServiceProvider);
        }
    }
}
