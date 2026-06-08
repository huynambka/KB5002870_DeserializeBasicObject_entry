using System;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006E6 RID: 1766
	internal class PostDisableTask : IsolationInvariantTask
	{
		// Token: 0x060044DF RID: 17631 RVA: 0x00220219 File Offset: 0x0021E419
		public PostDisableTask()
		{
			this.taskState = new AppPrincipalDisablerTaskState();
		}

		// Token: 0x060044E0 RID: 17632 RVA: 0x0022022C File Offset: 0x0021E42C
		public override int GetEstimatedDurationMinutes()
		{
			return 1;
		}

		// Token: 0x060044E1 RID: 17633 RVA: 0x0022022F File Offset: 0x0021E42F
		public override TaskSuccess Deploy()
		{
			ULS.SendTraceTag(1713181U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "PostDisableTask: Deploy method called.");
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x060044E2 RID: 17634 RVA: 0x00220250 File Offset: 0x0021E450
		public override TaskSuccess Rollback()
		{
			ULS.SendTraceTag(1713182U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PostDisableTask: Updating Content Database for disabled appInstance : {0}", new object[] { base.AppInstanceId });
			SprocWrappers.SetAppRuntimeMetadataIsKilled(TaskContext.Current.Session, base.AppInstanceId, true, base.SiteId);
			ULS.SendTraceTag(1713183U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PostDisableTask: Disabling the app principal for app instance with id: {0}", new object[] { base.AppInstanceId });
			string text = SPAppPrincipalPermissionsManager.SuperuserUpdateAppPrincipalFlags(TaskContext.Current.Session, base.AppInstanceId, base.SiteId, SPAppPrincipalFlag.Killed, true);
			ULS.SendTraceTag(1713184U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PostDisableTask: Updating App Management Service for disabled app principal name: {0}", new object[] { text });
			AppRegistrationAdmin.SuperuserUpdateAppPrincipalFlags(SPServiceContext.Current, text, SPAppPrincipalFlag.Killed, true);
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x170012E4 RID: 4836
		// (get) Token: 0x060044E3 RID: 17635 RVA: 0x00220324 File Offset: 0x0021E524
		// (set) Token: 0x060044E4 RID: 17636 RVA: 0x0022032C File Offset: 0x0021E52C
		protected override ITaskData TaskState
		{
			get
			{
				return this.taskState;
			}
			set
			{
				this.taskState = (AppPrincipalDisablerTaskState)value;
			}
		}

		// Token: 0x04002BB6 RID: 11190
		private AppPrincipalDisablerTaskState taskState;
	}
}
