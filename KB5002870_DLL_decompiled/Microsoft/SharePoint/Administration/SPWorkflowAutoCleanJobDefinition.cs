using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Administration;

[Guid("EF947F83-B39F-4eb1-BA0C-FB9F239AB229")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPWorkflowAutoCleanJobDefinition : SPWorkItemJobDefinition
{
	internal const string DefaultName = "job-workflow-autoclean";

	public override string DisplayName => SPResource.GetString("TimerJobTitleWorkflowAutoClean");

	public override string Description => SPResource.GetString("WorkflowAutoCleanJobDescription");

	public override bool EnableBackup => true;

	public SPWorkflowAutoCleanJobDefinition()
	{
	}

	public SPWorkflowAutoCleanJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
		base.Schedule = SPSchedule.FromString("daily between 22:00:00 and 6:00:00");
		base.IsDisabled = webApplication.Farm.InitializationSettings.GetValueOrDefault(SPFarmInitializationSettings.Network_LegacyWorkflowNotEnabled, defaultValue: false);
	}

	public override void Execute(SPJobState jobState)
	{
		try
		{
			SPWebApplication sPWebApplication = base.Parent as SPWebApplication;
			SPContentDatabase sPContentDatabase = sPWebApplication.ContentDatabases[jobState.TargetInstanceId];
			int value = 0;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AutoCleanupWorkflows(true, value);
			if (!sPContentDatabase.SupportsDeferDiskUsageUpdateInWorkflowCleanup && sPSqlCommand.Parameters.Contains("@DeferUpdateDiskUsed"))
			{
				sPSqlCommand.Parameters.RemoveAt("@DeferUpdateDiskUsed");
			}
			if (!sPContentDatabase.SupportsDontDropAllInWorkflowCleanup && sPSqlCommand.Parameters.Contains("@DropAll"))
			{
				sPSqlCommand.Parameters.RemoveAt("@DropAll");
			}
			sPSqlCommand.CommandTimeout = 1000;
			sPContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(546140828u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "SPWorkflowJobDefinition.Execute: Unexpected exception while running proc_AutoCleanupWorkflows: {0}", ex.ToString());
		}
		base.Execute(jobState);
	}

	public override Guid WorkItemType()
	{
		return SPWorkflowGUIDs.WorkflowAutoCleanType;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		try
		{
			SPSqlCommand sPSqlCommand;
			using (sPSqlCommand = SPStoredProceduresContent.proc_AutoDropWorkflows(workItem.SiteId, null, workItem.ParentId, workItem.ItemId, null, null, 1, null, false))
			{
				if (!contentDatabase.SupportsDeferDiskUsageUpdateInWorkflowCleanup && sPSqlCommand.Parameters.Contains("@DeferUpdateDiskUsed"))
				{
					sPSqlCommand.Parameters.RemoveAt("@DeferUpdateDiskUsed");
				}
				sPSqlCommand.CommandTimeout = 2000;
				contentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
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
}
