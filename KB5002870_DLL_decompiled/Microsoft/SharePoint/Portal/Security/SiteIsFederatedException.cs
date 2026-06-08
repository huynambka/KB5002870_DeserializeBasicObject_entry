using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Security;

[Obsolete("This exception is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SiteIsFederatedException : Exception
{
	private string m_SiteName;

	private PortalRight m_Rights;

	public string SiteName => m_SiteName;

	public PortalRight Rights => m_Rights;

	public SiteIsFederatedException(string message, string SiteName, PortalRight Rights, Exception inner)
		: base(message, inner)
	{
		m_SiteName = SiteName;
		m_Rights = Rights;
	}
}
