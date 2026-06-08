using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDeclarativeWorkflowProvisioningFullTrustOnlyFeatureReceiver : SPFeatureReceiver
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPDeclarativeWorkflowProvisioningFullTrustOnlyFeatureReceiver()
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		SPFeatureDefinition definition = properties.Definition;
		if (definition == null)
		{
			throw new ArgumentNullException("properties.Definition");
		}
		if (definition.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm)
		{
			SPDeclarativeWorkflowProvisioningFeatureReceiverCommon.FeatureActivatedCommon(properties);
		}
	}
}
