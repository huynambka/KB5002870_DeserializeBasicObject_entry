using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ProductCatalogListTemplateFeatureHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPSite value = (SPSite)((parent is SPSite) ? parent : null);
		CommonUtilities.ConfirmNotNull(value, "site");
		ULS.SendTraceTag(1847628u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Product Catalog List Template Feature activation event handled.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1847630u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Product Catalog List Template Feature deactivation event handled.");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1847631u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Product Catalog List Template features installing.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1847632u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Product Catalog List Template features uninstalling.");
	}
}
