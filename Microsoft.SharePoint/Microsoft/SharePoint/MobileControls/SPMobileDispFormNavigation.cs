using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002674 RID: 9844
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileDispFormNavigation : SPMobileLinkNavigation
	{
		// Token: 0x06017D4E RID: 97614 RVA: 0x00907D30 File Offset: 0x00905F30
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string dispFormUrl = SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
			return SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(dispFormUrl);
		}

		// Token: 0x17007300 RID: 29440
		// (get) Token: 0x06017D4F RID: 97615 RVA: 0x00907D5B File Offset: 0x00905F5B
		protected override bool DisplayNavigation
		{
			get
			{
				return this.AllowView(this.ListItem);
			}
		}

		// Token: 0x17007301 RID: 29441
		// (get) Token: 0x06017D50 RID: 97616 RVA: 0x00907D69 File Offset: 0x00905F69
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

		// Token: 0x17007302 RID: 29442
		// (get) Token: 0x06017D51 RID: 97617 RVA: 0x00907D97 File Offset: 0x00905F97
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

		// Token: 0x17007303 RID: 29443
		// (get) Token: 0x06017D52 RID: 97618 RVA: 0x00907DC0 File Offset: 0x00905FC0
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

		// Token: 0x0400F31E RID: 62238
		private int m_currentItemIndex = -1;

		// Token: 0x0400F31F RID: 62239
		private SPListItemCollection m_listItems;
	}
}
