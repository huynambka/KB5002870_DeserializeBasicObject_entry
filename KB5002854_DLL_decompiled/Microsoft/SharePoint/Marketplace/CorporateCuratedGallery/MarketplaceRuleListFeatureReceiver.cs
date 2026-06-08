using System;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal sealed class MarketplaceRuleListFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		throw new InvalidOperationException();
	}
}
