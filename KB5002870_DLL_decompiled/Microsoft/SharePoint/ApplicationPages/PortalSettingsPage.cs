using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PortalSettingsPage : WebAdminPageBase
{
	protected TextBox TxtPortalURL;

	protected TextBox TxtPortalName;

	protected Button BtnUpdatePortalSettings;

	protected RadioButton onetidPortalNotEnabled;

	protected RadioButton onetidPortalEnabled;

	private static readonly Guid ensureValidUrlKillSwitch = new Guid("A13D2645-9752-427C-83AB-479FDE3BAA19");

	protected override bool RequireSiteAdministrator => true;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			BtnUpdatePortalSettings.Enabled = !base.IsReadOnly;
			try
			{
				TxtPortalURL.Text = ((UnsecuredLayoutsPageBase)this).Web.Site.PortalUrl;
				TxtPortalName.Text = ((UnsecuredLayoutsPageBase)this).Web.Site.PortalName;
				onetidPortalEnabled.Checked = ((UnsecuredLayoutsPageBase)this).Web.Site.PortalUrl != string.Empty && ((UnsecuredLayoutsPageBase)this).Web.Site.PortalName != string.Empty;
			}
			catch (Exception)
			{
				onetidPortalEnabled.Checked = false;
				TxtPortalURL.Enabled = false;
				TxtPortalName.Enabled = false;
			}
			onetidPortalNotEnabled.Checked = !onetidPortalEnabled.Checked;
		}
		BtnUpdatePortalSettings.Click -= BtnUpdatePortalSettings_Click;
		BtnUpdatePortalSettings.Click += BtnUpdatePortalSettings_Click;
	}

	public void BtnUpdatePortalSettings_Click(object sender, EventArgs e)
	{
		if (onetidPortalEnabled.Checked)
		{
			string text = TxtPortalURL.Text;
			string text2 = TxtPortalName.Text;
			if (!SPKillSwitch.IsActivated(ensureValidUrlKillSwitch, "3/23/2017", "Ensure valid Url for Porta.aspx") && !SPCopy.EnsureValidUrl(text, false))
			{
				throw new InvalidOperationException();
			}
			((UnsecuredLayoutsPageBase)this).Web.Site.PortalUrl = text;
			((UnsecuredLayoutsPageBase)this).Web.Site.PortalName = text2;
		}
		else
		{
			((UnsecuredLayoutsPageBase)this).Web.Site.PortalUrl = null;
		}
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
