using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPUserCodeUsageProviderConstants
{
	internal enum UserCodeRequestsColumnPosition
	{
		UsagePid,
		SiteId,
		SolutionId,
		SolutionHash,
		RequestId,
		Tier,
		WorkerPid,
		ProxyPid
	}

	internal enum UserCodeRequestsMonitoredDataColumnPosition
	{
		UsagePid,
		SiteId,
		SolutionId,
		SolutionHash,
		RequestId,
		WorkerPid,
		ProxyPid,
		PercentProcessorTime,
		ProcessVirtualBytes,
		ProcessHandleCount,
		ProcessThreadCount,
		ProcessIOBytes,
		CpuExecutionTime,
		ProcessCpuCycles,
		AbnormalTerminationCount,
		CriticalExceptionsCount,
		UnhandledExceptionsCount,
		UnresponsiveProcessCount
	}

	internal const string SPUserCodeRequestsProviderName = "SandboxedRequests";

	internal const string SPUserCodeRequestsUsageProviderName = "SandboxedRequestsMonitoredData";

	internal const string UsagePidColumnName = "UsagePID";

	internal const string SiteIdColumnName = "SiteId";

	internal const string SolutionIdColumnName = "SolutionId";

	internal const string SolutionHashColumnName = "SolutionHash";

	internal const string RequestIdColumnName = "RequestId";

	internal const string TierColumnName = "Tier";

	internal const string WorkerPidColumnName = "WorkerPID";

	internal const string ProxyPidColumnName = "ProxyPID";

	internal const int MaxTierNameLength = 30;

	internal const int MaxSolutionHashNameLength = 44;
}
