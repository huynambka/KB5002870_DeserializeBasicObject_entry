using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025B2 RID: 9650
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileSwitchtoPCView : SPMobileLinkNavigation
	{
		// Token: 0x0601790B RID: 96523 RVA: 0x008F8984 File Offset: 0x008F6B84
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string currentUrl = SPMobileUtility.GetCurrentUrl();
			string text = SPUtility.RemoveUrlKey(currentUrl, "mobile");
			string text2 = SPMobileUtility.EncodePathAndQueryStrings(text);
			return SPMobileUtility.AppendMobileQueryString(text2, false);
		}
	}
}
