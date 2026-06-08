using System;

namespace Microsoft.Office.CompliancePolicy.Monitor;

internal static class DlpPolicyApplicationMonitor
{
	private static double darItemProcessingErrorAlertThreshold = 0.3;

	internal static void OnTaskEndPeriodicTask(PolicyApplicationMonitorManager monitorManager)
	{
		TimeSpan latencyValue = monitorManager.GetLatencyValue(DateTime.UtcNow - monitorManager.TaskStartTimeUtc);
		monitorManager.PerfCounterProvider.Increment("Dlp Periodic Task Internal Execution Cycles");
		monitorManager.PerfCounterProvider.Increment("Dlp Periodic Task Internal Success Rate Base");
		monitorManager.PerfCounterProvider.IncrementBy("Average Dlp Periodic Task Internal Processing Time/task", latencyValue.Ticks, "Average Dlp Periodic Task Internal Processing Time/task Base");
		if (monitorManager.TaskErrorInfo.HasError)
		{
			monitorManager.PerfCounterProvider.Increment("Dlp Periodic Task Internal Errors");
		}
		else
		{
			monitorManager.PerfCounterProvider.Increment("Dlp Periodic Task Internal Success Rate");
		}
		DarTriggerItemProcessingAlertIfNecessary(monitorManager);
	}

	internal static void OnTaskEndSyncUpdateTask(PolicyApplicationMonitorManager monitorManager)
	{
		TimeSpan latencyValue = monitorManager.GetLatencyValue(DateTime.UtcNow - monitorManager.TaskStartTimeUtc);
		monitorManager.PerfCounterProvider.Increment("Dlp Sync Update Task Internal Execution Cycles");
		monitorManager.PerfCounterProvider.Increment("Dlp Sync Update Task Internal Success Rate Base");
		monitorManager.PerfCounterProvider.IncrementBy("Average Dlp Sync Update Task Internal Processing Time/task", latencyValue.Ticks, "Average Dlp Sync Update Task Internal Processing Time/task Base");
		if (monitorManager.TaskErrorInfo.HasError)
		{
			monitorManager.PerfCounterProvider.Increment("Dlp Sync Update Task Internal Errors");
		}
		else
		{
			monitorManager.PerfCounterProvider.Increment("Dlp Sync Update Task Internal Success Rate");
		}
		DarTriggerItemProcessingAlertIfNecessary(monitorManager);
	}

	internal static void OnTaskErrorDar(PolicyApplicationMonitorManager monitorManager)
	{
		string text = null;
		switch (monitorManager.TaskErrorInfo.ErrorType)
		{
		case MonitorErrorType.GenericError:
			text = "UnifiedDlpPolicyApplication.DlpGenericError";
			break;
		case MonitorErrorType.PolicyLoadingError:
			text = "UnifiedDlpPolicyApplication.DlpPolicyLoadingError";
			break;
		case MonitorErrorType.PagedReaderQueryError:
			text = "UnifiedDlpPolicyApplication.DlpPagedReaderQueryError";
			break;
		}
		if (text != null)
		{
			string context = ((monitorManager.TaskErrorInfo.ErrorContextInfo != null) ? monitorManager.TaskErrorInfo.ErrorContextInfo : monitorManager.ConstructMonitorGenericContextInfo());
			monitorManager.AlertProvider.PublishEvent(text, monitorManager.TenantId, context, monitorManager.TaskErrorInfo.Exception);
		}
	}

	internal static void DarOnItemProcessingEnd(PolicyApplicationMonitorManager monitorManager)
	{
		TimeSpan latencyValue = monitorManager.GetLatencyValue(DateTime.UtcNow - monitorManager.ItemProcessingStartTimeUtc);
		monitorManager.PerfCounterProvider.Increment("Items Processed by DLP");
		if (monitorManager.ItemProcessingErrorInfo.HasError)
		{
			monitorManager.PerfCounterProvider.Increment("Items Failed to Be Processed by DLP");
		}
		else
		{
			monitorManager.PerfCounterProvider.Increment("Items Successfully Processed by DLP");
		}
		monitorManager.PerfCounterProvider.IncrementBy("Average Dlp Processing Time/item", latencyValue.Ticks, "Average Dlp Processing Time/item Base");
	}

	internal static void DarOnItemProcessingSkipped(PolicyApplicationMonitorManager monitorManager)
	{
		monitorManager.PerfCounterProvider.Increment("Items Skipped by DLP Processing");
	}

	internal static void DarOnActionApplied(PolicyApplicationMonitorManager monitorManager, bool isApply)
	{
		if (isApply)
		{
			monitorManager.PerfCounterProvider.Increment("Dlp Actions Applied/sec");
			monitorManager.PerfCounterProvider.Increment("Dlp Actions Applied");
		}
		else
		{
			monitorManager.PerfCounterProvider.Increment("Dlp Actions Undone/sec");
			monitorManager.PerfCounterProvider.Increment("Dlp Actions Undone");
		}
	}

	internal static void DarTriggerItemProcessingAlertIfNecessary(PolicyApplicationMonitorManager monitorManager)
	{
		if (monitorManager.ItemsProcessed != 0)
		{
			double num = (double)monitorManager.ItemProcessingFailures / (double)monitorManager.ItemsProcessed;
			if (num > darItemProcessingErrorAlertThreshold)
			{
				monitorManager.AlertProvider.PublishEvent("UnifiedDlpPolicyApplication.DlpItemProcessingError", monitorManager.TenantId, $"GenericContext:\r\n{monitorManager.ConstructMonitorGenericContextInfo()}\r\n AlertSpecificContext:\r\nErrorRate={num};ErrorItems={monitorManager.ItemProcessingFailures};ProcessedItems={monitorManager.ItemsProcessed}", monitorManager.ItemProcessingErrorInfo.Exception);
			}
		}
	}
}
