using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.App
{
    public class RegisteredViews
    {
        public const string BasketOrdersView = "BasketOrdersView";
        public const string AlgoProgressView = "AlgoProgressView";
    }
    public class RegisteredViewParams
    {
        public const string ParentAlgoId = "ParentAlgoId";
        public const string AlgoOrderSymbol = "AlgoOrderSymbol";
    }

    public class Global
    {
        //Abhay IP : 73.197.186.193
        //Kranti IP : 24.27.102.45
        //"100.1.87.145"; //"173.168.233.114"; //"70.127.101.205"; //108.35.138.130; 

        public static string BuildAlgoProgressViewCaption(string parentOrderId)
        {
            return $"Algo Monitor (Order: {parentOrderId})";
        }
    }
}
