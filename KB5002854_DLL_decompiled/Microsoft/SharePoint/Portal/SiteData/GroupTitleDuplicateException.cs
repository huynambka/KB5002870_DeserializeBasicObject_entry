using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class GroupTitleDuplicateException : Exception
{
	private string m_GroupTitle;

	public string GroupTitle => m_GroupTitle;

	public GroupTitleDuplicateException(string message, string GroupTitle, Exception inner)
		: base(message, inner)
	{
		m_GroupTitle = GroupTitle;
	}
}
