using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A94 RID: 2708
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("EF947F83-B39F-4eb1-BA0C-FB9F239AB229")]
	internal class SPWorkflowAutoCleanJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x0600735B RID: 29531 RVA: 0x00352ACB File Offset: 0x00350CCB
		public SPWorkflowAutoCleanJobDefinition()
		{
		}

		// Token: 0x0600735C RID: 29532 RVA: 0x00352AD3 File Offset: 0x00350CD3
		public SPWorkflowAutoCleanJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
			base.Schedule = SPSchedule.FromString("daily between 22:00:00 and 6:00:00");
			base.IsDisabled = webApplication.Farm.InitializationSettings.GetValueOrDefault<bool>(SPFarmInitializationSettings.Network_LegacyWorkflowNotEnabled, false);
		}

		// Token: 0x1700215F RID: 8543
		// (get) Token: 0x0600735D RID: 29533 RVA: 0x00352B09 File Offset: 0x00350D09
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleWorkflowAutoClean", new object[0]);
			}
		}

		// Token: 0x17002160 RID: 8544
		// (get) Token: 0x0600735E RID: 29534 RVA: 0x00352B1B File Offset: 0x00350D1B
		public override string Description
		{
			get
			{
				return SPResource.GetString("WorkflowAutoCleanJobDescription", new object[0]);
			}
		}

		// Token: 0x0600735F RID: 29535 RVA: 0x00352B30 File Offset: 0x00350D30
		public override void Execute(SPJobState jobState)
		{
			try
			{
				SPWebApplication spwebApplication = base.Parent as SPWebApplication;
				SPContentDatabase spcontentDatabase = spwebApplication.ContentDatabases[jobState.TargetInstanceId];
				int num = 0;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AutoCleanupWorkflows(new bool?(true), new int?(num)))
				{
					if (!spcontentDatabase.SupportsDeferDiskUsageUpdateInWorkflowCleanup && spsqlCommand.Parameters.Contains("@DeferUpdateDiskUsed"))
					{
						spsqlCommand.Parameters.RemoveAt("@DeferUpdateDiskUsed");
					}
					if (!spcontentDatabase.SupportsDontDropAllInWorkflowCleanup && spsqlCommand.Parameters.Contains("@DropAll"))
					{
						spsqlCommand.Parameters.RemoveAt("@DropAll");
					}
					spsqlCommand.CommandTimeout = 1000;
					spcontentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(546140828U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "SPWorkflowJobDefinition.Execute: Unexpected exception while running proc_AutoCleanupWorkflows: {0}", new object[] { ex.ToString() });
			}
			base.Execute(jobState);
		}

		// Token: 0x06007360 RID: 29536 RVA: 0x00352C40 File Offset: 0x00350E40
		public override Guid WorkItemType()
		{
			return SPWorkflowGUIDs.WorkflowAutoCleanType;
		}

		// Token: 0x06007361 RID: 29537 RVA: 0x00352C48 File Offset: 0x00350E48
		protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			try
			{
				SPSqlCommand spsqlCommand2;
				SPSqlCommand spsqlCommand = (spsqlCommand2 = SPStoredProceduresContent.proc_AutoDropWorkflows(new Guid?(workItem.SiteId), null, new Guid?(workItem.ParentId), new int?(workItem.ItemId), null, null, new int?(1), null, new bool?(false)));
				try
				{
					if (!contentDatabase.SupportsDeferDiskUsageUpdateInWorkflowCleanup && spsqlCommand.Parameters.Contains("@DeferUpdateDiskUsed"))
					{
						spsqlCommand.Parameters.RemoveAt("@DeferUpdateDiskUsed");
					}
					spsqlCommand.CommandTimeout = 2000;
					contentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				finally
				{
					if (spsqlCommand2 != null)
					{
						((IDisposable)spsqlCommand2).Dispose();
					}
				}
			}
			catch
			{
			}
			finally
			{
				workItem.Delete();
			}
			return true;
		}

		// Token: 0x17002161 RID: 8545
		// (get) Token: 0x06007362 RID: 29538 RVA: 0x00352D3C File Offset: 0x00350F3C
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040042D5 RID: 17109
		internal const string DefaultName = "job-workflow-autoclean";
	}
}
