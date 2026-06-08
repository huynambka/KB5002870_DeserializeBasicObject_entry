using System;
using Microsoft.SharePoint.MobileControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034EF RID: 13551
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal class SPMobileGroupBoardFacilitiesField : SPMobileLookupField
	{
		// Token: 0x1700A295 RID: 41621
		// (get) Token: 0x0601F988 RID: 129416 RVA: 0x00AF7649 File Offset: 0x00AF5849
		public override bool ReadOnly
		{
			get
			{
				return true;
			}
		}
	}
}
