using System;

namespace Microsoft.SharePoint.Utilities;

internal class SPDocumentLibraryRollBackRenameEvent : SPDocumentLibraryRollBackEvent
{
	public Guid PreviousParentId { get; private set; }

	public string PreviousItemName { get; private set; }

	public SPDocumentLibraryRollBackRenameEvent(int itemId, SPResourcePath itemUrl, string previousItemName, Guid previousParentId, SPDocumentLibraryRestoreStatus restoreStatus, DateTime changeTime, string restoreStatusDetail = "")
		: base(itemId, itemUrl, SPDocumentLibraryRestoreEventType.Rename, restoreStatus, changeTime, restoreStatusDetail)
	{
		PreviousParentId = previousParentId;
		PreviousItemName = previousItemName;
	}
}
