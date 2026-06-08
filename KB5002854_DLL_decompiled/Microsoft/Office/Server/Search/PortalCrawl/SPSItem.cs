using System;

namespace Microsoft.Office.Server.Search.PortalCrawl;

internal struct SPSItem
{
	public string ItemID;

	public DateTime LastModified;

	public SPSItem(string stringstrItemID, DateTime dtLastModified)
	{
		ItemID = stringstrItemID;
		LastModified = dtLastModified;
	}
}
