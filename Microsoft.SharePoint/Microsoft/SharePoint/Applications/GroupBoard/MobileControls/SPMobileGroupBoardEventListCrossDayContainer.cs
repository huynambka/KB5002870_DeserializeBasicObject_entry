using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034F6 RID: 13558
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal class SPMobileGroupBoardEventListCrossDayContainer : SPMobileGroupBoardEventListDateRangeContainer
	{
		// Token: 0x0601F9A1 RID: 129441 RVA: 0x00AF787C File Offset: 0x00AF5A7C
		public SPMobileGroupBoardEventListCrossDayContainer(string startDate, string startTime, string endDate, string endTime)
		{
			this.StartDateStr = startDate;
			this.StartTimeStr = startTime;
			this.EndDateStr = endDate;
			this.EndTimeStr = endTime;
		}

		// Token: 0x1700A2A1 RID: 41633
		// (get) Token: 0x0601F9A2 RID: 129442 RVA: 0x00AF78A1 File Offset: 0x00AF5AA1
		public override string FormatString
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return SPResource.GetString("MobileSRCrossDayScheduleFormat", new object[0]);
			}
		}

		// Token: 0x1700A2A2 RID: 41634
		// (get) Token: 0x0601F9A3 RID: 129443 RVA: 0x00AF78B4 File Offset: 0x00AF5AB4
		public override string Text
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				return string.Format(invariantCulture, this.FormatString, new object[] { this.StartDateStr, this.StartTimeStr, this.EndDateStr, this.EndTimeStr });
			}
		}
	}
}
