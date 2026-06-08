using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.SharePoint.Dar;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("CFBF8298-E99C-4E5A-AD34-0BF6DF2F560D")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class DarTaskHouseKeepingJobDefinition : SPAllSitesJobDefinition
{
	internal const string JobName = "DarTaskHouseKeeping";

	public override bool EnableBackup => true;

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.DarTaskHouseKeepingJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.DarTaskHouseKeepingJobDescription);

	public DarTaskHouseKeepingJobDefinition()
	{
	}

	public DarTaskHouseKeepingJobDefinition(SPWebApplication webApp)
		: base("DarTaskHouseKeeping", webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		DateTime utcNow = DateTime.UtcNow;
		ULS.SendTraceTag(7168672u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "DarTask House Keeping Job has started");
		SPMonitoredScope val = new SPMonitoredScope("DarTask House Keeping Job duration");
		try
		{
			((SPAllSitesJobDefinition)this).Execute(contentDatabase, jobState);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(7168673u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "DarTask House Keeping Job has finished.\nTime Spent: {0}. Database: {1}.", DateTime.UtcNow.Subtract(utcNow).ToString(), ((SPPersistedObject)contentDatabase).Name);
	}

	public override void ProcessSite(SPSite siteToProcess, SPJobState jobState)
	{
		if (siteToProcess == null)
		{
			throw new ArgumentNullException("siteToProcess");
		}
		try
		{
			if (string.Compare(SPComplianceUtility.GetTemplate(siteToProcess), SPComplianceConstants.CompliancePolicyCenterTemplate, ignoreCase: true) != 0)
			{
				ULS.SendTraceTag(7168674u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping Policy Processing for site {0} as it is not a policy center.", siteToProcess.Url);
				return;
			}
			if (!SPComplianceUtility.IsSiteLevelDarTaskHouseKeepingFlightEnabled(siteToProcess))
			{
				ULS.SendTraceTag(7168675u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping DarTask house keeping for site {0} as IsSiteLevelDarCleaningFlight Flight is not enabled.", siteToProcess.Url);
				return;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8947098u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "DarTask House Keeping Job has failed for site {0}. Exception : {1} ", siteToProcess.Url, ex);
			return;
		}
		try
		{
			Guid? tenantId = SPComplianceUtility.GetTenantId(siteToProcess);
			string tenantId2 = (tenantId.HasValue ? tenantId.Value.ToString() : Guid.Empty.ToString());
			SPDarServiceProvider sPDarServiceProvider = null;
			DarTaskManager taskManager = null;
			sPDarServiceProvider = new SPDarServiceProvider(siteToProcess.ContentDatabase, jobState);
			taskManager = new DarTaskManager(sPDarServiceProvider);
			TimerJobUtility timerJobUtility = new TimerJobUtility("DarTaskHouseKeeping", jobState);
			timerJobUtility.CancellationGranularity = IterationGranularity.Item;
			timerJobUtility.ResumeGranularity = IterationGranularity.List;
			timerJobUtility.ProcessSite(siteToProcess, delegate
			{
				CleanUpAllTasks(taskManager, tenantId2);
				using SPDarTaskStore taskStore = new SPDarTaskStore(siteToProcess.Url);
				FixUpWorkItem(taskStore);
			});
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(7168704u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "DarTask House Keeping Job has failed for policy center {0}. Exception : {1} ", siteToProcess.Url, ex2);
		}
	}

	private void FixUpWorkItem(SPDarTaskStore taskStore)
	{
		List<Guid> workItemIds = taskStore.GetWorkItemIds();
		if (workItemIds.Count == 0)
		{
			DarFilter darFilter = new DarFilter();
			darFilter.TaskStates = new DarTaskState[1] { DarTaskState.Ready };
			DarFilter filter = darFilter;
			List<DarTask> darTasks = taskStore.GetDarTasks(filter);
			if (darTasks.Count > 0)
			{
				taskStore.CreateWorkItem();
			}
		}
	}

	private void CleanUpAllTasks(DarTaskManager darTaskManager, string tenantId)
	{
		foreach (DarTaskAggregate item in darTaskManager.ServiceProvider.DarTaskAggregateProvider.FindAll(tenantId))
		{
			try
			{
				darTaskManager.CleanAndFixUpTasks(item.TaskType, tenantId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7168705u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "DarTask House Keeping Job has failed for task aggregate: {0}. Tenant {1}. Exception {2}", item.TaskType, item.ScopeId, ex);
			}
		}
	}
}
