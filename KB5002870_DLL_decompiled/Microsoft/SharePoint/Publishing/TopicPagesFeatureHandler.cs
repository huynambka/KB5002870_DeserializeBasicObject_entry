using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TopicPagesFeatureHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		CommonUtilities.ConfirmNotNull(val, "currentWeb");
		ULS.SendTraceTag(86152u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Deprecated feature TopicPages activated for web {0}", val.Url);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		CommonUtilities.ConfirmNotNull(val, "currentWeb");
		ULS.SendTraceTag(869027u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "TopicPages web feature is deactivating for web {0}", val.Url);
	}
}
