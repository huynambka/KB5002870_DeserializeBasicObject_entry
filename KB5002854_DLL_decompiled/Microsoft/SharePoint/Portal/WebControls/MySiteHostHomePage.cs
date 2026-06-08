using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class MySiteHostHomePage : WebPartPage
{
	protected Literal txtMySiteHelp;

	protected void Page_Load(object sender, EventArgs args)
	{
		string text = HttpContext.Current.Request.Headers["User-Agent"];
		if (text != null && text.IndexOf("MS Search", StringComparison.OrdinalIgnoreCase) > 0 && text.IndexOf("Robot", StringComparison.OrdinalIgnoreCase) > 0)
		{
			txtMySiteHelp.Visible = false;
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (SiteContext.IsMySiteUrl(contextWeb.Url, new UserProfileManager().MySiteHostUrl))
		{
			RedirectToMySite();
		}
		RedirectToAccessDenied();
	}

	private static void RedirectToMySite()
	{
		ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
		UserProfile userProfile = profileLoader.GetUserProfile();
		SPSite personalSite = userProfile.PersonalSite;
		try
		{
			if (personalSite != null)
			{
				string mappedUrl = ServerApplication.GetMappedUrl(ServerApplication.GetCanonicalUrl(personalSite.Url));
				SPUtility.Redirect(mappedUrl, (SPRedirectFlags)2, HttpContext.Current);
				return;
			}
		}
		finally
		{
			((IDisposable)personalSite)?.Dispose();
		}
		string text = ResourceFilePath.LayoutsPageUrlWithSubWeb("MySite.aspx");
		SPUtility.Redirect(text, (SPRedirectFlags)0, HttpContext.Current);
	}

	private static void RedirectToAccessDenied()
	{
		string text = ResourceFilePath.LayoutsPageUrlWithSubWeb("AccessDenied.aspx");
		SPUtility.Redirect(text, (SPRedirectFlags)0, HttpContext.Current);
	}
}
