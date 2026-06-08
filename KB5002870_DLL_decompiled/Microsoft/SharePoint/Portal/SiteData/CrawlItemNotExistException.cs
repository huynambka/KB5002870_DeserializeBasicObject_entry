using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class CrawlItemNotExistException : Exception
{
	private Guid m_ItemID;

	public Guid ItemID => m_ItemID;

	public CrawlItemNotExistException(string message, Guid ItemID, Exception inner)
		: base(message, inner)
	{
		m_ItemID = ItemID;
	}
}
