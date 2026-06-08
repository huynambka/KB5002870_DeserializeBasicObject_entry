using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.MobileControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class MobileUtility
{
	internal const string MyProfilePageFileName = "person.aspx";

	internal const string MySitePageFileName = "mblwp.aspx";

	internal const string ListsFileName = "mbllists.aspx";

	internal const string SearchPageFileName = "mobilesearch.aspx";

	internal const string ViewModeUrlKey = "ViewMode";

	internal const string UrlIdKey = "Url";

	internal static bool StsCompareStrings(string str1, string str2)
	{
		CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
		return 0 == compareInfo.Compare(str1, str2, CompareOptions.IgnoreCase);
	}

	internal static SPMobilePageViewMode GetViewMode()
	{
		string text = "ViewMode";
		string urlKeyValue = SPMobileUtility.GetUrlKeyValue(HttpContext.Current, text);
		if (!string.IsNullOrEmpty(urlKeyValue))
		{
			if (StsCompareStrings(urlKeyValue, ((object)(SPMobilePageViewMode)1).ToString()))
			{
				return (SPMobilePageViewMode)1;
			}
			if (StsCompareStrings(urlKeyValue, ((object)(SPMobilePageViewMode)2).ToString()))
			{
				return (SPMobilePageViewMode)2;
			}
		}
		return (SPMobilePageViewMode)0;
	}

	internal static string AppendViewModeQueryString(string url, SPMobilePageViewMode pageViewMode)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		string key = "ViewMode";
		string keyValue = ((object)pageViewMode).ToString();
		return AppendQueryString(url, key, keyValue);
	}

	internal static string AppendQueryString(string url, string key, string keyValue)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentException("url");
		}
		if (string.IsNullOrEmpty(keyValue))
		{
			return url;
		}
		string urlAppendSymbol = GetUrlAppendSymbol(url);
		return url + urlAppendSymbol + key + "=" + SPMobileUtility.UrlKeyValueEncode(keyValue);
	}

	internal static string GetUrlAppendSymbol(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return string.Empty;
		}
		string text = "?";
		if (url.IndexOf(text, StringComparison.Ordinal) != -1)
		{
			text = "&";
		}
		return text;
	}

	internal static string GetMobileContentPageUrl(UserProfile profile)
	{
		if (profile == null)
		{
			throw new ArgumentNullException("profile");
		}
		string text = profile.MakePersonalSiteUrl();
		if (text != null)
		{
			string text2 = (string)profile["AccountName"].Value;
			UserProfile userProfile = MySiteUserControlHelpers.GetUserProfile();
			string value = (string)userProfile["AccountName"].Value;
			string text3 = (text2.Equals(value, StringComparison.OrdinalIgnoreCase) ? "mblwp.aspx" : "mbllists.aspx");
			string text4 = UrlUtility.EnsureTrailingSlash(text) + SPMobileUtility.GetAppRootDirName() + text3;
			return SPHttpUtility.UrlPathEncode(text4, true, true);
		}
		return string.Empty;
	}

	internal static string GetMobileProfilePageUrl(string accountname)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
		string mySitePortalUrl = proxy.GetMySitePortalUrl(ServerApplication.CurrentUrlZone, SPServiceContext.Current);
		if (string.IsNullOrEmpty(accountname))
		{
			UserProfile userProfile = MySiteUserControlHelpers.GetUserProfile();
			accountname = (string)userProfile["AccountName"].Value;
		}
		string url = UrlUtility.EnsureTrailingSlash(mySitePortalUrl) + SPMobileUtility.GetAppRootDirName() + "person.aspx";
		url = AppendQueryString(url, "AccountName", accountname);
		return SPHttpUtility.UrlPathEncode(url, true, true);
	}

	internal static bool WebAccountIsMyAccount(SPWeb web, Page page)
	{
		string ownerAccountName = GetOwnerAccountName(web, page);
		UserProfile userProfile = MySiteUserControlHelpers.GetUserProfile();
		if (userProfile != null)
		{
			return ownerAccountName.Equals((string)userProfile["AccountName"].Value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool RequestPageIsListsPage()
	{
		string[] segments = SPAlternateUrl.ContextUri.Segments;
		string value = segments[checked(segments.Length - 1)];
		return "mbllists.aspx".Equals(value, StringComparison.OrdinalIgnoreCase);
	}

	internal static string GetOwnerAccountName(SPWeb web, Page page)
	{
		string text = (string)page.Items["AccountName"];
		if (text == null)
		{
			text = PersonalSpaceRedirect.GetOwnerAccountName(web);
			page.Items.Add("AccountName", text);
		}
		return text;
	}

	internal static string RemoveNewlines(string source)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(source))
		{
			result = Regex.Replace(source, "[\r\n]{1,}", string.Empty);
		}
		return result;
	}
}
