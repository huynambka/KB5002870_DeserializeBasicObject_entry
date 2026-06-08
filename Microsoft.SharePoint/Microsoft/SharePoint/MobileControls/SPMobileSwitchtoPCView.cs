using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200267D RID: 9853
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileSwitchtoPCView : SPMobileLinkNavigation
	{
		// Token: 0x06017D74 RID: 97652 RVA: 0x00908588 File Offset: 0x00906788
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string currentUrl = SPMobileUtility.GetCurrentUrl();
			string text = SPUtility.RemoveUrlKey(currentUrl, "mobile");
			string text2 = SPHttpUtility.HtmlUrlAttributeEncode(text);
			return SPMobileUtility.AppendMobileQueryString(text2, false);
		}
	}
}
