using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardEventListViewItemIterator : SPMobileListItemIterator
{
	public override string DefaultTemplateName => "GroupBoardMobileEventDailyViewItemIterator";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (SPUtility.IsAnonymousAccess)
		{
			return;
		}
		Controls.Clear();
		DateTime currentDate = GroupBoardMobileUtility.GetCurrentDate();
		string shortDateStringFromGregorianDate = SPUtility.GetShortDateStringFromGregorianDate(currentDate);
		List<ISPCalendarItem> calendarItem = SPMobileUtility.GetCalendarItem(View, shortDateStringFromGregorianDate, GroupBoardMobileUtility.GetCurrentUserId().ToString(CultureInfo.InvariantCulture));
		bool flag = false;
		foreach (ISPCalendarItem item2 in calendarItem)
		{
			if (flag)
			{
				InstantiateItemSeparator();
			}
			else
			{
				flag = true;
			}
			ExpandedCalendarItem item = SPMobileUtility.CreateExpandedCalendarItem(item2);
			TemplateName = DefaultTemplateName;
			SPMobileComponent sPMobileComponent = new SPMobileComponent();
			sPMobileComponent.Item = item;
			Template.InstantiateIn(sPMobileComponent);
			Controls.Add(sPMobileComponent);
		}
	}
}
