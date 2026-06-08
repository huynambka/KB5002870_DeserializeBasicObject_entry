using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal abstract class VariationsSpawnJobDefinitionBase : SPWorkItemJobDefinition
{
	private WorkItemTimerJobState workItemTimerJobState;

	internal abstract string JobName { get; }

	protected virtual IterationGranularity CancellationGranularity => IterationGranularity.Item;

	protected virtual IterationGranularity ResumeGranularity => IterationGranularity.Item;

	protected VariationsSpawnJobDefinitionBase()
	{
	}

	protected VariationsSpawnJobDefinitionBase(string name, SPWebApplication webApp)
		: base(name, webApp)
	{
	}

	protected abstract void PerformVariationsSpawn(SPWorkItem workItem, SPWeb currentWeb, CachedVariationSettings variationSettings);

	public override void Execute(SPJobState jobState)
	{
		DateTime now = DateTime.Now;
		ULS.SendTraceTag(1664104296u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "{0} has started", JobName);
		workItemTimerJobState = new WorkItemTimerJobState(fetchWeb: true);
		try
		{
			((SPWorkItemJobDefinition)this).Execute(jobState);
		}
		finally
		{
			workItemTimerJobState.Dispose();
			workItemTimerJobState = null;
		}
		DateTime now2 = DateTime.Now;
		ULS.SendTraceTag(1664104297u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "{0} has finished.\nTime Spent: {1}", JobName, now2.Subtract(now).ToString());
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		TimerJobUtility timerJobUtility = new TimerJobUtility(JobName, jobState);
		timerJobUtility.CancellationGranularity = CancellationGranularity;
		timerJobUtility.ResumeGranularity = ResumeGranularity;
		using (new VariationContext(timerJobUtility))
		{
			return timerJobUtility.ProcessWorkItem(workItems, workItem, workItemTimerJobState, ProcessWorkItemCore);
		}
	}

	private void ProcessWorkItemCore(SPWorkItem workItem, WorkItemTimerJobState timerJobState)
	{
		CommonUtilities.ConfirmNotNull(workItem, "workItem");
		CommonUtilities.ConfirmNotNull(timerJobState, "timerJobState");
		ULS.SendTraceTag(1651914096u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Entering ProcessWorkItem for {0}.", JobName);
		SPSite site = timerJobState.Site;
		SPWeb rootWeb = site.RootWeb;
		CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(site, forceRefresh: true);
		SPWeb val = site.OpenWeb(CommonUtilities.GetSiteRelativeUrlFromFullUrl(cachedVariationSettings.RootPublishingWebUrl), false);
		try
		{
			using (new ThreadCultureScope(cachedVariationSettings.RootWebLocale, cachedVariationSettings.RootWebUICulture))
			{
				using (new VariationContext(site, rootWeb, val))
				{
					PerformVariationsSpawn(workItem, timerJobState.Web, cachedVariationSettings);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(1651914099u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Leaving ProcessWorkItem for {0}.", JobName);
	}
}
