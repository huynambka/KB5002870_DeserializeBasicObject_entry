using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000A1 RID: 161
	internal class SiteFlagsUsageLog : SPSimpleUsageEvent
	{
		// Token: 0x060004DA RID: 1242 RVA: 0x00080A70 File Offset: 0x0007EC70
		public SiteFlagsUsageLog(long pUserId, Guid pSiteId, string pSiteUrl, string pPropertyName, long pPropertyOldValue, long pPropertyNewValue, string pProcessName, long pProcessId)
		{
			this.UserId = pUserId;
			this.SiteId = pSiteId;
			this.SiteUrl = pSiteUrl;
			this.PropertyName = pPropertyName;
			this.PropertyOldValue = pPropertyOldValue;
			this.PropertyNewValue = pPropertyNewValue;
			this.ProcessName = pProcessName;
			this.ProcessId = pProcessId;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00080AC0 File Offset: 0x0007ECC0
		internal SiteFlagsUsageLog()
		{
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x00080AC8 File Offset: 0x0007ECC8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "UserId", this.UserId },
					{ "SiteId", this.SiteId },
					{ "SiteUrl", this.SiteUrl },
					{ "PropertyName", this.PropertyName },
					{ "PropertyOldValue", this.PropertyOldValue },
					{ "PropertyNewValue", this.PropertyNewValue },
					{ "ProcessName", this.ProcessName },
					{ "ProcessId", this.ProcessId }
				};
			}
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00080B7D File Offset: 0x0007ED7D
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SiteFlagsUsageLog", this.PropertyDictionary);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00080B90 File Offset: 0x0007ED90
		public static void WriteLog(long pUserId, Guid pSiteId, string pSiteUrl, string pPropertyName, long pPropertyOldValue, long pPropertyNewValue, string pProcessName, long pProcessId)
		{
			SPSimpleUsageEventLog.WriteLog("SiteFlagsUsageLog", new Dictionary<string, object>
			{
				{ "UserId", pUserId },
				{ "SiteId", pSiteId },
				{ "SiteUrl", pSiteUrl },
				{ "PropertyName", pPropertyName },
				{ "PropertyOldValue", pPropertyOldValue },
				{ "PropertyNewValue", pPropertyNewValue },
				{ "ProcessName", pProcessName },
				{ "ProcessId", pProcessId }
			});
		}

		// Token: 0x0400046C RID: 1132
		internal long UserId;

		// Token: 0x0400046D RID: 1133
		internal Guid SiteId;

		// Token: 0x0400046E RID: 1134
		internal string SiteUrl;

		// Token: 0x0400046F RID: 1135
		internal string PropertyName;

		// Token: 0x04000470 RID: 1136
		internal long PropertyOldValue;

		// Token: 0x04000471 RID: 1137
		internal long PropertyNewValue;

		// Token: 0x04000472 RID: 1138
		internal string ProcessName;

		// Token: 0x04000473 RID: 1139
		internal long ProcessId;
	}
}
