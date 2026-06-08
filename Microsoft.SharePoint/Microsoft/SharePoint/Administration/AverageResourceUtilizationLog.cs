using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200009D RID: 157
	internal class AverageResourceUtilizationLog : SPSimpleUsageEvent
	{
		// Token: 0x060004C6 RID: 1222 RVA: 0x0008004C File Offset: 0x0007E24C
		public AverageResourceUtilizationLog(string pServerName, string pDatabaseName, string pSPROCName, string pQueryHash, string pSQLQueryText, long pIntervalId, long pPlanId, long pQueryId, DateTime pQueryStartTime, DateTime pQueryEndTime, double pAverageLogBytesUsed, double pAverageNumPhysicalIOReads, double pAverageQueryMaxUsedMemory, double pAverageLogicalIOReads, double pAverageDuration, long pCountofCompiles, long pCountofExecutions, double pAverageCompileDuration, double pAverageCPUUsage, double pAverageLogicalWrites, double pAverageTempDBSpaceUsed, double pAverageRowCount)
		{
			this.ServerName = pServerName;
			this.DatabaseName = pDatabaseName;
			this.SPROCName = pSPROCName;
			this.QueryHash = pQueryHash;
			this.SQLQueryText = pSQLQueryText;
			this.IntervalId = pIntervalId;
			this.PlanId = pPlanId;
			this.QueryId = pQueryId;
			this.QueryStartTime = pQueryStartTime;
			this.QueryEndTime = pQueryEndTime;
			this.AverageLogBytesUsed = pAverageLogBytesUsed;
			this.AverageNumPhysicalIOReads = pAverageNumPhysicalIOReads;
			this.AverageQueryMaxUsedMemory = pAverageQueryMaxUsedMemory;
			this.AverageLogicalIOReads = pAverageLogicalIOReads;
			this.AverageDuration = pAverageDuration;
			this.CountofCompiles = pCountofCompiles;
			this.CountofExecutions = pCountofExecutions;
			this.AverageCompileDuration = pAverageCompileDuration;
			this.AverageCPUUsage = pAverageCPUUsage;
			this.AverageLogicalWrites = pAverageLogicalWrites;
			this.AverageTempDBSpaceUsed = pAverageTempDBSpaceUsed;
			this.AverageRowCount = pAverageRowCount;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0008010C File Offset: 0x0007E30C
		internal AverageResourceUtilizationLog()
		{
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x00080114 File Offset: 0x0007E314
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ServerName", this.ServerName },
					{ "DatabaseName", this.DatabaseName },
					{ "SPROCName", this.SPROCName },
					{ "QueryHash", this.QueryHash },
					{ "SQLQueryText", this.SQLQueryText },
					{ "IntervalId", this.IntervalId },
					{ "PlanId", this.PlanId },
					{ "QueryId", this.QueryId },
					{ "QueryStartTime", this.QueryStartTime },
					{ "QueryEndTime", this.QueryEndTime },
					{ "AverageLogBytesUsed", this.AverageLogBytesUsed },
					{ "AverageNumPhysicalIOReads", this.AverageNumPhysicalIOReads },
					{ "AverageQueryMaxUsedMemory", this.AverageQueryMaxUsedMemory },
					{ "AverageLogicalIOReads", this.AverageLogicalIOReads },
					{ "AverageDuration", this.AverageDuration },
					{ "CountofCompiles", this.CountofCompiles },
					{ "CountofExecutions", this.CountofExecutions },
					{ "AverageCompileDuration", this.AverageCompileDuration },
					{ "AverageCPUUsage", this.AverageCPUUsage },
					{ "AverageLogicalWrites", this.AverageLogicalWrites },
					{ "AverageTempDBSpaceUsed", this.AverageTempDBSpaceUsed },
					{ "AverageRowCount", this.AverageRowCount }
				};
			}
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x000802F3 File Offset: 0x0007E4F3
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("AverageResourceUtilizationLog", this.PropertyDictionary);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00080308 File Offset: 0x0007E508
		public static void WriteLog(string pServerName, string pDatabaseName, string pSPROCName, string pQueryHash, string pSQLQueryText, long pIntervalId, long pPlanId, long pQueryId, DateTime pQueryStartTime, DateTime pQueryEndTime, double pAverageLogBytesUsed, double pAverageNumPhysicalIOReads, double pAverageQueryMaxUsedMemory, double pAverageLogicalIOReads, double pAverageDuration, long pCountofCompiles, long pCountofExecutions, double pAverageCompileDuration, double pAverageCPUUsage, double pAverageLogicalWrites, double pAverageTempDBSpaceUsed, double pAverageRowCount)
		{
			SPSimpleUsageEventLog.WriteLog("AverageResourceUtilizationLog", new Dictionary<string, object>
			{
				{ "ServerName", pServerName },
				{ "DatabaseName", pDatabaseName },
				{ "SPROCName", pSPROCName },
				{ "QueryHash", pQueryHash },
				{ "SQLQueryText", pSQLQueryText },
				{ "IntervalId", pIntervalId },
				{ "PlanId", pPlanId },
				{ "QueryId", pQueryId },
				{ "QueryStartTime", pQueryStartTime },
				{ "QueryEndTime", pQueryEndTime },
				{ "AverageLogBytesUsed", pAverageLogBytesUsed },
				{ "AverageNumPhysicalIOReads", pAverageNumPhysicalIOReads },
				{ "AverageQueryMaxUsedMemory", pAverageQueryMaxUsedMemory },
				{ "AverageLogicalIOReads", pAverageLogicalIOReads },
				{ "AverageDuration", pAverageDuration },
				{ "CountofCompiles", pCountofCompiles },
				{ "CountofExecutions", pCountofExecutions },
				{ "AverageCompileDuration", pAverageCompileDuration },
				{ "AverageCPUUsage", pAverageCPUUsage },
				{ "AverageLogicalWrites", pAverageLogicalWrites },
				{ "AverageTempDBSpaceUsed", pAverageTempDBSpaceUsed },
				{ "AverageRowCount", pAverageRowCount }
			});
		}

		// Token: 0x0400043A RID: 1082
		internal string ServerName;

		// Token: 0x0400043B RID: 1083
		internal string DatabaseName;

		// Token: 0x0400043C RID: 1084
		internal string SPROCName;

		// Token: 0x0400043D RID: 1085
		internal string QueryHash;

		// Token: 0x0400043E RID: 1086
		internal string SQLQueryText;

		// Token: 0x0400043F RID: 1087
		internal long IntervalId;

		// Token: 0x04000440 RID: 1088
		internal long PlanId;

		// Token: 0x04000441 RID: 1089
		internal long QueryId;

		// Token: 0x04000442 RID: 1090
		internal DateTime QueryStartTime;

		// Token: 0x04000443 RID: 1091
		internal DateTime QueryEndTime;

		// Token: 0x04000444 RID: 1092
		internal double AverageLogBytesUsed;

		// Token: 0x04000445 RID: 1093
		internal double AverageNumPhysicalIOReads;

		// Token: 0x04000446 RID: 1094
		internal double AverageQueryMaxUsedMemory;

		// Token: 0x04000447 RID: 1095
		internal double AverageLogicalIOReads;

		// Token: 0x04000448 RID: 1096
		internal double AverageDuration;

		// Token: 0x04000449 RID: 1097
		internal long CountofCompiles;

		// Token: 0x0400044A RID: 1098
		internal long CountofExecutions;

		// Token: 0x0400044B RID: 1099
		internal double AverageCompileDuration;

		// Token: 0x0400044C RID: 1100
		internal double AverageCPUUsage;

		// Token: 0x0400044D RID: 1101
		internal double AverageLogicalWrites;

		// Token: 0x0400044E RID: 1102
		internal double AverageTempDBSpaceUsed;

		// Token: 0x0400044F RID: 1103
		internal double AverageRowCount;
	}
}
