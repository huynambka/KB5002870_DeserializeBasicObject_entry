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

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034ED RID: 13549
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardDateTimeLabel : SPMobileLabel
	{
		// Token: 0x0601F97C RID: 129404 RVA: 0x00AF73D8 File Offset: 0x00AF55D8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (contextWeb == null)
			{
				ULS.SendTraceTag(1718368105U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileGroupBoardDateTimeLabel.OnLoad: {0} is null.", new object[] { contextWeb });
			}
			SPRegionalSettings spregionalSettings = ((SPContext.Current != null) ? SPContext.Current.RegionalSettings : null);
			if (spregionalSettings == null)
			{
				return;
			}
			DateTime currentDate = GroupBoardMobileUtility.GetCurrentDate();
			SPCalendarType calendarType = (SPCalendarType)spregionalSettings.CalendarType;
			string text = SPMobileDateTimeCommon.FormatDate(currentDate, contextWeb, true, calendarType);
			string @string = SPResource.GetString("ShortDayOfWeekFormat", new object[0]);
			CultureInfo calendarCulture = SPMobileDateTimeCommon.GetCalendarCulture(spregionalSettings);
			string text2 = currentDate.ToString(@string, calendarCulture);
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				string string2 = SPResource.GetString("MobileSRDateLabelFormat", new object[0]);
				base.Text = string.Format(calendarCulture, string2, new object[] { text, text2 });
			}
		}
	}
}
