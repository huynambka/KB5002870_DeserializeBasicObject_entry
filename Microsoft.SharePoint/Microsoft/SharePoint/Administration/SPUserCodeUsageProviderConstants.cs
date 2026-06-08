using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F79 RID: 8057
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class SPUserCodeUsageProviderConstants
	{
		// Token: 0x0400D04E RID: 53326
		internal const string SPUserCodeRequestsProviderName = "SandboxedRequests";

		// Token: 0x0400D04F RID: 53327
		internal const string SPUserCodeRequestsUsageProviderName = "SandboxedRequestsMonitoredData";

		// Token: 0x0400D050 RID: 53328
		internal const string UsagePidColumnName = "UsagePID";

		// Token: 0x0400D051 RID: 53329
		internal const string SiteIdColumnName = "SiteId";

		// Token: 0x0400D052 RID: 53330
		internal const string SolutionIdColumnName = "SolutionId";

		// Token: 0x0400D053 RID: 53331
		internal const string SolutionHashColumnName = "SolutionHash";

		// Token: 0x0400D054 RID: 53332
		internal const string RequestIdColumnName = "RequestId";

		// Token: 0x0400D055 RID: 53333
		internal const string TierColumnName = "Tier";

		// Token: 0x0400D056 RID: 53334
		internal const string WorkerPidColumnName = "WorkerPID";

		// Token: 0x0400D057 RID: 53335
		internal const string ProxyPidColumnName = "ProxyPID";

		// Token: 0x0400D058 RID: 53336
		internal const int MaxTierNameLength = 30;

		// Token: 0x0400D059 RID: 53337
		internal const int MaxSolutionHashNameLength = 44;

		// Token: 0x02001F7A RID: 8058
		internal enum UserCodeRequestsColumnPosition
		{
			// Token: 0x0400D05B RID: 53339
			UsagePid,
			// Token: 0x0400D05C RID: 53340
			SiteId,
			// Token: 0x0400D05D RID: 53341
			SolutionId,
			// Token: 0x0400D05E RID: 53342
			SolutionHash,
			// Token: 0x0400D05F RID: 53343
			RequestId,
			// Token: 0x0400D060 RID: 53344
			Tier,
			// Token: 0x0400D061 RID: 53345
			WorkerPid,
			// Token: 0x0400D062 RID: 53346
			ProxyPid
		}

		// Token: 0x02001F7B RID: 8059
		internal enum UserCodeRequestsMonitoredDataColumnPosition
		{
			// Token: 0x0400D064 RID: 53348
			UsagePid,
			// Token: 0x0400D065 RID: 53349
			SiteId,
			// Token: 0x0400D066 RID: 53350
			SolutionId,
			// Token: 0x0400D067 RID: 53351
			SolutionHash,
			// Token: 0x0400D068 RID: 53352
			RequestId,
			// Token: 0x0400D069 RID: 53353
			WorkerPid,
			// Token: 0x0400D06A RID: 53354
			ProxyPid,
			// Token: 0x0400D06B RID: 53355
			PercentProcessorTime,
			// Token: 0x0400D06C RID: 53356
			ProcessVirtualBytes,
			// Token: 0x0400D06D RID: 53357
			ProcessHandleCount,
			// Token: 0x0400D06E RID: 53358
			ProcessThreadCount,
			// Token: 0x0400D06F RID: 53359
			ProcessIOBytes,
			// Token: 0x0400D070 RID: 53360
			CpuExecutionTime,
			// Token: 0x0400D071 RID: 53361
			ProcessCpuCycles,
			// Token: 0x0400D072 RID: 53362
			AbnormalTerminationCount,
			// Token: 0x0400D073 RID: 53363
			CriticalExceptionsCount,
			// Token: 0x0400D074 RID: 53364
			UnhandledExceptionsCount,
			// Token: 0x0400D075 RID: 53365
			UnresponsiveProcessCount
		}
	}
}
