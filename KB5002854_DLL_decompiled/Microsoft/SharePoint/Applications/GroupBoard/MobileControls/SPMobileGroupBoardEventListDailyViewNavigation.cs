using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardEventListDailyViewNavigation : SPMobileListViewNavigation
{
	private GbwMobileRecentDayType m_DayType = GbwMobileRecentDayType.None;

	private static readonly Guid MobileCalendarTodaysDateKillSwitchId = new Guid("7D25D6A1-9DA2-43B3-A3DA-51E9AF960622");

	public GbwMobileRecentDayType DayType
	{
		get
		{
			return m_DayType;
		}
		set
		{
			m_DayType = value;
		}
	}

	internal DateTime TargetDate
	{
		get
		{
			DateTime result = GroupBoardMobileUtility.GetCurrentDate();
			switch (DayType)
			{
			case GbwMobileRecentDayType.Today:
				result = ((SPKillSwitch.IsActivated(MobileCalendarTodaysDateKillSwitchId, "2/22/2016", "MobileCalendarTodaysDateKillSwitch") || SPContext.Current == null) ? DateTime.Today : SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).Date);
				break;
			case GbwMobileRecentDayType.PrevDay:
				result = result.AddDays(-1.0);
				break;
			case GbwMobileRecentDayType.NextDay:
				result = result.AddDays(1.0);
				break;
			}
			return result;
		}
	}

	protected override bool DisplayNavigation
	{
		get
		{
			SPContext context = SPContext.GetContext(Context);
			SPCalendarType calendarType = SPMobileDateTimeCommon.GetCalendarType(context);
			return SPMobileDateTimeCommon.IsValidDate(TargetDate, calendarType);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string viewUrl = SPMobileUtility.GetViewUrl(List, View);
		if (!string.IsNullOrEmpty(viewUrl))
		{
			viewUrl = GroupBoardMobileUtility.AppendDate(viewUrl, TargetDate);
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			if (!SPUtility.IsAnonymousAccess)
			{
				int currentUserId = GroupBoardMobileUtility.GetCurrentUserId();
				string userId = Convert.ToString(currentUserId, invariantCulture);
				return GroupBoardMobileUtility.AppendUserId(viewUrl, userId);
			}
			return viewUrl;
		}
		return base.GenerateUrl();
	}
}
