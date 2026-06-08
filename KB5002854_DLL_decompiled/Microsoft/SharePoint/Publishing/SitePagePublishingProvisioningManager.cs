using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory.SharePoint.Utils;
using Microsoft.Office.Server.SiteProvisioning;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[Guid("4CAF6CB4-5EF3-47A4-B4B9-D6C768ED7DC4")]
internal class SitePagePublishingProvisioningManager : SiteProvisioningManager<SitePagePublishingProvisioningContext>
{
	internal const string SitePagePublishingTemplateNoConfig = "SITEPAGEPUBLISHING";

	internal const string SitePagePublishingTemplate = "SITEPAGEPUBLISHING#0";

	private static readonly Guid AddCreatorToOwnerGroupKillSwitch = new Guid("A38342E4-63F0-4581-ADF4-9405AD0D3295");

	internal SitePagePublishingProvisioningManager(CommunicationSiteCreationRequest creationRequest)
		: this(new SitePagePublishingProvisioningContext(creationRequest))
	{
	}

	internal SitePagePublishingProvisioningManager(string url)
		: this(new SitePagePublishingProvisioningContext(url))
	{
	}

	internal SitePagePublishingProvisioningManager(SitePagePublishingProvisioningContext provCtx)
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
		return "SITEPAGEPUBLISHING#0";
	}

	protected override void GetCreateSiteMonitorTags(out uint startTag, out uint successTag, out uint unexpectedFailureTag, out uint expectedFailureTag)
	{
		startTag = TaggingUtilities.ReserveTag(21549384u);
		successTag = TaggingUtilities.ReserveTag(21549385u);
		unexpectedFailureTag = TaggingUtilities.ReserveTag(21549386u);
		expectedFailureTag = TaggingUtilities.ReserveTag(21549387u);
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
				ULS.SendTraceTag(21549388u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Neither SiteSubscription nor WebApp is available. Unable to initialize RootSiteUri");
				throw new SiteProvisioningException(SiteProvisioningExceptionType.RootSiteEmpty);
			}
			string portalUrl = CommonGroupsUtils.GetPortalUrl(SPContext.Current.Site.SiteSubscription, SPContext.Current.Site);
			provCtx.RootSiteUri = new HttpUrlBuilder(portalUrl).GetAsUri();
		}
		return provCtx.RootSiteUri;
	}

	protected override bool InitShareByEmailEnabled()
	{
		return provCtx.AllowFileSharingForGuestUsers;
	}

	protected override void RunPostProvisioningTasks(SPSite newSite, SPWeb newRootWeb, SPMonitoredScope scope, ref string strError)
	{
		if (SPKillSwitch.IsActivated(new Guid("7497CE96-FEDF-4A28-97F4-690DE611AFB3"), "2/13/2018", "Only set Classification,ShareByEmailEnabled in CreateSiteCore") || !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOneDriveForGuestUsers) || SPKillSwitch.IsActivated(new Guid("BB81916F-E9C2-429C-8E53-1588E5A7955A"), "12/06/2017", "Apply SiteClassification KillSwitch"))
		{
			newSite.Classification = provCtx.Classification.ToString();
			newSite.ShareByEmailEnabled = provCtx.AllowFileSharingForGuestUsers;
		}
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
