using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Web;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class MySiteUserControlHelpers
{
	private const string RedirectedToOneDriveLicenseAssignement = "RedirectedToOneDriveLicenseAssignment";

	internal static UserProfile GetUserProfile()
	{
		if (SPServiceContext.Current == (SPServiceContext)null || !UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
		{
			return null;
		}
		UserProfile result = null;
		try
		{
			result = ProfileLoader.GetProfileLoader().GetUserProfile();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(930642542u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Error while trying to load UserProfile for My Site link: {0}.", ex);
		}
		return result;
	}

	internal static string GetPersonaJSON(UserProfile user, string fieldName, ProfilePropertyImage.ProfileImageSize imageSize = ProfilePropertyImage.ProfileImageSize.Small)
	{
		string result = string.Empty;
		if (user != null)
		{
			string text = (string)user["PictureURL"].Value;
			if (!string.IsNullOrWhiteSpace(text))
			{
				switch (imageSize)
				{
				case ProfilePropertyImage.ProfileImageSize.Small:
					text = UserProfileGlobal.GetSmallThumbnailUrl(text);
					break;
				case ProfilePropertyImage.ProfileImageSize.Medium:
					text = UserProfileGlobal.GetMediumThumbnailUrl(text);
					break;
				case ProfilePropertyImage.ProfileImageSize.Large:
					text = UserProfileGlobal.GetLargeThumbnailUrl(text);
					break;
				}
			}
			result = "{\r\n                                    '" + fieldName + "': [\r\n                                    {\r\n                                        'AccountName': '" + WCUtil.EcmaText(GetPropertyValue(user, "AccountName")) + "',\r\n                                        'title': '" + WCUtil.EcmaText(user.DisplayName) + "',\r\n                                        'email': '" + WCUtil.EcmaText(GetPropertyValue(user, "WorkEmail")) + "',\r\n                                        'picture': '" + WCUtil.EcmaText(text) + "',\r\n                                        'sip': '" + WCUtil.EcmaText(GetPropertyValue(user, "SPS-SipAddress")) + "',\r\n                                        'jobTitle': '" + WCUtil.EcmaText(GetPropertyValue(user, "Title")) + "',\r\n                                        'department': '" + WCUtil.EcmaText(GetPropertyValue(user, "Department")) + "',\r\n                                    }]}";
		}
		return result;
	}

	internal static string GetPropertyValue(UserProfile user, string propertyName)
	{
		string text = string.Empty;
		if (user != null)
		{
			ProfileValueCollectionBase profileValueCollection = user.GetProfileValueCollection(propertyName);
			if (profileValueCollection != null)
			{
				text = user[propertyName].Value as string;
				if (string.IsNullOrWhiteSpace(text))
				{
					text = string.Empty;
				}
			}
		}
		return text;
	}

	internal static bool IsPersonPage(UserProfile user, Uri uri, string personPage)
	{
		bool result = false;
		if (user != null)
		{
			Uri baseUri = new Uri(user.UserProfileManager.MySiteHostUrl);
			Uri uri2 = new Uri(baseUri, personPage);
			result = uri != null && uri2 != null && Uri.Compare(uri, uri2, UriComponents.HostAndPort | UriComponents.Path, UriFormat.UriEscaped, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return result;
	}

	internal static string GetPersonalPageUrl(UserProfile user)
	{
		string result = string.Empty;
		if (user != null)
		{
			SPSite personalSite = user.PersonalSite;
			try
			{
				result = ((personalSite == null) ? UserProfileGlobal.GetBaseMySiteUrl(user) : personalSite.Url);
			}
			finally
			{
				((IDisposable)personalSite)?.Dispose();
			}
		}
		return result;
	}

	internal static void LogMUIUserExperienceInMySites()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		SPSite val = ((SPContext.Current != null) ? SPContext.Current.Site : null);
		if (val == null || val.RootWeb == null)
		{
			return;
		}
		int webTemplateId = val.RootWeb.WebTemplateId;
		if (webTemplateId != 54 && webTemplateId != 21)
		{
			return;
		}
		bool flag = webTemplateId == 54;
		List<int> list = new List<int>();
		try
		{
			SPUser currentUser = val.RootWeb.CurrentUser;
			foreach (SPLanguage item in (SPBaseCollection)currentUser.LanguageSettings.PreferredDisplayLanguages)
			{
				SPLanguage val2 = item;
				list.Add(val2.LCID);
			}
		}
		catch
		{
			list.Clear();
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("MUIEnabled", val.RootWeb.IsMultilingual);
		dictionary.Add("DefaultLcid", val.RootWeb.Language);
		dictionary.Add("UserLcid", CultureInfo.CurrentUICulture.LCID);
		dictionary.Add("UserPreferredLcids", list);
		string text = (flag ? "MUIWebMySiteHost" : "MUIWebMySitePersonal");
		SPUserEngagement.WriteLog(text, dictionary);
	}

	internal static void RedirectToOneDriveLicenseAssignmentPage()
	{
		HttpCookie httpCookie = new HttpCookie("RedirectedToOneDriveLicenseAssignment");
		httpCookie.Value = "RedirectedToOneDriveLicenseAssignment";
		httpCookie.Expires = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow.AddHours(6.0));
		HttpContext.Current.Response.SetCookie(httpCookie);
		string text = string.Empty;
		string text2 = string.Empty;
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
		{
			text = ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName;
			text2 = SPContext.Current.Web.CurrentUser.Email;
		}
		string text3 = ((SPPersistedObject)SPContext.Current.Site.WebApplication).Properties["Office365PortalUrl"] as string;
		if (!string.IsNullOrWhiteSpace(text3))
		{
			string text4 = SPUrlUtility.CombineUrl(text3, "/OneDrive");
			string text5 = string.Format(CultureInfo.InvariantCulture, SPUrlUtility.CombineUrl(text3, "/Start/Signup?Sku=e6778190-713e-4e4f-9119-8b8238de25df&ru={0}&email={1}"), new object[2] { text4, text2 });
			if (IsLicenseAssignmentPageAvailable(text5))
			{
				ULS.SendTraceTag(6120924u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "RedirectToOneDriveLicenseAssignmentPage: Redirecting the user to license assignment page. User = [{0}].", text);
				SPUtility.Redirect(text5, (SPRedirectFlags)3, HttpContext.Current);
			}
		}
		else
		{
			ULS.SendTraceTag(6636935u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "RedirectToOneDriveLicenseAssignmentPage: Couldn't find portal office URL in web application.");
		}
	}

	private static bool IsLicenseAssignmentPageAvailable(string endpointUrl)
	{
		HttpWebRequest httpWebRequest = null;
		HttpWebResponse httpWebResponse = null;
		bool result = false;
		try
		{
			httpWebRequest = (HttpWebRequest)WebRequest.Create(endpointUrl);
			httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			result = true;
		}
		catch (WebException ex)
		{
			httpWebResponse = ex.Response as HttpWebResponse;
			ULS.SendTraceTag(6120925u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Web Exception when getting the web response. HTTP status code =  {0}. Exception = {1} ", (httpWebResponse != null) ? httpWebResponse.StatusCode.ToString() : string.Empty, ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(6120926u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Exception when getting the web response. Exception = {0} ", ex2);
		}
		return result;
	}

	internal static bool ShouldRedirectToOneDriveLicenseAssignmentPage(HttpContext httpContext, SPContext spContext)
	{
		if (spContext != null && spContext.Web != null && spContext.Web.CurrentUser != null && !spContext.Web.CurrentUser.IsShareByEmailGuestUser && spContext.Site != null && (SPPersistedObject)(object)spContext.Site.WebApplication != (SPPersistedObject)null && !spContext.Site.WebApplication.IsUserLicensedForEntity("CloudStorage") && httpContext != null && httpContext.Request != null)
		{
			return httpContext.Request.Cookies["RedirectedToOneDriveLicenseAssignment"] == null;
		}
		return false;
	}
}
