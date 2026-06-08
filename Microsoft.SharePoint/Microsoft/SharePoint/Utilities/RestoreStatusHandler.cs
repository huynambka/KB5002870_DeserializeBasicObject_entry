using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002135 RID: 8501
	internal class RestoreStatusHandler : IRestoreStatusHandler
	{
		// Token: 0x170063FF RID: 25599
		// (get) Token: 0x06014D72 RID: 85362 RVA: 0x00808D23 File Offset: 0x00806F23
		// (set) Token: 0x06014D73 RID: 85363 RVA: 0x00808D2B File Offset: 0x00806F2B
		public SPWorkItemCollection WorkItems { get; private set; }

		// Token: 0x17006400 RID: 25600
		// (get) Token: 0x06014D74 RID: 85364 RVA: 0x00808D34 File Offset: 0x00806F34
		// (set) Token: 0x06014D75 RID: 85365 RVA: 0x00808D3C File Offset: 0x00806F3C
		public SPWorkItem WorkItem { get; private set; }

		// Token: 0x17006401 RID: 25601
		// (get) Token: 0x06014D76 RID: 85366 RVA: 0x00808D45 File Offset: 0x00806F45
		// (set) Token: 0x06014D77 RID: 85367 RVA: 0x00808D4D File Offset: 0x00806F4D
		public SPList List { get; private set; }

		// Token: 0x17006402 RID: 25602
		// (get) Token: 0x06014D78 RID: 85368 RVA: 0x00808D56 File Offset: 0x00806F56
		// (set) Token: 0x06014D79 RID: 85369 RVA: 0x00808D5E File Offset: 0x00806F5E
		public SPDocumentLibraryRestoreJobPayLoad PayLoad { get; private set; }

		// Token: 0x17006403 RID: 25603
		// (get) Token: 0x06014D7A RID: 85370 RVA: 0x00808D67 File Offset: 0x00806F67
		// (set) Token: 0x06014D7B RID: 85371 RVA: 0x00808D6F File Offset: 0x00806F6F
		public SPFile LogFile { get; private set; }

		// Token: 0x06014D7C RID: 85372 RVA: 0x00808D78 File Offset: 0x00806F78
		public RestoreStatusHandler(SPWorkItemCollection workItems, SPWorkItem workItem, SPList docLib)
		{
			this.WorkItems = workItems;
			this.WorkItem = workItem;
			this.List = docLib;
			this.PayLoad = SPDocumentLibraryRestoreJobPayLoad.Deserialize(workItem.BinaryPayload);
			this.LogFile = SPDocumentLibraryRestoreUtility.GetRestoreLogFile(this.List, this.WorkItem.Id);
		}

		// Token: 0x06014D7D RID: 85373 RVA: 0x00808DCD File Offset: 0x00806FCD
		public SPDocumentLibraryRestoreJobPayLoad GetRestorePayload()
		{
			return this.PayLoad;
		}

		// Token: 0x06014D7E RID: 85374 RVA: 0x00808DD8 File Offset: 0x00806FD8
		public void UpdateRestorePayLoad(SPDocumentLibraryRestoreJobPayLoad payLoadToUpdate)
		{
			this.PayLoad = payLoadToUpdate;
			this.WorkItem.BinaryPayload = payLoadToUpdate.Serialize();
			this.WorkItem.Update();
			this.WorkItem.SetUpdated(SPWorkItemCollection.Schema.BinaryPayload);
			this.WorkItems.UpdateWorkItemNoCatch(this.WorkItem.Id, DateTime.MinValue, this.WorkItem.BinaryPayload, null);
		}

		// Token: 0x06014D7F RID: 85375 RVA: 0x00808E3C File Offset: 0x0080703C
		public void UpdateRestoreLogWithEventsInfo(List<SPDocumentLibraryRollBackEvent> events, bool isReadOnlyMode)
		{
			if (this.PayLoad.logFileSizeThresholdExceeded)
			{
				return;
			}
			long num = (isReadOnlyMode ? 10240L : 1024L);
			if (this.LogFile != null && this.LogFile.Exists && this.LogFile.Length >= num)
			{
				this.PayLoad.logFileSizeThresholdExceeded = true;
				this.UpdateRestorePayLoad(this.PayLoad);
				this.UpdateLogFileContent("Log is truncated...");
				return;
			}
			string text = RestoreStatusHandler.GenerateRestoreEventsReportString(events, isReadOnlyMode);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			if (this.LogFile == null || !this.LogFile.Exists)
			{
				this.LogFile = SPDocumentLibraryRestoreUtility.CreateRestoreReportStubFile(this.List, this.WorkItem.Id);
			}
			this.UpdateLogFileContent(text);
		}

		// Token: 0x06014D80 RID: 85376 RVA: 0x00808EF9 File Offset: 0x008070F9
		public void UpdateRestoreLogWithSummary(SPDocumentLibraryRestoreWorkItemState state, string stateDetail)
		{
			if (this.LogFile == null || !this.LogFile.Exists)
			{
				return;
			}
			this.UpdateLogFileContent(this.GenerateWorkItemSummary(state, stateDetail));
		}

		// Token: 0x06014D81 RID: 85377 RVA: 0x00808F20 File Offset: 0x00807120
		public string GenerateWorkItemSummary(SPDocumentLibraryRestoreWorkItemState state, string stateDetail)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("Site ID: {0}", this.WorkItem.SiteId);
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("Web ID: {0}", this.WorkItem.WebId);
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("List ID: {0}", this.WorkItem.ParentId);
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("Number of total restore events: {0}", this.PayLoad.numOfTotalEvents);
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("Number of failed restore events: {0}", this.PayLoad.numOfFailedEvents);
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("DateTime of job created: {0}", SPUtility.FormatDateTime(SPDateFormat.DateTime, this.PayLoad.jobCreatedUtcDateTime, this.List.ParentWeb, null));
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("DateTime of job started: {0}", SPUtility.FormatDateTime(SPDateFormat.DateTime, this.PayLoad.jobStartedUtcDateTime, this.List.ParentWeb, null));
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("DateTime of job ended: {0}", SPUtility.FormatDateTime(SPDateFormat.DateTime, DateTime.UtcNow, this.List.ParentWeb, null));
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("DateTime to restore: {0}", SPUtility.FormatDateTime(SPDateFormat.DateTime, this.PayLoad.utcDateTimeToRestore, this.List.ParentWeb, null));
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("ReadOnly mode: {0}", !this.PayLoad.attemptRestore);
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("System token: {0},{1},{2}", this.PayLoad.version, this.PayLoad.coalesceEngineVersion, this.PayLoad.startChangeToken);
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
			ULS.SendTraceTag(25428547U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
			SPUserEngagement.WriteLog("SPDocumentLibraryRestoreWorkItem", new Dictionary<string, object>
			{
				{
					"SiteId",
					this.WorkItem.SiteId
				},
				{
					"WebId",
					this.WorkItem.WebId
				},
				{
					"ListId",
					this.WorkItem.ParentId
				},
				{
					"WaitingTime",
					(this.PayLoad.jobStartedUtcDateTime - this.PayLoad.jobCreatedUtcDateTime).TotalSeconds
				},
				{
					"ExecutionTime",
					(DateTime.UtcNow - this.PayLoad.jobStartedUtcDateTime).TotalSeconds
				},
				{
					"NumOfTotalRestoreEvents",
					this.PayLoad.numOfTotalEvents
				},
				{
					"NumOfFailedRestoreEvents",
					this.PayLoad.numOfFailedEvents
				},
				{ "RestoreStatus", state },
				{ "StatusDetail", stateDetail }
			});
			return text;
		}

		// Token: 0x06014D82 RID: 85378 RVA: 0x0080927C File Offset: 0x0080747C
		private void UpdateLogFileContent(string newContent)
		{
			Stream stream = this.LogFile.OpenBinaryStream();
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (StreamWriter streamWriter = new StreamWriter(memoryStream))
				{
					streamWriter.Write(newContent);
					streamWriter.Flush();
					memoryStream.Position = 0L;
					Stream stream2 = new StreamConcatenator(stream, memoryStream);
					this.LogFile.SaveBinary(stream2);
				}
			}
		}

		// Token: 0x06014D83 RID: 85379 RVA: 0x00809300 File Offset: 0x00807500
		private static string GenerateRestoreEventsReportString(List<SPDocumentLibraryRollBackEvent> events, bool isReadOnlyMode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPDocumentLibraryRollBackEvent spdocumentLibraryRollBackEvent in events)
			{
				if (isReadOnlyMode)
				{
					stringBuilder.Append(RestoreStatusHandler.GenerateSingleEventReportString(spdocumentLibraryRollBackEvent));
				}
				else if (spdocumentLibraryRollBackEvent.RestoreStatus == SPDocumentLibraryRestoreStatus.Failed)
				{
					stringBuilder.Append(RestoreStatusHandler.GenerateSingleEventReportString(spdocumentLibraryRollBackEvent));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06014D84 RID: 85380 RVA: 0x0080937C File Offset: 0x0080757C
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

		// Token: 0x0400D8EA RID: 55530
		private const long readOnlyLogFileThreshold = 10240L;

		// Token: 0x0400D8EB RID: 55531
		private const long logFileThreshold = 1024L;
	}
}
