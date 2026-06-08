using System;
using System.Collections;
using System.Configuration;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EA4 RID: 11940
	internal abstract class PartCache
	{
		// Token: 0x0601CE20 RID: 118304 RVA: 0x009DD69A File Offset: 0x009DB89A
		protected PartCache(WebPart webPart)
		{
			this._page = webPart.Page;
			this._webpart = webPart;
		}

		// Token: 0x0601CE21 RID: 118305 RVA: 0x009DD6B8 File Offset: 0x009DB8B8
		internal static CacheType GetCacheType(WebPart webPart)
		{
			CacheType cacheType = CacheType.None;
			if (webPart != null && !webPart.IsDesignTime)
			{
				cacheType = PartCache.GetConfigCacheType();
				if (CacheType.CacheObject == cacheType && (HttpContext.Current == null || Guid.Empty == webPart._docId || webPart._cacheFileHash == null || SPFileLevel.Published != webPart._fileLevel || webPart.Web == null || webPart.Web.Site == null))
				{
					cacheType = CacheType.None;
				}
			}
			return cacheType;
		}

		// Token: 0x0601CE22 RID: 118306
		internal abstract void Add(string key, object data, TimeSpan timeout, bool allUsers);

		// Token: 0x0601CE23 RID: 118307
		internal abstract object Get(string key, bool allUsers);

		// Token: 0x0601CE24 RID: 118308
		internal abstract void InvalidateAll(bool allUsers);

		// Token: 0x0601CE25 RID: 118309
		internal abstract void Invalidate(string key, bool allUsers);

		// Token: 0x0601CE26 RID: 118310
		internal abstract void ClearCachedData(bool allUsers);

		// Token: 0x0601CE27 RID: 118311 RVA: 0x009DD71E File Offset: 0x009DB91E
		internal static void ResetConfigCacheType()
		{
			PartCache._gotConfigCacheType = false;
		}

		// Token: 0x0601CE28 RID: 118312 RVA: 0x009DD728 File Offset: 0x009DB928
		protected static CacheType GetConfigCacheType()
		{
			if (!PartCache._gotConfigCacheType)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (!PartCache._gotConfigCacheType)
					{
						PartCache._gotConfigCacheType = true;
						string text = null;
						IDictionary dictionary = (IDictionary)ConfigurationManager.GetSection("SharePoint/WebPartCache");
						Utility.InitializeFromDictionary(dictionary, "Storage", ref text);
						if (text == null)
						{
							PartCache._configcaCacheType = CacheType.None;
						}
						else
						{
							try
							{
								PartCache._configcaCacheType = (CacheType)Enum.Parse(typeof(CacheType), text, true);
							}
							catch (ArgumentException)
							{
								PartCache._configcaCacheType = CacheType.None;
							}
						}
					}
				}
			}
			return PartCache._configcaCacheType;
		}

		// Token: 0x040180C4 RID: 98500
		protected Page _page;

		// Token: 0x040180C5 RID: 98501
		protected WebPart _webpart;

		// Token: 0x040180C6 RID: 98502
		private static bool _gotConfigCacheType;

		// Token: 0x040180C7 RID: 98503
		private static CacheType _configcaCacheType = CacheType.None;
	}
}
