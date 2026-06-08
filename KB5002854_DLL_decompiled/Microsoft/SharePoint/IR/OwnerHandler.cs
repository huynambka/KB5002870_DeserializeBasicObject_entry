using System;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR;

internal class OwnerHandler : BaseHandler
{
	internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
	{
		aIRReference.OwnerTenantId = GetSourceItemTenantId(context);
		aIRReference.OwnerTenantName = ItemReferenceUtil.GetTenantDisplayName(context.SourceItemParentSite);
		if (context.SourceItemOwner != null)
		{
			aIRReference.OwnerID = context.SourceItemOwner.LoginName;
			aIRReference.OwnerDisplayName = context.SourceItemOwner.Name;
			aIRReference.OwnerSipAddress = context.SourceItemOwner.SipAddress;
		}
	}

	private Guid GetSourceItemTenantId(SharedWithContext context)
	{
		SPSiteSubscription siteSubscription = context.SourceItemParentSite.SiteSubscription;
		return (siteSubscription == null) ? SPSiteSubscriptionIdentifier.Default : siteSubscription.Id;
	}
}
