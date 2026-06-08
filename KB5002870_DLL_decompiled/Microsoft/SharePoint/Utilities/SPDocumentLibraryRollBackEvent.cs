using System;

namespace Microsoft.SharePoint.Utilities;

internal abstract class SPDocumentLibraryRollBackEvent
{
	public int ItemId { get; private set; }

	public SPResourcePath ItemUrl { get; private set; }

	public SPDocumentLibraryRestoreEventType EventType { get; private set; }

	public SPDocumentLibraryRestoreStatus RestoreStatus { get; private set; }

	public string RestoreStatusDetail { get; private set; }

	public DateTime ChangeTime { get; private set; }

	public SPDocumentLibraryRollBackEvent(int itemId, SPResourcePath itemUrl, SPDocumentLibraryRestoreEventType eventType, SPDocumentLibraryRestoreStatus status, DateTime changeTime, string statusDetail = "")
	{
		ItemId = itemId;
		ItemUrl = itemUrl;
		EventType = eventType;
		RestoreStatus = status;
		RestoreStatusDetail = statusDetail;
		ChangeTime = changeTime;
	}
}
