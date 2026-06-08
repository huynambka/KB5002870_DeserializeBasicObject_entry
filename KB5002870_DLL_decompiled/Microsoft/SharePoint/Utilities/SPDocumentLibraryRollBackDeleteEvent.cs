using System;

namespace Microsoft.SharePoint.Utilities;

internal class SPDocumentLibraryRollBackDeleteEvent : SPDocumentLibraryRollBackEvent
{
	public SPDocumentLibraryRestoreItemType ItemType { get; private set; }

	public SPDocumentLibraryRollBackDeleteEvent(int itemId, SPResourcePath itemUrl, SPDocumentLibraryRestoreStatus restoreStatus, SPDocumentLibraryRestoreItemType itemType, DateTime changeTime, string restoreStatusDetail = "")
		: base(itemId, itemUrl, SPDocumentLibraryRestoreEventType.Delete, restoreStatus, changeTime, restoreStatusDetail)
	{
		ItemType = itemType;
	}
}
