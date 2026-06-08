using System;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class NotEnoughPrivilegeException : SecurityException
{
	private Guid m_CatOrLstID;

	public Guid CatOrLstID => m_CatOrLstID;

	public NotEnoughPrivilegeException(string message, Guid CatOrLstID, Exception inner)
		: base(message, inner)
	{
		m_CatOrLstID = CatOrLstID;
	}
}
