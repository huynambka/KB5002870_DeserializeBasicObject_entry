using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SiteAdminPageNoBrowserCheck : PageBase
{
	protected override void OnInit(EventArgs e)
	{
		if (HttpContext.Current != null && HttpContext.Current.Request != null && !HttpContext.Current.Request.CurrentExecutionFilePath.EndsWith("/error.aspx", StringComparison.OrdinalIgnoreCase))
		{
			SiteInfo.RedirectToErrorPageIfProductHasExpired();
		}
		base.OnInit(e);
	}
}
