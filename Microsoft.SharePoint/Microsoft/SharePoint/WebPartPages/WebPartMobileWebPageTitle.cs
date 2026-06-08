using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FB8 RID: 12216
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class WebPartMobileWebPageTitle : SPMobileLabel
	{
		// Token: 0x0601D936 RID: 121142 RVA: 0x00A3096C File Offset: 0x00A2EB6C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			WebPartMobileWebPage webPartMobileWebPage = this.Page as WebPartMobileWebPage;
			if (webPartMobileWebPage != null)
			{
				base.Text = webPartMobileWebPage.TargetWebPartPageTitle;
			}
			base.Render(writer);
		}
	}
}
