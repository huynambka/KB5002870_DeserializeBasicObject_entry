using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
internal class SPMobileGroupBoardEventListSameDayContainer : SPMobileGroupBoardEventListDateRangeContainer
{
	public override string FormatString => SPResource.GetString("MobileSRSameDayScheduleFormat");

	public override string Text
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			return string.Format(invariantCulture, FormatString, new object[2] { StartTimeStr, EndTimeStr });
		}
	}

	public SPMobileGroupBoardEventListSameDayContainer(string startTime, string endTime)
	{
		StartTimeStr = startTime;
		EndTimeStr = endTime;
	}
}
