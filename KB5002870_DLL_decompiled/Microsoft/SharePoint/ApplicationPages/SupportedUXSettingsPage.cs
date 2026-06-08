using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class SupportedUXSettingsPage : WebAdminPageBase
{
	protected Button btnHideVisualUpgrade;

	protected Button btnUpdateAllSites;

	protected override bool RequireSiteAdministrator => true;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		btnHideVisualUpgrade.Enabled = false;
		btnUpdateAllSites.Enabled = false;
	}

	public void BtnHideVisualUpgrade_Click(object sender, EventArgs e)
	{
	}

	public void BtnUpdateAllSites_Click(object sender, EventArgs e)
	{
	}

	public void BtnCancel_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
