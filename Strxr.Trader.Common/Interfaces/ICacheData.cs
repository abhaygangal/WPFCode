namespace Strxr.Trader.Common.Interfaces
{
    public interface ICacheData
    {
        string? CacheOperation { get; set; }
        string? CacheType { get; set; }
        string? CacheKey { get; set; }
    }
}
