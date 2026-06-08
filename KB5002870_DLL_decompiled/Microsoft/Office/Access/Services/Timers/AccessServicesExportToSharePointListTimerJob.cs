using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.ExportToSharePointList;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.Timers;

[CLSCompliant(false)]
public sealed class AccessServicesExportToSharePointListTimerJob : SPWorkItemJobDefinition
{
	public const string JobName = "AccessServicesExportToSharePointListTimerJob";

	private static readonly Guid AccessExportToSharePointListWorkItemType = new Guid("025BF89F-249E-45C4-B42B-8C2A2934302E");

	public override string DisplayName => StringManager.GetString(StringManager.StringId.Title_AccessServicesExportToSharePointListTimerJob);

	public override string Description => StringManager.GetString(StringManager.StringId.Description_AccessServicesExportToSharePointListTimerJob);

	public AccessServicesExportToSharePointListTimerJob()
	{
	}

	public AccessServicesExportToSharePointListTimerJob(SPWebApplication webApplication)
		: base("AccessServicesExportToSharePointListTimerJob", webApplication)
	{
		((SPJobDefinition)this).IsDisabled = false;
		SetSchedule(1);
	}

	public void SetSchedule(int minutes)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPMinuteSchedule val = new SPMinuteSchedule();
		val.Interval = minutes;
		((SPJobDefinition)this).Schedule = (SPSchedule)(object)val;
	}

	public override Guid WorkItemType()
	{
		return AccessExportToSharePointListWorkItemType;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, "AccessServicesExportToSharePointListTimerJob");
		ULS.SendTraceTag(20287968u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "AccessServicesExportToSharePointListTimerJob.ProcessWorkItem. Start");
		if (workItem == null)
		{
			ULS.SendTraceTag(20809678u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "AccessServicesExportToSharePointListTimerJob.ProcessWorkItem. Work item is invalid");
			throw new ArgumentNullException("workItem");
		}
		monitoredScopeToLogResponseData.AppendNote("WorkItemQueuedCount", ((SPBaseCollection)workItems).Count);
		monitoredScopeToLogResponseData.AppendNote("WorkItemProcessingId", workItem.Id.ToString());
		monitoredScopeToLogResponseData.AppendNote("JobState", ((object)jobState).ToString());
		ULS.SendTraceTag(20809679u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesExportToSharePointListTimerJob.ProcessWorkItem. Content Database Name: '{0}' WorkItems Count:'{1}' WorkItem Id:'{2}' JobState:'{3}'.", ((SPPersistedObject)contentDatabase).Name, ((SPBaseCollection)workItems).Count, workItem.Id, ((object)jobState).ToString());
		ULS.SendTraceTag(20809680u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesExportToSharePointListTimerJob.ProcessWorkItem. Start processing WorkItem Id:'{0}' BatchId:'{1}' Created:'{2}' DeliveryDate:'{3}' InternalState:'{4}' ItemGuid:'{5}' SiteId:'{6}' Subtype:'{7}' Type:'{8}' UserId:'{9}' WebId:'{10}'.", workItem.Id, workItem.BatchId, workItem.Created, workItem.DeliveryDate, workItem.InternalState, workItem.ItemGuid, workItem.SiteId, workItem.SubType, workItem.Type, workItem.UserId, workItem.WebId);
		bool flag = ProcessExportWorkItem(workItems, workItem);
		ULS.SendTraceTag(20809681u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesExportToSharePointListTimerJob.ProcessWorkItem. End. Returning '{0}' for continue processing the work item.", flag);
		return flag;
	}

	private static bool ProcessExportWorkItem(SPWorkItemCollection workItems, SPWorkItem workItem)
	{
		bool flag = true;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExportToSharePointList-TimerJob-ProcessExportWorkItem", TaggingUtilities.ReserveTag(21549334u), TaggingUtilities.ReserveTag(21549335u), TaggingUtilities.ReserveTag(21549336u), (SPLogType)0))
		{
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, "ProcessExportWorkItem");
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			try
			{
				dictionary["SiteId"] = workItem.SiteId;
				dictionary["AppInstanceId"] = workItem.ItemGuid;
				dictionary["WorkItemId"] = workItem.Id;
				dictionary["TextPayload"] = workItem.TextPayload;
				using ExportToSharePointListManager exportToSharePointListManager = new ExportToSharePointListManager(workItems, workItem);
				if (exportToSharePointListManager.IsQualifiedForExport())
				{
					monitoredScopeToLogResponseData.AppendNote("ProcessingGoodWorkItemId", workItem.Id.ToString());
					monitoredScopeToLogResponseData.UsageData.DatabaseName = exportToSharePointListManager.WorkItemManager.ExportPayload.DatabaseName;
					ULS.SendTraceTag(20809682u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "AccessServicesExportToSharePointListTimerJob.ProcessExportWorkItem. Start.");
					flag = exportToSharePointListManager.Process();
					ULS.SendTraceTag(20809683u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "AccessServicesExportToSharePointListTimerJob.ProcessExportWorkItem. End.");
					if (flag)
					{
						sPReliabilityMonitor.Success(dictionary);
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21549337u), "Failed to Export with Good Work Item", dictionary);
					}
				}
				else
				{
					monitoredScopeToLogResponseData.AppendNote("DeletedBadWorkItemId", workItem.Id.ToString());
					ULS.SendTraceTag(20809684u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "AccessServicesExportToSharePointListTimerJob.ProcessExportWorkItem. Found Workitem in bad state.");
					workItems.DeleteWorkItem(workItem.Id);
					ULS.SendTraceTag(21001620u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesExportToSharePointListTimerJob.ProcessExportWorkItem. Workitem in bad state is deleted.");
					flag = false;
					sPReliabilityMonitor.UnexpectedFailure("Corrupted WorkItem", dictionary);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20809685u, ULSCat.msoulscat_ACCSRV_Administration, ex, "AccessServicesExportToSharePointListTimerJob.ProcessExportWorkItem. Failed with exception. {0}", ex.ToString());
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				sPReliabilityMonitor.UnexpectedFailure(ex, dictionary);
				flag = false;
			}
		}
		return flag;
	}
}
