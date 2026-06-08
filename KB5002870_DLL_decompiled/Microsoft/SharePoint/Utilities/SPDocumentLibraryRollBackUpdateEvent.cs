using System;

namespace Microsoft.SharePoint.Utilities;

internal class SPDocumentLibraryRollBackUpdateEvent : SPDocumentLibraryRollBackEvent
{
	public SPDocumentLibraryRollBackUpdateEvent(int itemId, SPResourcePath itemUrl, SPDocumentLibraryRestoreStatus restoreStatus, DateTime changeTime, string restoreStatusDetail = "")
		: base(itemId, itemUrl, SPDocumentLibraryRestoreEventType.Update, restoreStatus, changeTime, restoreStatusDetail)
	{
	}
}
