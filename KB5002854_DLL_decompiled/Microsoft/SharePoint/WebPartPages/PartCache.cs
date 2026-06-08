using System;
using System.Collections;
using System.Configuration;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal abstract class PartCache
{
	protected Page _page;

	protected WebPart _webpart;

	private static bool _gotConfigCacheType;

	private static CacheType _configcaCacheType = CacheType.None;

	protected PartCache(WebPart webPart)
	{
		_page = webPart.Page;
		_webpart = webPart;
	}

	internal static CacheType GetCacheType(WebPart webPart)
	{
		CacheType cacheType = CacheType.None;
		if (webPart != null && !webPart.IsDesignTime)
		{
			cacheType = GetConfigCacheType();
			if (CacheType.CacheObject == cacheType && (HttpContext.Current == null || Guid.Empty == webPart._docId || webPart._cacheFileHash == null || SPFileLevel.Published != webPart._fileLevel || webPart.Web == null || webPart.Web.Site == null))
			{
				cacheType = CacheType.None;
			}
		}
		return cacheType;
	}

	internal abstract void Add(string key, object data, TimeSpan timeout, bool allUsers);

	internal abstract object Get(string key, bool allUsers);

	internal abstract void InvalidateAll(bool allUsers);

	internal abstract void Invalidate(string key, bool allUsers);

	internal abstract void ClearCachedData(bool allUsers);

	internal static void ResetConfigCacheType()
	{
		_gotConfigCacheType = false;
	}

	protected static CacheType GetConfigCacheType()
	{
		if (!_gotConfigCacheType)
		{
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				if (!_gotConfigCacheType)
				{
					_gotConfigCacheType = true;
					string s = null;
					IDictionary dictionary = (IDictionary)ConfigurationManager.GetSection("SharePoint/WebPartCache");
					Utility.InitializeFromDictionary(dictionary, "Storage", ref s);
					if (s == null)
					{
						_configcaCacheType = CacheType.None;
					}
					else
					{
						try
						{
							_configcaCacheType = (CacheType)Enum.Parse(typeof(CacheType), s, ignoreCase: true);
						}
						catch (ArgumentException)
						{
							_configcaCacheType = CacheType.None;
						}
					}
				}
			}
		}
		return _configcaCacheType;
	}
}
