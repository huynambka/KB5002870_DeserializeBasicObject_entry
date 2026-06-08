using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A96 RID: 2710
	[Guid("BDEADF17-C265-11d0-BCED-00A0C90AB50F")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPWorkflowFailOverJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x0600736F RID: 29551 RVA: 0x0035365F File Offset: 0x0035185F
		public SPWorkflowFailOverJobDefinition()
		{
		}

		// Token: 0x06007370 RID: 29552 RVA: 0x00353667 File Offset: 0x00351867
		public SPWorkflowFailOverJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x17002169 RID: 8553
		// (get) Token: 0x06007371 RID: 29553 RVA: 0x00353671 File Offset: 0x00351871
		public override string Description
		{
			get
			{
				return SPResource.GetString("WorkflowFailoverJobDescription", new object[0]);
			}
		}

		// Token: 0x1700216A RID: 8554
		// (get) Token: 0x06007372 RID: 29554 RVA: 0x00353683 File Offset: 0x00351883
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleWorkflowFailover", new object[0]);
			}
		}

		// Token: 0x06007373 RID: 29555 RVA: 0x00353695 File Offset: 0x00351895
		public override Guid WorkItemType()
		{
			return SPWorkflowGUIDs.WorkflowFailover;
		}

		// Token: 0x06007374 RID: 29556 RVA: 0x0035369C File Offset: 0x0035189C
		protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			try
			{
				SPSqlCommand spsqlCommand;
				switch (workItem.ItemId)
				{
				case 0:
				{
					ULS.SendTraceTag(1878115U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "In failover job, failover in progress work items for workItem.ParentId: {0}, id: {1}", new object[] { workItem.ParentId, workItem.Id });
					SPSqlCommand spsqlCommand2;
					spsqlCommand = (spsqlCommand2 = SPStoredProceduresContent.proc_FailOverInProgressWorkItems(new Guid?(workItem.Id)));
					try
					{
						spsqlCommand.CommandTimeout = 1000;
						contentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
						goto IL_0137;
					}
					finally
					{
						if (spsqlCommand2 != null)
						{
							((IDisposable)spsqlCommand2).Dispose();
						}
					}
					break;
				}
				case 1:
					break;
				default:
					goto IL_0137;
				}
				ULS.SendTraceTag(1878144U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "In workflow failover job, unlocking workflow instance: {0}, processing id: {1}", new object[] { workItem.ParentId, workItem.Id });
				SPSqlCommand spsqlCommand3;
				spsqlCommand = (spsqlCommand3 = SPStoredProceduresContent.proc_UpdateListItemWorkflowLock(new Guid?(workItem.SiteId), new Guid?(workItem.ParentId), new bool?(false), new Guid?(workItem.Id), null, null));
				try
				{
					contentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				finally
				{
					if (spsqlCommand3 != null)
					{
						((IDisposable)spsqlCommand3).Dispose();
					}
				}
				IL_0137:;
			}
			catch
			{
			}
			return true;
		}

		// Token: 0x1700216B RID: 8555
		// (get) Token: 0x06007375 RID: 29557 RVA: 0x00353834 File Offset: 0x00351A34
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06007376 RID: 29558 RVA: 0x00353838 File Offset: 0x00351A38
		public override void Execute(SPJobState jobState)
		{
			base.Execute(jobState);
			SPWebApplication spwebApplication = base.Parent as SPWebApplication;
			if (base.LockType == SPJobLockType.ContentDatabase)
			{
				SPContentDatabase spcontentDatabase = spwebApplication.ContentDatabases[jobState.TargetInstanceId];
				this.HandleOneContentDatabase(spcontentDatabase);
				return;
			}
			if (base.LockType == SPJobLockType.None)
			{
				foreach (SPContentDatabase spcontentDatabase2 in spwebApplication.ContentDatabases)
				{
					this.HandleOneContentDatabase(spcontentDatabase2);
				}
			}
		}

		// Token: 0x06007377 RID: 29559 RVA: 0x003538C4 File Offset: 0x00351AC4
		private void HandleOneContentDatabase(SPContentDatabase db)
		{
			try
			{
				SqlCommand sqlCommand = new SqlCommand("dbo.proc_FailOverInProgressWorkItems");
				sqlCommand.CommandTimeout = 1000;
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@ProcessingId", SqlDbType.UniqueIdentifier).Value = Guid.Empty;
				db.SqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1967302U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "TimerJob Post WorkItem Processing exception: %s", new object[] { ex.ToString() });
			}
		}

		// Token: 0x040042D7 RID: 17111
		internal const string DefaultName = "job-workflow-failover";

		// Token: 0x02000A97 RID: 2711
		internal enum FailOverType
		{
			// Token: 0x040042D9 RID: 17113
			WorkItemBatchProcessing,
			// Token: 0x040042DA RID: 17114
			WorkflowLock
		}
	}
}
