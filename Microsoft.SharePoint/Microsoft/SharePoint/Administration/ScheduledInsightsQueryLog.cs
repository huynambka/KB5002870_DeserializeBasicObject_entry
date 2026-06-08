using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200009F RID: 159
	internal class ScheduledInsightsQueryLog : SPSimpleUsageEvent
	{
		// Token: 0x060004D0 RID: 1232 RVA: 0x0008078F File Offset: 0x0007E98F
		public ScheduledInsightsQueryLog(Guid pTenantId, string pQueryName, string pSiteGroup, int pCount, long pSize)
		{
			this.TenantId = pTenantId;
			this.QueryName = pQueryName;
			this.SiteGroup = pSiteGroup;
			this.Count = pCount;
			this.Size = pSize;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x000807BC File Offset: 0x0007E9BC
		internal ScheduledInsightsQueryLog()
		{
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x000807C4 File Offset: 0x0007E9C4
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "TenantId", this.TenantId },
					{ "QueryName", this.QueryName },
					{ "SiteGroup", this.SiteGroup },
					{ "Count", this.Count },
					{ "Size", this.Size }
				};
			}
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0008083C File Offset: 0x0007EA3C
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ScheduledInsightsQueryLog", this.PropertyDictionary);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00080850 File Offset: 0x0007EA50
		public static void WriteLog(Guid pTenantId, string pQueryName, string pSiteGroup, int pCount, long pSize)
		{
			SPSimpleUsageEventLog.WriteLog("ScheduledInsightsQueryLog", new Dictionary<string, object>
			{
				{ "TenantId", pTenantId },
				{ "QueryName", pQueryName },
				{ "SiteGroup", pSiteGroup },
				{ "Count", pCount },
				{ "Size", pSize }
			});
		}

		// Token: 0x0400045F RID: 1119
		internal Guid TenantId;

		// Token: 0x04000460 RID: 1120
		internal string QueryName;

		// Token: 0x04000461 RID: 1121
		internal string SiteGroup;

		// Token: 0x04000462 RID: 1122
		internal int Count;

		// Token: 0x04000463 RID: 1123
		internal long Size;
	}
}
