using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPActionLink
{
	private SPActionLinkType m_linkType;

	private string m_url;

	private string m_promptMessage;

	public SPActionLinkType LinkType => m_linkType;

	public string Url => m_url;

	public string PromptMessage => m_promptMessage;

	public SPActionLink(SPActionLinkType linkType, string url, string promptMessage)
	{
		m_linkType = linkType;
		m_url = url;
		m_promptMessage = promptMessage;
	}

	public SPActionLink(string url)
	{
		m_linkType = SPActionLinkType.UserInterface;
		m_url = url;
	}

	public SPActionLink(SPActionLinkType linkType)
	{
		m_linkType = linkType;
	}
}
