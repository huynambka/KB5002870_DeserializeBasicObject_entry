using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000B0 RID: 176
	internal class ComplianceTagWorkloadInfoLog : SPSimpleUsageEvent
	{
		// Token: 0x06000525 RID: 1317 RVA: 0x00082D26 File Offset: 0x00080F26
		public ComplianceTagWorkloadInfoLog(Guid pTenantId, Guid pTagId, string pTagName, string pWorkload, long pCount)
		{
			this.TenantId = pTenantId;
			this.TagId = pTagId;
			this.TagName = pTagName;
			this.Workload = pWorkload;
			this.Count = pCount;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00082D53 File Offset: 0x00080F53
		internal ComplianceTagWorkloadInfoLog()
		{
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x00082D5C File Offset: 0x00080F5C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "TenantId", this.TenantId },
					{ "TagId", this.TagId },
					{ "TagName", this.TagName },
					{ "Workload", this.Workload },
					{ "Count", this.Count }
				};
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00082DD4 File Offset: 0x00080FD4
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ComplianceTagWorkloadInfoLog", this.PropertyDictionary);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00082DE8 File Offset: 0x00080FE8
		public static void WriteLog(Guid pTenantId, Guid pTagId, string pTagName, string pWorkload, long pCount)
		{
			SPSimpleUsageEventLog.WriteLog("ComplianceTagWorkloadInfoLog", new Dictionary<string, object>
			{
				{ "TenantId", pTenantId },
				{ "TagId", pTagId },
				{ "TagName", pTagName },
				{ "Workload", pWorkload },
				{ "Count", pCount }
			});
		}

		// Token: 0x04000516 RID: 1302
		internal Guid TenantId;

		// Token: 0x04000517 RID: 1303
		internal Guid TagId;

		// Token: 0x04000518 RID: 1304
		internal string TagName;

		// Token: 0x04000519 RID: 1305
		internal string Workload;

		// Token: 0x0400051A RID: 1306
		internal long Count;
	}
}
