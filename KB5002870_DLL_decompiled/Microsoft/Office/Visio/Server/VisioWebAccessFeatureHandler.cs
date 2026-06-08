using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Visio.Server;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class VisioWebAccessFeatureHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1698198133u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "VisioWebAccessFeatureHandler.FeatureActivated");
		if (properties != null && properties.Feature != null && properties.Feature.Parent != null)
		{
			object parent = properties.Feature.Parent;
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			if (val == null)
			{
				ULS.SendTraceTag(1698198134u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "The parent of the feature is not a site.");
			}
			else
			{
				SPSiteExtension.ActivateHelpCollection(val, "VGSEndUser");
			}
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1698198135u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "VisioWebAccessFeatureHandler.FeatureDeactivating");
		if (properties != null && properties.Feature != null && properties.Feature.Parent != null)
		{
			object parent = properties.Feature.Parent;
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			if (val == null)
			{
				ULS.SendTraceTag(1698198136u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "The parent of the feature is not a site.");
			}
			else
			{
				SPSiteExtension.DeactivateHelpCollection(val, "VGSEndUser");
			}
		}
	}
}
