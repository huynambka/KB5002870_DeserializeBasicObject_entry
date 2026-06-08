namespace Microsoft.SharePoint;

internal static class SPEdgeHeaderCacheManagerInitializer
{
	private static readonly SPEdgeHeaderCacheManager _cache = new SPEdgeHeaderCacheManager();

	internal static SPEdgeHeaderCacheManager Cache => _cache;
}
