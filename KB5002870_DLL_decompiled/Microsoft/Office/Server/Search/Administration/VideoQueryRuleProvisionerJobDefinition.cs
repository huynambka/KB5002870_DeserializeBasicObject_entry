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
internal sealed class VideoQueryRuleProvisionerJobDefinition : SPWorkItemJobDefinition
{
	private WorkItemTimerJobState timerJobState;

	internal static Guid VideoQueryRuleProvisionerWorkItemGuid = new Guid("7A35048F-A4B3-41F0-BE50-8A8C4212A166");

	private static readonly string LogPrefix = DefaultTimerJobName + ": ";

	internal static string DefaultTimerJobName => "VideoQueryRuleProvisioner";

	public override string DisplayName => StringResourceManager.GetString(LocStringId.VideoQueryRuleProvisionerJobDefinition_Title);

	public override string Description => StringResourceManager.GetString(LocStringId.VideoQueryRuleProvisionerJobDefinition_Description);

	public override bool EnableBackup => true;

	public VideoQueryRuleProvisionerJobDefinition()
	{
	}

	public VideoQueryRuleProvisionerJobDefinition(SPWebApplication webApp)
		: base(DefaultTimerJobName, webApp)
	{
	}

	public override Guid WorkItemType()
	{
		return VideoQueryRuleProvisionerWorkItemGuid;
	}

	public override void Execute(SPJobState jobState)
	{
		ULS.SendTraceTag(1073862u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0}Execute - start.", new object[1] { LogPrefix }));
		timerJobState = new WorkItemTimerJobState(fetchWeb: true);
		try
		{
			((SPWorkItemJobDefinition)this).Execute(jobState);
		}
		finally
		{
			timerJobState.Dispose();
			timerJobState = null;
		}
		ULS.SendTraceTag(1073866u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0}Execute - end.", new object[1] { LogPrefix }));
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		TimerJobUtility timerJobUtility = new TimerJobUtility("Video Query Rule Provisioner Job", jobState);
		try
		{
			timerJobState.OnNextWorkItem(workItem);
			return timerJobUtility.ProcessWorkItem(workItems, workItem, timerJobState, ProcessWorkItemCore);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1073867u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "{0}ProcessWorkItem - no work to do for a deleted site based on exception: {1}. This work item will be removed from the system after gradual site deletion completes for this site.", LogPrefix, ex.GetType());
			return true;
		}
	}

	private void ProcessWorkItemCore(SPWorkItem workItem, WorkItemTimerJobState timerJobState)
	{
		if (!timerJobState.Web.Exists)
		{
			ULS.SendTraceTag(1073869u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0}ProcessWorkItemCore - no work to do for a web that no longer exists.", new object[1] { LogPrefix }));
			return;
		}
		ULS.SendTraceTag(1073870u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0}ProcessWorkItemCore - start. Getting search service app proxy for web {1}.", new object[2] { LogPrefix, "<PII timerJobState.Web.Url>" }));
		SearchServiceApplicationProxy searchServiceApplicationProxy = PremiumSearchVerticalsUtility.GetSearchServiceApplicationProxy(timerJobState.Site);
		if ((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null)
		{
			try
			{
				if (string.IsNullOrEmpty(workItem.TextPayload))
				{
					PremiumSearchVerticalsUtility.ProvisionVideoRule(timerJobState.Web, searchServiceApplicationProxy);
				}
				else if (workItem.TextPayload.Equals("UpgradeQueryRuleLocalization", StringComparison.OrdinalIgnoreCase))
				{
					PremiumSearchVerticalsUtility.UpgradeQueryRuleLocalization(timerJobState.Web, searchServiceApplicationProxy);
				}
				else if (workItem.TextPayload.Equals("UpgradeQueryRuleConditionType", StringComparison.OrdinalIgnoreCase))
				{
					PremiumSearchVerticalsUtility.UpgradeQueryRuleConditionType(timerJobState.Web, searchServiceApplicationProxy);
				}
			}
			catch (Exception ex)
			{
				if (!PremiumSearchVerticalsUtility.IsExceptionRecoverable(ex))
				{
					ULS.SendExceptionTag(1651088u, ULSCat.msoulscat_SEARCH_Featurization, ex, "{0}ProcessWorkItemCore: failed due to exception: {1}. Stacktrace: {2}.", LogPrefix, ex.GetType(), ex.StackTrace);
					throw;
				}
				ULS.SendTraceTag(1651087u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Monitorable, "{0}ProcessWorkItemCore: unable to provision rule due to {1}. Adding work item to provision video rule for web {2} after necessary services are enabled.", LogPrefix, ex.GetType(), "<PII timerJobState.Web.Url>");
				PremiumSearchVerticalsUtility.AddWorkItemToProvisionVideoRule(timerJobState.Web);
			}
		}
		else
		{
			ULS.SendTraceTag(1073871u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}ProcessWorkItemCore - search proxy for web {1} is unavailable. Adding work item to provision video rule for it later.", new object[2] { LogPrefix, "<PII timerJobState.Web.Url>" }));
			PremiumSearchVerticalsUtility.AddWorkItemToProvisionVideoRule(timerJobState.Web);
		}
		ULS.SendTraceTag(1073872u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0}ProcessWorkItemCore - end for web {1}.", new object[2] { LogPrefix, "<PII timerJobState.Web.Url>" }));
	}
}
