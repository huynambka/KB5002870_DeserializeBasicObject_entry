using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000A3 RID: 163
	internal class ScheduledRetentionInsightsLog : SPSimpleUsageEvent
	{
		// Token: 0x060004E4 RID: 1252 RVA: 0x00080D00 File Offset: 0x0007EF00
		public ScheduledRetentionInsightsLog(Guid pTenantId, long pSizeCovered, long pSizeNotCovered, string pWorkload)
		{
			this.TenantId = pTenantId;
			this.SizeCovered = pSizeCovered;
			this.SizeNotCovered = pSizeNotCovered;
			this.Workload = pWorkload;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00080D25 File Offset: 0x0007EF25
		internal ScheduledRetentionInsightsLog()
		{
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00080D30 File Offset: 0x0007EF30
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "TenantId", this.TenantId },
					{ "SizeCovered", this.SizeCovered },
					{ "SizeNotCovered", this.SizeNotCovered },
					{ "Workload", this.Workload }
				};
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00080D97 File Offset: 0x0007EF97
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ScheduledRetentionInsightsLog", this.PropertyDictionary);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00080DAC File Offset: 0x0007EFAC
		public static void WriteLog(Guid pTenantId, long pSizeCovered, long pSizeNotCovered, string pWorkload)
		{
			SPSimpleUsageEventLog.WriteLog("ScheduledRetentionInsightsLog", new Dictionary<string, object>
			{
				{ "TenantId", pTenantId },
				{ "SizeCovered", pSizeCovered },
				{ "SizeNotCovered", pSizeNotCovered },
				{ "Workload", pWorkload }
			});
		}

		// Token: 0x04000477 RID: 1143
		internal Guid TenantId;

		// Token: 0x04000478 RID: 1144
		internal long SizeCovered;

		// Token: 0x04000479 RID: 1145
		internal long SizeNotCovered;

		// Token: 0x0400047A RID: 1146
		internal string Workload;
	}
}
