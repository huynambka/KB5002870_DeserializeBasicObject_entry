using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class InstallAndConnectPage : PJWebPage
{
	public override void PJWebPage_OnLoad(EventArgs e)
	{
		if (!GraphApiUtility.DoesUserHaveProjectClientSubscription())
		{
			ULS.SendTraceTag(4268227u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "User navigated to the InstallAndConnect page when the page was not enabled.  Likely they typed the url directly");
			throw new InvalidOperationException("The Install and Connect page should not be seen.");
		}
		if (!CheckPermissions())
		{
			PJUtility.HandleFailedPwaAuth();
			return;
		}
		string qS = GetQS("Source");
		if (!string.IsNullOrEmpty(qS))
		{
			PJUtility.SendAnalyticsTag(4268228u, ULSTraceLevel.Verbose, $"Landed on InstallAndConnect page from source={qS}");
		}
		else
		{
			PJUtility.SendAnalyticsTag(4268229u, ULSTraceLevel.Verbose, "Landed on InstallAndConnect page, no source specified");
		}
		string text = PJContext.Current.LanguageCulture.TwoLetterISOLanguageName.ToLowerInvariant();
		if (text.Equals("zh") || text.Equals("fy") || text.Equals("ga") || text.Equals("mt") || text.Equals("pt") || text.Equals("sr") || text.Equals("tg") || text.Equals("uz") || text.Equals("dsb") || text.Equals("hsb"))
		{
			text = PJContext.Current.LanguageCulture.Name;
		}
		string text2 = $"http://g.microsoftonline.com/{0}BX20{text}/840";
		string url = SPContext.Current.Site.Url;
		if (url.Contains("spoppe.com"))
		{
			text2 = "https://portal.ccsctp.com/OLS/MySoftware.aspx";
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(InstallAndConnectPage), ((Control)(object)this).ClientID + "_startup", $"_spBodyOnLoadFunctions.push(function() {{ InitializeInstallAndConnectPage('{text2}', '{base.PjContext.SitePath}', '{base.PjContext.Site.ID}', '{PJContext.Current.PSI.PWAWebService.GetLastCreatedProjectNameOwnedByCurrentUser()}'); }});");
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("InstallAndConnect");
	}

	private bool CheckPermissions()
	{
		return base.PjContext.Security.AccessCheckGlobal(PSSecurityGlobalPermission.NewProject);
	}
}
