using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200212C RID: 8492
	internal class SPDocumentLibraryRollBackDeleteEvent : SPDocumentLibraryRollBackEvent
	{
		// Token: 0x170063F8 RID: 25592
		// (get) Token: 0x06014D59 RID: 85337 RVA: 0x00808B35 File Offset: 0x00806D35
		// (set) Token: 0x06014D5A RID: 85338 RVA: 0x00808B3D File Offset: 0x00806D3D
		public SPDocumentLibraryRestoreItemType ItemType { get; private set; }

		// Token: 0x06014D5B RID: 85339 RVA: 0x00808B46 File Offset: 0x00806D46
		public SPDocumentLibraryRollBackDeleteEvent(int itemId, SPResourcePath itemUrl, SPDocumentLibraryRestoreStatus restoreStatus, SPDocumentLibraryRestoreItemType itemType, DateTime changeTime, string restoreStatusDetail = "")
			: base(itemId, itemUrl, SPDocumentLibraryRestoreEventType.Delete, restoreStatus, changeTime, restoreStatusDetail)
		{
			this.ItemType = itemType;
		}
	}
}
