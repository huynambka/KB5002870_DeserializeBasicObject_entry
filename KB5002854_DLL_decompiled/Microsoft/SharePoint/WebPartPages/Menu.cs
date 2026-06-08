using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class Menu
{
	private MenuItemCollection _menuItems;

	internal string MenuID;

	private bool _isWebPartPageDefaultMenu;

	public MenuItemCollection MenuItems
	{
		get
		{
			if (_menuItems == null)
			{
				_menuItems = new MenuItemCollection();
			}
			return _menuItems;
		}
	}

	public bool IsParent
	{
		get
		{
			if (_menuItems != null)
			{
				return _menuItems.Count > 0;
			}
			return false;
		}
	}

	internal bool IsWebPartPageDefaultMenu
	{
		get
		{
			return _isWebPartPageDefaultMenu;
		}
		set
		{
			_isWebPartPageDefaultMenu = value;
		}
	}

	internal void RenderAsPopup(HtmlTextWriter output, System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		HtcMenu.RenderPopupBeginTag(output, isSubMenu: false, MenuID);
		if (_menuItems != null)
		{
			foreach (MenuItem menuItem in _menuItems)
			{
				menuItem.RenderAsPopup(output, webPart);
			}
		}
		HtcMenu.RenderPopupEndTag(output, isSubMenu: false);
	}

	internal void RenderAsNavigation(HtmlTextWriter output, System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		SPMenu.RenderNavigationBeginTag(output);
		if (_menuItems != null)
		{
			foreach (MenuItem menuItem in _menuItems)
			{
				menuItem.RenderAsNavigation(output, webPart);
			}
		}
		SPMenu.RenderNavigationEndTag(output);
	}
}
