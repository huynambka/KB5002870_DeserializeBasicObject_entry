using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002581 RID: 9601
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileListItemIterator : SPMobileComponent
	{
		// Token: 0x170070C7 RID: 28871
		// (get) Token: 0x06017811 RID: 96273 RVA: 0x008F4860 File Offset: 0x008F2A60
		public override string DefaultTemplateName
		{
			get
			{
				switch (SPMobileUtility.GetViewMode())
				{
				case SPMobilePageViewMode.Simple:
					return "Adv_MobileSimpleViewListItemIterator";
				case SPMobilePageViewMode.Detail:
					return "Adv_MobileListItemIterator";
				case SPMobilePageViewMode.Thumbnail:
					return "Adv_MobileThumbnailViewListItemIterator";
				default:
					return base.DefaultTemplateName;
				}
			}
		}

		// Token: 0x170070C8 RID: 28872
		// (get) Token: 0x06017812 RID: 96274 RVA: 0x008F489F File Offset: 0x008F2A9F
		// (set) Token: 0x06017813 RID: 96275 RVA: 0x008F48A7 File Offset: 0x008F2AA7
		public virtual string ListItemSeparatorTemplateName { get; set; }

		// Token: 0x06017814 RID: 96276 RVA: 0x008F48B0 File Offset: 0x008F2AB0
		internal void InstantiateItemSeparator()
		{
			SPMobileUtility.InstantiateSeparatorTemplateAdv(this.ListItemSeparatorTemplateName, this.Controls);
		}

		// Token: 0x06017815 RID: 96277 RVA: 0x008F48C3 File Offset: 0x008F2AC3
		internal static int GetListItemCount()
		{
			if (SPMobileListItemIterator.ListItemAll == null)
			{
				return 0;
			}
			return SPMobileListItemIterator.ListItemAll.Count;
		}

		// Token: 0x06017816 RID: 96278 RVA: 0x008F48D8 File Offset: 0x008F2AD8
		internal static IEnumerable<SPListItem> GetPageItems()
		{
			return SPMobileListItemIterator.ListPageItems;
		}

		// Token: 0x06017817 RID: 96279 RVA: 0x008F48E0 File Offset: 0x008F2AE0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			bool flag = false;
			int num = 1;
			int? num2 = SPRequestParameterUtility.TryGetValue<int?>(this.Context.Request, "PageFirstRow");
			if (num2 != null)
			{
				num = num2.Value;
			}
			SPMobileListItemIterator.ListItemAll = this.QueryListItems();
			int count = SPMobileListItemIterator.ListItemAll.Count;
			SPMobileListItemIterator.ListPageItems.Clear();
			if (num < 0)
			{
				num = 1;
			}
			if (num > count)
			{
				num = count;
			}
			int num3 = num - 1;
			int num4 = num3;
			while (num4 >= 0 && num4 < count && num4 < num3 + 20)
			{
				SPListItem splistItem = SPMobileListItemIterator.ListItemAll[num4];
				if (this.AllowView(splistItem))
				{
					if (flag)
					{
						this.InstantiateItemSeparator();
					}
					else
					{
						flag = true;
					}
					this.TemplateName = this.DefaultTemplateName;
					SPMobileTemplateContainer spmobileTemplateContainer = new SPMobileTemplateContainer();
					spmobileTemplateContainer.Item = splistItem;
					this.Template.InstantiateIn(spmobileTemplateContainer);
					this.Controls.Add(spmobileTemplateContainer);
					SPMobileListItemIterator.ListPageItems.Add(splistItem);
				}
				num4++;
			}
		}

		// Token: 0x170070C9 RID: 28873
		// (get) Token: 0x06017818 RID: 96280 RVA: 0x008F49DA File Offset: 0x008F2BDA
		protected int RowLimit
		{
			get
			{
				return SPMobileUtility.GetRowLimit(this.Web);
			}
		}

		// Token: 0x170070CA RID: 28874
		// (get) Token: 0x06017819 RID: 96281 RVA: 0x008F49E7 File Offset: 0x008F2BE7
		// (set) Token: 0x0601781A RID: 96282 RVA: 0x008F4A10 File Offset: 0x008F2C10
		public virtual string QueryString
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_QueryString) && this.View != null)
				{
					return this.View.Query;
				}
				return this.m_QueryString;
			}
			set
			{
				this.m_QueryString = value;
			}
		}

		// Token: 0x0601781B RID: 96283 RVA: 0x008F4A19 File Offset: 0x008F2C19
		protected virtual SPListItemCollection QueryListItems()
		{
			return this.List.GetItems(this.ListItemQuery);
		}

		// Token: 0x170070CB RID: 28875
		// (get) Token: 0x0601781C RID: 96284 RVA: 0x008F4A2C File Offset: 0x008F2C2C
		internal virtual SPQuery ListItemQuery
		{
			get
			{
				SPQuery spquery = new SPQuery(this.View);
				spquery.RowLimit = (uint)this.RowLimit;
				if (this.List.RootFolderUrl != this.MobileContext.CurrentFolderUrl)
				{
					spquery.Folder = this.MobileContext.CurrentFolder;
				}
				return spquery;
			}
		}

		// Token: 0x0400F206 RID: 61958
		private static SPListItemCollection ListItemAll = new SPListItemCollection();

		// Token: 0x0400F207 RID: 61959
		private static List<SPListItem> ListPageItems = new List<SPListItem>();

		// Token: 0x0400F208 RID: 61960
		private string m_QueryString = string.Empty;
	}
}
