using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000045 RID: 69
	internal class AnalyticsUsageEntryUserIdMismatch : SPSimpleUsageEvent
	{
		// Token: 0x0600030E RID: 782 RVA: 0x0007591B File Offset: 0x00073B1B
		public AnalyticsUsageEntryUserIdMismatch(bool pAnonymous)
		{
			this.Anonymous = pAnonymous;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0007592A File Offset: 0x00073B2A
		internal AnalyticsUsageEntryUserIdMismatch()
		{
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000310 RID: 784 RVA: 0x00075934 File Offset: 0x00073B34
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object> { { "Anonymous", this.Anonymous } };
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0007595E File Offset: 0x00073B5E
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("AnalyticsUsageEntryUserIdMismatch", this.PropertyDictionary);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00075970 File Offset: 0x00073B70
		public static void WriteLog(bool pAnonymous)
		{
			SPSimpleUsageEventLog.WriteLog("AnalyticsUsageEntryUserIdMismatch", new Dictionary<string, object> { { "Anonymous", pAnonymous } });
		}

		// Token: 0x04000119 RID: 281
		internal bool Anonymous;
	}
}
