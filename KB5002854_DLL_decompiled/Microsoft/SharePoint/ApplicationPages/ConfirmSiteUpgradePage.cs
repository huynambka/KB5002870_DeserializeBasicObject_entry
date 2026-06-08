using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ConfirmSiteUpgradePage : LayoutsPageBase
{
	protected Button BtnConfirmUpgrade;

	protected override bool RequireSiteAdministrator => true;

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		BtnConfirmUpgrade.Focus();
	}
}
