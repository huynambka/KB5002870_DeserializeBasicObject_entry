using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
internal class SPMobileGroupBoardEventListCrossDayContainer : SPMobileGroupBoardEventListDateRangeContainer
{
	public override string FormatString
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return SPResource.GetString("MobileSRCrossDayScheduleFormat");
		}
	}

	public override string Text
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			return string.Format(invariantCulture, FormatString, StartDateStr, StartTimeStr, EndDateStr, EndTimeStr);
		}
	}

	public SPMobileGroupBoardEventListCrossDayContainer(string startDate, string startTime, string endDate, string endTime)
	{
		StartDateStr = startDate;
		StartTimeStr = startTime;
		EndDateStr = endDate;
		EndTimeStr = endTime;
	}
}
