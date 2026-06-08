using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034FE RID: 13566
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal class SPMobileGroupBoardEventListSameDayContainer : SPMobileGroupBoardEventListDateRangeContainer
	{
		// Token: 0x0601F9D0 RID: 129488 RVA: 0x00AF80E8 File Offset: 0x00AF62E8
		public SPMobileGroupBoardEventListSameDayContainer(string startTime, string endTime)
		{
			this.StartTimeStr = startTime;
			this.EndTimeStr = endTime;
		}

		// Token: 0x1700A2BA RID: 41658
		// (get) Token: 0x0601F9D1 RID: 129489 RVA: 0x00AF80FE File Offset: 0x00AF62FE
		public override string FormatString
		{
			get
			{
				return SPResource.GetString("MobileSRSameDayScheduleFormat", new object[0]);
			}
		}

		// Token: 0x1700A2BB RID: 41659
		// (get) Token: 0x0601F9D2 RID: 129490 RVA: 0x00AF8110 File Offset: 0x00AF6310
		public override string Text
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				return string.Format(invariantCulture, this.FormatString, new object[] { this.StartTimeStr, this.EndTimeStr });
			}
		}
	}
}
