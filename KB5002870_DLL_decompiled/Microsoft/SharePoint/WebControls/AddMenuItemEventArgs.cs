using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AddMenuItemEventArgs : EventArgs
{
	private MenuItemTemplate m_menuItem;

	public MenuItemTemplate MenuItem => m_menuItem;

	public AddMenuItemEventArgs(MenuItemTemplate menuItem)
	{
		m_menuItem = menuItem;
	}
}
