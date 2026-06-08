using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Lifecycle;

internal class PostDisableTask : IsolationInvariantTask
{
	private AppPrincipalDisablerTaskState taskState;

	protected override ITaskData TaskState
	{
		get
		{
			return taskState;
		}
		set
		{
			taskState = (AppPrincipalDisablerTaskState)value;
		}
	}

	public PostDisableTask()
	{
		taskState = new AppPrincipalDisablerTaskState();
	}

	public override int GetEstimatedDurationMinutes()
	{
		return 1;
	}

	public override TaskSuccess Deploy()
	{
		ULS.SendTraceTag(1713181u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "PostDisableTask: Deploy method called.");
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Rollback()
	{
		ULS.SendTraceTag(1713182u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PostDisableTask: Updating Content Database for disabled appInstance : {0}", base.AppInstanceId);
		SprocWrappers.SetAppRuntimeMetadataIsKilled(TaskContext.Current.Session, base.AppInstanceId, isKilled: true, base.SiteId);
		ULS.SendTraceTag(1713183u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PostDisableTask: Disabling the app principal for app instance with id: {0}", base.AppInstanceId);
		string text = SPAppPrincipalPermissionsManager.SuperuserUpdateAppPrincipalFlags(TaskContext.Current.Session, base.AppInstanceId, base.SiteId, SPAppPrincipalFlag.Killed, setOrClearFlags: true);
		ULS.SendTraceTag(1713184u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PostDisableTask: Updating App Management Service for disabled app principal name: {0}", text);
		AppRegistrationAdmin.SuperuserUpdateAppPrincipalFlags(SPServiceContext.Current, text, SPAppPrincipalFlag.Killed, setOrClearFlags: true);
		return new BooleanTaskSuccess(s: true);
	}
}
