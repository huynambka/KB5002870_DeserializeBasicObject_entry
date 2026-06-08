using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class DeepCrawlSuggestionFailureException : Exception
{
	private string m_Title;

	private string m_Url;

	public string Title => m_Title;

	public string Url => m_Url;

	public DeepCrawlSuggestionFailureException(string message, string Title, string Url, Exception inner)
		: base(message, inner)
	{
		m_Title = Title;
		m_Url = Url;
	}
}
