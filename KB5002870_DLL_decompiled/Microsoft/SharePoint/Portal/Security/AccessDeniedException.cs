using System;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Security;

[Obsolete("This exception is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AccessDeniedException : SecurityException
{
	private PortalRight m_rights;

	public PortalRight rights => m_rights;

	public AccessDeniedException(string message, PortalRight rights, Exception inner)
		: base(message, inner)
	{
		m_rights = rights;
	}
}
