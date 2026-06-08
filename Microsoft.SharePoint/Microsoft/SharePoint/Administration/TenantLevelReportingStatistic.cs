using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000068 RID: 104
	internal class TenantLevelReportingStatistic : SPSimpleUsageEvent
	{
		// Token: 0x060003BD RID: 957 RVA: 0x00078A59 File Offset: 0x00076C59
		public TenantLevelReportingStatistic(string pName, string pTenantId, double pValue, DateTime pLoggerRunTime)
		{
			this.Name = pName;
			this.TenantId = pTenantId;
			this.Value = pValue;
			this.LoggerRunTime = pLoggerRunTime;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00078A7E File Offset: 0x00076C7E
		internal TenantLevelReportingStatistic()
		{
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00078A88 File Offset: 0x00076C88
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Name", this.Name },
					{ "TenantId", this.TenantId },
					{ "Value", this.Value },
					{ "LoggerRunTime", this.LoggerRunTime }
				};
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00078AEA File Offset: 0x00076CEA
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("TenantLevelReportingStatistic", this.PropertyDictionary);
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00078AFC File Offset: 0x00076CFC
		public static void WriteLog(string pName, string pTenantId, double pValue, DateTime pLoggerRunTime)
		{
			SPSimpleUsageEventLog.WriteLog("TenantLevelReportingStatistic", new Dictionary<string, object>
			{
				{ "Name", pName },
				{ "TenantId", pTenantId },
				{ "Value", pValue },
				{ "LoggerRunTime", pLoggerRunTime }
			});
		}

		// Token: 0x040001F9 RID: 505
		internal string Name;

		// Token: 0x040001FA RID: 506
		internal string TenantId;

		// Token: 0x040001FB RID: 507
		internal double Value;

		// Token: 0x040001FC RID: 508
		internal DateTime LoggerRunTime;
	}
}
