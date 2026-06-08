using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FED RID: 12269
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class XsltListViewWebPartMobileAdapter : WebPartMobileAdapter
	{
		// Token: 0x170098CF RID: 39119
		// (get) Token: 0x0601DB8A RID: 121738 RVA: 0x00A4571C File Offset: 0x00A4391C
		protected new XsltListViewWebPart Control
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.Control as XsltListViewWebPart;
			}
		}

		// Token: 0x0601DB8B RID: 121739 RVA: 0x00A45729 File Offset: 0x00A43929
		protected override void OnPreRenderForMobile(EventArgs e)
		{
		}

		// Token: 0x0601DB8C RID: 121740 RVA: 0x00A4572C File Offset: 0x00A4392C
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		protected override void CreateControlsForSummaryView()
		{
			if (!this.IsCurrentViewMobile())
			{
				return;
			}
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (context == null || context.MobileContext == null)
			{
				return;
			}
			base.Controls.Add(this.CreateIconImage());
			base.Controls.Add(this.CreateTitleLink());
			context.MobileContext.PageType = PAGETYPE.PAGE_VIEW;
			context.MobileContext.View = this.CurrentView;
			this.CreateControlsForEachListItem();
		}

		// Token: 0x0601DB8D RID: 121741 RVA: 0x00A457A0 File Offset: 0x00A439A0
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		private void CreateControlsForEachListItem()
		{
			int num = 0;
			foreach (object obj in this.CurrentListItems)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (SPMobileUtility.SupportsTouchUserInterface(HttpContext.Current))
				{
					base.Controls.Add(new Microsoft.SharePoint.Mobile.WebControls.SPMobileLabel());
				}
				if ((long)num++ >= (long)((ulong)this.SummaryViewItemNumberLimit))
				{
					base.Controls.Add(this.CreateMoreItemLink());
					break;
				}
				Microsoft.SharePoint.MobileControls.SPMobileTemplateContainer spmobileTemplateContainer = new Microsoft.SharePoint.MobileControls.SPMobileTemplateContainer();
				spmobileTemplateContainer.List = this.CurrentList;
				spmobileTemplateContainer.View = this.CurrentView;
				spmobileTemplateContainer.Item = splistItem;
				ITemplate templateByName = SPControlTemplateManager.GetTemplateByName(this.ItemIteratorTemplateName);
				templateByName.InstantiateIn(spmobileTemplateContainer);
				base.Controls.Add(spmobileTemplateContainer);
				base.Controls.Add(new Microsoft.SharePoint.Mobile.WebControls.SPMobileLabel());
			}
		}

		// Token: 0x0601DB8E RID: 121742 RVA: 0x00A45894 File Offset: 0x00A43A94
		private bool IsCurrentViewMobile()
		{
			return this.CurrentView != null && this.CurrentView.MobileView;
		}

		// Token: 0x0601DB8F RID: 121743 RVA: 0x00A458AC File Offset: 0x00A43AAC
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		private global::System.Web.UI.MobileControls.Image CreateIconImage()
		{
			global::System.Web.UI.MobileControls.Image image = base.CreateWebPartIcon(WebPartMobileAdapter.WebPartIconLink.NoLink);
			image.BreakAfter = false;
			return image;
		}

		// Token: 0x0601DB90 RID: 121744 RVA: 0x00A458CC File Offset: 0x00A43ACC
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		private Link CreateTitleLink()
		{
			string webPartTitle = base.WebPartTitle;
			int mobileConfigValueAsInt = SPMobileUtility.GetMobileConfigValueAsInt(base.Web, "mobile_listtitlelimit");
			return new Microsoft.SharePoint.MobileControls.SPMobileLink
			{
				Text = SPMobileUtility.GetEllipsisString(webPartTitle, mobileConfigValueAsInt),
				NavigateUrl = SPMobileUtility.GetViewUrl(this.CurrentList),
				StyleReference = "MobileWebPartTitleLinkStyle"
			};
		}

		// Token: 0x0601DB91 RID: 121745 RVA: 0x00A45924 File Offset: 0x00A43B24
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		private Link CreateMoreItemLink()
		{
			return new Microsoft.SharePoint.MobileControls.SPMobileLink
			{
				Text = WebPartPageResource.GetString("MobileSummaryViewMoreItems"),
				NavigateUrl = SPMobileUtility.GetViewUrl(this.CurrentList)
			};
		}

		// Token: 0x170098D0 RID: 39120
		// (get) Token: 0x0601DB92 RID: 121746 RVA: 0x00A4595C File Offset: 0x00A43B5C
		protected SPList CurrentList
		{
			get
			{
				SPContext spcontext = SPContext.Current;
				if (spcontext == null)
				{
					return null;
				}
				Guid guid = new Guid(this.Control.ListName);
				return spcontext.MobileContext.CachedListCollection.GetListById(guid, false);
			}
		}

		// Token: 0x170098D1 RID: 39121
		// (get) Token: 0x0601DB93 RID: 121747 RVA: 0x00A45998 File Offset: 0x00A43B98
		protected SPView CurrentView
		{
			get
			{
				if (this.m_currentView == null && this.Control != null)
				{
					this.Control.EnsureView();
					this.m_currentView = this.Control.view;
				}
				return this.m_currentView;
			}
		}

		// Token: 0x170098D2 RID: 39122
		// (get) Token: 0x0601DB94 RID: 121748 RVA: 0x00A459CC File Offset: 0x00A43BCC
		protected ICollection CurrentListItems
		{
			get
			{
				if (this.m_currentListItems == null && this.CurrentView != null)
				{
					SPQuery spquery = new SPQuery(this.CurrentView);
					spquery.RowLimit = (uint)this.RowLimit;
					if (this.CurrentView.RecurrenceRowset)
					{
						spquery.ExpandRecurrence = true;
					}
					this.m_currentListItems = this.CurrentList.GetItems(spquery);
				}
				return this.m_currentListItems;
			}
		}

		// Token: 0x170098D3 RID: 39123
		// (get) Token: 0x0601DB95 RID: 121749 RVA: 0x00A45A2D File Offset: 0x00A43C2D
		private uint SummaryViewItemNumberLimit
		{
			get
			{
				return this.CurrentView.MobileItemLimit;
			}
		}

		// Token: 0x170098D4 RID: 39124
		// (get) Token: 0x0601DB96 RID: 121750 RVA: 0x00A45A3A File Offset: 0x00A43C3A
		private int RowLimit
		{
			get
			{
				return SPMobileUtility.GetRowLimit(base.Web);
			}
		}

		// Token: 0x170098D5 RID: 39125
		// (get) Token: 0x0601DB97 RID: 121751 RVA: 0x00A45A47 File Offset: 0x00A43C47
		private string ItemIteratorTemplateName
		{
			get
			{
				if (base.MobilePage != null)
				{
					return "MobileSimpleViewListItemIterator";
				}
				if (base.MobileWebPage != null)
				{
					return "Adv_MobileSimpleViewListItemIterator";
				}
				return "";
			}
		}

		// Token: 0x0601DB98 RID: 121752 RVA: 0x00A45A6C File Offset: 0x00A43C6C
		protected override void CreateControlsForSummaryViewAdv()
		{
			if (!this.IsCurrentViewMobile())
			{
				return;
			}
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (context == null || context.MobileContext == null)
			{
				return;
			}
			base.Controls.Add(this.CreateTitleLinkAdv());
			context.MobileContext.PageType = PAGETYPE.PAGE_VIEW;
			context.MobileContext.View = this.CurrentView;
			this.CreateControlsForEachListItemAdv();
		}

		// Token: 0x0601DB99 RID: 121753 RVA: 0x00A45AD0 File Offset: 0x00A43CD0
		private void CreateControlsForEachListItemAdv()
		{
			int num = 0;
			foreach (object obj in this.CurrentListItems)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (SPMobileUtility.SupportsTouchUserInterface(HttpContext.Current))
				{
					base.Controls.Add(new Microsoft.SharePoint.Mobile.WebControls.SPMobileLabel());
				}
				if ((long)num++ >= (long)((ulong)this.SummaryViewItemNumberLimit))
				{
					base.Controls.Add(this.CreateMoreItemLinkAdv());
					break;
				}
				Microsoft.SharePoint.Mobile.WebControls.SPMobileTemplateContainer spmobileTemplateContainer = new Microsoft.SharePoint.Mobile.WebControls.SPMobileTemplateContainer();
				spmobileTemplateContainer.List = this.CurrentList;
				spmobileTemplateContainer.View = this.CurrentView;
				spmobileTemplateContainer.Item = splistItem;
				ITemplate templateByName = SPControlTemplateManager.GetTemplateByName(this.ItemIteratorTemplateName);
				templateByName.InstantiateIn(spmobileTemplateContainer);
				base.Controls.Add(spmobileTemplateContainer);
			}
		}

		// Token: 0x0601DB9A RID: 121754 RVA: 0x00A45BB4 File Offset: 0x00A43DB4
		private HyperLink CreateTitleLinkAdv()
		{
			string webPartTitle = base.WebPartTitle;
			int webConfigValueAsInt = SPMobileUtility.GetWebConfigValueAsInt("mobile_listtitlelimit");
			return new Microsoft.SharePoint.Mobile.WebControls.SPMobileLink
			{
				Text = SPMobileUtility.GetEllipsisString(webPartTitle, webConfigValueAsInt),
				NavigateUrl = SPMobileUtility.GetViewUrl(this.CurrentList),
				CssClass = "mb-wp-title-link",
				BreakAfter = false
			};
		}

		// Token: 0x0601DB9B RID: 121755 RVA: 0x00A45C0C File Offset: 0x00A43E0C
		private HyperLink CreateMoreItemLinkAdv()
		{
			return new Microsoft.SharePoint.Mobile.WebControls.SPMobileLink
			{
				Text = WebPartPageResource.GetString("MobileSummaryViewMoreItems"),
				NavigateUrl = SPMobileUtility.GetViewUrl(this.CurrentList),
				CssClass = "mb-wp-more-link"
			};
		}

		// Token: 0x04018EA6 RID: 102054
		private SPView m_currentView;

		// Token: 0x04018EA7 RID: 102055
		private ICollection m_currentListItems;
	}
}
