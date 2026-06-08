using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class MobileMyProfileRedirection : SPMobileComponent
{
	protected override void OnInit(EventArgs e)
	{
		string mobileProfilePageUrl = MobileUtility.GetMobileProfilePageUrl(SPRequestParameterUtility.GetValue<string>(((MobileControl)this).MobilePage.Request, "AccountName"));
		SPUtility.Redirect(mobileProfilePageUrl, (SPRedirectFlags)64, ((Control)(object)this).Context);
	}
}
