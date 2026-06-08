using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AddGroupEventArgs : EventArgs
{
	private LinkSection m_linkSection;

	private SPCustomActionGroupElement m_element;

	public LinkSection LinkSection => m_linkSection;

	internal SPCustomActionGroupElement CustomActionGroupElement => m_element;

	public AddGroupEventArgs(LinkSection linkSection)
	{
		m_linkSection = linkSection;
	}

	internal AddGroupEventArgs(LinkSection linkSection, SPCustomActionGroupElement element)
	{
		m_linkSection = linkSection;
		m_element = element;
	}
}
