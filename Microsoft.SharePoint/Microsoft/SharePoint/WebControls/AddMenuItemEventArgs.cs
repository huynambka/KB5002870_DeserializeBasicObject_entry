using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002294 RID: 8852
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class AddMenuItemEventArgs : EventArgs
	{
		// Token: 0x06015BC3 RID: 89027 RVA: 0x00853846 File Offset: 0x00851A46
		public AddMenuItemEventArgs(MenuItemTemplate menuItem)
		{
			this.m_menuItem = menuItem;
		}

		// Token: 0x1700674F RID: 26447
		// (get) Token: 0x06015BC4 RID: 89028 RVA: 0x00853855 File Offset: 0x00851A55
		public MenuItemTemplate MenuItem
		{
			get
			{
				return this.m_menuItem;
			}
		}

		// Token: 0x0400DFF4 RID: 57332
		private MenuItemTemplate m_menuItem;
	}
}
