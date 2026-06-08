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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ListViewWebPartMobileAdapter : WebPartMobileAdapter
{
	private List<ISPCalendarItem> m_calendarItemList;

	private SPView m_currentView;

	private ICollection m_currentListItems;

	protected new ListViewWebPart Control
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return base.Control as ListViewWebPart;
		}
	}

	private List<ISPCalendarItem> CalendarItemList
	{
		get
		{
			if (m_calendarItemList == null && !SPUtility.IsAnonymousAccess)
			{
				m_calendarItemList = SPMobileUtility.GetCalendarItem(CurrentView, null, GroupBoardMobileUtility.GetCurrentUserId().ToString(CultureInfo.InvariantCulture));
			}
			return m_calendarItemList;
		}
	}

	protected SPList CurrentList
	{
		get
		{
			SPContext current = SPContext.Current;
			if (current == null)
			{
				return null;
			}
			Guid uniqueID = new Guid(Control.ListName);
			return current.MobileContext.CachedListCollection.GetListById(uniqueID, bThrowException: false);
		}
	}

	protected SPView CurrentView
	{
		get
		{
			if (m_currentView == null && Control != null)
			{
				m_currentView = Control.View;
			}
			return m_currentView;
		}
	}

	protected ICollection CurrentListItems
	{
		get
		{
			if (m_currentListItems == null && CurrentView != null && !IsCalendarView)
			{
				SPQuery sPQuery = new SPQuery(CurrentView);
				sPQuery.RowLimit = (uint)RowLimit;
				if (CurrentView.RecurrenceRowset)
				{
					sPQuery.ExpandRecurrence = true;
				}
				m_currentListItems = CurrentList.GetItems(sPQuery);
			}
			return m_currentListItems;
		}
	}

	private uint SummaryViewItemNumberLimit => CurrentView.MobileItemLimit;

	private int RowLimit
	{
		get
		{
			string key = "mobile_viewitemnumberlimit";
			return SPMobileUtility.GetMobileConfigValueAsInt(base.Web, key);
		}
	}

	private string ItemIteratorTemplateName
	{
		get
		{
			if (IsCalendarView)
			{
				return "MobileSimpleViewListItemIterator";
			}
			return "MobileSimpleViewListItemIterator";
		}
	}

	private bool IsCalendarView => SPUtilityInternal.StsCompareStrings(CurrentView.Type, "Calendar");

	private string ItemIteratorTemplateNameAdv => "Adv_MobileSimpleViewListItemIterator";

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected override void CreateControlsForSummaryView()
	{
		if (!IsCurrentViewMobile())
		{
			return;
		}
		SPContext context = SPContext.GetContext(HttpContext.Current);
		if (context != null && context.MobileContext != null)
		{
			base.Controls.Add(CreateIconImage());
			base.Controls.Add(CreateTitleLink());
			context.MobileContext.PageType = PAGETYPE.PAGE_VIEW;
			context.MobileContext.View = CurrentView;
			if (!IsCalendarView)
			{
				CreateControlsForEachListItem();
			}
			else
			{
				CreateControlsForEachCalendarItem();
			}
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	private void CreateControlsForEachCalendarItem()
	{
		if (CalendarItemList == null)
		{
			return;
		}
		if (CalendarItemList.Count > 0)
		{
			Microsoft.SharePoint.Applications.GroupBoard.MobileControls.SPMobileGroupBoardDateTimeLabel sPMobileGroupBoardDateTimeLabel = new Microsoft.SharePoint.Applications.GroupBoard.MobileControls.SPMobileGroupBoardDateTimeLabel();
			sPMobileGroupBoardDateTimeLabel.Font.Bold = BooleanOption.True;
			base.Controls.Add(sPMobileGroupBoardDateTimeLabel);
		}
		int num = 0;
		foreach (ISPCalendarItem calendarItem in CalendarItemList)
		{
			if (num++ >= SummaryViewItemNumberLimit)
			{
				base.Controls.Add(CreateMoreItemLink());
				break;
			}
			ExpandedCalendarItem item = SPMobileUtility.CreateExpandedCalendarItem(calendarItem);
			Microsoft.SharePoint.MobileControls.SPMobileTemplateContainer sPMobileTemplateContainer = new Microsoft.SharePoint.MobileControls.SPMobileTemplateContainer();
			sPMobileTemplateContainer.List = CurrentList;
			sPMobileTemplateContainer.View = CurrentView;
			sPMobileTemplateContainer.Item = item;
			ITemplate templateByName = SPControlTemplateManager.GetTemplateByName(ItemIteratorTemplateName);
			templateByName.InstantiateIn(sPMobileTemplateContainer);
			base.Controls.Add(sPMobileTemplateContainer);
			base.Controls.Add(new LiteralText());
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	private void CreateControlsForEachListItem()
	{
		int num = 0;
		foreach (SPListItem currentListItem in CurrentListItems)
		{
			if (SPMobileUtility.SupportsTouchUserInterface(HttpContext.Current))
			{
				base.Controls.Add(new Microsoft.SharePoint.Mobile.WebControls.SPMobileLabel());
			}
			if (num++ >= SummaryViewItemNumberLimit)
			{
				base.Controls.Add(CreateMoreItemLink());
				break;
			}
			Microsoft.SharePoint.MobileControls.SPMobileTemplateContainer sPMobileTemplateContainer = new Microsoft.SharePoint.MobileControls.SPMobileTemplateContainer();
			sPMobileTemplateContainer.List = CurrentList;
			sPMobileTemplateContainer.View = CurrentView;
			sPMobileTemplateContainer.Item = currentListItem;
			ITemplate templateByName = SPControlTemplateManager.GetTemplateByName(ItemIteratorTemplateName);
			templateByName.InstantiateIn(sPMobileTemplateContainer);
			base.Controls.Add(sPMobileTemplateContainer);
			base.Controls.Add(new Microsoft.SharePoint.Mobile.WebControls.SPMobileLabel());
		}
	}

	private bool IsCurrentViewMobile()
	{
		if (CurrentView != null)
		{
			return CurrentView.MobileView;
		}
		return false;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	private System.Web.UI.MobileControls.Image CreateIconImage()
	{
		System.Web.UI.MobileControls.Image image = CreateWebPartIcon(WebPartIconLink.NoLink);
		image.BreakAfter = false;
		return image;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	private Link CreateTitleLink()
	{
		string webPartTitle = base.WebPartTitle;
		int mobileConfigValueAsInt = SPMobileUtility.GetMobileConfigValueAsInt(base.Web, "mobile_listtitlelimit");
		Microsoft.SharePoint.MobileControls.SPMobileLink sPMobileLink = new Microsoft.SharePoint.MobileControls.SPMobileLink();
		sPMobileLink.Text = SPMobileUtility.GetEllipsisString(webPartTitle, mobileConfigValueAsInt);
		sPMobileLink.NavigateUrl = SPMobileUtility.GetViewUrl(CurrentList);
		sPMobileLink.StyleReference = "MobileWebPartTitleLinkStyle";
		return sPMobileLink;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	private Link CreateMoreItemLink()
	{
		Microsoft.SharePoint.MobileControls.SPMobileLink sPMobileLink = new Microsoft.SharePoint.MobileControls.SPMobileLink();
		sPMobileLink.Text = WebPartPageResource.GetString("MobileSummaryViewMoreItems");
		sPMobileLink.NavigateUrl = SPMobileUtility.GetViewUrl(CurrentList);
		return sPMobileLink;
	}

	protected override void CreateControlsForSummaryViewAdv()
	{
		if (!IsCurrentViewMobile())
		{
			return;
		}
		SPContext context = SPContext.GetContext(HttpContext.Current);
		if (context != null && context.MobileContext != null)
		{
			base.Controls.Add(CreateTitleLinkAdv());
			context.MobileContext.PageType = PAGETYPE.PAGE_VIEW;
			context.MobileContext.View = CurrentView;
			if (!IsCalendarView)
			{
				CreateControlsForEachListItemAdv();
			}
			else
			{
				CreateControlsForEachCalendarItemAdv();
			}
		}
	}

	private void CreateControlsForEachCalendarItemAdv()
	{
		if (CalendarItemList == null)
		{
			return;
		}
		if (CalendarItemList.Count > 0)
		{
			Microsoft.SharePoint.Applications.GroupBoard.WebControls.SPMobileGroupBoardDateTimeLabel sPMobileGroupBoardDateTimeLabel = new Microsoft.SharePoint.Applications.GroupBoard.WebControls.SPMobileGroupBoardDateTimeLabel();
			sPMobileGroupBoardDateTimeLabel.BoldFont = true;
			base.Controls.Add(sPMobileGroupBoardDateTimeLabel);
		}
		int num = 0;
		foreach (ISPCalendarItem calendarItem in CalendarItemList)
		{
			if (num++ >= SummaryViewItemNumberLimit)
			{
				base.Controls.Add(CreateMoreItemLinkAdv());
				break;
			}
			ExpandedCalendarItem item = SPMobileUtility.CreateExpandedCalendarItem(calendarItem);
			Microsoft.SharePoint.Mobile.WebControls.SPMobileTemplateContainer sPMobileTemplateContainer = new Microsoft.SharePoint.Mobile.WebControls.SPMobileTemplateContainer();
			sPMobileTemplateContainer.List = CurrentList;
			sPMobileTemplateContainer.View = CurrentView;
			sPMobileTemplateContainer.Item = item;
			ITemplate templateByName = SPControlTemplateManager.GetTemplateByName(ItemIteratorTemplateNameAdv);
			templateByName.InstantiateIn(sPMobileTemplateContainer);
			base.Controls.Add(sPMobileTemplateContainer);
			base.Controls.Add(new Literal());
		}
	}

	private void CreateControlsForEachListItemAdv()
	{
		int num = 0;
		foreach (SPListItem currentListItem in CurrentListItems)
		{
			if (SPMobileUtility.SupportsTouchUserInterface(HttpContext.Current))
			{
				base.Controls.Add(new Literal());
			}
			if (num++ >= SummaryViewItemNumberLimit)
			{
				base.Controls.Add(CreateMoreItemLinkAdv());
				break;
			}
			Microsoft.SharePoint.Mobile.WebControls.SPMobileTemplateContainer sPMobileTemplateContainer = new Microsoft.SharePoint.Mobile.WebControls.SPMobileTemplateContainer();
			sPMobileTemplateContainer.List = CurrentList;
			sPMobileTemplateContainer.View = CurrentView;
			sPMobileTemplateContainer.Item = currentListItem;
			ITemplate templateByName = SPControlTemplateManager.GetTemplateByName(ItemIteratorTemplateNameAdv);
			templateByName.InstantiateIn(sPMobileTemplateContainer);
			base.Controls.Add(sPMobileTemplateContainer);
			base.Controls.Add(new Literal());
		}
	}

	private Microsoft.SharePoint.Mobile.WebControls.SPMobileLink CreateTitleLinkAdv()
	{
		string webPartTitle = base.WebPartTitle;
		int webConfigValueAsInt = SPMobileUtility.GetWebConfigValueAsInt("mobile_listtitlelimit");
		Microsoft.SharePoint.Mobile.WebControls.SPMobileLink sPMobileLink = new Microsoft.SharePoint.Mobile.WebControls.SPMobileLink();
		sPMobileLink.Text = SPMobileUtility.GetEllipsisString(webPartTitle, webConfigValueAsInt);
		sPMobileLink.NavigateUrl = SPMobileUtility.GetViewUrl(CurrentList);
		sPMobileLink.CssClass = "mb-wp-title-link";
		sPMobileLink.BreakAfter = false;
		return sPMobileLink;
	}

	private Microsoft.SharePoint.Mobile.WebControls.SPMobileLink CreateMoreItemLinkAdv()
	{
		Microsoft.SharePoint.Mobile.WebControls.SPMobileLink sPMobileLink = new Microsoft.SharePoint.Mobile.WebControls.SPMobileLink();
		sPMobileLink.Text = WebPartPageResource.GetString("MobileSummaryViewMoreItems");
		sPMobileLink.NavigateUrl = SPMobileUtility.GetViewUrl(CurrentList);
		sPMobileLink.CssClass = "mb-wp-more-link";
		return sPMobileLink;
	}
}
