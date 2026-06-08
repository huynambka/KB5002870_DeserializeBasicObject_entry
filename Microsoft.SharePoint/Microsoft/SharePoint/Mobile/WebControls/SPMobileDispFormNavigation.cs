using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025B7 RID: 9655
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileDispFormNavigation : SPMobileLinkNavigation
	{
		// Token: 0x06017920 RID: 96544 RVA: 0x008F8CE3 File Offset: 0x008F6EE3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			return SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
		}

		// Token: 0x1700711C RID: 28956
		// (get) Token: 0x06017921 RID: 96545 RVA: 0x008F8CFC File Offset: 0x008F6EFC
		protected override bool DisplayNavigation
		{
			get
			{
				return this.AllowView(this.ListItem);
			}
		}

		// Token: 0x1700711D RID: 28957
		// (get) Token: 0x06017922 RID: 96546 RVA: 0x008F8D0A File Offset: 0x008F6F0A
		protected override string ContentTypeUrl
		{
			get
			{
				if (this.ListItem == null || this.ListItem.ContentType == null)
				{
					return base.ContentTypeUrl;
				}
				return this.ListItem.ContentType.MobileDisplayFormUrl;
			}
		}

		// Token: 0x1700711E RID: 28958
		// (get) Token: 0x06017923 RID: 96547 RVA: 0x008F8D38 File Offset: 0x008F6F38
		protected int CurrentItemIndex
		{
			get
			{
				if (-1 == this.m_currentItemIndex)
				{
					this.m_currentItemIndex = this.ListItems.GetItemIndexById(this.ItemId);
				}
				return this.m_currentItemIndex;
			}
		}

		// Token: 0x1700711F RID: 28959
		// (get) Token: 0x06017924 RID: 96548 RVA: 0x008F8D60 File Offset: 0x008F6F60
		internal SPListItemCollection ListItems
		{
			get
			{
				if (this.m_listItems == null && this.List != null)
				{
					SPQuery spquery = new SPQuery
					{
						RowLimit = (uint)SPMobileUtility.GetRowLimit(this.Web),
						ViewFields = "<FieldRef Name=\"ID\"/>"
					};
					this.m_listItems = this.List.GetItems(spquery);
				}
				return this.m_listItems;
			}
		}

		// Token: 0x0400F25D RID: 62045
		private int m_currentItemIndex = -1;

		// Token: 0x0400F25E RID: 62046
		private SPListItemCollection m_listItems;
	}
}
