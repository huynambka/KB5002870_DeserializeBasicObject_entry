using System.Collections.Generic;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPExternalSubscriptionListUpgradeFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPFeature feature = properties.Feature;
		if (!(feature.Parent is SPWeb web))
		{
			throw new SPException(SPResource.GetString("FeatureIsNotWebScope"));
		}
		if (upgradeActionName.Equals("RemoveView"))
		{
			EnsureViewsRemoval(web);
		}
	}

	private void EnsureViewsRemoval(SPWeb web)
	{
		string strUrl = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "_private/ExtSubs/AllItems.aspx");
		SPFile file = web.GetFile(strUrl);
		if (file.Exists)
		{
			file.Delete();
		}
	}
}
