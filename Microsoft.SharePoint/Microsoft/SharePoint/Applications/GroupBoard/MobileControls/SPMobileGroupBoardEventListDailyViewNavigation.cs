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

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034F8 RID: 13560
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardEventListDailyViewNavigation : SPMobileListViewNavigation
	{
		// Token: 0x1700A2A3 RID: 41635
		// (get) Token: 0x0601F9A4 RID: 129444 RVA: 0x00AF78FF File Offset: 0x00AF5AFF
		// (set) Token: 0x0601F9A5 RID: 129445 RVA: 0x00AF7907 File Offset: 0x00AF5B07
		public GbwMobileRecentDayType DayType
		{
			get
			{
				return this.m_DayType;
			}
			set
			{
				this.m_DayType = value;
			}
		}

		// Token: 0x1700A2A4 RID: 41636
		// (get) Token: 0x0601F9A6 RID: 129446 RVA: 0x00AF7910 File Offset: 0x00AF5B10
		internal DateTime TargetDate
		{
			get
			{
				DateTime dateTime = GroupBoardMobileUtility.GetCurrentDate();
				switch (this.DayType)
				{
				case GbwMobileRecentDayType.Today:
					if (!SPKillSwitch.IsActivated(SPMobileGroupBoardEventListDailyViewNavigation.MobileCalendarTodaysDateKillSwitchId, "2/22/2016", "MobileCalendarTodaysDateKillSwitch") && SPContext.Current != null)
					{
						dateTime = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).Date;
					}
					else
					{
						dateTime = DateTime.Today;
					}
					break;
				case GbwMobileRecentDayType.PrevDay:
					dateTime = dateTime.AddDays(-1.0);
					break;
				case GbwMobileRecentDayType.NextDay:
					dateTime = dateTime.AddDays(1.0);
					break;
				}
				return dateTime;
			}
		}

		// Token: 0x1700A2A5 RID: 41637
		// (get) Token: 0x0601F9A7 RID: 129447 RVA: 0x00AF79AC File Offset: 0x00AF5BAC
		protected override bool DisplayNavigation
		{
			get
			{
				SPContext context = SPContext.GetContext(this.Context);
				SPCalendarType calendarType = SPMobileDateTimeCommon.GetCalendarType(context);
				return SPMobileDateTimeCommon.IsValidDate(this.TargetDate, calendarType);
			}
		}

		// Token: 0x0601F9A8 RID: 129448 RVA: 0x00AF79D8 File Offset: 0x00AF5BD8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string text = SPMobileUtility.GetViewUrl(this.List, this.View);
			if (string.IsNullOrEmpty(text))
			{
				return base.GenerateUrl();
			}
			text = GroupBoardMobileUtility.AppendDate(text, this.TargetDate);
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			if (!SPUtility.IsAnonymousAccess)
			{
				int currentUserId = GroupBoardMobileUtility.GetCurrentUserId();
				string text2 = Convert.ToString(currentUserId, invariantCulture);
				return GroupBoardMobileUtility.AppendUserId(text, text2);
			}
			return text;
		}

		// Token: 0x04019E1B RID: 106011
		private GbwMobileRecentDayType m_DayType = GbwMobileRecentDayType.None;

		// Token: 0x04019E1C RID: 106012
		private static readonly Guid MobileCalendarTodaysDateKillSwitchId = new Guid("7D25D6A1-9DA2-43B3-A3DA-51E9AF960622");
	}
}
