using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class MyProjects : PersonalAdminPage
{
	private const string c_ProjectUrlEnding = "/sites/pwa";

	private const string c_ProjectDefaultPage = "/default.aspx";

	protected void Page_Load(object sender, EventArgs args)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("MyProjects::PageLoad Finding PWA Redirect Url");
		try
		{
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void RedirectToPWASite(string portalUrl)
	{
		string text = SPUtility.ConcatUrls(portalUrl, "/sites/pwa");
		if (SPSite.Exists(new Uri(text), true))
		{
			ULS.SendTraceTag(21321187u, ULSCat.msoulscat_MyProjects, ULSTraceLevel.Verbose, "Found sites/pwa under tenant url: {0}.", portalUrl);
			HttpContext.Current.Response.Redirect(SPUtility.ConcatUrls(text, "/default.aspx"));
		}
		else
		{
			ULS.SendTraceTag(21321216u, ULSCat.msoulscat_MyProjects, ULSTraceLevel.Medium, "Could not find expected default pwa site [Url={0}]", text);
			PWANotFoundRedirectToErrorPage();
		}
	}

	private static void PWANotFoundRedirectToErrorPage()
	{
		SPUtility.RedirectToErrorPage(StringResourceManager.GetString((LocStringId)4293), StringResourceManager.GetString((LocStringId)4294), (string)null, (Uri)null, false, HttpContext.Current);
	}
}
