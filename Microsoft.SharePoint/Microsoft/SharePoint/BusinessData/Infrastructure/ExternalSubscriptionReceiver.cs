using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003802 RID: 14338
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ExternalSubscriptionReceiver : SPFeatureReceiver
	{
		// Token: 0x060211F1 RID: 135665 RVA: 0x00B7E530 File Offset: 0x00B7C730
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			base.FeatureActivated(properties);
			SPWeb spweb = (SPWeb)properties.Feature.Parent;
			spweb.ExternalSubscriptions.BreakRoleInheritance();
		}
	}
}
