using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002129 RID: 8489
	internal class SPDocumentLibraryRollbackAddEvent : SPDocumentLibraryRollBackEvent
	{
		// Token: 0x06014D52 RID: 85330 RVA: 0x00808AD3 File Offset: 0x00806CD3
		public SPDocumentLibraryRollbackAddEvent(int itemId, SPResourcePath itemUrl, SPDocumentLibraryRestoreStatus restoreStatus, DateTime changeTime, string restoreStatusDetail = "")
			: base(itemId, itemUrl, SPDocumentLibraryRestoreEventType.Add, restoreStatus, changeTime, restoreStatusDetail)
		{
		}
	}
}
