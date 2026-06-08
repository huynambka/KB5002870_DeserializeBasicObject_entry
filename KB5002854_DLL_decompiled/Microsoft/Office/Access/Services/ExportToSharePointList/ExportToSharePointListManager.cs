using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ExportToSharePointListManager : IDisposable
{
	private delegate bool ExportOperation();

	private ExportToSharePointListModerator m_exportModerator;

	public ExportToSharePointListWorkItemManager WorkItemManager { get; private set; }

	private ExportToSharePointListModerator ExportModerator
	{
		get
		{
			if (m_exportModerator == null)
			{
				m_exportModerator = new ExportToSharePointListModerator(WorkItemManager);
			}
			return m_exportModerator;
		}
	}

	internal ExportToSharePointListManager(SPWorkItemCollection workItems, SPWorkItem workItem)
	{
		ULS.SendTraceTag(20809686u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListManager. Initializing for work item {0}.", workItem.Id);
		WorkItemManager = new ExportToSharePointListWorkItemManager(workItems, workItem);
	}

	public void Dispose()
	{
		if (m_exportModerator != null)
		{
			m_exportModerator.Dispose();
		}
	}

	internal bool IsQualifiedForExport()
	{
		return WorkItemManager.IsWorkItemValidForExport();
	}

	private bool ExecuteOperation(ExportToSharePointListOperation operation)
	{
		ExportOperation exportOperation = null;
		return (operation switch
		{
			ExportToSharePointListOperation.PrepareSharePointLists => PrepareSharePointLists, 
			ExportToSharePointListOperation.PrepareSharePointFields => PrepareSharePointFields, 
			ExportToSharePointListOperation.PerformImageExport => PerformImageExport, 
			ExportToSharePointListOperation.PerformDataExport => PerformDataExport, 
			ExportToSharePointListOperation.PerformLookupWrapup => WrapUpLookup, 
			ExportToSharePointListOperation.PerformIndexWrapup => WrapUpIndex, 
			ExportToSharePointListOperation.FinishExport => MarkExportSucceeded, 
			ExportToSharePointListOperation.CompleteExportWithFailure => MarkExportCompletedWithError, 
			ExportToSharePointListOperation.NoOperation => NoOperation, 
			_ => throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "Operation {0} is not added to ExportToSharePointListManager.ExecuteOperation", new object[1] { operation.ToString() })), 
		})();
	}

	internal bool Process()
	{
		try
		{
			while (WorkItemManager.IsValidStatusForExport())
			{
				ExportToSharePointListOperation operationForCurrentState = WorkItemManager.OperationForCurrentState;
				ULS.SendTraceTag(20809687u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListManager.Process. Starting operation '{0}' for work item '{1}' in state '{2}'. AppInstanceId '{3}', DatabaseName '{4}', SubsiteName '{5}, SiteId '{6}.", operationForCurrentState, WorkItemManager.WorkItem.Id, WorkItemManager.ExportPayload.Status, WorkItemManager.ExportPayload.AppInstanceId, WorkItemManager.ExportPayload.DatabaseName, WorkItemManager.ExportPayload.SubsiteName, WorkItemManager.ExportPayload.SiteId);
				bool flag = ExecuteOperation(operationForCurrentState);
				ULS.SendTraceTag(20809688u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListManager.Process. Operation '{0}' finished (Success '{1}') for work item '{2}' in state '{3}', which will be advanced to the next step.", operationForCurrentState, flag, WorkItemManager.WorkItem.Id, WorkItemManager.ExportPayload.Status);
				WorkItemManager.AdvanceExportStatus(flag);
				if (WorkItemManager.NeedBreakBeforeContinue())
				{
					ULS.SendTraceTag(21001668u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListManager.Process. Taking a break before continue to process work item '{0}' in state '{1}'.", WorkItemManager.WorkItem.Id, WorkItemManager.ExportPayload.Status);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20809689u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListManager.Process. Failed with Exception for work item '{0}'.", WorkItemManager.WorkItem.Id);
			return false;
		}
		ULS.SendTraceTag(20809690u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListManager.Process. Completed.");
		return true;
	}

	private bool PrepareSharePointLists()
	{
		if (!ExportModerator.IsLoaded())
		{
			ULS.SendTraceTag(22325248u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListManager.PrepareSharePointLists. Fails to load Access and SharePoint Objects to proceed");
			ExportModerator.MarkExportStartFailed();
			return false;
		}
		ExportModerator.MarkExportStarted();
		return ExportModerator.PrepareExport_SharePointLists();
	}

	private bool PrepareSharePointFields()
	{
		if (!ExportModerator.IsLoaded())
		{
			return false;
		}
		return ExportModerator.PrepareExport_SharePointFields();
	}

	private bool PerformImageExport()
	{
		if (!ExportModerator.IsLoaded())
		{
			return false;
		}
		return ExportModerator.ExecuteExport_ExportImage();
	}

	private bool PerformDataExport()
	{
		if (!ExportModerator.IsLoaded())
		{
			return false;
		}
		return ExportModerator.ExecuteExport_ExportData();
	}

	private bool WrapUpLookup()
	{
		if (!ExportModerator.IsLoaded())
		{
			return false;
		}
		return ExportModerator.WrapUpExport_FinalizeLookup();
	}

	private bool WrapUpIndex()
	{
		if (!ExportModerator.IsLoaded())
		{
			return false;
		}
		return ExportModerator.WrapUpExport_FinalizeIndex();
	}

	private bool MarkExportSucceeded()
	{
		if (!ExportModerator.IsLoaded())
		{
			ULS.SendTraceTag(35991940u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListManager.MarkExportSucceeded: Fails to load Access and SharePoint Objects for the App which is successfully exported to SharePoint Lists");
			return false;
		}
		ULS.SendTraceTag(22325249u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListManager.MarkExportSucceeded.");
		ExportModerator.MarkExportSucceeded();
		return true;
	}

	private bool MarkExportCompletedWithError()
	{
		ULS.SendTraceTag(22325250u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListManager.MarkExportCompletedWithError.");
		if (WorkItemManager != null && WorkItemManager.WorkItem != null && WorkItemManager.ExportPayload != null)
		{
			ULS.SendTraceTag(22325251u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListManager.MarkExportCompletedWithError. Called for WorkItem:{0}, AppInstanceId:{1}, DatabaseName:{2}, SiteId:{3}, WebId:{4}, SubsiteName:{5}", WorkItemManager.WorkItem.Id, WorkItemManager.ExportPayload.AppInstanceId, WorkItemManager.ExportPayload.DatabaseName, WorkItemManager.ExportPayload.SiteId, WorkItemManager.ExportPayload.WebId, WorkItemManager.ExportPayload.SubsiteName);
		}
		if (ExportModerator.IsLoaded())
		{
			ExportModerator.MarkExportCompletedWithError();
		}
		else
		{
			ULS.SendTraceTag(35991941u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "ExportToSharePointListManager.MarkExportCompletedWithError: Unable to load Access and SharePoint Objects for the App failed to export");
		}
		return true;
	}

	private bool NoOperation()
	{
		return true;
	}
}
