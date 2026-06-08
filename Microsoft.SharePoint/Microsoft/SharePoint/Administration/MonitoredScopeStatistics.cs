using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200005B RID: 91
	internal class MonitoredScopeStatistics : SPSimpleUsageEvent
	{
		// Token: 0x0600037C RID: 892 RVA: 0x00077A14 File Offset: 0x00075C14
		public MonitoredScopeStatistics(Guid pAppRequestId, int pClaimCount, long pCpuCycles, int pCurrentOperationCount, double pExecutionTimeMilliseconds, string pFileLevel, int pHostBlobDataCount, long pMemoryUsage, string pName, string pOtherData, int pServiceCallCount, int pSPRequestCount, int pSqlQueryCount, long pSqlQueryTimeMilliseconds, int pWebPartEventCount, long pULSTagId)
		{
			this.AppRequestId = pAppRequestId;
			this.ClaimCount = pClaimCount;
			this.CpuCycles = pCpuCycles;
			this.CurrentOperationCount = pCurrentOperationCount;
			this.ExecutionTimeMilliseconds = pExecutionTimeMilliseconds;
			this.FileLevel = pFileLevel;
			this.HostBlobDataCount = pHostBlobDataCount;
			this.MemoryUsage = pMemoryUsage;
			this.Name = pName;
			this.OtherData = pOtherData;
			this.ServiceCallCount = pServiceCallCount;
			this.SPRequestCount = pSPRequestCount;
			this.SqlQueryCount = pSqlQueryCount;
			this.SqlQueryTimeMilliseconds = pSqlQueryTimeMilliseconds;
			this.WebPartEventCount = pWebPartEventCount;
			this.ULSTagId = pULSTagId;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00077AA4 File Offset: 0x00075CA4
		internal MonitoredScopeStatistics()
		{
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00077AAC File Offset: 0x00075CAC
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "AppRequestId", this.AppRequestId },
					{ "ClaimCount", this.ClaimCount },
					{ "CpuCycles", this.CpuCycles },
					{ "CurrentOperationCount", this.CurrentOperationCount },
					{ "ExecutionTimeMilliseconds", this.ExecutionTimeMilliseconds },
					{ "FileLevel", this.FileLevel },
					{ "HostBlobDataCount", this.HostBlobDataCount },
					{ "MemoryUsage", this.MemoryUsage },
					{ "Name", this.Name },
					{ "OtherData", this.OtherData },
					{ "ServiceCallCount", this.ServiceCallCount },
					{ "SPRequestCount", this.SPRequestCount },
					{ "SqlQueryCount", this.SqlQueryCount },
					{ "SqlQueryTimeMilliseconds", this.SqlQueryTimeMilliseconds },
					{ "WebPartEventCount", this.WebPartEventCount },
					{ "ULSTagId", this.ULSTagId }
				};
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00077C11 File Offset: 0x00075E11
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("MonitoredScopeStatistics", this.PropertyDictionary);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00077C24 File Offset: 0x00075E24
		public static void WriteLog(Guid pAppRequestId, int pClaimCount, long pCpuCycles, int pCurrentOperationCount, double pExecutionTimeMilliseconds, string pFileLevel, int pHostBlobDataCount, long pMemoryUsage, string pName, string pOtherData, int pServiceCallCount, int pSPRequestCount, int pSqlQueryCount, long pSqlQueryTimeMilliseconds, int pWebPartEventCount, long pULSTagId)
		{
			SPSimpleUsageEventLog.WriteLog("MonitoredScopeStatistics", new Dictionary<string, object>
			{
				{ "AppRequestId", pAppRequestId },
				{ "ClaimCount", pClaimCount },
				{ "CpuCycles", pCpuCycles },
				{ "CurrentOperationCount", pCurrentOperationCount },
				{ "ExecutionTimeMilliseconds", pExecutionTimeMilliseconds },
				{ "FileLevel", pFileLevel },
				{ "HostBlobDataCount", pHostBlobDataCount },
				{ "MemoryUsage", pMemoryUsage },
				{ "Name", pName },
				{ "OtherData", pOtherData },
				{ "ServiceCallCount", pServiceCallCount },
				{ "SPRequestCount", pSPRequestCount },
				{ "SqlQueryCount", pSqlQueryCount },
				{ "SqlQueryTimeMilliseconds", pSqlQueryTimeMilliseconds },
				{ "WebPartEventCount", pWebPartEventCount },
				{ "ULSTagId", pULSTagId }
			});
		}

		// Token: 0x040001AF RID: 431
		internal Guid AppRequestId;

		// Token: 0x040001B0 RID: 432
		internal int ClaimCount;

		// Token: 0x040001B1 RID: 433
		internal long CpuCycles;

		// Token: 0x040001B2 RID: 434
		internal int CurrentOperationCount;

		// Token: 0x040001B3 RID: 435
		internal double ExecutionTimeMilliseconds;

		// Token: 0x040001B4 RID: 436
		internal string FileLevel;

		// Token: 0x040001B5 RID: 437
		internal int HostBlobDataCount;

		// Token: 0x040001B6 RID: 438
		internal long MemoryUsage;

		// Token: 0x040001B7 RID: 439
		internal string Name;

		// Token: 0x040001B8 RID: 440
		internal string OtherData;

		// Token: 0x040001B9 RID: 441
		internal int ServiceCallCount;

		// Token: 0x040001BA RID: 442
		internal int SPRequestCount;

		// Token: 0x040001BB RID: 443
		internal int SqlQueryCount;

		// Token: 0x040001BC RID: 444
		internal long SqlQueryTimeMilliseconds;

		// Token: 0x040001BD RID: 445
		internal int WebPartEventCount;

		// Token: 0x040001BE RID: 446
		internal long ULSTagId;
	}
}
