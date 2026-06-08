using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ExportToSharePointListWorkItemManager
{
	private Dictionary<string, object> monitorProperties;

	public ExportToSharePointListPayload ExportPayload { get; private set; }

	public SPWorkItem WorkItem { get; private set; }

	private SPWorkItemCollection WorkItems { get; set; }

	public bool WorkItemDeleted { get; private set; }

	public bool WorkItemStuck { get; private set; }

	private ExportToSharePointListStateTransitionInfo StateTransForCurrentStatus => ExportToSharePointListStateTransitionTable.GetTransitionInfo(ExportPayload.Status);

	internal ExportToSharePointListOperation OperationForCurrentState => StateTransForCurrentStatus.OperationForState;

	internal Dictionary<string, object> MonitorProperties
	{
		get
		{
			if (monitorProperties == null)
			{
				monitorProperties = new Dictionary<string, object>();
				monitorProperties["WorkItemId"] = WorkItem.ItemId;
				monitorProperties["SiteId"] = WorkItem.SiteId;
				monitorProperties["AppInstanceId"] = WorkItem.ItemGuid;
				monitorProperties["TextPayload"] = WorkItem.TextPayload;
				if (!ExportPayload.PayloadInError)
				{
					monitorProperties["DatabaseName"] = ExportPayload.DatabaseName;
					monitorProperties["AppWebId"] = ExportPayload.WebId;
					monitorProperties["SubsiteName"] = ExportPayload.SubsiteName;
					monitorProperties["Status"] = ExportPayload.Status.ToString();
				}
			}
			return monitorProperties;
		}
	}

	internal ExportToSharePointListWorkItemManager(SPWorkItemCollection workItems, SPWorkItem workItem)
	{
		WorkItems = workItems;
		WorkItem = workItem;
		ExportPayload = new ExportToSharePointListPayload(WorkItem.TextPayload);
	}

	internal void AdvanceExportStatus(bool operationSucceeded)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ManageWorkItem, "AdvanceWorkItem");
		ULS.SendTraceTag(20809730u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "ExportToSharePointListPayload.AdvanceExportStatus. Start to advance Export state, which is currently '{0}'", ExportPayload.Status);
		ExportToSharePointListStateTransitionInfo stateTransForCurrentStatus = StateTransForCurrentStatus;
		ExportToSharePointListStatus exportToSharePointListStatus = (operationSucceeded ? stateTransForCurrentStatus.NextStateForSuccess : stateTransForCurrentStatus.NextStateForFail);
		ULS.SendTraceTag(20809732u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.AdvanceExportStatus. With operationSuccess '{0}', Will advance Export state from '{1}' to '{2}'", operationSucceeded, ExportPayload.Status, exportToSharePointListStatus);
		ExportToSharePointListStatus status = ExportPayload.Status;
		UpdateExportState(exportToSharePointListStatus);
		UpdateWorkItemDeliveryDate(StateTransForCurrentStatus.MinutesToSetDeliveryDate);
		WorkItemStuck = status == ExportPayload.Status;
		monitoredScopeToLogResponseData.UsageData.DatabaseName = ExportPayload.DatabaseName;
		monitoredScopeToLogResponseData.AppendNote("CurrentState", stateTransForCurrentStatus.CurrentState.ToString());
		monitoredScopeToLogResponseData.AppendNote("NextState", exportToSharePointListStatus.ToString());
		monitoredScopeToLogResponseData.AppendNote("NextDeliveryDate", WorkItem.DeliveryDate.ToString());
		monitoredScopeToLogResponseData.AppendNote("WorkItemStuck", WorkItemStuck.ToString());
		monitoredScopeToLogResponseData.AppendNote("StateToRemoveWorkItem", stateTransForCurrentStatus.StateToRemoveWorkItem.ToString());
		monitoredScopeToLogResponseData.AppendNote("OperationSucceeded", operationSucceeded.ToString());
		monitoredScopeToLogResponseData.AppendNote("AdvancedToFailedState", (exportToSharePointListStatus == ExportToSharePointListStatus.ExportFailed).ToString());
		if (stateTransForCurrentStatus.StateToRemoveWorkItem)
		{
			ULS.SendTraceTag(20984926u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.AdvanceExportStatus. It is requested to delete the work item");
			DeleteWorkItem();
			return;
		}
		ULS.SendTraceTag(20809733u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.AdvanceExportStatus. Finish advancing Export status. WorkItemStuck '{0}' PreviousStatus '{1}' NewStatus '{2}'", WorkItemStuck, status, ExportPayload.Status);
	}

	private void UpdateExportState(ExportToSharePointListStatus newStatus)
	{
		ExportPayload.Status = newStatus;
		UpdateWorkItemPayload();
	}

	private void UpdateWorkItemPayload()
	{
		string text = ExportPayload.Serialize();
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(20809734u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListPayload.UpdateWorkItem. Serialized Payload is empty string.");
			return;
		}
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ManageWorkItem, "UpdateWorkItemPayload");
		monitoredScopeToLogResponseData.UsageData.DatabaseName = ExportPayload.DatabaseName;
		try
		{
			ULS.SendTraceTag(20809735u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.UpdateWorkItem. Updating workitem with Payload '{0}'", text);
			WorkItem.TextPayload = text;
			WorkItem.Update();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20809736u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListPayload.UpdateWorkItem. Exception thrown upon trying to update workitem with Payload '{0}'", text);
			monitoredScopeToLogResponseData.AppendNote("FailedUpdateWorkItemPayload", text);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
		}
	}

	private void UpdateWorkItemDeliveryDate(int minutesToNextDeliveryDate)
	{
		try
		{
			if (minutesToNextDeliveryDate > 0)
			{
				DateTime dateTime = DateTime.UtcNow.AddMinutes(minutesToNextDeliveryDate);
				ULS.SendTraceTag(21001731u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.UpdateWorkItemDeliveryDate. Updating workitem DeliveryDate with Payload '{0}'", dateTime);
				WorkItem.DeliveryDate = dateTime;
				WorkItem.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21001732u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListPayload.UpdateWorkItemDeliveryDate. Exception thrown upon trying to update DeliveryDate of workitem");
		}
	}

	private void DeleteWorkItem()
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ManageWorkItem, "DeleteWorkItem");
		monitoredScopeToLogResponseData.UsageData.DatabaseName = ExportPayload.DatabaseName;
		if (WorkItems == null || WorkItem == null)
		{
			ULS.SendTraceTag(20809737u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.DeleteWorkItem. Workitem has already been removed");
			return;
		}
		try
		{
			monitoredScopeToLogResponseData.AppendNote("DeletedProcessedWorkItemId", WorkItem.Id.ToString());
			ULS.SendTraceTag(20809738u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.DeleteWorkItem. Start deleting work item Id '{0}'", WorkItem.Id);
			WorkItems.DeleteWorkItem(WorkItem.Id);
			WorkItem = null;
			WorkItems = null;
			WorkItemDeleted = true;
			ULS.SendTraceTag(20809739u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.DeleteWorkItem. Finish deleting work item");
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20809740u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListPayload.DeleteWorkItem. Exception thrown upon trying to delete workitem");
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
		}
	}

	internal bool IsWorkItemValidForExport()
	{
		if (ExportPayload == null || ExportPayload.PayloadInError)
		{
			ULS.SendTraceTag(20809741u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListPayload.IsValidWorkItemForExport. WorkItem doesn't have valid Payload");
			return false;
		}
		if (WorkItem == null || WorkItemDeleted)
		{
			ULS.SendTraceTag(20809742u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "ExportToSharePointListPayload.IsValidWorkItemForExport. WorkItem is remove or not set yet.");
			return false;
		}
		return true;
	}

	internal bool IsValidStatusForExport()
	{
		if (!IsWorkItemValidForExport())
		{
			ULS.SendTraceTag(20809743u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.IsValidStatusForExport. Returning False: WorkItem is remove or not valid.");
			return false;
		}
		if (!StateTransForCurrentStatus.StateValidToContinue)
		{
			ULS.SendTraceTag(20809744u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.IsValidStatusForExport. Returning False: Status '{0}' is one of end status.", ExportPayload.Status);
			return false;
		}
		if (WorkItemStuck)
		{
			ULS.SendTraceTag(20809745u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.IsValidStatusForExport. Returning False: Stuck at Current Status '{0}'.", ExportPayload.Status);
			return false;
		}
		return true;
	}

	internal bool NeedBreakBeforeContinue()
	{
		if (StateTransForCurrentStatus.StateBreakBeforeContinue)
		{
			ULS.SendTraceTag(21001733u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.NeedBreakAfterExecute. Returning True: Status '{0}' requires break before continue.", ExportPayload.Status);
			return true;
		}
		return false;
	}
}
