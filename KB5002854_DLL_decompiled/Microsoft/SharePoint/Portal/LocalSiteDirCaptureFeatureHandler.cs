using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.SiteAdmin;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class LocalSiteDirCaptureFeatureHandler : SPFeatureReceiver
{
	private static Guid featureGuid = new Guid("{8F15B342-80B1-4508-8641-0751E2B55CA6}");

	private static string LocalSiteDirectoryLocation = "DefaultSiteDirectoryLocation";

	private static string SiteDir_EnforceNewSitesListing = LocalSiteDirectoryConstants.EnforceNewListingForSites.ToString();

	private static string SiteDir_EntryRequirements = "SiteDirectoryEntryRequirements";

	private static string SiteDir_SiteCategoriesOptional = SiteDirectoryEntryRequirements.SiteDirectoryCatsOptional.ToString();

	public static Guid FeatureGuid => featureGuid;

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "properties.Feature");
		}
		ULS.SendTraceTag(959473766u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectory: Capture Meta Data feature activated...");
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val != null)
		{
			SPWeb val2 = (val.IsRootWeb ? val : val.Site.RootWeb);
			if (!val2.AllProperties.ContainsKey(LocalSiteDirectoryLocation) && !val2.AllProperties.ContainsKey("DefaultSiteDirectorySiteId") && !val2.AllProperties.ContainsKey("DefaultSiteDirectoryWebId"))
			{
				val2.AllProperties.Add("DefaultSiteDirectorySiteId", val.Site.ID.ToString("D", CultureInfo.InvariantCulture));
				val2.AllProperties.Add("DefaultSiteDirectoryWebId", val.ID.ToString("D", CultureInfo.InvariantCulture));
				val2.AllProperties.Add(SiteDir_EnforceNewSitesListing, "false");
				val2.AllProperties.Add(SiteDir_EntryRequirements, SiteDir_SiteCategoriesOptional);
				val2.Update();
				ULS.SendTraceTag(926508912u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectory: RootWeb property set to site directory location:" + val.ServerRelativeUrl);
			}
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(926508913u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectory: MetaData capture feature deactivating...");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(926508914u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "LocalSiteDirectory: MetaData capture feature uninstalling...");
	}
}
