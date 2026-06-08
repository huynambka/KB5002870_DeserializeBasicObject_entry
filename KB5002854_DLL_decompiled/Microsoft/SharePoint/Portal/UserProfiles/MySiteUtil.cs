using System;
using System.Globalization;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.UserProfiles;

internal static class MySiteUtil
{
	internal const string GlobalMySiteRedirectUrl = "/MySite.aspx?MySiteRedirect={0}&Source=SP";

	internal static string GetMySiteFollowedSitesUrl(UserProfile profile, SPWeb personalWeb)
	{
		string result = null;
		if (profile != null)
		{
			Uri followedSitesUrl = profile.FollowedContent.GetFollowedSitesUrl(personalWeb);
			if (followedSitesUrl != null)
			{
				result = followedSitesUrl.AbsoluteUri;
			}
		}
		return result;
	}

	internal static string GetGlobalMySiteFollowedSitesUrl(UserProfile profile, SPWeb personalWeb)
	{
		if (profile.IsPersonalSiteHybridRemote && (profile.ProfileManager.UserProfileApplicationProxy.RemotePersonalSitePages & UserProfileApplication.PersonalSitePagesRemoteStatus.SitesPage) == UserProfileApplication.PersonalSitePagesRemoteStatus.SitesPage)
		{
			return GetGlobalMySiteUrlForPage(profile, "AllSites");
		}
		return GetMySiteFollowedSitesUrl(profile, personalWeb);
	}

	internal static string GetGlobalMySiteUrlForPage(UserProfile profile, string pageRedirect)
	{
		return GetGlobalMySiteUrlForPage(profile.HybridRemotePersonalSiteHostUrl.ToString(), pageRedirect);
	}

	internal static string GetGlobalMySiteUrlForPage(string mySiteHostUrl, string pageRedirect)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "/MySite.aspx?MySiteRedirect={0}&Source=SP", new object[1] { pageRedirect });
		return SPUrlUtility.CombineUrl(mySiteHostUrl, SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, text));
	}
}
