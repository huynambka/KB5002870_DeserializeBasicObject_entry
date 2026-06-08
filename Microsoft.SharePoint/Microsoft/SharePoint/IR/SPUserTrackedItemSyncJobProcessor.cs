using System;
using System.Globalization;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BFD RID: 7165
	internal class SPUserTrackedItemSyncJobProcessor
	{
		// Token: 0x06011CEB RID: 72939 RVA: 0x006E34AA File Offset: 0x006E16AA
		internal SPUserTrackedItemSyncJobProcessor(SPUserTrackedItemSyncJobConfiguration jobConfiguration)
		{
			if (jobConfiguration == null)
			{
				throw new ArgumentNullException("jobConfiguration");
			}
			this.configuration = jobConfiguration;
		}

		// Token: 0x06011CEC RID: 72940 RVA: 0x006E34C8 File Offset: 0x006E16C8
		internal bool ProcessWorkItem(SPWorkItem workItem, SPServiceContext serviceContext, SPSite contextSite)
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(serviceContext, SPFeatureId.ItemReference_SyncJob, SPOperationId.ItemReference_SyncJob_ProcessAutoBackoffWorkItem);
			try
			{
				itemReferenceQosEvent.CallerId = contextSite.OwnerLoginName;
				SPUserTrackedItemSyncJobPayload spuserTrackedItemSyncJobPayload = SPUserTrackedItemSyncJobPayload.Deserialize(workItem.TextPayload);
				if (contextSite.RootWebTemplateId != SPWebTemplate.WebTemplate.MySitePersonalWebTemplate)
				{
					ULS.SendTraceTag(36284183U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "The parent site is not personal site. Skip processing the work tiem.");
					itemReferenceQosEvent.SetResult(QosErrorType.ExpectedFailure, "Parent site is not MySite.", 0, null);
					return true;
				}
				if (workItem.Id != SPUserTrackedItemSyncJobScheduler.GetScheduledWorkItemId(contextSite.RootWeb))
				{
					ULS.SendTraceTag(36284184U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "There is a new work item scheduled. Skip processing the work tiem.");
					itemReferenceQosEvent.SetResult(QosErrorType.Success, "Successfully replaced", 0, null);
					return true;
				}
				this.SyncTrackedItems(serviceContext, contextSite);
				spuserTrackedItemSyncJobPayload.RunCount++;
				if (this.ShouldDeleteWorkItem(spuserTrackedItemSyncJobPayload))
				{
					itemReferenceQosEvent.SetResult(QosErrorType.Success, "Successfully finished", 0, null);
					return true;
				}
				workItem.DeliveryDate = workItem.DeliveryDate.AddMinutes((double)spuserTrackedItemSyncJobPayload.WaitTimeBeforeNextRun);
				spuserTrackedItemSyncJobPayload.WaitTimeBeforeNextRun += spuserTrackedItemSyncJobPayload.WaitTimeBeforeNextRun;
				if (spuserTrackedItemSyncJobPayload.WaitTimeBeforeNextRun > this.configuration.MaxTimeInMinutesBetweenRuns)
				{
					spuserTrackedItemSyncJobPayload.WaitTimeBeforeNextRun = this.configuration.MaxTimeInMinutesBetweenRuns;
				}
				workItem.TextPayload = spuserTrackedItemSyncJobPayload.Serialize();
				workItem.Update();
				string text = string.Format(CultureInfo.InvariantCulture, "Next DeliveryDate: {0}", new object[] { workItem.DeliveryDate });
				itemReferenceQosEvent.SetResult(QosErrorType.Success, "Successully rescheduled", 0, text);
				return false;
			}
			catch (Exception ex)
			{
				itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Unexpected Failure.", 0, ex.ToString());
				ULS.SendTraceTag(36284185U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to process the auto-backoff work item. Error: {0}", new object[] { ex });
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ProcessWorkItem", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncJob.cs", 269);
			}
			return true;
		}

		// Token: 0x06011CED RID: 72941 RVA: 0x006E36D8 File Offset: 0x006E18D8
		private bool ShouldDeleteWorkItem(SPUserTrackedItemSyncJobPayload jobPayload)
		{
			return jobPayload.RunCount >= this.configuration.MaxRunPerWorkItem;
		}

		// Token: 0x06011CEE RID: 72942 RVA: 0x006E36F0 File Offset: 0x006E18F0
		protected virtual void SyncTrackedItems(SPServiceContext serviceContext, SPSite contextSite)
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(serviceContext, SPFeatureId.ItemReference_SyncJob, SPOperationId.ItemReference_SyncJob_SyncTrackedItemForUser);
			try
			{
				using (new SPMonitoredScope("SPUserTrackedItemSyncJob.FullSync"))
				{
					using (SPUserTrackedItemSyncHelper spuserTrackedItemSyncHelper = SPUserTrackedItemSyncHelper.CreateHelper(contextSite))
					{
						spuserTrackedItemSyncHelper.FullSync();
					}
				}
				itemReferenceQosEvent.SetResult(QosErrorType.Success, "Success", 0, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36284186U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to sync tracked items. Error: {0}", new object[] { ex });
				itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Unexpected failure", 0, ex.ToString());
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "SyncTrackedItems", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncJob.cs", 310);
			}
		}

		// Token: 0x0400BA72 RID: 47730
		private SPUserTrackedItemSyncJobConfiguration configuration;
	}
}
