using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200212A RID: 8490
	internal class SPDocumentLibraryRollBackRenameEvent : SPDocumentLibraryRollBackEvent
	{
		// Token: 0x170063F6 RID: 25590
		// (get) Token: 0x06014D53 RID: 85331 RVA: 0x00808AE3 File Offset: 0x00806CE3
		// (set) Token: 0x06014D54 RID: 85332 RVA: 0x00808AEB File Offset: 0x00806CEB
		public Guid PreviousParentId { get; private set; }

		// Token: 0x170063F7 RID: 25591
		// (get) Token: 0x06014D55 RID: 85333 RVA: 0x00808AF4 File Offset: 0x00806CF4
		// (set) Token: 0x06014D56 RID: 85334 RVA: 0x00808AFC File Offset: 0x00806CFC
		public string PreviousItemName { get; private set; }

		// Token: 0x06014D57 RID: 85335 RVA: 0x00808B05 File Offset: 0x00806D05
		public SPDocumentLibraryRollBackRenameEvent(int itemId, SPResourcePath itemUrl, string previousItemName, Guid previousParentId, SPDocumentLibraryRestoreStatus restoreStatus, DateTime changeTime, string restoreStatusDetail = "")
			: base(itemId, itemUrl, SPDocumentLibraryRestoreEventType.Rename, restoreStatus, changeTime, restoreStatusDetail)
		{
			this.PreviousParentId = previousParentId;
			this.PreviousItemName = previousItemName;
		}
	}
}
