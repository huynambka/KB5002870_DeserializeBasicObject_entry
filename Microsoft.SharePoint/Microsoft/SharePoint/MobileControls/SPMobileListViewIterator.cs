using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002630 RID: 9776
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileListViewIterator : SPMobileComponent
	{
		// Token: 0x1700729B RID: 29339
		// (get) Token: 0x06017C34 RID: 97332 RVA: 0x00904504 File Offset: 0x00902704
		protected override string SubControlNumberLimitKey
		{
			get
			{
				return "mobile_viewnumberlimit";
			}
		}

		// Token: 0x1700729C RID: 29340
		// (get) Token: 0x06017C35 RID: 97333 RVA: 0x0090450B File Offset: 0x0090270B
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_viewtitlelimit";
			}
		}

		// Token: 0x1700729D RID: 29341
		// (get) Token: 0x06017C36 RID: 97334 RVA: 0x00904512 File Offset: 0x00902712
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				return this.SubControlNumberLimit > 0;
			}
		}

		// Token: 0x1700729E RID: 29342
		// (get) Token: 0x06017C37 RID: 97335 RVA: 0x0090451D File Offset: 0x0090271D
		// (set) Token: 0x06017C38 RID: 97336 RVA: 0x00904525 File Offset: 0x00902725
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

		// Token: 0x1700729F RID: 29343
		// (get) Token: 0x06017C39 RID: 97337 RVA: 0x0090452E File Offset: 0x0090272E
		public override string DefaultTemplateName
		{
			get
			{
				if (this.Format == SPMobileListViewIteratorFormat.List)
				{
					return "MobileListViewIterator";
				}
				return base.DefaultTemplateName;
			}
		}

		// Token: 0x06017C3A RID: 97338 RVA: 0x00904545 File Offset: 0x00902745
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

		// Token: 0x170072A0 RID: 29344
		// (get) Token: 0x06017C3B RID: 97339 RVA: 0x00904571 File Offset: 0x00902771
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

		// Token: 0x06017C3C RID: 97340 RVA: 0x00904598 File Offset: 0x00902798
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

		// Token: 0x06017C3D RID: 97341 RVA: 0x0090463C File Offset: 0x0090283C
		internal MobileListItem ConvertToListItem(SPView view)
		{
			MobileListItem mobileListItem = new MobileListItem();
			if (view != null)
			{
				mobileListItem.Text = this.GetEllipsisString(view.Title);
				mobileListItem.Value = Convert.ToString(view.ID, CultureInfo.InvariantCulture);
				if (this.ViewId != Guid.Empty)
				{
					mobileListItem.Selected = view.ID == this.ViewId;
				}
				else
				{
					mobileListItem.Selected = view.ID == this.FirstValidMobileView.ID;
				}
			}
			return mobileListItem;
		}

		// Token: 0x06017C3E RID: 97342 RVA: 0x009046C8 File Offset: 0x009028C8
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
				MobileListItem mobileListItem = this.ConvertToListItem(spview);
				this.ListViewSelectionListControl.Items.Add(mobileListItem);
			}
			MobileListItem mobileListItem2 = this.ConvertToListItem(this.FirstValidMobileView);
			this.ListViewSelectionListControl.Items.Insert(0, mobileListItem2);
			this.Controls.Add(this.ListViewSelectionListControl);
		}

		// Token: 0x06017C3F RID: 97343 RVA: 0x009047B0 File Offset: 0x009029B0
		private void CreateCurrentViewLabel(SPView view)
		{
			if (view == null)
			{
				throw new ArgumentNullException("view");
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string @string = SPResource.GetString("MobileViewSelectorLabel", new object[0]);
			SPMobileLabel spmobileLabel = new SPMobileLabel
			{
				Text = string.Format(invariantCulture, @string, new object[] { view.Title })
			};
			this.Controls.Add(spmobileLabel);
		}

		// Token: 0x170072A1 RID: 29345
		// (get) Token: 0x06017C40 RID: 97344 RVA: 0x00904818 File Offset: 0x00902A18
		public SelectionList ListViewSelectionListControl
		{
			get
			{
				if (this.m_ListViewSelectionListControl == null)
				{
					this.m_ListViewSelectionListControl = new SelectionList
					{
						BreakAfter = this.BreakAfter
					};
				}
				return this.m_ListViewSelectionListControl;
			}
		}

		// Token: 0x06017C41 RID: 97345 RVA: 0x0090484C File Offset: 0x00902A4C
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

		// Token: 0x0400F2E4 RID: 62180
		private SPMobileListViewIteratorFormat m_Format = SPMobileListViewIteratorFormat.List;

		// Token: 0x0400F2E5 RID: 62181
		private SPView m_firstValidMobileView;

		// Token: 0x0400F2E6 RID: 62182
		private SelectionList m_ListViewSelectionListControl;
	}
}
