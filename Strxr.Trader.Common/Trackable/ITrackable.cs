using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Trackable
{
    public interface ITrackable
    {
        bool HasChanges();
        bool CopyFromInstance<TInstance>(TInstance instance);
    }
}
