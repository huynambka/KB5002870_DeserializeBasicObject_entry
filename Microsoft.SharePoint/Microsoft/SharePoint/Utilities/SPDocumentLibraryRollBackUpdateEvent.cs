using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200212B RID: 8491
	internal class SPDocumentLibraryRollBackUpdateEvent : SPDocumentLibraryRollBackEvent
	{
		// Token: 0x06014D58 RID: 85336 RVA: 0x00808B25 File Offset: 0x00806D25
		public SPDocumentLibraryRollBackUpdateEvent(int itemId, SPResourcePath itemUrl, SPDocumentLibraryRestoreStatus restoreStatus, DateTime changeTime, string restoreStatusDetail = "")
			: base(itemId, itemUrl, SPDocumentLibraryRestoreEventType.Update, restoreStatus, changeTime, restoreStatusDetail)
		{
		}
	}
}
