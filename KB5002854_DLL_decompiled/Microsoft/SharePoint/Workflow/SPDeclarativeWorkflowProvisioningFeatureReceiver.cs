using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDeclarativeWorkflowProvisioningFeatureReceiver : SPFeatureReceiver
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPDeclarativeWorkflowProvisioningFeatureReceiver()
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		SPDeclarativeWorkflowProvisioningFeatureReceiverCommon.FeatureActivatedCommon(properties);
	}
}
