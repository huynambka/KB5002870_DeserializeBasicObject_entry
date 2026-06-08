using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR;

internal class RemoteItemIDsHandler : BaseHandler
{
	internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
	{
		aIRReference.RemoteItemSiteId = context.SourceItemParentSite.ID;
		aIRReference.RemoteItemWebId = context.SourceItemParentWeb.ID;
		aIRReference.RemoteItemListId = context.SourceItem.ParentList.ID;
		aIRReference.RemoteItemItemUniqueId = context.SourceItem.UniqueId;
		aIRReference.RemoteItemItemId = context.SourceItem.ID;
	}
}
