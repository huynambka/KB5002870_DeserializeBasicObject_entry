using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPResourceMeasureConstants
{
	internal const string cpuExecutionTime = "CPUExecutionTime";

	internal const string percentProcessorTime = "PercentProcessorTime";

	internal const string idlePercentProcessorTime = "IdlePercentProcessorTime";

	internal const string processVirtualBytes = "ProcessVirtualBytes";

	internal const string processHandleCount = "ProcessHandleCount";

	internal const string processThreadCount = "ProcessThreadCount";

	internal const string processIOBytes = "ProcessIOBytes";

	internal const string processCPUCycles = "ProcessCPUCycles";

	internal const string abnormalTerminationCount = "AbnormalProcessTerminationCount";

	internal const string criticalExceptionsCount = "CriticalExceptionCount";

	internal const string unhandledExceptionsCount = "UnhandledExceptionCount";

	internal const string unresponsiveProcessCount = "UnresponsiveprocessCount";

	internal const string processingTime = "ProcessingTime";

	internal const string invocationCount = "InvocationCount";

	internal const string sharePointDatabaseQueryTime = "SharePointDatabaseQueryTime";

	internal const string sharePointDatabaseQueryCount = "SharePointDatabaseQueryCount";

	public static string CpuExecutionTime => "CPUExecutionTime";

	public static string PercentProcessorTime => "PercentProcessorTime";

	public static string IdlePercentProcessorTime => "IdlePercentProcessorTime";

	public static string ProcessVirtualBytes => "ProcessVirtualBytes";

	public static string ProcessHandleCount => "ProcessHandleCount";

	public static string ProcessThreadCount => "ProcessThreadCount";

	public static string ProcessIOBytes => "ProcessIOBytes";

	public static string ProcessCPUCycles => "ProcessCPUCycles";

	public static string AbnormalTerminationCount => "AbnormalProcessTerminationCount";

	public static string CriticalExceptionsCount => "CriticalExceptionCount";

	public static string UnhandledExceptionsCount => "UnhandledExceptionCount";

	public static string UnresponsiveProcessCount => "UnresponsiveprocessCount";

	public static string ProcessingTime => "ProcessingTime";

	public static string InvocationCount => "InvocationCount";

	public static string SharePointDatabaseQueryTime => "SharePointDatabaseQueryTime";

	public static string SharePointDatabaseQueryCount => "SharePointDatabaseQueryCount";
}
