using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Diagnostics;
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
public class SPMobileGroupBoardDateTimeLabel : SPMobileLabel
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (contextWeb == null)
		{
			ULS.SendTraceTag(1718368105u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileGroupBoardDateTimeLabel.OnLoad: {0} is null.", contextWeb);
		}
		SPRegionalSettings sPRegionalSettings = ((SPContext.Current != null) ? SPContext.Current.RegionalSettings : null);
		if (sPRegionalSettings != null)
		{
			DateTime currentDate = GroupBoardMobileUtility.GetCurrentDate();
			SPCalendarType calendarType = (SPCalendarType)sPRegionalSettings.CalendarType;
			string text = SPMobileDateTimeCommon.FormatDate(currentDate, contextWeb, dateOnly: true, calendarType);
			string text2 = SPResource.GetString("ShortDayOfWeekFormat");
			CultureInfo calendarCulture = SPMobileDateTimeCommon.GetCalendarCulture(sPRegionalSettings);
			string text3 = currentDate.ToString(text2, calendarCulture);
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text3))
			{
				string format = SPResource.GetString("MobileSRDateLabelFormat");
				base.Text = string.Format(calendarCulture, format, new object[2] { text, text3 });
			}
		}
	}
}
