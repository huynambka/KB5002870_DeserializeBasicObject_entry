using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalSpacePublicRedirect : WebControl, IDesignTimeHtmlProvider
{
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return DesignTimeHtmlProviderHelper.HtmlToHideControl;
	}

	public PersonalSpacePublicRedirect()
	{
		base.Load += LoadControl;
	}

	private void LoadControl(object sender, EventArgs e)
	{
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			return;
		}
		IPersonalPage personalPage = (IPersonalPage)Page;
		if (personalPage.IsProfileError)
		{
			return;
		}
		UserProfile profile = personalPage.Profile;
		if (profile == null)
		{
			return;
		}
		try
		{
			Uri remotePersonalSiteHostUrl = profile.RemotePersonalSiteHostUrl;
			if (remotePersonalSiteHostUrl != null)
			{
				if (HttpContext.Current.Request.FilePath.EndsWith("/default.aspx", StringComparison.OrdinalIgnoreCase))
				{
					RedirectIfNoLoops(remotePersonalSiteHostUrl.AbsoluteUri, publicPage: true, ignoreHops: false);
					return;
				}
				string strValue = (string)profile["AccountName"].Value;
				string userProfileURL = UserProfileGlobal.GetUserProfileURL(remotePersonalSiteHostUrl.AbsoluteUri, "?accountname=", strValue);
				RedirectIfNoLoops(userProfileURL, publicPage: true, ignoreHops: false);
			}
		}
		catch (RemotePersonalSiteHostException ex)
		{
			ULS.SendTraceTag(8439379u, ULSCat.msoulscat_mypersonalspace_cs, ULSTraceLevel.High, "Error while checking user's My Site location: {0}.", ex);
			ErrorUtility.RedirectToStandardErrorPage(ex.Message);
		}
		catch (PersonalSiteProvisionBlockedException ex2)
		{
			ULS.SendTraceTag(20744291u, ULSCat.msoulscat_mypersonalspace_cs, ULSTraceLevel.High, "Error while provisioning user's My Site: {0}.", ex2);
			ErrorUtility.RedirectToStandardErrorPage(ex2.Message);
		}
	}

	internal static void RedirectIfNoLoops(string remoteUrl, bool publicPage, bool ignoreHops)
	{
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "PortalUrl");
		if (!ignoreHops && !string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(926508907u, ULSCat.msoulscat_SPS_People, ULSTraceLevel.Medium, "My Site: PersonalSpacePublicRedirect: User was redirected to here from '{0}', but should have gone to '{1}'.", value, remoteUrl);
			return;
		}
		value = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Path);
		if (remoteUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			remoteUrl += "default.aspx";
		}
		remoteUrl += ((remoteUrl.IndexOf('?') >= 0) ? "&" : "?");
		remoteUrl += SPHttpUtility.UrlKeyValueEncode("PortalUrl", value);
		remoteUrl = remoteUrl + "&" + SPHttpUtility.UrlKeyValueEncode("Public", publicPage ? "1" : "0");
		SPUtility.Redirect(remoteUrl, (SPRedirectFlags)2, HttpContext.Current);
	}
}
