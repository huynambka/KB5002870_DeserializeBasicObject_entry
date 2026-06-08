using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002588 RID: 9608
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileListViewIterator : SPMobileComponent
	{
		// Token: 0x06017832 RID: 96306 RVA: 0x008F53F4 File Offset: 0x008F35F4
		private void ListViewSelectionListControl_SelectedIndexChanged(object sender, EventArgs e)
		{
			string selectedValue = this.ListViewSelectionListControl.SelectedValue;
			SPView view = this.List.GetView(new Guid(selectedValue));
			string text = SPMobileUtility.GetViewUrl(this.List, view);
			text = SPMobileUtility.AppendViewModeQueryString(text, SPMobileUtility.GetViewMode());
			SPMobileUtility.Redirect(text, SPRedirectFlags.DoNotEncodeUrl, this.Context);
		}

		// Token: 0x170070D0 RID: 28880
		// (get) Token: 0x06017833 RID: 96307 RVA: 0x008F5447 File Offset: 0x008F3647
		protected override string SubControlNumberLimitKey
		{
			get
			{
				return "mobile_viewnumberlimit";
			}
		}

		// Token: 0x170070D1 RID: 28881
		// (get) Token: 0x06017834 RID: 96308 RVA: 0x008F544E File Offset: 0x008F364E
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_viewtitlelimit";
			}
		}

		// Token: 0x170070D2 RID: 28882
		// (get) Token: 0x06017835 RID: 96309 RVA: 0x008F5455 File Offset: 0x008F3655
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				return this.SubControlNumberLimit > 0;
			}
		}

		// Token: 0x170070D3 RID: 28883
		// (get) Token: 0x06017836 RID: 96310 RVA: 0x008F5460 File Offset: 0x008F3660
		// (set) Token: 0x06017837 RID: 96311 RVA: 0x008F5468 File Offset: 0x008F3668
		public SPMobileListViewIteratorFormat Format
		{
			get
			{
				return this.m_Format;
			}
			set
			{
				this.m_Format = value;
			}
		}

		// Token: 0x170070D4 RID: 28884
		// (get) Token: 0x06017838 RID: 96312 RVA: 0x008F5471 File Offset: 0x008F3671
		public override string DefaultTemplateName
		{
			get
			{
				if (this.Format == SPMobileListViewIteratorFormat.List)
				{
					return "Adv_MobileListViewIterator";
				}
				return base.DefaultTemplateName;
			}
		}

		// Token: 0x06017839 RID: 96313 RVA: 0x008F5488 File Offset: 0x008F3688
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.Format == SPMobileListViewIteratorFormat.DropDown)
			{
				this.CreateChildControlsAsDropDown();
				return;
			}
			if (this.Format == SPMobileListViewIteratorFormat.List)
			{
				this.CreateChildControlsAsList();
			}
		}

		// Token: 0x170070D5 RID: 28885
		// (get) Token: 0x0601783A RID: 96314 RVA: 0x008F54B4 File Offset: 0x008F36B4
		private SPView FirstValidMobileView
		{
			get
			{
				if (this.m_firstValidMobileView == null)
				{
					this.m_firstValidMobileView = SPMobileUtility.GetMobileViewFromList(this.List, this.SharePointContext);
				}
				return this.m_firstValidMobileView;
			}
		}

		// Token: 0x0601783B RID: 96315 RVA: 0x008F54DC File Offset: 0x008F36DC
		private List<SPView> GetUnmatchMobileViews(SPView targetView)
		{
			if (targetView == null)
			{
				throw new ArgumentNullException("targetView");
			}
			string serverRelativeUrl = targetView.ServerRelativeUrl;
			List<SPView> list = new List<SPView>();
			foreach (object obj in this.List.LightweightViews)
			{
				SPView spview = (SPView)obj;
				if (!SPMobileUtility.IsViewExcluded(spview, this.SharePointContext) && !serverRelativeUrl.Equals(spview.ServerRelativeUrl))
				{
					list.Add(spview);
				}
			}
			list.Sort(new ViewNameComparer());
			return list;
		}

		// Token: 0x0601783C RID: 96316 RVA: 0x008F5580 File Offset: 0x008F3780
		internal ListItem ConvertToListItem(SPView view)
		{
			ListItem listItem = new ListItem();
			if (view != null)
			{
				listItem.Text = SPHttpUtility.HtmlEncode(this.GetEllipsisString(view.Title));
				listItem.Value = Convert.ToString(view.ID, CultureInfo.InvariantCulture);
				if (this.ViewId != Guid.Empty)
				{
					listItem.Selected = view.ID == this.ViewId;
				}
				else
				{
					listItem.Selected = view.ID == this.FirstValidMobileView.ID;
				}
			}
			return listItem;
		}

		// Token: 0x0601783D RID: 96317 RVA: 0x008F5610 File Offset: 0x008F3810
		private void CreateChildControlsAsDropDown()
		{
			if (this.FirstValidMobileView == null || this.View == null)
			{
				return;
			}
			List<SPView> unmatchMobileViews = this.GetUnmatchMobileViews(this.FirstValidMobileView);
			if (unmatchMobileViews.Count == 0 || this.SubControlNumberLimit == 1)
			{
				this.CreateCurrentViewLabel(this.FirstValidMobileView);
				return;
			}
			int num = 1;
			foreach (SPView spview in unmatchMobileViews)
			{
				if (this.NeedEllipsisRendering && num++ >= this.SubControlNumberLimit)
				{
					break;
				}
				ListItem listItem = this.ConvertToListItem(spview);
				this.ListViewSelectionListControl.Items.Add(listItem);
			}
			ListItem listItem2 = this.ConvertToListItem(this.FirstValidMobileView);
			this.ListViewSelectionListControl.Items.Insert(0, listItem2);
			this.Controls.Add(this.ListViewSelectionListControl);
		}

		// Token: 0x0601783E RID: 96318 RVA: 0x008F56F8 File Offset: 0x008F38F8
		private void CreateCurrentViewLabel(SPView view)
		{
			if (view == null)
			{
				throw new ArgumentNullException("view");
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileViewSelectorLabel", new object[0]);
			SPMobileLabel spmobileLabel = new SPMobileLabel
			{
				Text = string.Format(invariantCulture, @string, new object[] { view.Title })
			};
			this.Controls.Add(spmobileLabel);
		}

		// Token: 0x170070D6 RID: 28886
		// (get) Token: 0x0601783F RID: 96319 RVA: 0x008F5764 File Offset: 0x008F3964
		public SelectionList ListViewSelectionListControl
		{
			get
			{
				if (this.m_ListViewSelectionListControl == null)
				{
					this.m_ListViewSelectionListControl = new SelectionList
					{
						AutoPostBack = true
					};
					this.m_ListViewSelectionListControl.SelectedIndexChanged += this.ListViewSelectionListControl_SelectedIndexChanged;
				}
				return this.m_ListViewSelectionListControl;
			}
		}

		// Token: 0x06017840 RID: 96320 RVA: 0x008F57AC File Offset: 0x008F39AC
		private void CreateChildControlsAsList()
		{
			foreach (object obj in this.List.Views)
			{
				SPView spview = (SPView)obj;
				if (!SPMobileUtility.IsViewExcluded(spview, this.SharePointContext))
				{
					SPMobileTemplateContainer spmobileTemplateContainer = new SPMobileTemplateContainer();
					spmobileTemplateContainer.View = spview;
					this.Controls.Add(spmobileTemplateContainer);
					this.Template.InstantiateIn(spmobileTemplateContainer);
				}
			}
		}

		// Token: 0x0400F210 RID: 61968
		private SPMobileListViewIteratorFormat m_Format = SPMobileListViewIteratorFormat.List;

		// Token: 0x0400F211 RID: 61969
		private SPView m_firstValidMobileView;

		// Token: 0x0400F212 RID: 61970
		private SelectionList m_ListViewSelectionListControl;
	}
}
