using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BcsEventsActivatorReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		base.FeatureActivated(properties);
		SPWeb sPWeb = (SPWeb)properties.Feature.Parent;
		if (sPWeb.Features.GetFeature(ExternalSubscriptionStoreConstants.FeatureId) == null)
		{
			sPWeb.Features.Add(ExternalSubscriptionStoreConstants.FeatureId);
		}
	}
}
