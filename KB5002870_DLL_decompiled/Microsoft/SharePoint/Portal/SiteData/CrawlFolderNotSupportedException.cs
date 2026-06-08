using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class CrawlFolderNotSupportedException : Exception
{
	private string m_folder;

	public string folder => m_folder;

	public CrawlFolderNotSupportedException(string message, string folder, Exception inner)
		: base(message, inner)
	{
		m_folder = folder;
	}
}
