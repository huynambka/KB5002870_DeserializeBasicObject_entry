using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class KeywordDuplicateException : Exception
{
	private string m_KeywordName;

	public string KeywordName => m_KeywordName;

	public KeywordDuplicateException(string message, string KeywordName, Exception inner)
		: base(message, inner)
	{
		m_KeywordName = KeywordName;
	}
}
