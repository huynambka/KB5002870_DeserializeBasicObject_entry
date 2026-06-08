using System;
using System.Security;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SiteNavigationSettingsPage : BasePublishingPage
{
	protected HtmlInputCheckBox navigationEnabled;

	protected HtmlInputCheckBox securityTrimmingEnabled;

	protected HtmlInputCheckBox audienceTargetingEnabled;

	protected override void OnLoad(EventArgs e)
	{
		ULS.SendTraceTag(3539586u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Load edit navigation settings page.");
		base.OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			SiteNavigationSettings siteNavigationSettings = SiteNavigationSettings.GetSiteNavigationSettings(SPContext.Current.Site);
			navigationEnabled.Checked = siteNavigationSettings.NavigationEnabled;
			securityTrimmingEnabled.Checked = siteNavigationSettings.SecurityTrimmingEnabled;
			audienceTargetingEnabled.Checked = siteNavigationSettings.AudienceTargetingEnabled;
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		ULS.SendTraceTag(3539587u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Navigation settings saved.");
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		SiteNavigationSettingsWriter siteNavigationSettingsWriter = new SiteNavigationSettingsWriter(SPContext.Current.Site);
		siteNavigationSettingsWriter.NavigationEnabled = navigationEnabled.Checked;
		siteNavigationSettingsWriter.SecurityTrimmingEnabled = securityTrimmingEnabled.Checked;
		siteNavigationSettingsWriter.AudienceTargetingEnabled = audienceTargetingEnabled.Checked;
		siteNavigationSettingsWriter.Update();
		RedirectToFinishUrl((SPRedirectFlags)0);
	}

	protected void CancelButton_Click(object sender, EventArgs e)
	{
		ULS.SendTraceTag(3539588u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Cancel Edit navigation settings.");
		RedirectToCancelUrl();
	}
}
