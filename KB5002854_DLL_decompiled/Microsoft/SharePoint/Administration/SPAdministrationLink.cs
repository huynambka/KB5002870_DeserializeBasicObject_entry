using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAdministrationLink
{
	private string m_Url;

	public string Url => m_Url;

	public SPAdministrationLink(string url)
	{
		m_Url = url;
	}

	internal static string GetUrl(SPAdministrationLink link)
	{
		return link?.m_Url;
	}
}
