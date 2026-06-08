using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FB7 RID: 12215
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class WebPartMobilePageTitle : SPMobileLabel
	{
		// Token: 0x0601D934 RID: 121140 RVA: 0x00A30934 File Offset: 0x00A2EB34
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnRender(HtmlTextWriter writer)
		{
			WebPartMobilePage webPartMobilePage = base.MobilePage as WebPartMobilePage;
			if (webPartMobilePage != null)
			{
				base.Text = webPartMobilePage.TargetWebPartPageTitle;
			}
			base.OnRender(writer);
		}
	}
}
