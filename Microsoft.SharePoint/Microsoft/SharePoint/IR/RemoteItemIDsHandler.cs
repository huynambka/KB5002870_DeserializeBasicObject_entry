using System;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BD5 RID: 7125
	internal class RemoteItemIDsHandler : BaseHandler
	{
		// Token: 0x06011B49 RID: 72521 RVA: 0x006D8978 File Offset: 0x006D6B78
		internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
		{
			aIRReference.RemoteItemSiteId = context.SourceItemParentSite.ID;
			aIRReference.RemoteItemWebId = context.SourceItemParentWeb.ID;
			aIRReference.RemoteItemListId = context.SourceItem.ParentList.ID;
			aIRReference.RemoteItemItemUniqueId = context.SourceItem.UniqueId;
			aIRReference.RemoteItemItemId = context.SourceItem.ID;
		}
	}
}
