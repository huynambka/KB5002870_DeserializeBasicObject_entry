using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RollupPageLayoutsFeatureHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		CommonUtilities.ConfirmNotNull(val, "site");
		ULS.SendTraceTag(1435091u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Deprecated feature RollupPageLayouts activated for site collection {0}", val.Url);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		CommonUtilities.ConfirmNotNull(val, "site");
		ULS.SendTraceTag(1435092u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "RollupPageLayouts site feature is being deactivated for site {0}", val.Url);
	}
}
