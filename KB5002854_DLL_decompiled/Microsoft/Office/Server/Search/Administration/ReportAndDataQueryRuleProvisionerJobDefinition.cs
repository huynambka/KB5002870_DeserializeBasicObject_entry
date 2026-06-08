using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class ReportAndDataQueryRuleProvisionerJobDefinition : SPWorkItemJobDefinition
{
	private WorkItemTimerJobState timerJobState;

	internal static Guid ReportAndDataQueryRuleProvisionerWorkItemGuid = new Guid("7A35048F-A4B3-41F0-BE50-8A8C4212A166");

	private static readonly string LogPrefix = DefaultTimerJobName + ": ";

	internal static string DefaultTimerJobName => "ReportAndDataQueryRuleProvisioner";

	public override string DisplayName => StringResourceManager.GetString(LocStringId.ReportsAndDataQueryRuleProvisionerJobDefinition_Title);

	public override string Description => StringResourceManager.GetString(LocStringId.ReportsAndDataQueryRuleProvisionerJobDefinition_Description);

	public override bool EnableBackup => true;

	public ReportAndDataQueryRuleProvisionerJobDefinition()
	{
	}

	public ReportAndDataQueryRuleProvisionerJobDefinition(SPWebApplication webApp)
		: base(DefaultTimerJobName, webApp)
	{
	}

	public override Guid WorkItemType()
	{
		return ReportAndDataQueryRuleProvisionerWorkItemGuid;
	}

	public override void Execute(SPJobState jobState)
	{
		ULS.SendTraceTag(2114898u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0}Execute - start.", new object[1] { LogPrefix }));
		SearchServiceApplicationProxy searchServiceApplicationProxy = null;
		if (((SPBaseCollection)((SPJobDefinition)this).WebApplication.Sites).Count == 0)
		{
			ULS.SendTraceTag(2114899u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0}Execute - Web app {1} has no site collections, but work items in it have not yet been deleted.", new object[2]
			{
				LogPrefix,
				((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id.ToString()
			}));
		}
		else
		{
			ULS.SendTraceTag(2114900u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0}Execute - getting SearchServiceApplicationProxy.", new object[1] { LogPrefix }));
			searchServiceApplicationProxy = ReportsAndDataSearchUtility.GetSearchServiceApplicationProxy(((SPJobDefinition)this).WebApplication.Sites[0]);
			if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(2114901u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0}Execute - Skipping processing of work items since required search service application cannot be found.", new object[1] { LogPrefix }));
				return;
			}
		}
		timerJobState = new WorkItemTimerJobState((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null);
		try
		{
			((SPWorkItemJobDefinition)this).Execute(jobState);
		}
		finally
		{
			timerJobState.Dispose();
			timerJobState = null;
		}
		ULS.SendTraceTag(2114902u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0}Execute - end.", new object[1] { LogPrefix }));
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		TimerJobUtility timerJobUtility = new TimerJobUtility("ReportAndData Query Rule Provisioner Job", jobState);
		try
		{
			timerJobState.OnNextWorkItem(workItem);
			return timerJobUtility.ProcessWorkItem(workItems, workItem, timerJobState, ProcessWorkItemCore);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(2114903u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "{0}ProcessWorkItem - no work to do for a deleted site based on exception: {1}. This work item will be removed from the system after gradual site deletion completes for this site.", LogPrefix, ex.GetType());
			return true;
		}
	}

	private void ProcessWorkItemCore(SPWorkItem workItem, WorkItemTimerJobState timerJobState)
	{
		if (!timerJobState.Web.Exists)
		{
			ULS.SendTraceTag(2114904u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0}ProcessWorkItemCore - no work to do for a web that no longer exists.", new object[1] { LogPrefix }));
			return;
		}
		ULS.SendTraceTag(2114905u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0}ProcessWorkItemCore - start. Getting search service app proxy for web {1}.", new object[2] { LogPrefix, "<PII timerJobState.Web.Url>" }));
		SearchServiceApplicationProxy searchServiceApplicationProxy = ReportsAndDataSearchUtility.GetSearchServiceApplicationProxy(timerJobState.Site);
		if ((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null)
		{
			try
			{
				ReportsAndDataSearchUtility.ProvisionReportsAndDataRule(timerJobState.Web, searchServiceApplicationProxy);
			}
			catch (Exception ex)
			{
				if (!ReportsAndDataSearchUtility.IsExceptionRecoverable(ex))
				{
					ULS.SendExceptionTag(2114907u, ULSCat.msoulscat_SEARCH_Featurization, ex, "{0}ProcessWorkItemCore: failed due to exception: {1}. Stacktrace: {2}.", LogPrefix, ex.GetType(), ex.StackTrace);
					throw;
				}
				ULS.SendTraceTag(2114906u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Monitorable, "{0}ProcessWorkItemCore: unable to provision rule due to {1}. Adding work item to provision reports and data rule for web {2} after necessary services are enabled.", LogPrefix, ex.GetType(), "<PII timerJobState.Web.Url>");
				ReportsAndDataSearchUtility.AddWorkItemToProvisionReportsAndDataRule(timerJobState.Web);
			}
		}
		else
		{
			ULS.SendTraceTag(2114908u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}ProcessWorkItemCore - search proxy for web {1} is unavailable. Adding work item to provision reports and data rule for it later.", new object[2] { LogPrefix, "<PII timerJobState.Web.Url>" }));
			ReportsAndDataSearchUtility.AddWorkItemToProvisionReportsAndDataRule(timerJobState.Web);
		}
		ULS.SendTraceTag(2114909u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0}ProcessWorkItemCore - end for web {1}.", new object[2] { LogPrefix, "<PII timerJobState.Web.Url>" }));
	}
}
