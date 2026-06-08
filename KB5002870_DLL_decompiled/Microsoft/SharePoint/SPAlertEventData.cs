using System;

namespace Microsoft.SharePoint;

public struct SPAlertEventData
{
	public string eventXml;

	public string formattedEvent;

	public int eventType;

	public DateTime eventTime;

	public int itemId;

	public string itemFullUrl;

	public string modifiedBy;
}
