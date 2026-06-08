using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteAssetsFeatureReceiver : SPFeatureReceiver
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (!(properties.Feature.Parent is SPWeb sPWeb))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException"));
		}
		sPWeb.Lists.EnsureSiteAssetsLibrary();
	}
}
