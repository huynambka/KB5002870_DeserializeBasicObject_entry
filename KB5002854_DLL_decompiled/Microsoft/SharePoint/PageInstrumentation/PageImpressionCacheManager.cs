namespace Microsoft.SharePoint.PageInstrumentation;

internal class PageImpressionCacheManager
{
	private static PageImpressionCacheManager _PICacheMgr;

	private static object _InstanceCreatorLock = new object();

	private IPageImpressionListCache cache;

	internal PageImpressionCacheManager()
	{
		cache = new PageImpressionListBloomCache();
	}

	public bool NeedLogging(byte[] listHash)
	{
		return cache.NeedLogging(listHash);
	}

	public static PageImpressionCacheManager GetInstance()
	{
		if (_PICacheMgr == null)
		{
			lock (_InstanceCreatorLock)
			{
				if (_PICacheMgr == null)
				{
					_PICacheMgr = new PageImpressionCacheManager();
				}
			}
		}
		return _PICacheMgr;
	}
}
