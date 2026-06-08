using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ListingNotExistException : Exception
{
	private Guid m_LstID;

	public Guid LstID => m_LstID;

	public ListingNotExistException(string message, Guid LstID, Exception inner)
		: base(message, inner)
	{
		m_LstID = LstID;
	}
}
