using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileSwitchtoPCView : SPMobileLinkNavigation
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string currentUrl = SPMobileUtility.GetCurrentUrl();
		string url = SPUtility.RemoveUrlKey(currentUrl, "mobile");
		string url2 = SPMobileUtility.EncodePathAndQueryStrings(url);
		return SPMobileUtility.AppendMobileQueryString(url2, redirectToMobilePage: false);
	}
}
