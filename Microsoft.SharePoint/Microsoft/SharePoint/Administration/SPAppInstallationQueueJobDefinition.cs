using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000678 RID: 1656
	internal class SPAppInstallationQueueJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x0600417B RID: 16763 RVA: 0x0020B535 File Offset: 0x00209735
		public static Guid SPAppInstallationQueueWorkItemType
		{
			get
			{
				return new Guid("C80E76D7-D6E6-46AA-9253-8F3633CBCA4D");
			}
		}

		// Token: 0x0600417C RID: 16764 RVA: 0x0020B541 File Offset: 0x00209741
		public SPAppInstallationQueueJobDefinition()
		{
		}

		// Token: 0x0600417D RID: 16765 RVA: 0x0020B549 File Offset: 0x00209749
		public SPAppInstallationQueueJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, SPJobLockType.None)
		{
		}

		// Token: 0x0600417E RID: 16766 RVA: 0x0020B554 File Offset: 0x00209754
		public override Guid WorkItemType()
		{
			return SPAppInstallationQueueJobDefinition.SPAppInstallationQueueWorkItemType;
		}

		// Token: 0x0600417F RID: 16767 RVA: 0x0020B55C File Offset: 0x0020975C
		protected override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
		{
			ULS.SendTraceTag(20468312U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Processing work items for app installation queue");
			bool flag = false;
			foreach (object obj in workItems)
			{
				SPWorkItem spworkItem = (SPWorkItem)obj;
				Guid guid;
				if (Guid.TryParse(spworkItem.TextPayload, out guid))
				{
					if (guid == contentDatabase.Id)
					{
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(20468313U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "App installation queued item does not match content database: {0}", new object[] { guid });
					}
				}
			}
			SPAppInstallationQueueJobDefinition.DeleteAllWorkItems(workItems);
			if (flag)
			{
				SPFarm localOrThrow = SPFarm.LocalOrThrow;
				SPAppInstallationJobDefinition value = localOrThrow.TimerService.JobDefinitions.GetValue<SPAppInstallationJobDefinition>("job-app-installation");
				if (value != null)
				{
					ULS.SendTraceTag(20468314U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Scheduling app installation job content db: {0}", new object[] { contentDatabase.Id });
					TaskExecutor.PrioritizeDatabase(contentDatabase);
					try
					{
						value.priorityOnly = true;
						SPTimerJobInvokeInternal.InvokeAdminCmdLineJob(value);
						return true;
					}
					finally
					{
						value.priorityOnly = false;
					}
				}
				ULS.SendTraceTag(20468315U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "App installation job not found and could not be scheduled.");
			}
			return true;
		}

		// Token: 0x06004180 RID: 16768 RVA: 0x0020B6B8 File Offset: 0x002098B8
		private static void DeleteAllWorkItems(SPWorkItemCollection workItems)
		{
			int num = 0;
			foreach (object obj in workItems)
			{
				SPWorkItem spworkItem = (SPWorkItem)obj;
				try
				{
					workItems.DeleteWorkItem(spworkItem.Id);
					num++;
				}
				catch (Exception ex)
				{
					string text = "Caught exception deleting the work item.";
					ULS.SendExceptionTag(20468316U, ULSCat.msoulscat_WSS_General, ex, text, new object[0]);
				}
			}
			if (num > 0)
			{
				ULS.SendTraceTag(20468317U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Dequeued {0} work items", new object[] { num });
			}
		}

		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x06004181 RID: 16769 RVA: 0x0020B77C File Offset: 0x0020997C
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPAppInstallationQueueJobTitle", new object[0]);
			}
		}

		// Token: 0x04002A13 RID: 10771
		internal const string DefaultName = "job-app-install-queue";
	}
}
