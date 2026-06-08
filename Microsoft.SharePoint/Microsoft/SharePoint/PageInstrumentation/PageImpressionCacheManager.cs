using System;

namespace Microsoft.SharePoint.PageInstrumentation
{
	// Token: 0x020038CA RID: 14538
	internal class PageImpressionCacheManager
	{
		// Token: 0x06021ADA RID: 137946 RVA: 0x00BBE016 File Offset: 0x00BBC216
		internal PageImpressionCacheManager()
		{
			this.cache = new PageImpressionListBloomCache();
		}

		// Token: 0x06021ADB RID: 137947 RVA: 0x00BBE029 File Offset: 0x00BBC229
		public bool NeedLogging(byte[] listHash)
		{
			return this.cache.NeedLogging(listHash);
		}

		// Token: 0x06021ADC RID: 137948 RVA: 0x00BBE038 File Offset: 0x00BBC238
		public static PageImpressionCacheManager GetInstance()
		{
			if (PageImpressionCacheManager._PICacheMgr == null)
			{
				lock (PageImpressionCacheManager._InstanceCreatorLock)
				{
					if (PageImpressionCacheManager._PICacheMgr == null)
					{
						PageImpressionCacheManager._PICacheMgr = new PageImpressionCacheManager();
					}
				}
			}
			return PageImpressionCacheManager._PICacheMgr;
		}

		// Token: 0x0401B159 RID: 110937
		private static PageImpressionCacheManager _PICacheMgr;

		// Token: 0x0401B15A RID: 110938
		private static object _InstanceCreatorLock = new object();

		// Token: 0x0401B15B RID: 110939
		private IPageImpressionListCache cache;
	}
}
