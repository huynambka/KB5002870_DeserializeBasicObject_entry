using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Administration;

internal class SPAppInstallationQueueJobDefinition : SPWorkItemJobDefinition
{
	internal const string DefaultName = "job-app-install-queue";

	public static Guid SPAppInstallationQueueWorkItemType => new Guid("C80E76D7-D6E6-46AA-9253-8F3633CBCA4D");

	public override string DisplayName => SPResource.GetString("SPAppInstallationQueueJobTitle");

	public SPAppInstallationQueueJobDefinition()
	{
	}

	public SPAppInstallationQueueJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, SPJobLockType.None)
	{
	}

	public override Guid WorkItemType()
	{
		return SPAppInstallationQueueWorkItemType;
	}

	protected override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
	{
		ULS.SendTraceTag(20468312u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Processing work items for app installation queue");
		bool flag = false;
		foreach (SPWorkItem workItem in workItems)
		{
			if (Guid.TryParse(workItem.TextPayload, out var result))
			{
				if (result == contentDatabase.Id)
				{
					flag = true;
					continue;
				}
				ULS.SendTraceTag(20468313u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "App installation queued item does not match content database: {0}", result);
			}
		}
		DeleteAllWorkItems(workItems);
		if (flag)
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			SPAppInstallationJobDefinition value = localOrThrow.TimerService.JobDefinitions.GetValue<SPAppInstallationJobDefinition>("job-app-installation");
			if (value != null)
			{
				ULS.SendTraceTag(20468314u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Scheduling app installation job content db: {0}", contentDatabase.Id);
				TaskExecutor.PrioritizeDatabase(contentDatabase);
				try
				{
					value.priorityOnly = true;
					SPTimerJobInvokeInternal.InvokeAdminCmdLineJob(value);
				}
				finally
				{
					value.priorityOnly = false;
				}
			}
			else
			{
				ULS.SendTraceTag(20468315u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "App installation job not found and could not be scheduled.");
			}
		}
		return true;
	}

	private static void DeleteAllWorkItems(SPWorkItemCollection workItems)
	{
		int num = 0;
		foreach (SPWorkItem workItem in workItems)
		{
			try
			{
				workItems.DeleteWorkItem(workItem.Id);
				num++;
			}
			catch (Exception ex)
			{
				string output = "Caught exception deleting the work item.";
				ULS.SendExceptionTag(20468316u, ULSCat.msoulscat_WSS_General, ex, output);
			}
		}
		if (num > 0)
		{
			ULS.SendTraceTag(20468317u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Dequeued {0} work items", num);
		}
	}
}
