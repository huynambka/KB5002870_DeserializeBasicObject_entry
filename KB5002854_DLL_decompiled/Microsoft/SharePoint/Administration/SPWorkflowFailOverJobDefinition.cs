using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Administration;

[Guid("BDEADF17-C265-11d0-BCED-00A0C90AB50F")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPWorkflowFailOverJobDefinition : SPWorkItemJobDefinition
{
	internal enum FailOverType
	{
		WorkItemBatchProcessing,
		WorkflowLock
	}

	internal const string DefaultName = "job-workflow-failover";

	public override string Description => SPResource.GetString("WorkflowFailoverJobDescription");

	public override string DisplayName => SPResource.GetString("TimerJobTitleWorkflowFailover");

	public override bool EnableBackup => true;

	public SPWorkflowFailOverJobDefinition()
	{
	}

	public SPWorkflowFailOverJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override Guid WorkItemType()
	{
		return SPWorkflowGUIDs.WorkflowFailover;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		SPSqlCommand sPSqlCommand = null;
		try
		{
			switch (workItem.ItemId)
			{
			case 0:
				ULS.SendTraceTag(1878115u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "In failover job, failover in progress work items for workItem.ParentId: {0}, id: {1}", workItem.ParentId, workItem.Id);
				using (sPSqlCommand = SPStoredProceduresContent.proc_FailOverInProgressWorkItems(workItem.Id))
				{
					sPSqlCommand.CommandTimeout = 1000;
					contentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
				}
				break;
			case 1:
				ULS.SendTraceTag(1878144u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "In workflow failover job, unlocking workflow instance: {0}, processing id: {1}", workItem.ParentId, workItem.Id);
				using (sPSqlCommand = SPStoredProceduresContent.proc_UpdateListItemWorkflowLock(workItem.SiteId, workItem.ParentId, false, workItem.Id, null, null))
				{
					contentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
				}
				break;
			}
		}
		catch
		{
		}
		return true;
	}

	public override void Execute(SPJobState jobState)
	{
		base.Execute(jobState);
		SPWebApplication sPWebApplication = base.Parent as SPWebApplication;
		if (base.LockType == SPJobLockType.ContentDatabase)
		{
			SPContentDatabase db = sPWebApplication.ContentDatabases[jobState.TargetInstanceId];
			HandleOneContentDatabase(db);
		}
		else
		{
			if (base.LockType != SPJobLockType.None)
			{
				return;
			}
			foreach (SPContentDatabase contentDatabase in sPWebApplication.ContentDatabases)
			{
				HandleOneContentDatabase(contentDatabase);
			}
		}
	}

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
			ULS.SendTraceTag(1967302u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "TimerJob Post WorkItem Processing exception: %s", ex.ToString());
		}
	}
}
