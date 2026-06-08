using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200008B RID: 139
	public class TaxonomyCacheStatisticsLog : SPSimpleUsageEvent
	{
		// Token: 0x0600046C RID: 1132 RVA: 0x0007DA70 File Offset: 0x0007BC70
		public TaxonomyCacheStatisticsLog(string pItemType, long pTotalLookups, long pCacheHits, long pCacheMisses, long pTotalLookupMilliseconds)
		{
			this.ItemType = pItemType;
			this.TotalLookups = pTotalLookups;
			this.CacheHits = pCacheHits;
			this.CacheMisses = pCacheMisses;
			this.TotalLookupMilliseconds = pTotalLookupMilliseconds;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0007DA9D File Offset: 0x0007BC9D
		internal TaxonomyCacheStatisticsLog()
		{
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0007DAA8 File Offset: 0x0007BCA8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ItemType", this.ItemType },
					{ "TotalLookups", this.TotalLookups },
					{ "CacheHits", this.CacheHits },
					{ "CacheMisses", this.CacheMisses },
					{ "TotalLookupMilliseconds", this.TotalLookupMilliseconds }
				};
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0007DB25 File Offset: 0x0007BD25
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("TaxonomyCacheStatisticsLog", this.PropertyDictionary);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0007DB38 File Offset: 0x0007BD38
		public static void WriteLog(string pItemType, long pTotalLookups, long pCacheHits, long pCacheMisses, long pTotalLookupMilliseconds)
		{
			SPSimpleUsageEventLog.WriteLog("TaxonomyCacheStatisticsLog", new Dictionary<string, object>
			{
				{ "ItemType", pItemType },
				{ "TotalLookups", pTotalLookups },
				{ "CacheHits", pCacheHits },
				{ "CacheMisses", pCacheMisses },
				{ "TotalLookupMilliseconds", pTotalLookupMilliseconds }
			});
		}

		// Token: 0x04000387 RID: 903
		internal string ItemType;

		// Token: 0x04000388 RID: 904
		internal long TotalLookups;

		// Token: 0x04000389 RID: 905
		internal long CacheHits;

		// Token: 0x0400038A RID: 906
		internal long CacheMisses;

		// Token: 0x0400038B RID: 907
		internal long TotalLookupMilliseconds;
	}
}
