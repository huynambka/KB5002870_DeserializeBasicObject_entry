using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F13 RID: 12051
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class Menu
	{
		// Token: 0x17009692 RID: 38546
		// (get) Token: 0x0601D233 RID: 119347 RVA: 0x009F82ED File Offset: 0x009F64ED
		public MenuItemCollection MenuItems
		{
			get
			{
				if (this._menuItems == null)
				{
					this._menuItems = new MenuItemCollection();
				}
				return this._menuItems;
			}
		}

		// Token: 0x17009693 RID: 38547
		// (get) Token: 0x0601D234 RID: 119348 RVA: 0x009F8308 File Offset: 0x009F6508
		public bool IsParent
		{
			get
			{
				return this._menuItems != null && this._menuItems.Count > 0;
			}
		}

		// Token: 0x0601D235 RID: 119349 RVA: 0x009F8324 File Offset: 0x009F6524
		internal void RenderAsPopup(HtmlTextWriter output, WebPart webPart)
		{
			HtcMenu.RenderPopupBeginTag(output, false, this.MenuID);
			if (this._menuItems != null)
			{
				foreach (object obj in this._menuItems)
				{
					MenuItem menuItem = (MenuItem)obj;
					menuItem.RenderAsPopup(output, webPart);
				}
			}
			HtcMenu.RenderPopupEndTag(output, false);
		}

		// Token: 0x0601D236 RID: 119350 RVA: 0x009F839C File Offset: 0x009F659C
		internal void RenderAsNavigation(HtmlTextWriter output, WebPart webPart)
		{
			SPMenu.RenderNavigationBeginTag(output);
			if (this._menuItems != null)
			{
				foreach (object obj in this._menuItems)
				{
					MenuItem menuItem = (MenuItem)obj;
					menuItem.RenderAsNavigation(output, webPart);
				}
			}
			SPMenu.RenderNavigationEndTag(output);
		}

		// Token: 0x17009694 RID: 38548
		// (get) Token: 0x0601D237 RID: 119351 RVA: 0x009F840C File Offset: 0x009F660C
		// (set) Token: 0x0601D238 RID: 119352 RVA: 0x009F8414 File Offset: 0x009F6614
		internal bool IsWebPartPageDefaultMenu
		{
			get
			{
				return this._isWebPartPageDefaultMenu;
			}
			set
			{
				this._isWebPartPageDefaultMenu = value;
			}
		}

		// Token: 0x04018798 RID: 100248
		private MenuItemCollection _menuItems;

		// Token: 0x04018799 RID: 100249
		internal string MenuID;

		// Token: 0x0401879A RID: 100250
		private bool _isWebPartPageDefaultMenu;
	}
}
