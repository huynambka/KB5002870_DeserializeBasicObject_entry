using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006EF RID: 1775
	internal class SPAppRuntimeMetadataManagementTask : IsolationInvariantTask
	{
		// Token: 0x06004510 RID: 17680 RVA: 0x00220F95 File Offset: 0x0021F195
		public override int GetEstimatedDurationMinutes()
		{
			return 5;
		}

		// Token: 0x06004511 RID: 17681 RVA: 0x00220F98 File Offset: 0x0021F198
		public SPAppRuntimeMetadataManagementTask()
		{
			this.taskData = new SPAppRuntimeMetadataManagementTaskData();
		}

		// Token: 0x06004512 RID: 17682 RVA: 0x00220FAC File Offset: 0x0021F1AC
		public override TaskSuccess Deploy()
		{
			SPAppInstance byId = SPAppInstance.GetById(base.SiteId, base.WebId, base.AppInstanceId);
			SprocWrappers.EnsureAppRuntimeMetadata(TaskContext.Current.Session, base.AppInstanceId, byId.AppPrincipalId, base.SiteId);
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06004513 RID: 17683 RVA: 0x00220FF8 File Offset: 0x0021F1F8
		public override TaskSuccess Rollback()
		{
			SprocWrappers.RemoveAppRuntimeMetadata(TaskContext.Current.Session, base.AppInstanceId, base.SiteId);
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x170012F5 RID: 4853
		// (get) Token: 0x06004514 RID: 17684 RVA: 0x0022101B File Offset: 0x0021F21B
		// (set) Token: 0x06004515 RID: 17685 RVA: 0x00221024 File Offset: 0x0021F224
		protected override ITaskData TaskState
		{
			get
			{
				return this.taskData;
			}
			set
			{
				SPAppRuntimeMetadataManagementTaskData spappRuntimeMetadataManagementTaskData = value as SPAppRuntimeMetadataManagementTaskData;
				this.taskData = spappRuntimeMetadataManagementTaskData;
			}
		}

		// Token: 0x04002BBB RID: 11195
		private SPAppRuntimeMetadataManagementTaskData taskData;
	}
}
