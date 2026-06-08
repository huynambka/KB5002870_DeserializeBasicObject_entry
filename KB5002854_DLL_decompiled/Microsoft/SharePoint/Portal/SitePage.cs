using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SitePage : PageBase
{
	protected override void OnInit(EventArgs e)
	{
		SiteInfo.RedirectToErrorPageIfProductHasExpired();
		base.OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		SPWeb val = SiteInfo.CurrentWeb();
		if (val == null)
		{
			CURLBuilder.RedirectToError((LocStringId)5493);
			return;
		}
		if (!((SPSecurableObject)val).DoesUserHavePermissions((SPBasePermissions)131072))
		{
			CURLBuilder.RedirectToError((LocStringId)5493);
		}
		base.OnPreRender(e);
	}
}
