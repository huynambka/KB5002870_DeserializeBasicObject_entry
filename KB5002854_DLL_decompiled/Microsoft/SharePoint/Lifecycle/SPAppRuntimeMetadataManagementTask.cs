using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Lifecycle;

internal class SPAppRuntimeMetadataManagementTask : IsolationInvariantTask
{
	private SPAppRuntimeMetadataManagementTaskData taskData;

	protected override ITaskData TaskState
	{
		get
		{
			return taskData;
		}
		set
		{
			SPAppRuntimeMetadataManagementTaskData sPAppRuntimeMetadataManagementTaskData = value as SPAppRuntimeMetadataManagementTaskData;
			taskData = sPAppRuntimeMetadataManagementTaskData;
		}
	}

	public override int GetEstimatedDurationMinutes()
	{
		return 5;
	}

	public SPAppRuntimeMetadataManagementTask()
	{
		taskData = new SPAppRuntimeMetadataManagementTaskData();
	}

	public override TaskSuccess Deploy()
	{
		SPAppInstance byId = SPAppInstance.GetById(base.SiteId, base.WebId, base.AppInstanceId);
		SprocWrappers.EnsureAppRuntimeMetadata(TaskContext.Current.Session, base.AppInstanceId, byId.AppPrincipalId, base.SiteId);
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Rollback()
	{
		SprocWrappers.RemoveAppRuntimeMetadata(TaskContext.Current.Session, base.AppInstanceId, base.SiteId);
		return new BooleanTaskSuccess(s: true);
	}
}
