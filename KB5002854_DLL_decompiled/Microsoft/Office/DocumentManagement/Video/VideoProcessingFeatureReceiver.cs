using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.DocumentManagement.Video;

internal class VideoProcessingFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}
}
