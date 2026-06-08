using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AreaTooDeepException : Exception
{
	private Guid m_CatID;

	public Guid CatID => m_CatID;

	public AreaTooDeepException(string message, Guid CatID, Exception inner)
		: base(message, inner)
	{
		m_CatID = CatID;
	}
}
