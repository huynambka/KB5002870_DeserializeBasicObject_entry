using System;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public sealed class MySiteLicenseCheck : WebControl
{
	protected override void OnInit(EventArgs e)
	{
		if (!SPContext.Current.Web.Site.WebApplication.IsUserLicensedForEntity("MySites"))
		{
			throw new UnauthorizedAccessException();
		}
		base.OnInit(e);
	}
}
