using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034F4 RID: 13556
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal class SPMobileGroupBoardEventListAllDaySameContainer : SPMobileGroupBoardEventListDateRangeContainer
	{
		// Token: 0x1700A29E RID: 41630
		// (get) Token: 0x0601F99C RID: 129436 RVA: 0x00AF7811 File Offset: 0x00AF5A11
		public override string FormatString
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return SPResource.GetString("MobileSRAllDaySameScheduleFormat", new object[0]);
			}
		}

		// Token: 0x1700A29F RID: 41631
		// (get) Token: 0x0601F99D RID: 129437 RVA: 0x00AF7823 File Offset: 0x00AF5A23
		public override string Text
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.FormatString;
			}
		}
	}
}
