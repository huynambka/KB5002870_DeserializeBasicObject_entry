using System;
using System.Globalization;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR;

internal class SPUserTrackedItemSyncJobProcessor
{
	private SPUserTrackedItemSyncJobConfiguration configuration;

	internal SPUserTrackedItemSyncJobProcessor(SPUserTrackedItemSyncJobConfiguration jobConfiguration)
	{
		if (jobConfiguration == null)
		{
			throw new ArgumentNullException("jobConfiguration");
		}
		configuration = jobConfiguration;
	}

	internal bool ProcessWorkItem(SPWorkItem workItem, SPServiceContext serviceContext, SPSite contextSite)
	{
		IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(serviceContext, SPFeatureId.ItemReference_SyncJob, SPOperationId.ItemReference_SyncJob_ProcessAutoBackoffWorkItem);
		try
		{
			((QosEventBase)itemReferenceQosEvent).CallerId = contextSite.OwnerLoginName;
			SPUserTrackedItemSyncJobPayload sPUserTrackedItemSyncJobPayload = SPUserTrackedItemSyncJobPayload.Deserialize(workItem.TextPayload);
			if (contextSite.RootWebTemplateId != SPWebTemplate.WebTemplate.MySitePersonalWebTemplate)
			{
				ULS.SendTraceTag(36284183u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "The parent site is not personal site. Skip processing the work tiem.");
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)1, "Parent site is not MySite.", 0, (string)null);
				return true;
			}
			if (workItem.Id != SPUserTrackedItemSyncJobScheduler.GetScheduledWorkItemId(contextSite.RootWeb))
			{
				ULS.SendTraceTag(36284184u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "There is a new work item scheduled. Skip processing the work tiem.");
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, "Successfully replaced", 0, (string)null);
				return true;
			}
			SyncTrackedItems(serviceContext, contextSite);
			sPUserTrackedItemSyncJobPayload.RunCount++;
			if (ShouldDeleteWorkItem(sPUserTrackedItemSyncJobPayload))
			{
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, "Successfully finished", 0, (string)null);
				return true;
			}
			workItem.DeliveryDate = workItem.DeliveryDate.AddMinutes(sPUserTrackedItemSyncJobPayload.WaitTimeBeforeNextRun);
			sPUserTrackedItemSyncJobPayload.WaitTimeBeforeNextRun += sPUserTrackedItemSyncJobPayload.WaitTimeBeforeNextRun;
			if (sPUserTrackedItemSyncJobPayload.WaitTimeBeforeNextRun > configuration.MaxTimeInMinutesBetweenRuns)
			{
				sPUserTrackedItemSyncJobPayload.WaitTimeBeforeNextRun = configuration.MaxTimeInMinutesBetweenRuns;
			}
			workItem.TextPayload = sPUserTrackedItemSyncJobPayload.Serialize();
			workItem.Update();
			string text = string.Format(CultureInfo.InvariantCulture, "Next DeliveryDate: {0}", new object[1] { workItem.DeliveryDate });
			((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, "Successully rescheduled", 0, text);
			return false;
		}
		catch (Exception ex)
		{
			((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, "Unexpected Failure.", 0, ex.ToString());
			ULS.SendTraceTag(36284185u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to process the auto-backoff work item. Error: {0}", ex);
		}
		finally
		{
			SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ProcessWorkItem", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncJob.cs", 269);
		}
		return true;
	}

	private bool ShouldDeleteWorkItem(SPUserTrackedItemSyncJobPayload jobPayload)
	{
		return jobPayload.RunCount >= configuration.MaxRunPerWorkItem;
	}

	protected virtual void SyncTrackedItems(SPServiceContext serviceContext, SPSite contextSite)
	{
		IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(serviceContext, SPFeatureId.ItemReference_SyncJob, SPOperationId.ItemReference_SyncJob_SyncTrackedItemForUser);
		try
		{
			using (new SPMonitoredScope("SPUserTrackedItemSyncJob.FullSync"))
			{
				using SPUserTrackedItemSyncHelper sPUserTrackedItemSyncHelper = SPUserTrackedItemSyncHelper.CreateHelper(contextSite);
				sPUserTrackedItemSyncHelper.FullSync();
			}
			((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, "Success", 0, (string)null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36284186u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to sync tracked items. Error: {0}", ex);
			((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, "Unexpected failure", 0, ex.ToString());
		}
		finally
		{
			SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "SyncTrackedItems", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncJob.cs", 310);
		}
	}
}
