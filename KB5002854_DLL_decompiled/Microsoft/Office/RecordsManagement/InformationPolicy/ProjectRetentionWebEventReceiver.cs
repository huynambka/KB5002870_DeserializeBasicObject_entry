using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

internal class ProjectRetentionWebEventReceiver : SPWebEventReceiver
{
	internal static readonly string ReceiverName = typeof(ProjectRetentionWebEventReceiver).Name;

	internal static readonly int SequenceNumber = 2500;

	public override void WebDeleting(SPWebEventProperties properties)
	{
		ULS.SendTraceTag(1385809u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "ProjectRetention WebDeleting EventReceiver: start.");
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ProjectRetentionWebDeleting", TaggingUtilities.ReserveTag(21630976u), TaggingUtilities.ReserveTag(21630977u), TaggingUtilities.ReserveTag(21630978u), (SPLogType)0))
		{
			CommonUtilities.ConfirmNotNull((object)properties, "properties");
			((SPWebEventReceiver)this).WebDeleting(properties);
			SPWeb web = properties.Web;
			try
			{
				string url = web.Url;
				Guid iD = web.ID;
				Guid iD2 = web.Site.ID;
				Guid siteSubscriptionId = ProjectPolicyTeamMailBoxActionTimerJobUtility.GetSiteSubscriptionId(web.Site);
				string teamMailBoxId = string.Empty;
				if (ProjectPolicyTeamMailBoxActionTimerJobUtility.TryGetTeamMailBoxId(web, out teamMailBoxId))
				{
					ULS.SendTraceTag(1385810u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "There is a Team Mail Boxes associated with the site at {0}.", url);
					string currentPayLoad = ProjectPolicyTeamMailBoxActionTimerJobUtility.TeamMailBoxIdToPayLoad(url, teamMailBoxId);
					ProjectPolicyTeamMailBoxActionWorkItem pptmbawi = new ProjectPolicyTeamMailBoxActionWorkItem(ProjectPolicyTeamMailBoxActionOption.DeleteTeamMailBox_WebDelete, 0, iD, iD2, siteSubscriptionId, currentPayLoad);
					Guid guid = ProjectPolicyTeamMailBoxActionTimerJobUtility.SubmitTeamMailBoxWorkItemInElevatedMode(iD2, pptmbawi);
					sPReliabilityMonitor.Success();
					ULS.SendTraceTag(1385811u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully submit a timer job with id {0} to unlink the Team Mail Boxes associated with the web at {1}.", guid, url);
				}
				else
				{
					string text = string.Format(CultureInfo.InvariantCulture, "There is no Team Mail Box associated with the web at {0}.", new object[1] { url });
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21630979u), text);
					ULS.SendTraceTag(1385812u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, text);
				}
			}
			finally
			{
				((IDisposable)web)?.Dispose();
			}
		}
		ULS.SendTraceTag(1385813u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "ProjectRetention WebDeleting EventReceiver: end.");
	}

	public override void WebDeleted(SPWebEventProperties properties)
	{
		ULS.SendTraceTag(885315u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "ProjectRetention WebDeleted EventReceiver: start.");
		CommonUtilities.ConfirmNotNull((object)properties, "properties");
		((SPWebEventReceiver)this).WebDeleted(properties);
		Guid webId = properties.WebId;
		ULS.SendTraceTag(885316u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "ProjectRetention WebDeleted EventReceiver: the web that is deleted with id {0} and url {1}.", webId, properties.ServerRelativeUrl);
		SPWeb web = properties.Web;
		try
		{
			SPSite site = web.Site;
			SPList projectPolicyItemList = ProjectPolicyItemListUtility.GetProjectPolicyItemList(site);
			SPListItem projectPolicyItemWithProjectWebGuid = ProjectPolicyItemListUtility.GetProjectPolicyItemWithProjectWebGuid(projectPolicyItemList, webId);
			if (projectPolicyItemWithProjectWebGuid != null)
			{
				ULS.SendTraceTag(885317u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "ProjectRetention WebDeleted EventReceiver: find the project item with id {0} of the deleted web.", webId);
				((SPItem)projectPolicyItemWithProjectWebGuid).Delete();
				ULS.SendTraceTag(885318u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "ProjectRetention WebDeleted EventReceiver: successfully delete the project item with id {0} of the deleted web.", webId);
			}
		}
		finally
		{
			((IDisposable)web)?.Dispose();
		}
		ULS.SendTraceTag(885319u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "ProjectRetention WebDeleted EventReceiver: end.");
	}

	public override void SiteDeleting(SPWebEventProperties properties)
	{
		ULS.SendTraceTag(1385814u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "ProjectRetention SiteDeleting EventReceiver: start.");
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ProjectRetentionSiteDeleting", TaggingUtilities.ReserveTag(21630980u), TaggingUtilities.ReserveTag(21630981u), TaggingUtilities.ReserveTag(21630982u), (SPLogType)0))
		{
			CommonUtilities.ConfirmNotNull((object)properties, "properties");
			((SPWebEventReceiver)this).SiteDeleting(properties);
			SPWeb web = properties.Web;
			try
			{
				SPSite site = web.Site;
				Dictionary<string, string> teamMailBoxIds = ProjectPolicyTeamMailBoxActionTimerJobUtility.GetTeamMailBoxIds(site);
				Guid iD = site.ID;
				Guid siteSubscriptionId = ProjectPolicyTeamMailBoxActionTimerJobUtility.GetSiteSubscriptionId(site);
				string url = site.RootWeb.Url;
				int count = teamMailBoxIds.Count;
				if (count > 0)
				{
					ULS.SendTraceTag(1385815u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "There are {0} Team Mail Boxes associated with the site at {1}.", count, url);
					string currentPayLoad = ProjectPolicyTeamMailBoxActionTimerJobUtility.TeamMailBoxIdsToPayLoad(teamMailBoxIds);
					ProjectPolicyTeamMailBoxActionWorkItem pptmbawi = new ProjectPolicyTeamMailBoxActionWorkItem(ProjectPolicyTeamMailBoxActionOption.DeleteTeamMailBox_SiteDelete, 0, Guid.Empty, iD, siteSubscriptionId, currentPayLoad);
					Guid guid = ProjectPolicyTeamMailBoxActionTimerJobUtility.SubmitTeamMailBoxWorkItemInElevatedMode(iD, pptmbawi);
					sPReliabilityMonitor.Success();
					ULS.SendTraceTag(1385816u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully submit a timer job with id {0} to unlink all Team Mail Boxes associated with the site at {1}.", guid, url);
				}
				else
				{
					string text = string.Format(CultureInfo.InvariantCulture, "There is no Team Mail Box associated with the site at {0}.", new object[1] { url });
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21630983u), text);
					ULS.SendTraceTag(1385817u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, text);
				}
			}
			finally
			{
				((IDisposable)web)?.Dispose();
			}
		}
		ULS.SendTraceTag(1385818u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "ProjectRetention SiteDeleting EventReceiver: end.");
	}
}
