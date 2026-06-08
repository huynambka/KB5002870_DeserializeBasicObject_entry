using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileSwitchtoPCView : SPMobileLinkNavigation
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string currentUrl = SPMobileUtility.GetCurrentUrl();
		string urlAttributeToEncode = SPUtility.RemoveUrlKey(currentUrl, "mobile");
		string url = SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode);
		return SPMobileUtility.AppendMobileQueryString(url, redirectToMobilePage: false);
	}
}
