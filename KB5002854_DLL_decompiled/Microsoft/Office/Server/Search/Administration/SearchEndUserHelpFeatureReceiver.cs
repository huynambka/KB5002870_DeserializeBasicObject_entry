using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class SearchEndUserHelpFeatureReceiver : SPFeatureReceiver
{
	internal const string SearchEndUserHelpCollectionName = "MSSEndUser";

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1718973238u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Installed Search End User Help.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (!SearchHelper.IsSearchSKU)
		{
			ULS.SendTraceTag(1718973239u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Skipped activating Search End User Help Feature for it is NOT search SKU.");
			return;
		}
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentNullException("properties.Feature");
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(1718973240u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "The parent of the feature is not a site.");
			return;
		}
		SPSiteExtension.ActivateHelpCollection(val, "MSSEndUser");
		ULS.SendTraceTag(1718973241u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activated Search End User Help Feature");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		if (!SearchHelper.IsSearchSKU)
		{
			ULS.SendTraceTag(1718973488u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Skipped deactivating Search End User Help Feature for it is NOT search SKU.");
			return;
		}
		ULS.SendTraceTag(1718973489u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Enter SearchEndUserHelpFeature deactivating.");
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentNullException("properties.Feature");
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val != null)
		{
			SPSiteExtension.DeactivateHelpCollection(val, "MSSEndUser");
			ULS.SendTraceTag(1718973491u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Deactivated Search End User Help Feature");
		}
		else
		{
			ULS.SendTraceTag(1718973490u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "SearchEndUserHelpFeature deactivating: site is null.");
		}
	}
}
