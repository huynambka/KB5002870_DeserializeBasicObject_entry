using System;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BD7 RID: 7127
	internal class OwnerHandler : BaseHandler
	{
		// Token: 0x06011B50 RID: 72528 RVA: 0x006D8AF4 File Offset: 0x006D6CF4
		internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
		{
			aIRReference.OwnerTenantId = this.GetSourceItemTenantId(context);
			aIRReference.OwnerTenantName = ItemReferenceUtil.GetTenantDisplayName(context.SourceItemParentSite);
			if (context.SourceItemOwner != null)
			{
				aIRReference.OwnerID = context.SourceItemOwner.LoginName;
				aIRReference.OwnerDisplayName = context.SourceItemOwner.Name;
				aIRReference.OwnerSipAddress = context.SourceItemOwner.SipAddress;
			}
		}

		// Token: 0x06011B51 RID: 72529 RVA: 0x006D8B5C File Offset: 0x006D6D5C
		private Guid GetSourceItemTenantId(SharedWithContext context)
		{
			SPSiteSubscription siteSubscription = context.SourceItemParentSite.SiteSubscription;
			return (siteSubscription == null) ? SPSiteSubscriptionIdentifier.Default : siteSubscription.Id;
		}
	}
}
