using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Applications.GroupBoard.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Applications.GroupBoard.WebControls;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E70 RID: 11888
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ListViewWebPartMobileAdapter : WebPartMobileAdapter
	{
		// Token: 0x1700953B RID: 38203
		// (get) Token: 0x0601CC51 RID: 117841 RVA: 0x009D213B File Offset: 0x009D033B
		protected new ListViewWebPart Control
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.Control as ListViewWebPart;
			}
		}

		// Token: 0x0601CC52 RID: 117842 RVA: 0x009D2148 File Offset: 0x009D0348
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
			if (!this.IsCalendarView)
			{
				this.CreateControlsForEachListItem();
				return;
			}
			this.CreateControlsForEachCalendarItem();
		}

		// Token: 0x0601CC53 RID: 117843 RVA: 0x009D21CC File Offset: 0x009D03CC
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		private void CreateControlsForEachCalendarItem()
		{
			if (this.CalendarItemList == null)
			{
				return;
			}
			if (this.CalendarItemList.Count > 0)
			{
				Microsoft.SharePoint.Applications.GroupBoard.MobileControls.SPMobileGroupBoardDateTimeLabel spmobileGroupBoardDateTimeLabel = new Microsoft.SharePoint.Applications.GroupBoard.MobileControls.SPMobileGroupBoardDateTimeLabel();
				spmobileGroupBoardDateTimeLabel.Font.Bold = BooleanOption.True;
				base.Controls.Add(spmobileGroupBoardDateTimeLabel);
			}
			int num = 0;
			foreach (ISPCalendarItem ispcalendarItem in this.CalendarItemList)
			{
				if ((long)num++ >= (long)((ulong)this.SummaryViewItemNumberLimit))
				{
					base.Controls.Add(this.CreateMoreItemLink());
					break;
				}
				ExpandedCalendarItem expandedCalendarItem = SPMobileUtility.CreateExpandedCalendarItem(ispcalendarItem);
				Microsoft.SharePoint.MobileControls.SPMobileTemplateContainer spmobileTemplateContainer = new Microsoft.SharePoint.MobileControls.SPMobileTemplateContainer();
				spmobileTemplateContainer.List = this.CurrentList;
				spmobileTemplateContainer.View = this.CurrentView;
				spmobileTemplateContainer.Item = expandedCalendarItem;
				ITemplate templateByName = SPControlTemplateManager.GetTemplateByName(this.ItemIteratorTemplateName);
				templateByName.InstantiateIn(spmobileTemplateContainer);
				base.Controls.Add(spmobileTemplateContainer);
				base.Controls.Add(new LiteralText());
			}
		}

		// Token: 0x0601CC54 RID: 117844 RVA: 0x009D22DC File Offset: 0x009D04DC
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

		// Token: 0x0601CC55 RID: 117845 RVA: 0x009D23D0 File Offset: 0x009D05D0
		private bool IsCurrentViewMobile()
		{
			return this.CurrentView != null && this.CurrentView.MobileView;
		}

		// Token: 0x0601CC56 RID: 117846 RVA: 0x009D23E8 File Offset: 0x009D05E8
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		private global::System.Web.UI.MobileControls.Image CreateIconImage()
		{
			global::System.Web.UI.MobileControls.Image image = base.CreateWebPartIcon(WebPartMobileAdapter.WebPartIconLink.NoLink);
			image.BreakAfter = false;
			return image;
		}

		// Token: 0x0601CC57 RID: 117847 RVA: 0x009D2408 File Offset: 0x009D0608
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

		// Token: 0x0601CC58 RID: 117848 RVA: 0x009D2460 File Offset: 0x009D0660
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		private Link CreateMoreItemLink()
		{
			return new Microsoft.SharePoint.MobileControls.SPMobileLink
			{
				Text = WebPartPageResource.GetString("MobileSummaryViewMoreItems"),
				NavigateUrl = SPMobileUtility.GetViewUrl(this.CurrentList)
			};
		}

		// Token: 0x1700953C RID: 38204
		// (get) Token: 0x0601CC59 RID: 117849 RVA: 0x009D2498 File Offset: 0x009D0698
		private List<ISPCalendarItem> CalendarItemList
		{
			get
			{
				if (this.m_calendarItemList == null && !SPUtility.IsAnonymousAccess)
				{
					this.m_calendarItemList = SPMobileUtility.GetCalendarItem(this.CurrentView, null, GroupBoardMobileUtility.GetCurrentUserId().ToString(CultureInfo.InvariantCulture));
				}
				return this.m_calendarItemList;
			}
		}

		// Token: 0x1700953D RID: 38205
		// (get) Token: 0x0601CC5A RID: 117850 RVA: 0x009D24E0 File Offset: 0x009D06E0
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

		// Token: 0x1700953E RID: 38206
		// (get) Token: 0x0601CC5B RID: 117851 RVA: 0x009D251C File Offset: 0x009D071C
		protected SPView CurrentView
		{
			get
			{
				if (this.m_currentView == null && this.Control != null)
				{
					this.m_currentView = this.Control.View;
				}
				return this.m_currentView;
			}
		}

		// Token: 0x1700953F RID: 38207
		// (get) Token: 0x0601CC5C RID: 117852 RVA: 0x009D2548 File Offset: 0x009D0748
		protected ICollection CurrentListItems
		{
			get
			{
				if (this.m_currentListItems == null && this.CurrentView != null && !this.IsCalendarView)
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

		// Token: 0x17009540 RID: 38208
		// (get) Token: 0x0601CC5D RID: 117853 RVA: 0x009D25B1 File Offset: 0x009D07B1
		private uint SummaryViewItemNumberLimit
		{
			get
			{
				return this.CurrentView.MobileItemLimit;
			}
		}

		// Token: 0x17009541 RID: 38209
		// (get) Token: 0x0601CC5E RID: 117854 RVA: 0x009D25C0 File Offset: 0x009D07C0
		private int RowLimit
		{
			get
			{
				string text = "mobile_viewitemnumberlimit";
				return SPMobileUtility.GetMobileConfigValueAsInt(base.Web, text);
			}
		}

		// Token: 0x17009542 RID: 38210
		// (get) Token: 0x0601CC5F RID: 117855 RVA: 0x009D25DF File Offset: 0x009D07DF
		private string ItemIteratorTemplateName
		{
			get
			{
				if (this.IsCalendarView)
				{
					return "MobileSimpleViewListItemIterator";
				}
				return "MobileSimpleViewListItemIterator";
			}
		}

		// Token: 0x17009543 RID: 38211
		// (get) Token: 0x0601CC60 RID: 117856 RVA: 0x009D25F4 File Offset: 0x009D07F4
		private bool IsCalendarView
		{
			get
			{
				return SPUtilityInternal.StsCompareStrings(this.CurrentView.Type, "Calendar");
			}
		}

		// Token: 0x17009544 RID: 38212
		// (get) Token: 0x0601CC61 RID: 117857 RVA: 0x009D260B File Offset: 0x009D080B
		private string ItemIteratorTemplateNameAdv
		{
			get
			{
				return "Adv_MobileSimpleViewListItemIterator";
			}
		}

		// Token: 0x0601CC62 RID: 117858 RVA: 0x009D2614 File Offset: 0x009D0814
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
			if (!this.IsCalendarView)
			{
				this.CreateControlsForEachListItemAdv();
				return;
			}
			this.CreateControlsForEachCalendarItemAdv();
		}

		// Token: 0x0601CC63 RID: 117859 RVA: 0x009D2684 File Offset: 0x009D0884
		private void CreateControlsForEachCalendarItemAdv()
		{
			if (this.CalendarItemList == null)
			{
				return;
			}
			if (this.CalendarItemList.Count > 0)
			{
				Microsoft.SharePoint.Applications.GroupBoard.WebControls.SPMobileGroupBoardDateTimeLabel spmobileGroupBoardDateTimeLabel = new Microsoft.SharePoint.Applications.GroupBoard.WebControls.SPMobileGroupBoardDateTimeLabel();
				spmobileGroupBoardDateTimeLabel.BoldFont = true;
				base.Controls.Add(spmobileGroupBoardDateTimeLabel);
			}
			int num = 0;
			foreach (ISPCalendarItem ispcalendarItem in this.CalendarItemList)
			{
				if ((long)num++ >= (long)((ulong)this.SummaryViewItemNumberLimit))
				{
					base.Controls.Add(this.CreateMoreItemLinkAdv());
					break;
				}
				ExpandedCalendarItem expandedCalendarItem = SPMobileUtility.CreateExpandedCalendarItem(ispcalendarItem);
				Microsoft.SharePoint.Mobile.WebControls.SPMobileTemplateContainer spmobileTemplateContainer = new Microsoft.SharePoint.Mobile.WebControls.SPMobileTemplateContainer();
				spmobileTemplateContainer.List = this.CurrentList;
				spmobileTemplateContainer.View = this.CurrentView;
				spmobileTemplateContainer.Item = expandedCalendarItem;
				ITemplate templateByName = SPControlTemplateManager.GetTemplateByName(this.ItemIteratorTemplateNameAdv);
				templateByName.InstantiateIn(spmobileTemplateContainer);
				base.Controls.Add(spmobileTemplateContainer);
				base.Controls.Add(new Literal());
			}
		}

		// Token: 0x0601CC64 RID: 117860 RVA: 0x009D2790 File Offset: 0x009D0990
		private void CreateControlsForEachListItemAdv()
		{
			int num = 0;
			foreach (object obj in this.CurrentListItems)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (SPMobileUtility.SupportsTouchUserInterface(HttpContext.Current))
				{
					base.Controls.Add(new Literal());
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
				ITemplate templateByName = SPControlTemplateManager.GetTemplateByName(this.ItemIteratorTemplateNameAdv);
				templateByName.InstantiateIn(spmobileTemplateContainer);
				base.Controls.Add(spmobileTemplateContainer);
				base.Controls.Add(new Literal());
			}
		}

		// Token: 0x0601CC65 RID: 117861 RVA: 0x009D2884 File Offset: 0x009D0A84
		private Microsoft.SharePoint.Mobile.WebControls.SPMobileLink CreateTitleLinkAdv()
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

		// Token: 0x0601CC66 RID: 117862 RVA: 0x009D28DC File Offset: 0x009D0ADC
		private Microsoft.SharePoint.Mobile.WebControls.SPMobileLink CreateMoreItemLinkAdv()
		{
			return new Microsoft.SharePoint.Mobile.WebControls.SPMobileLink
			{
				Text = WebPartPageResource.GetString("MobileSummaryViewMoreItems"),
				NavigateUrl = SPMobileUtility.GetViewUrl(this.CurrentList),
				CssClass = "mb-wp-more-link"
			};
		}

		// Token: 0x04017FD7 RID: 98263
		private List<ISPCalendarItem> m_calendarItemList;

		// Token: 0x04017FD8 RID: 98264
		private SPView m_currentView;

		// Token: 0x04017FD9 RID: 98265
		private ICollection m_currentListItems;
	}
}
