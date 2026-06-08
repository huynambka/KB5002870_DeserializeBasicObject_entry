namespace Microsoft.SharePoint;

internal static class SPEdgeHeaderLocalCacheInitializer
{
	private static readonly SPEdgeHeaderLocalCache _cache = new SPEdgeHeaderLocalCache();

	internal static SPEdgeHeaderLocalCache Cache => _cache;
}
