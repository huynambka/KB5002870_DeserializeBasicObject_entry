using System.Security.Permissions;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.DocumentManagement;

public class MetadataNavigationFeatureReceiver : SPFeatureReceiver
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		CommonUtilities.ConfirmNotNull((object)receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull((object)receiverProperties.Feature, "receiverProperties.Feature");
		object parent = receiverProperties.Feature.Parent;
		SPWeb web = (SPWeb)((parent is SPWeb) ? parent : null);
		CommonActivateForRouting(web, bDeferUpdate: false);
	}

	internal static bool CommonActivateForRouting(SPWeb web, bool bDeferUpdate)
	{
		bool flag = true;
		CommonUtilities.ConfirmNotNull((object)web, "web");
		if (string.IsNullOrEmpty(web.CustomUploadPage))
		{
			web.CustomUploadPage = EcmCommonUrls.GetLayoutsUrl(web, EcmCommonUrls.Id.UploadExPageUrl);
			flag = true;
		}
		if (web.FileDialogPostProcessorId != DlcFeatureIds.FileDialogPostProcessor)
		{
			web.FileDialogPostProcessorId = DlcFeatureIds.FileDialogPostProcessor;
			flag = true;
		}
		if (flag && !bDeferUpdate)
		{
			web.Update();
			flag = false;
		}
		return flag;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureDeactivating(SPFeatureReceiverProperties receiverProperties)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
