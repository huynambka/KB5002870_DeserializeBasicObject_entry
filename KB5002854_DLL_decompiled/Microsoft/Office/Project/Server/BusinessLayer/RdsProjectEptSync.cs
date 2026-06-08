using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class RdsProjectEptSync
{
	protected IPlatformContext _context;

	protected Guid ProjectUid { get; private set; }

	public RdsProjectEptSync(IPlatformContext context, Guid ProjectGuid)
	{
		_context = context;
		ProjectUid = ProjectGuid;
	}

	public void Sync()
	{
		if (IsEPTSyncNeeded())
		{
			SyncEPTtoRDB();
		}
	}

	internal bool IsEPTSyncNeeded()
	{
		if (IsProjectPublished())
		{
			return IsEPTInfoOutOfSync();
		}
		return false;
	}

	protected virtual bool IsEPTInfoOutOfSync()
	{
		try
		{
			return _context.Dal.Operational.Project.IsProjectEPTInfoOutOfSync(ProjectUid);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(8213005u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to check if the EPT for project {0} needed to be synced with the error: {1}. The information will be refreshed in this case!", ProjectUid, ex);
			return true;
		}
	}

	protected virtual bool IsProjectPublished()
	{
		try
		{
			return _context.Dal.Operational.Project.CheckProjectExists(ProjectUid);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(8213006u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to determine if the project {0} is published or not: {1}. To be safe, the information will not be refreshed in this case!", ProjectUid, ex);
			return false;
		}
	}

	private void SyncEPTtoRDB()
	{
		if (GetCurrentEPTUidAndEPTName(out var EptName, out var currentEptUid))
		{
			try
			{
				_context.Dal.Reporting.ReportingWorkflow.SetEnterpriseProjectTypeForProject(ProjectUid, currentEptUid, EptName);
			}
			catch (Exception ex)
			{
				_context.Error.SendTraceTag(8213007u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to sync EPT for project {0} to RDB", ProjectUid, ex);
			}
		}
	}

	protected virtual bool GetCurrentEPTUidAndEPTName(out string EptName, out Guid currentEptUid)
	{
		EptName = string.Empty;
		currentEptUid = Guid.Empty;
		WorkflowDataSet workflowInstanceForProject;
		try
		{
			workflowInstanceForProject = _context.Dal.Operational.Workflow.GetWorkflowInstanceForProject(ProjectUid);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(8213008u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ProjectPublishMessage for project {0} failed to read the Enterprise Project Type: {1}", ProjectUid, ex);
			return false;
		}
		if (workflowInstanceForProject.WorkflowInstance.Count > 1)
		{
			_context.Error.SendTraceTag(8213009u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Published DB Reading method returned {0} Enterprise Project Types for the specified Project UID {1}", workflowInstanceForProject.WorkflowInstance.Count, ProjectUid);
			return false;
		}
		if (workflowInstanceForProject.WorkflowInstance.Count == 0)
		{
			_context.Error.SendTraceTag(8213010u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Published DB Reading method returned 0 Enterprise Project Types for the specified Project UID ({0})", ProjectUid);
			return false;
		}
		EptName = workflowInstanceForProject.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_NAME;
		currentEptUid = workflowInstanceForProject.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_UID;
		return true;
	}
}
