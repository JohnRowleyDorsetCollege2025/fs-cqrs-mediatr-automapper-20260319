namespace CqrsDemo.Api.Common;

/// <summary>
/// Centralising cache key strings prevents typos and makes cache invalidation
/// across multiple handlers much easier to manage.
/// </summary>
public static class CacheKeys
{
    /// <summary>Key for the full product list result.</summary>
    public const string AllProducts = "products_all";

    /// <summary>
    /// Generates a per-product key so individual items can be cached and
    /// invalidated independently.
    /// </summary>
    public static string Product(int id) => $"product_{id}";
}
