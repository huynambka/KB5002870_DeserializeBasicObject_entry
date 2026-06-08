using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SiteHealthCheckPage : LayoutsPageBase
{
	protected Button BtnStartCheck;

	protected override bool RequireSiteAdministrator => true;

	protected void BtnStartCheck_Click(object sender, EventArgs e)
	{
		SiteUpgradeHelper.PerformSiteHealthCheck(((UnsecuredLayoutsPageBase)this).Site);
	}

	protected override void OnLoad(EventArgs eventArgs)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(eventArgs);
		if (((Page)this).IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
	}
}
