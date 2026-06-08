using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ExternalSubscriptionReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		base.FeatureActivated(properties);
		SPWeb sPWeb = (SPWeb)properties.Feature.Parent;
		sPWeb.ExternalSubscriptions.BreakRoleInheritance();
	}
}
