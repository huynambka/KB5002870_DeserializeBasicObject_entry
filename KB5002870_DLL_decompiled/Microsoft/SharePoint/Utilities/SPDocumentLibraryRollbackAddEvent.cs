using System;

namespace Microsoft.SharePoint.Utilities;

internal class SPDocumentLibraryRollbackAddEvent : SPDocumentLibraryRollBackEvent
{
	public SPDocumentLibraryRollbackAddEvent(int itemId, SPResourcePath itemUrl, SPDocumentLibraryRestoreStatus restoreStatus, DateTime changeTime, string restoreStatusDetail = "")
		: base(itemId, itemUrl, SPDocumentLibraryRestoreEventType.Add, restoreStatus, changeTime, restoreStatusDetail)
	{
	}
}
