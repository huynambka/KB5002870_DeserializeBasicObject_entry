using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024AD RID: 9389
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDeclarativeWorkflowProvisioningFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x06016F15 RID: 93973 RVA: 0x008BFA0B File Offset: 0x008BDC0B
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public SPDeclarativeWorkflowProvisioningFeatureReceiver()
		{
		}

		// Token: 0x06016F16 RID: 93974 RVA: 0x008BFA13 File Offset: 0x008BDC13
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			SPDeclarativeWorkflowProvisioningFeatureReceiverCommon.FeatureActivatedCommon(properties);
		}
	}
}
