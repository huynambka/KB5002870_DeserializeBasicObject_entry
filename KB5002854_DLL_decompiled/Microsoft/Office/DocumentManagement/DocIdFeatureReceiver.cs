using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.DocumentManagement;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DocIdFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		FeatureActivateDeactivate(receiverProperties, fActivate: true);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties receiverProperties)
	{
		FeatureActivateDeactivate(receiverProperties, fActivate: false);
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	private static void FeatureActivateDeactivate(SPFeatureReceiverProperties receiverProperties, bool fActivate)
	{
		object parent = receiverProperties.Feature.Parent;
		SPSite site = (SPSite)((parent is SPSite) ? parent : null);
		ULS.SendTraceTag(1630694711u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "Document ID/FeatureActivateDeactivate: Entering with fActivate = {0}", fActivate);
		DocumentId.EnableAssignment(site, null, fActivate, fActivate, fOverwriteExistingIds: false, fDocsetCtUpdateOnly: false);
		ULS.SendTraceTag(1630694712u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "Document ID/FeatureActivateDeactivate: Leaving");
	}
}
