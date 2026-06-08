using System;

namespace Microsoft.Office.CompliancePolicy.Monitor;

internal static class TaskGeneratorMonitor
{
	internal static void OnTaskEndTaskGenerator(PolicyApplicationMonitorManager monitorManager)
	{
		TimeSpan latencyValue = monitorManager.GetLatencyValue(DateTime.UtcNow - monitorManager.TaskStartTimeUtc);
		monitorManager.PerfCounterProvider.Increment("Task Generator Internal Execution Cycles");
		monitorManager.PerfCounterProvider.Increment("Task Generator Internal Success Rate Base");
		monitorManager.PerfCounterProvider.IncrementBy("Average Task Generator Internal Processing Time/task", latencyValue.Ticks, "Average Task Generator Internal Processing Time/task Base");
		if (monitorManager.TaskErrorInfo.HasError)
		{
			monitorManager.PerfCounterProvider.Increment("Task Generator Internal Errors");
		}
		else
		{
			monitorManager.PerfCounterProvider.Increment("Task Generator Internal Success Rate");
		}
	}

	internal static void OnTaskErrorDar(PolicyApplicationMonitorManager monitorManager)
	{
		string text = null;
		MonitorErrorType errorType = monitorManager.TaskErrorInfo.ErrorType;
		if (errorType == MonitorErrorType.TaskGenerateError)
		{
			text = "UnifiedPolicy.TaskGeneratorError";
		}
		if (text != null)
		{
			string context = ((monitorManager.TaskErrorInfo.ErrorContextInfo != null) ? monitorManager.TaskErrorInfo.ErrorContextInfo : monitorManager.ConstructMonitorGenericContextInfo());
			monitorManager.AlertProvider.PublishEvent(text, monitorManager.TenantId, context, monitorManager.TaskErrorInfo.Exception);
		}
	}
}
