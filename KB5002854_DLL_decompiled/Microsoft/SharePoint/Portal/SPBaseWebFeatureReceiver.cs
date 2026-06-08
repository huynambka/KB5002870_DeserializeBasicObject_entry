using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

public class SPBaseWebFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		if (receiverProperties != null && receiverProperties.Feature != null)
		{
			object parent = receiverProperties.Feature.Parent;
			SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
			if (val != null && string.IsNullOrEmpty(val.CustomUploadPage))
			{
				val.CustomUploadPage = "/" + SPUtility.GetLayoutsFolder(val) + "/UploadEx.aspx";
				val.Update();
			}
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties receiverProperties)
	{
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
