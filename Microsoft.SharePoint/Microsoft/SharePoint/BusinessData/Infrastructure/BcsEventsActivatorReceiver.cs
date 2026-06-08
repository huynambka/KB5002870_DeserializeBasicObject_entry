using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003803 RID: 14339
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class BcsEventsActivatorReceiver : SPFeatureReceiver
	{
		// Token: 0x060211F3 RID: 135667 RVA: 0x00B7E568 File Offset: 0x00B7C768
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			base.FeatureActivated(properties);
			SPWeb spweb = (SPWeb)properties.Feature.Parent;
			if (spweb.Features.GetFeature(ExternalSubscriptionStoreConstants.FeatureId) == null)
			{
				spweb.Features.Add(ExternalSubscriptionStoreConstants.FeatureId);
			}
		}
	}
}
