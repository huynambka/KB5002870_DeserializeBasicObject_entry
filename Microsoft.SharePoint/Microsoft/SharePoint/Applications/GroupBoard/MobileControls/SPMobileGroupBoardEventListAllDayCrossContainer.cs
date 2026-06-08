using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034F3 RID: 13555
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal class SPMobileGroupBoardEventListAllDayCrossContainer : SPMobileGroupBoardEventListDateRangeContainer
	{
		// Token: 0x0601F999 RID: 129433 RVA: 0x00AF77AF File Offset: 0x00AF59AF
		public SPMobileGroupBoardEventListAllDayCrossContainer(string startDate, string endDate)
		{
			this.StartDateStr = startDate;
			this.EndDateStr = endDate;
		}

		// Token: 0x1700A29C RID: 41628
		// (get) Token: 0x0601F99A RID: 129434 RVA: 0x00AF77C5 File Offset: 0x00AF59C5
		public override string FormatString
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return SPResource.GetString("MobileSRAllDayCrossScheduleFormat", new object[0]);
			}
		}

		// Token: 0x1700A29D RID: 41629
		// (get) Token: 0x0601F99B RID: 129435 RVA: 0x00AF77D8 File Offset: 0x00AF59D8
		public override string Text
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				return string.Format(invariantCulture, this.FormatString, new object[] { this.StartDateStr, this.EndDateStr });
			}
		}
	}
}
