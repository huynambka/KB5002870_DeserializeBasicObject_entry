using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory.SharePoint.Utils;
using Microsoft.Office.Server.SiteProvisioning;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[Guid("D5B583ED-74AB-4E24-A18C-CB09FAF58078")]
internal class SPSiteProvisioningManager : SiteProvisioningManager<SiteProvisioningContext>
{
	private static readonly Guid AddCreatorToOwnerGroupKillSwitch = new Guid("A38342E4-63F0-4581-ADF4-9405AD0D3295");

	internal SPSiteProvisioningManager(SPSiteCreationRequest creationRequest)
	{
		SiteProvisioningContext siteProvisioningContext = new SiteProvisioningContext
		{
			Title = creationRequest.Title
		};
		if (!string.IsNullOrEmpty(creationRequest.Url))
		{
			Uri asUri = new HttpUrlBuilder(creationRequest.Url).GetAsUri();
			siteProvisioningContext.DesiredAbsoluteUri = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(asUri, (SPUrlZone?)(SPUrlZone)0);
		}
		siteProvisioningContext.Description = creationRequest.Description;
		siteProvisioningContext.Classification = creationRequest.Classification;
		siteProvisioningContext.SiteDesignId = creationRequest.SiteDesignId;
		siteProvisioningContext.ShareByEmailEnabled = creationRequest.ShareByEmailEnabled;
		siteProvisioningContext.WebTemplateExtensionId = creationRequest.WebTemplateExtensionId;
		siteProvisioningContext.Lcid = creationRequest.Lcid;
		siteProvisioningContext.WebTemplate = creationRequest.WebTemplate;
		provCtx = siteProvisioningContext;
	}

	internal SPSiteProvisioningManager(string url)
	{
		SiteProvisioningContext siteProvisioningContext = new SiteProvisioningContext();
		if (!string.IsNullOrEmpty(url))
		{
			siteProvisioningContext.DesiredAbsoluteUri = new HttpUrlBuilder(url).GetAsUri();
		}
		provCtx = siteProvisioningContext;
	}

	internal SPSiteProvisioningManager(SiteProvisioningContext provCtx)
	{
		base.provCtx = provCtx;
	}

	protected override int InitCompatibilityLevel()
	{
		return 15;
	}

	protected override string InitTitle()
	{
		return provCtx.Title;
	}

	protected override string InitWebTemplate()
	{
		return provCtx.WebTemplate;
	}

	protected override bool InitShareByEmailEnabled()
	{
		return provCtx.ShareByEmailEnabled;
	}

	protected override void GetCreateSiteMonitorTags(out uint startTag, out uint successTag, out uint unexpectedFailureTag, out uint expectedFailureTag)
	{
		startTag = TaggingUtilities.ReserveTag(34100104u);
		successTag = TaggingUtilities.ReserveTag(34100105u);
		unexpectedFailureTag = TaggingUtilities.ReserveTag(34100106u);
		expectedFailureTag = TaggingUtilities.ReserveTag(34100107u);
	}

	protected override Uri GetNextAbsoluteUri(int attemptIndex)
	{
		if (attemptIndex == 0)
		{
			return provCtx.DesiredAbsoluteUri;
		}
		return null;
	}

	protected override Uri InitDesiredAbsoluteUri()
	{
		return provCtx.DesiredAbsoluteUri;
	}

	protected override Uri InitRootSiteUri()
	{
		if (provCtx.RootSiteUri == null)
		{
			if (SPContext.Current == null || SPContext.Current.Site == null)
			{
				ULS.SendTraceTag(34100108u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Neither SiteSubscription nor WebApp is available. Unable to initialize RootSiteUri");
				throw new SiteProvisioningException(SiteProvisioningExceptionType.RootSiteEmpty);
			}
			string portalUrl = CommonGroupsUtils.GetPortalUrl(SPContext.Current.Site.SiteSubscription, SPContext.Current.Site);
			provCtx.RootSiteUri = new HttpUrlBuilder(portalUrl).GetAsUri();
		}
		return provCtx.RootSiteUri;
	}

	protected override void RunPostProvisioningTasks(SPSite newSite, SPWeb newRootWeb, SPMonitoredScope scope, ref string strError)
	{
		if (SPKillSwitch.IsActivated(new Guid("EB0BF54B-DFFF-4F3F-B27E-F317F160BB21"), "2/13/2018", "Create default SPGroups through SPFeatures") || newRootWeb.Features[WssFeatureIds.DefaultSPGroupsSiteMaster] == null)
		{
			newRootWeb.CreateDefaultAssociatedGroups(provCtx.Owner, (string)null, newRootWeb.Title);
		}
	}

	internal SiteSyncProvisioningState PollSiteState(out SPSite existingSite)
	{
		existingSite = null;
		try
		{
			InitializeCoreContext();
			SPUser val = SiteSyncProvisioningManager.SetUserInContext(provCtx, provCtx.RootSite);
			string serverRelativeUrl = SiteProvisioningUtility.GetServerRelativeUrl(provCtx.DesiredAbsoluteUri);
			if (SiteInstantiationWorkItemJobDefinition.HasPendingRequestInQueue(provCtx.RootSite, hasUserId: true, ((SPMember)val).ID, GetType().GUID, serverRelativeUrl, out var _))
			{
				return SiteSyncProvisioningState.Creating;
			}
			if (HasExistingSite(provCtx.DesiredAbsoluteUri, out existingSite))
			{
				return SiteSyncProvisioningState.Created;
			}
			return SiteSyncProvisioningState.NoWorkItemFound;
		}
		finally
		{
			DisposeRootSite();
		}
	}
}
