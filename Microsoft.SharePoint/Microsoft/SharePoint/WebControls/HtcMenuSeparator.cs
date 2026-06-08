using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002CA2 RID: 11426
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class HtcMenuSeparator : HtcMenuItem
	{
		// Token: 0x0601BBD4 RID: 113620 RVA: 0x0096E733 File Offset: 0x0096C933
		public override void RenderAsPopup(HtmlTextWriter output)
		{
			HtcMenuSeparator.RenderAsPopupStatic(output);
		}

		// Token: 0x0601BBD5 RID: 113621 RVA: 0x0096E73B File Offset: 0x0096C93B
		public static void RenderAsPopupStatic(HtmlTextWriter output)
		{
			output.Write("<ie:menuitem type=\"separator\"></ie:menuitem>");
		}
	}
}
