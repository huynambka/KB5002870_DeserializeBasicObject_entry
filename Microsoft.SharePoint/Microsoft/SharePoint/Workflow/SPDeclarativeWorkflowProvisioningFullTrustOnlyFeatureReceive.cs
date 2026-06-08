using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024AE RID: 9390
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDeclarativeWorkflowProvisioningFullTrustOnlyFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x06016F17 RID: 93975 RVA: 0x008BFA1B File Offset: 0x008BDC1B
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public SPDeclarativeWorkflowProvisioningFullTrustOnlyFeatureReceiver()
		{
		}

		// Token: 0x06016F18 RID: 93976 RVA: 0x008BFA24 File Offset: 0x008BDC24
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
			if (definition.FeatureDefinitionScope != SPFeatureDefinitionScope.Farm)
			{
				return;
			}
			SPDeclarativeWorkflowProvisioningFeatureReceiverCommon.FeatureActivatedCommon(properties);
		}
	}
}
