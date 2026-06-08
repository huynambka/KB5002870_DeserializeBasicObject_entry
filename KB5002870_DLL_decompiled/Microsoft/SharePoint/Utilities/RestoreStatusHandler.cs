using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class RestoreStatusHandler : IRestoreStatusHandler
{
	private const long readOnlyLogFileThreshold = 10240L;

	private const long logFileThreshold = 1024L;

	public SPWorkItemCollection WorkItems { get; private set; }

	public SPWorkItem WorkItem { get; private set; }

	public SPList List { get; private set; }

	public SPDocumentLibraryRestoreJobPayLoad PayLoad { get; private set; }

	public SPFile LogFile { get; private set; }

	public RestoreStatusHandler(SPWorkItemCollection workItems, SPWorkItem workItem, SPList docLib)
	{
		WorkItems = workItems;
		WorkItem = workItem;
		List = docLib;
		PayLoad = SPDocumentLibraryRestoreJobPayLoad.Deserialize(workItem.BinaryPayload);
		LogFile = SPDocumentLibraryRestoreUtility.GetRestoreLogFile(List, WorkItem.Id);
	}

	public SPDocumentLibraryRestoreJobPayLoad GetRestorePayload()
	{
		return PayLoad;
	}

	public void UpdateRestorePayLoad(SPDocumentLibraryRestoreJobPayLoad payLoadToUpdate)
	{
		PayLoad = payLoadToUpdate;
		WorkItem.BinaryPayload = payLoadToUpdate.Serialize();
		WorkItem.Update();
		WorkItem.SetUpdated(SPWorkItemCollection.Schema.BinaryPayload);
		WorkItems.UpdateWorkItemNoCatch(WorkItem.Id, DateTime.MinValue, WorkItem.BinaryPayload, null);
	}

	public void UpdateRestoreLogWithEventsInfo(List<SPDocumentLibraryRollBackEvent> events, bool isReadOnlyMode)
	{
		if (PayLoad.logFileSizeThresholdExceeded)
		{
			return;
		}
		long num = (isReadOnlyMode ? 10240 : 1024);
		if (LogFile != null && LogFile.Exists && LogFile.Length >= num)
		{
			PayLoad.logFileSizeThresholdExceeded = true;
			UpdateRestorePayLoad(PayLoad);
			UpdateLogFileContent("Log is truncated...");
			return;
		}
		string text = GenerateRestoreEventsReportString(events, isReadOnlyMode);
		if (!string.IsNullOrEmpty(text))
		{
			if (LogFile == null || !LogFile.Exists)
			{
				LogFile = SPDocumentLibraryRestoreUtility.CreateRestoreReportStubFile(List, WorkItem.Id);
			}
			UpdateLogFileContent(text);
		}
	}

	public void UpdateRestoreLogWithSummary(SPDocumentLibraryRestoreWorkItemState state, string stateDetail)
	{
		if (LogFile != null && LogFile.Exists)
		{
			UpdateLogFileContent(GenerateWorkItemSummary(state, stateDetail));
		}
	}

	public string GenerateWorkItemSummary(SPDocumentLibraryRestoreWorkItemState state, string stateDetail)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("Site ID: {0}", WorkItem.SiteId);
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("Web ID: {0}", WorkItem.WebId);
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("List ID: {0}", WorkItem.ParentId);
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("Number of total restore events: {0}", PayLoad.numOfTotalEvents);
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("Number of failed restore events: {0}", PayLoad.numOfFailedEvents);
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("DateTime of job created: {0}", SPUtility.FormatDateTime(SPDateFormat.DateTime, PayLoad.jobCreatedUtcDateTime, List.ParentWeb, null));
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("DateTime of job started: {0}", SPUtility.FormatDateTime(SPDateFormat.DateTime, PayLoad.jobStartedUtcDateTime, List.ParentWeb, null));
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("DateTime of job ended: {0}", SPUtility.FormatDateTime(SPDateFormat.DateTime, DateTime.UtcNow, List.ParentWeb, null));
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("DateTime to restore: {0}", SPUtility.FormatDateTime(SPDateFormat.DateTime, PayLoad.utcDateTimeToRestore, List.ParentWeb, null));
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("ReadOnly mode: {0}", !PayLoad.attemptRestore);
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("System token: {0},{1},{2}", PayLoad.version, PayLoad.coalesceEngineVersion, PayLoad.startChangeToken);
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("Restore status: {0}", state);
		if (SPDocumentLibraryRestoreWorkItemState.Failed == state)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("Error: {0}", stateDetail);
		}
		else if (SPDocumentLibraryRestoreWorkItemState.Canceled == state)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("Reason of canceling: {0}", stateDetail);
		}
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(25428547u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteId", WorkItem.SiteId);
		dictionary.Add("WebId", WorkItem.WebId);
		dictionary.Add("ListId", WorkItem.ParentId);
		dictionary.Add("WaitingTime", (PayLoad.jobStartedUtcDateTime - PayLoad.jobCreatedUtcDateTime).TotalSeconds);
		dictionary.Add("ExecutionTime", (DateTime.UtcNow - PayLoad.jobStartedUtcDateTime).TotalSeconds);
		dictionary.Add("NumOfTotalRestoreEvents", PayLoad.numOfTotalEvents);
		dictionary.Add("NumOfFailedRestoreEvents", PayLoad.numOfFailedEvents);
		dictionary.Add("RestoreStatus", state);
		dictionary.Add("StatusDetail", stateDetail);
		SPUserEngagement.WriteLog("SPDocumentLibraryRestoreWorkItem", dictionary);
		return text;
	}

	private void UpdateLogFileContent(string newContent)
	{
		Stream stream = LogFile.OpenBinaryStream();
		using MemoryStream memoryStream = new MemoryStream();
		using StreamWriter streamWriter = new StreamWriter(memoryStream);
		streamWriter.Write(newContent);
		streamWriter.Flush();
		memoryStream.Position = 0L;
		Stream file = new StreamConcatenator(stream, memoryStream);
		LogFile.SaveBinary(file);
	}

	private static string GenerateRestoreEventsReportString(List<SPDocumentLibraryRollBackEvent> events, bool isReadOnlyMode)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPDocumentLibraryRollBackEvent @event in events)
		{
			if (isReadOnlyMode)
			{
				stringBuilder.Append(GenerateSingleEventReportString(@event));
			}
			else if (@event.RestoreStatus == SPDocumentLibraryRestoreStatus.Failed)
			{
				stringBuilder.Append(GenerateSingleEventReportString(@event));
			}
		}
		return stringBuilder.ToString();
	}

	private static string GenerateSingleEventReportString(SPDocumentLibraryRollBackEvent rollbackEvent)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine();
		stringBuilder.Append(rollbackEvent.EventType).Append("\t");
		stringBuilder.Append(rollbackEvent.ItemId).Append("\t");
		stringBuilder.Append(rollbackEvent.ItemUrl).Append("\t");
		stringBuilder.Append(rollbackEvent.ChangeTime).Append("\t");
		stringBuilder.Append(rollbackEvent.RestoreStatus).Append("\t");
		stringBuilder.Append(rollbackEvent.RestoreStatusDetail).Append("\t");
		return stringBuilder.ToString();
	}
}
