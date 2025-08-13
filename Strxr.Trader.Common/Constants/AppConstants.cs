using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Constants
{
    public class AppConstants
    {
        public const string AppShortName = "st-rxr-trader";
        public const string AppFullName = "ST RXR Trader";
        public const string TokenFileName = "token.dat";
        public const string LayoutsFolderName = "Layouts";
        public const string ConnectionIdFileName = "twsconnection.dat";
        public const string UserInfoFileName = "userinfo.dat";
        public const string CsvBaseFolder = @"C:\ST RXR\Basket Files";
        public const string WindowSettingsFileName = "windowprops.dat";

        public const string CacheAllMessagesFilterString = "*";

        public static readonly int CacheOperationIndex = 0;
        public static readonly int CacheTypeIndex = 1;
        public static readonly int CacheKeyIndex = 2;
        public static readonly int SymbolIndex = 3;
        public static readonly int StrikeIndex = 4;
        public static readonly int ExpirationIndex = 5;
        public static readonly int PutCallIndex = 6;
        public static readonly int VolumeIndex = 7;
        public static readonly int LastIndex = 8;
        public static readonly int HighIndex = 9;
        public static readonly int LowIndex = 10;
        public static readonly int CloseIndex = 11;
        public static readonly int BidIndex = 12;
        public static readonly int AskIndex = 13;
        public static readonly int BidSizeIndex = 14;
        public static readonly int AskSizeIndex = 15;
        public static readonly int LastSizeIndex = 16;
        public static readonly int DeltaIndex = 17;
        public static readonly int ImpliedVolatalityIndex = 18;
        public static readonly int TimeValueIndex = 19;
        public static readonly int ChangeIndex = 20;
        public static readonly int ChangePercentIndex = 21;
        public static readonly int LastUpdateTimeIndex = 22;

        public static readonly string CacheOperationAdd = "add";
        public static readonly string CacheOperationUpdate = "update";
        public static readonly string CacheOperationDelete = "delete";
    }
}
