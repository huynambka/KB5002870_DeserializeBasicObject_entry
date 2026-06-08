using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Security;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UserNotFoundException : Exception
{
	private string m_username;

	public string username => m_username;

	public UserNotFoundException(string message, string username, Exception inner)
		: base(message, inner)
	{
		m_username = username;
	}
}
