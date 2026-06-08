using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WebPartMobilePageTitle : SPMobileLabel
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnRender(HtmlTextWriter writer)
	{
		if (base.MobilePage is WebPartMobilePage webPartMobilePage)
		{
			base.Text = webPartMobilePage.TargetWebPartPageTitle;
		}
		base.OnRender(writer);
	}
}
