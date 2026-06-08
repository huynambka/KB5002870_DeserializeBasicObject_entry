using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPExecutionLog : ExecutionLog
{
	private static HashSet<string> monitoredEvents = new HashSet<string>
	{
		"BindingTask3", "BindingTask13", "BindingTask14", "BindingTask16", "BindingTask17", "ComplianceService5", "ComplianceService6", "ComplianceService8", "PolicyConfigChangeEventHandler0", "PolicyConfigChangeEventHandler14",
		"DarTask2", "DarTask4", "DarTask5", "DarTask7", "TaskGenerator2", "TaskGenerator7"
	};

	private SPReliabilityMonitor reliableMonitor;

	private ULSCat ulsTagName;

	public SPExecutionLog()
		: this(null)
	{
	}

	internal SPExecutionLog(ULSCat ulsTag)
	{
		ulsTagName = ((ulsTag == null) ? ULSCat.msoulscat_DLC_Policy : ulsTag);
	}

	public override void LogOneEntry(string client, string correlationId, EventType eventType, string contextData, Exception exception)
	{
		string text = ((exception != null) ? ("Exception: " + exception.ToString()) : string.Empty);
		ULS.SendTraceTag(4206817u, ulsTagName, ConvertUlsTraceLevel(eventType), "{0}:{1} {2}", (client == null) ? "SharePoint" : client, contextData, text);
		if (eventType == EventType.Error || eventType == EventType.CriticalError)
		{
			ULSEvent.eventDlcCompliancePlaformProcessingError_sssss.Send(string.IsNullOrEmpty(client) ? Guid.Empty.ToString() : client, string.IsNullOrEmpty(correlationId) ? string.Empty : correlationId, string.IsNullOrEmpty(contextData) ? string.Empty : contextData, string.Empty, (exception != null) ? exception.ToString() : string.Empty);
		}
	}

	public override void LogInformation(string client, string tenantId, string correlationId, string contextData, params KeyValuePair<string, object>[] customData)
	{
		ULS.SendTraceTag(6094937u, ulsTagName, ULSTraceLevel.Medium, GetLogString(client, tenantId, correlationId, contextData, null, customData));
	}

	public override void LogVerbose(string client, string tenantId, string correlationId, string contextData, params KeyValuePair<string, object>[] customData)
	{
		ULS.SendTraceTag(6094938u, ulsTagName, ULSTraceLevel.Verbose, GetLogString(client, tenantId, correlationId, contextData, null, customData));
	}

	public override void LogWarnining(string client, string tenantId, string correlationId, string contextData, params KeyValuePair<string, object>[] customData)
	{
		ULS.SendTraceTag(6094939u, ulsTagName, ULSTraceLevel.Medium, GetLogString(client, tenantId, correlationId, contextData, null, customData));
	}

	public override void LogError(string client, string tenantId, string correlationId, Exception exception, string contextData, params KeyValuePair<string, object>[] customData)
	{
		ULS.SendTraceWithCallStackTag(6094940u, ulsTagName, ULSTraceLevel.Unexpected, GetLogString(client, tenantId, correlationId, contextData, exception, customData));
		if (customData != null && customData.Any((KeyValuePair<string, object> pair) => pair.Key == "Tag" && IsMonitored(pair.Value.ToString())))
		{
			ULSEvent.eventDlcCompliancePlaformProcessingError_sssss.Send(string.IsNullOrEmpty(tenantId) ? Guid.Empty.ToString() : tenantId, string.IsNullOrEmpty(correlationId) ? string.Empty : correlationId, string.IsNullOrEmpty(contextData) ? string.Empty : contextData, GetCustomDataString(customData), (exception != null) ? exception.ToString() : string.Empty);
		}
	}

	public override void LogOneEntry(string client, string tenantId, string correlationId, EventType eventType, string tag, string contextData, Exception exception, params KeyValuePair<string, object>[] customData)
	{
		ULS.SendTraceTag(4801300u, ulsTagName, ConvertUlsTraceLevel(eventType), GetLogString((client == null) ? "SharePoint" : client, tenantId, correlationId, contextData, exception, customData));
		if (eventType == EventType.Error || eventType == EventType.CriticalError)
		{
			ULSEvent.eventDlcCompliancePlaformProcessingError_sssss.Send(string.IsNullOrEmpty(tenantId) ? Guid.Empty.ToString() : tenantId, string.IsNullOrEmpty(correlationId) ? string.Empty : correlationId, string.IsNullOrEmpty(contextData) ? string.Empty : contextData, GetCustomDataString(customData), (exception != null) ? exception.ToString() : string.Empty);
		}
	}

	public override void LogOneEntry(uint tagId, string client, string tenantId, string correlationId, EventType eventType, string tag, string contextData, Exception exception, params KeyValuePair<string, object>[] customData)
	{
		ULS.SendTraceTag(tagId, ulsTagName, ConvertUlsTraceLevel(eventType), GetLogString((client == null) ? "SharePoint" : client, tenantId, correlationId, contextData, exception, customData));
		if (eventType == EventType.Error || eventType == EventType.CriticalError)
		{
			ULSEvent.eventDlcCompliancePlaformProcessingError_sssss.Send(string.IsNullOrEmpty(tenantId) ? Guid.Empty.ToString() : tenantId, string.IsNullOrEmpty(correlationId) ? string.Empty : correlationId, string.IsNullOrEmpty(contextData) ? string.Empty : contextData, GetCustomDataString(customData), (exception != null) ? exception.ToString() : string.Empty);
		}
	}

	public override void LogReliabilityStart(string client, string tenantId, string correlationId, string contextData, params KeyValuePair<string, object>[] customData)
	{
		DisposeReliabilityMonitor();
		CreateNewReliabilityMonitor(client, tenantId, correlationId, contextData, customData);
	}

	public override void LogReliabilityEnd(string client, string tenantId, string correlationId, string contextData, Exception exception = null, params KeyValuePair<string, object>[] customData)
	{
		DisposeReliabilityMonitor();
	}

	public override void LogReliabilityResult(string client, string tenantId, string correlationId, string contextData, Exception exception = null, params KeyValuePair<string, object>[] customData)
	{
		EnsureReliabilityMonitor(client, tenantId, correlationId, contextData, customData);
		if (exception != null)
		{
			LogReliabilityFailure(exception);
		}
		else
		{
			string resultDetail = MonitorDetailMessage(tenantId, correlationId, includeExecutionResult: true, customData);
			if (ExtractDarTaskExecutionResult(customData, out var result))
			{
				LogReliabilityExecutionResult(result, resultDetail);
			}
			else
			{
				reliableMonitor.Success();
			}
		}
		DisposeReliabilityMonitor();
	}

	public override string GetSyncCorrelationId(WorkItemBase workItem)
	{
		return ULS.CorrelationGetVisibleID().ToString();
	}

	public override string GetDarCorrelationId(DarTask darTask)
	{
		return ULS.CorrelationGetVisibleID().ToString();
	}

	private string MonitorDetailMessage(string tenantId, string correlationId, bool includeExecutionResult, params KeyValuePair<string, object>[] customData)
	{
		ExtractDarTaskId(customData, out var taskId);
		if (includeExecutionResult)
		{
			ExtractDarTaskExecutionResult(customData, out var result);
			return string.Format(CultureInfo.InvariantCulture, "DlpBindingTask: MsoTenantId:{0};CorrelationId:{1};TaskId:{2}.TaskResult:{3}", tenantId, correlationId, taskId, result.ToString());
		}
		return string.Format(CultureInfo.InvariantCulture, "DlpBindingTask: MsoTenantId:{0};CorrelationId:{1};TaskId:{2}", new object[3] { tenantId, correlationId, taskId });
	}

	private bool ExtractDarTaskExecutionResult(KeyValuePair<string, object>[] customData, out DarTaskExecutionResult result)
	{
		bool result2 = false;
		result = DarTaskExecutionResult.Completed;
		if (customData != null && customData.Count() > 0)
		{
			for (int i = 0; i < customData.Length; i++)
			{
				KeyValuePair<string, object> keyValuePair = customData[i];
				if (ExecutionLog.DarTaskResultTypeName.Equals(keyValuePair.Key, StringComparison.InvariantCultureIgnoreCase))
				{
					if (keyValuePair.Value is DarTaskExecutionResult)
					{
						result = (DarTaskExecutionResult)keyValuePair.Value;
						result2 = true;
					}
					else if (keyValuePair.Value is string)
					{
						result2 = Enum.TryParse<DarTaskExecutionResult>((string)keyValuePair.Value, out result);
					}
				}
			}
		}
		return result2;
	}

	private bool ExtractDarTaskId(KeyValuePair<string, object>[] customData, out string taskId)
	{
		taskId = string.Empty;
		if (customData == null)
		{
			return false;
		}
		bool result = false;
		KeyValuePair<string, object> keyValuePair = customData.FirstOrDefault((KeyValuePair<string, object> x) => ExecutionLog.DarTaskIdName.Equals(x.Key, StringComparison.InvariantCultureIgnoreCase));
		if (!keyValuePair.Equals(default(KeyValuePair<string, object>)))
		{
			taskId = (string)keyValuePair.Value;
		}
		return result;
	}

	private void LogReliabilityFailure(Exception ex)
	{
		if (ex != null)
		{
			if (ex is SPException)
			{
				reliableMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9204833u), ex);
			}
			else
			{
				reliableMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9204834u), ex);
			}
		}
	}

	private void LogReliabilityExecutionResult(DarTaskExecutionResult result, string resultDetail)
	{
		switch (result)
		{
		case DarTaskExecutionResult.Completed:
			reliableMonitor.Success();
			break;
		case DarTaskExecutionResult.Yielded:
		case DarTaskExecutionResult.TransientError:
		case DarTaskExecutionResult.Cancelled:
		case DarTaskExecutionResult.Paused:
			reliableMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9204835u), string.Format(CultureInfo.InvariantCulture, "Dlp dar task is not complete. Detail:{0}", new object[1] { resultDetail }));
			break;
		default:
			reliableMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9204864u), string.Format(CultureInfo.InvariantCulture, "Dlp dar task failed. Detail:{0}", new object[1] { resultDetail }));
			break;
		}
	}

	private void CreateNewReliabilityMonitor(string client, string tenantId, string correlationId, string contextData, params KeyValuePair<string, object>[] customData)
	{
		string scenarioName = MonitorDetailMessage(tenantId, correlationId, includeExecutionResult: false, customData);
		Guid result = Guid.Empty;
		Guid.TryParse(tenantId, out result);
		reliableMonitor = new SPReliabilityMonitor(scenarioName, TaggingUtilities.ReserveTag(9204830u), TaggingUtilities.ReserveTag(9204831u), TaggingUtilities.ReserveTag(9204832u), string.Empty, result, null, null, (SPLogType)1);
	}

	private void EnsureReliabilityMonitor(string client, string tenantId, string correlationId, string contextData, params KeyValuePair<string, object>[] customData)
	{
		if (reliableMonitor == null)
		{
			CreateNewReliabilityMonitor(client, tenantId, correlationId, contextData, customData);
		}
	}

	private void DisposeReliabilityMonitor()
	{
		if (reliableMonitor != null)
		{
			SPReliabilityMonitorBase sPReliabilityMonitorBase = reliableMonitor;
			sPReliabilityMonitorBase.Dispose();
			reliableMonitor = null;
		}
	}

	private static string GetLogString(string client, string tenantId, string correlationId, string contextData, Exception exception, params KeyValuePair<string, object>[] customData)
	{
		string text = ((exception != null) ? ("Exception: " + exception.ToString()) : string.Empty);
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}; MsoTenantId: {2}; CorrelationId: {3}; CorCustom Data: {4} {5}", (client == null) ? "SharePoint" : client, contextData, tenantId, correlationId, GetCustomDataString(customData), text);
	}

	private static string GetCustomDataString(params KeyValuePair<string, object>[] customData)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (customData != null)
		{
			for (int i = 0; i < customData.Length; i++)
			{
				KeyValuePair<string, object> keyValuePair = customData[i];
				stringBuilder.AppendFormat("{0}={1}", keyValuePair.Key, keyValuePair.Value);
			}
		}
		return stringBuilder.ToString();
	}

	private static ULSTraceLevel ConvertUlsTraceLevel(EventType eventType)
	{
		return eventType switch
		{
			EventType.CriticalError => ULSTraceLevel.Unexpected, 
			EventType.Error => ULSTraceLevel.Unexpected, 
			EventType.Warning => ULSTraceLevel.High, 
			EventType.Information => ULSTraceLevel.Medium, 
			EventType.Verbose => ULSTraceLevel.Verbose, 
			_ => ULSTraceLevel.Medium, 
		};
	}

	private static bool IsMonitored(string name)
	{
		return monitoredEvents.Contains(name);
	}
}
