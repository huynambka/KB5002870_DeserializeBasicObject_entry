using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing;

internal class PictureHttpModule
{
	private const int defaultMaxAgeInHours = 24;

	private const int maximumMaxAgeInSeconds = 31536000;

	private const string SetCookieHeader = "Set-Cookie";

	private const string BackEndCookieName = "X-BackEndCookie";

	private const string BackEndCookieValue = "X-BackEndCookieValue";

	private const string BackEndCookieDomain = "X-BackEndCookieDomain";

	private const string BackEndCookiePath = "X-BackEndCookiePath";

	private const string BackEndCookieExpires = "X-BackEndCookieExpires";

	private const string BackEndCookieSecure = "X-BackEndCookieSecure";

	private const string BackEndCookieHttpOnly = "X-BackEndCookieHttpOnly";

	private string mySiteHostUrl;

	private string path;

	private string email;

	private SPWeb web;

	private SPFile file;

	private HttpContext httpContext;

	private string userName;

	internal static DateTime expiredDate = new DateTime(2000, 1, 1, 0, 0, 0);

	internal static DateTime spPicDate = new DateTime(1999, 1, 1, 0, 0, 0);

	private static DateTime onDiskDefaultPictureLastTimeModified = expiredDate;

	private static bool onDiskDefaultPictureLastTimeModifiedSet = false;

	private static string saveAsExtension = ".jpg";

	internal static string ImagesFolderPath => SPUtility.GetVersionedGenericSetupPath("template\\images", SPUtility.ContextCompatibilityLevel);

	public PictureHttpModule(object sender)
	{
		HttpApplication httpApplication = (HttpApplication)sender;
		httpContext = httpApplication.Context;
	}

	public PictureHttpModule(HttpContext context)
	{
		httpContext = context;
	}

	private bool BailOut(out bool needToCleanUpPicturePath)
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		needToCleanUpPicturePath = false;
		if (path == null)
		{
			path = httpContext.Request.FilePath;
		}
		if (path == null)
		{
			ULS.SendTraceTag(22376982u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "BailOut: Unable to set path");
			return true;
		}
		string text = httpContext.Request.HttpMethod.ToUpper(CultureInfo.InvariantCulture);
		if (text != "GET")
		{
			return true;
		}
		if (!path.EndsWith(saveAsExtension, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (CommonUtilities.IsLayoutsUrl(path))
		{
			return true;
		}
		SPWebApplication val = SPWebApplication.Lookup(CommonUtilities.CurrentUri);
		if (IsRequestForPublishedFeedAttachment(val))
		{
			return true;
		}
		string text2 = httpContext.Request.QueryString["t"];
		if (UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos && UserProfileGlobal.IsTimestampQueryParameterRecent(text2))
		{
			ULS.SendTraceTag(2757411u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Requesting user photo with a recent timestamp; will bypass blob cache for this request to ensure freshness");
			BlobCache.SkipRequest = true;
			httpContext.Response.Cache.SetMaxAge(TimeSpan.FromHours(24.0));
		}
		if (!val.UserPhotoImportEnabled)
		{
			return true;
		}
		UserProfileManager userProfileManager = new UserProfileManager(SPServiceContext.Current, IgnoreUserPrivacy: false, backwardCompatible: false);
		mySiteHostUrl = userProfileManager.MySiteHostUrl;
		SPSite val2 = new SPSite(mySiteHostUrl);
		string userPhotosLibraryServerRelativeUrl;
		try
		{
			userPhotosLibraryServerRelativeUrl = GetUserPhotosLibraryServerRelativeUrl(val2);
			if (!path.StartsWith(userPhotosLibraryServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(22376983u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "BailOut: request is not to the mysite host's picture library's photo folder");
				return true;
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		userName = UserProfileGlobal.GetCurrentUserName();
		if (!IsRequestForLoggedInUserPicture(userProfileManager, val))
		{
			if (UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos && !string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(2757440u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Requesting another user's photo with a timestamp; will set max-age to maximum value");
				BlobCache.OverrideMaxAgeInSeconds = 31536000;
			}
			ULS.SendTraceTag(22376984u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "BailOut: requested image will not trigger Exchange sync");
			return true;
		}
		if (web == null)
		{
			web = SPControl.GetContextWeb(httpContext);
		}
		if (web == null)
		{
			ULS.SendTraceTag(22376985u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "BailOut: web could not be resolved");
			return true;
		}
		path = UserProfileGlobal.GetMediumThumbnailUrl(path);
		object obj = null;
		try
		{
			obj = web.GetFileOrFolderObject(path);
		}
		catch (FileNotFoundException)
		{
		}
		file = (SPFile)((obj is SPFile) ? obj : null);
		if (file == null || !file.Exists)
		{
			needToCleanUpPicturePath = true;
			ULS.SendTraceTag(22376986u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "BailOut: file could not be resolved");
			return true;
		}
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			ULS.SendTraceTag(22376987u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "BailOut: CompatibilityLevel < 15");
			return true;
		}
		if (!file.ParentFolder.ParentWeb.IsRootWeb)
		{
			ULS.SendTraceTag(22376988u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "BailOut: !IsRootWeb");
			return true;
		}
		userPhotosLibraryServerRelativeUrl += UserProfileGlobal.GetImportPhotoFolderName(file.ParentFolder.ParentWeb.Locale);
		if (!path.StartsWith(userPhotosLibraryServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(22376989u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "BailOut: Url does not contain folder path");
			return true;
		}
		return false;
	}

	private bool IsPictureCacheRecent()
	{
		object property = file.GetProperty((object)"PictureLastTimeModified");
		if (property != null)
		{
			DateTime dateTime = (DateTime)property;
			DateTime minValue = DateTime.MinValue;
			_ = web.Site.WebApplication.UserPhotoExpiration;
			minValue = dateTime.AddHours(web.Site.WebApplication.UserPhotoExpiration);
			if (DateTime.Compare(minValue, DateTime.UtcNow) > 0)
			{
				return true;
			}
		}
		object property2 = file.GetProperty((object)"PictureLastTimeErrorRecorded");
		if (property2 != null)
		{
			DateTime t = ((DateTime)property2).AddHours(web.Site.WebApplication.UserPhotoErrorExpiration);
			if (DateTime.Compare(t, DateTime.UtcNow) > 0)
			{
				return true;
			}
		}
		if (property == null || (DateTime)property == expiredDate)
		{
			SPUser userFromWeb = GetUserFromWeb(web, userName);
			if (userFromWeb != null && userFromWeb.IsShareByEmailGuestUser)
			{
				ULS.SendTraceTag(2208653u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Skipping Exchange import for share-by-email user for Url - {0}", path);
				return true;
			}
		}
		return false;
	}

	internal static string GetUserPhotosLibraryServerRelativeUrl(SPSite mySiteHost)
	{
		return UrlUtility.EnsureTrailingSlash(SPUrlUtility.CombineUrl(mySiteHost.ServerRelativeUrl, UserProfileGlobal.GetImportPhotoListUrl(ProfileType.User)));
	}

	private bool IsRequestForPublishedFeedAttachment(SPWebApplication webApp)
	{
		string value = ((SPPersistedObject)webApp).Properties["PublishedFeedAttachmentMaxAgeDisabled"] as string;
		bool result = false;
		if (!string.IsNullOrEmpty(value) && bool.TryParse(value, out result) && result)
		{
			return false;
		}
		string text = ((SPPersistedObject)webApp).Properties["PublishedFeedAttachmentMaxAgeInHours"] as string;
		int result2 = 0;
		if (string.IsNullOrEmpty(text) || !int.TryParse(text, out result2))
		{
			result2 = 24;
		}
		string value2 = SPUrlUtility.CombineUrl("/Lists/PublishedFeed", "Attachments");
		bool flag = path.IndexOf(value2, StringComparison.OrdinalIgnoreCase) >= 0;
		if (flag)
		{
			httpContext.Response.Cache.SetMaxAge(TimeSpan.FromHours(result2));
		}
		return flag;
	}

	private bool IsRequestForLoggedInUserPicture(UserProfileManager upm, SPWebApplication webApp)
	{
		string text = UserProfile.GenerateFileName(bCollision: false, userName, null, upm);
		string value = text + "_LThumb" + saveAsExtension;
		string value2 = text + "_MThumb" + saveAsExtension;
		string value3 = text + "_SThumb" + saveAsExtension;
		string value4 = ((SPPersistedObject)webApp).Properties["AllowAllPhotoThumbnailsTriggerExchangeSync"] as string;
		bool result = false;
		if ((!string.IsNullOrEmpty(value4) && bool.TryParse(value4, out result) && result) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AllowAllPhotoThumbnailsTriggerExchangeSync))
		{
			if (!path.EndsWith(value, StringComparison.OrdinalIgnoreCase) && !path.EndsWith(value2, StringComparison.OrdinalIgnoreCase))
			{
				return path.EndsWith(value3, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return path.EndsWith(value, StringComparison.OrdinalIgnoreCase);
	}

	private void AutoDiscoverPhotoUrls(out Uri photosUri, out Uri ecpPhotoUri, out string onlineUser)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PictureHttpModule: AutoDiscoverPhotoUrls", 3000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPExecutionTimeCounter() });
		try
		{
			if (!UserProfileGlobal.IsFlightEnabled(ExpFeatureId.UserPhotoInvalidUserExchangeResponse))
			{
				ExchangeUtility.GetPhotoUrls(web.Site.WebApplication, email, out photosUri, out ecpPhotoUri, out onlineUser, "PhotoImport");
				ULS.SendTraceTag(2393861u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PictureHttpModule: AutoDiscoverPhotoUrls returned the following: ExternalPhotosUrl = {0}, ExternalEcpPhotoUrl = {1}, UserMSOnline = {2}, Execution time = {3}", (photosUri == null) ? string.Empty : photosUri.ToString(), (ecpPhotoUri == null) ? string.Empty : ecpPhotoUri.ToString(), (onlineUser == null) ? string.Empty : onlineUser, GetExecutionTime(val));
				if (photosUri == null || ecpPhotoUri == null)
				{
					ULS.SendTraceTag(2208654u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PhotosUrl or EcpPhotoUrl is null (from AutoDiscover) for Url - {0}", path);
				}
				return;
			}
			string responseError = null;
			ExchangeUtility.GetPhotoUrls(web.Site.WebApplication, email, out photosUri, out ecpPhotoUri, out onlineUser, out responseError, "PhotoImport");
			ULS.SendTraceTag(25823245u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PictureHttpModule: AutoDiscoverPhotoUrls returned the following: ExternalPhotosUrl = {0}, ExternalEcpPhotoUrl = {1}, UserMSOnline = {2}, Execution time = {3}", (photosUri == null) ? string.Empty : photosUri.ToString(), (ecpPhotoUri == null) ? string.Empty : ecpPhotoUri.ToString(), (onlineUser == null) ? string.Empty : onlineUser, GetExecutionTime(val));
			if (photosUri == null || ecpPhotoUri == null)
			{
				if (responseError == "InvalidUser")
				{
					UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
					string text = (string)userProfile["AccountName"].Value;
					SetDefaultPictureForUser(text);
					ULS.SendTraceTag(25823246u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "AutoDiscover returned : [{0}] for account :[{1}] for Url - {2} ", responseError, text, path);
				}
				ULS.SendTraceTag(25823247u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PhotosUrl or EcpPhotoUrl is null (from AutoDiscover) for Url - {0}", path);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static SPUser GetUserFromWeb(SPWeb web, string accountName)
	{
		SPUser val = null;
		try
		{
			return web.AllUsers[accountName];
		}
		catch (Exception)
		{
			return null;
		}
	}

	private HttpWebRequest CreateUserPhotoWebRequest(string photosUrl)
	{
		string requestUriString = string.Format(CultureInfo.InvariantCulture, "{0}/GetUserPhoto?email={1}&size=HR648x648", new object[2]
		{
			photosUrl,
			SPEncode.UrlEncode(email)
		});
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
		httpWebRequest.Credentials = (ICredentials)SPOAuth2BearerCredentials.Create(SPIdentityContext.Current, (string)null, ExchangeUtility.GetRealm(SPServiceContext.Current));
		httpWebRequest.PreAuthenticate = true;
		httpWebRequest.Timeout = 5000;
		httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
		httpWebRequest.Headers["client-request-id"] = ULS.CorrelationGetVisibleID().ToString();
		string value = (string)file.GetProperty((object)"PictureETag");
		httpWebRequest.Headers["If-None-Match"] = value;
		httpWebRequest.Method = "GET";
		httpWebRequest.UserAgent = "PhotoImport";
		if (file.GetProperty((object)"X-BackEndCookieValue") is string value2)
		{
			Cookie cookie = new Cookie("X-BackEndCookie", value2);
			string text = file.GetProperty((object)"X-BackEndCookieDomain") as string;
			if (!string.IsNullOrEmpty(text))
			{
				cookie.Domain = text;
			}
			string value3 = file.GetProperty((object)"X-BackEndCookiePath") as string;
			if (!string.IsNullOrEmpty(value3))
			{
				cookie.Path = value3;
			}
			if (file.GetProperty((object)"X-BackEndCookieExpires") != null)
			{
				cookie.Expires = (DateTime)file.GetProperty((object)"X-BackEndCookieExpires");
			}
			bool result = false;
			if (bool.TryParse(file.GetProperty((object)"X-BackEndCookieSecure") as string, out result))
			{
				cookie.Secure = result;
			}
			bool result2 = false;
			if (bool.TryParse(file.GetProperty((object)"X-BackEndCookieHttpOnly") as string, out result2))
			{
				cookie.HttpOnly = result2;
			}
			if (httpWebRequest.CookieContainer == null)
			{
				httpWebRequest.CookieContainer = new CookieContainer();
			}
			try
			{
				httpWebRequest.CookieContainer.Add(new Uri(photosUrl), cookie);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5768841u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CreateUserPhotoWebRequest: Failed to add the cookie to the request. Path={0} . Error={1}", path, ex.ToString());
			}
		}
		return httpWebRequest;
	}

	private bool EnsurePictureIsFresh(string photosUrl, string ecpPhotoUrl, string onlineUser, bool isCurrentPhotoFromExchange)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected O, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected O, but got Unknown
		CodeToRunElevated val = null;
		bool succeeded = false;
		HttpWebRequest httpWebRequest = CreateUserPhotoWebRequest(photosUrl);
		SPMonitoredScope val2 = new SPMonitoredScope("PictureHttpModule: EnsurePictureIsFresh", 3000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPExecutionTimeCounter() });
		try
		{
			CodeToRunElevated val3 = null;
			HttpCookie exchangeBackendCookie = null;
			try
			{
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				ULS.SendTraceTag(3716673u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "EnsurePictureIsFresh: GetUserPhoto request completed, photo URL = {0}, HTTP status code - {1}, execution time = {2} ", photosUrl, httpWebResponse.StatusCode, GetExecutionTime(val2));
				exchangeBackendCookie = GetExchangeBackendCookie(httpWebResponse);
				if (httpWebResponse.StatusCode == HttpStatusCode.OK)
				{
					Stream strm = httpWebResponse.GetResponseStream();
					string newETag = httpWebResponse.Headers["ETag"];
					SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
					{
						Hashtable properties = new Hashtable
						{
							["PictureETag"] = newETag,
							["DefaultPictureLastTimeModified"] = null,
							["PictureLastTimeModified"] = DateTime.UtcNow,
							["PictureLastTimeErrorRecorded"] = expiredDate
						};
						PeopleManager.SetUsersPicture(strm, userName, properties, allowUnsafeUpdates: true);
					});
					string text = httpWebResponse.Headers["request-id"];
					ULS.SendTraceTag(2192727u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Server returned a 200 and the picture has been updated for Url - {0} with request-id {1}", path, (text == null) ? string.Empty : text);
					succeeded = true;
				}
			}
			catch (WebException ex)
			{
				string text2 = null;
				if (ex.Response is HttpWebResponse httpWebResponse2)
				{
					ULS.SendTraceTag(3716674u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "EnsurePictureIsFresh: Web exception when getting the response, photo URL = {0}, HTTP status code - {1}, execution time = {2}", photosUrl, httpWebResponse2.StatusCode, GetExecutionTime(val2));
					exchangeBackendCookie = GetExchangeBackendCookie(httpWebResponse2);
					if (httpWebResponse2.StatusCode == HttpStatusCode.NotModified)
					{
						if (val == null)
						{
							val = (CodeToRunElevated)delegate
							{
								//IL_0006: Unknown result type (might be due to invalid IL or missing references)
								//IL_000c: Expected O, but got Unknown
								SPSite val4 = new SPSite(mySiteHostUrl);
								try
								{
									SPWeb rootWeb = val4.RootWeb;
									SPFile val5 = rootWeb.GetFile(file.ServerRelativeUrl);
									val5.SetProperty((object)"PictureLastTimeModified", (object)DateTime.UtcNow);
									val5.SetProperty((object)"PictureLastTimeErrorRecorded", (object)expiredDate);
									val5.Web.AllowUnsafeUpdates = true;
									val5.Update();
								}
								finally
								{
									((IDisposable)val4)?.Dispose();
								}
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val);
						ULS.SendTraceTag(2192728u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Server returned a 304 and the picture metadata has been updated for Url - {0}", path);
						succeeded = true;
					}
					else if (httpWebResponse2.StatusCode == HttpStatusCode.NotFound)
					{
						ULS.SendTraceTag(2192729u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Server returned a 404 in EnsurePictureIsFresh for Url - {0}", path);
						if (isCurrentPhotoFromExchange)
						{
							UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
							if (userProfile != null && !IsDefaultPicture())
							{
								string accountName = (string)userProfile["AccountName"].Value;
								Hashtable hashtable = new Hashtable();
								hashtable["PictureLastTimeModified"] = DateTime.UtcNow;
								hashtable["PictureLastTimeErrorRecorded"] = DateTime.UtcNow;
								hashtable["ExternalPhotosUrl"] = photosUrl;
								hashtable["ExternalEcpPhotoUrl"] = ecpPhotoUrl;
								if (onlineUser != null)
								{
									hashtable["UserMSOnline"] = onlineUser;
								}
								SetDefaultPictureForUser(accountName, hashtable);
							}
						}
					}
					string text3 = httpWebResponse2.Headers["request-id"];
					text2 = httpWebResponse2.Headers["ETag"];
					ULS.SendTraceTag(2192730u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Received the request-id / requestid / etag - {0} / {1}", (text3 == null) ? string.Empty : text3, (text2 == null) ? string.Empty : text2);
				}
				else
				{
					ULS.SendTraceTag(3716675u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "EnsurePictureIsFresh: Web exception when getting the response, photo URL = {0}, execution time = {1}", photosUrl, GetExecutionTime(val2));
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2192731u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Application error in EnsurePictureIsFresh for {0}, Error={1}", path, ex2.ToString());
			}
			finally
			{
				if (val3 == null)
				{
					val3 = (CodeToRunElevated)delegate
					{
						//IL_0010: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Expected O, but got Unknown
						SPSite val4 = new SPSite(mySiteHostUrl);
						try
						{
							SPWeb rootWeb = val4.RootWeb;
							CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, delegate
							{
								SPFile val5 = rootWeb.GetFile(file.ServerRelativeUrl);
								bool flag = false;
								if (!succeeded)
								{
									flag = true;
									val5.SetProperty((object)"PictureLastTimeErrorRecorded", (object)DateTime.UtcNow);
								}
								if (flag | UpdateExchangeBackendCookieForPhoto(val5, exchangeBackendCookie))
								{
									val5.Update();
								}
							});
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val3);
				if (!succeeded)
				{
					ULS.SendTraceTag(2192732u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Server returned a 404 or some error happened in EnsurePictureIsFresh for Url - {0}", path);
				}
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return succeeded;
	}

	private static bool UpdateExchangeBackendCookieForPhoto(SPFile pictureFile, HttpCookie exchangeBackendCookie)
	{
		bool result = false;
		if (exchangeBackendCookie == null)
		{
			return false;
		}
		string value = pictureFile.GetProperty((object)"X-BackEndCookieValue") as string;
		DateTime dateTime = expiredDate;
		object property = pictureFile.GetProperty((object)"X-BackEndCookieExpires");
		if (property != null)
		{
			dateTime = (DateTime)property;
		}
		if ((string.IsNullOrEmpty(value) || property == null || dateTime < DateTime.UtcNow) && !string.IsNullOrEmpty(exchangeBackendCookie.Value))
		{
			result = true;
			pictureFile.SetProperty((object)"X-BackEndCookieValue", (object)exchangeBackendCookie.Value);
			pictureFile.SetProperty((object)"X-BackEndCookieDomain", (object)exchangeBackendCookie.Domain);
			pictureFile.SetProperty((object)"X-BackEndCookiePath", (object)exchangeBackendCookie.Path);
			pictureFile.SetProperty((object)"X-BackEndCookieExpires", (object)exchangeBackendCookie.Expires);
			pictureFile.SetProperty((object)"X-BackEndCookieSecure", (object)exchangeBackendCookie.Secure);
			pictureFile.SetProperty((object)"X-BackEndCookieHttpOnly", (object)exchangeBackendCookie.HttpOnly);
		}
		return result;
	}

	private static HttpCookie GetExchangeBackendCookie(HttpWebResponse response)
	{
		HttpCookie httpCookie = null;
		if (response != null && response.Cookies != null && response.Cookies.Count > 0)
		{
			foreach (Cookie cookie in response.Cookies)
			{
				if (cookie != null && "X-BackEndCookie".Equals(cookie.Name, StringComparison.OrdinalIgnoreCase))
				{
					httpCookie = new HttpCookie(cookie.Name, cookie.Value);
					httpCookie.Expires = cookie.Expires;
					httpCookie.Domain = cookie.Domain;
					httpCookie.Path = cookie.Path;
					httpCookie.HttpOnly = cookie.HttpOnly;
					httpCookie.Secure = cookie.Secure;
					return httpCookie;
				}
			}
		}
		string text = (from k in response.Headers.AllKeys
			where k.Equals("Set-Cookie", StringComparison.OrdinalIgnoreCase)
			select response.Headers[k]).First();
		string[] array = text.Split(',');
		foreach (string text2 in array)
		{
			if (!string.IsNullOrWhiteSpace(text2) && text2.StartsWith("X-BackEndCookie", StringComparison.OrdinalIgnoreCase))
			{
				httpCookie = OWAWebService.ParseCookieFromSetCookieHeader(text2, text);
				if (httpCookie != null)
				{
					return httpCookie;
				}
			}
		}
		return httpCookie;
	}

	private static double GetExecutionTime(SPMonitoredScope scope)
	{
		double result = 0.0;
		try
		{
			SPExecutionTimeCounter monitor = scope.GetMonitor<SPExecutionTimeCounter>();
			if (monitor != null)
			{
				result = monitor.ElapsedTime.TotalMilliseconds;
			}
		}
		catch
		{
		}
		return result;
	}

	internal bool IsDefaultPicture()
	{
		object property = file.GetProperty((object)"DefaultPictureLastTimeModified");
		if (property != null && (DateTime)property > expiredDate)
		{
			return true;
		}
		return false;
	}

	internal static string SetDefaultPictureForUser(string accountName)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["PictureLastTimeModified"] = expiredDate;
		hashtable["PictureLastTimeErrorRecorded"] = expiredDate;
		return SetDefaultPictureForUser(accountName, hashtable);
	}

	internal static string SetDefaultPictureForUser(string accountName, Hashtable ht)
	{
		ht["PictureETag"] = null;
		ht["DefaultPictureLastTimeModified"] = onDiskDefaultPictureLastTimeModified;
		return SetDefaultPictureForUser(accountName, ht, expiredDate);
	}

	private static string SetDefaultPictureForUser(string accountName, Hashtable ht, DateTime defaultPictureLastTimeModified)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		string pictureUrl = string.Empty;
		if (onDiskDefaultPictureLastTimeModifiedSet && DateTime.Compare(onDiskDefaultPictureLastTimeModified, defaultPictureLastTimeModified) <= 0)
		{
			return pictureUrl;
		}
		string fileName = Path.Combine(ImagesFolderPath, UserProfileGlobal.PROFILEIMAGE_DEFAULT_MEDIUM);
		string fileName2 = Path.Combine(ImagesFolderPath, UserProfileGlobal.PROFILEIMAGE_DEFAULT_LARGE);
		FileInfo fileInfo = new FileInfo(fileName);
		FileInfo fileInfo2 = new FileInfo(fileName2);
		FileStream defaultPictureStream = fileInfo.OpenRead();
		try
		{
			CodeToRunElevated val = null;
			FileStream defaultLargePictureStream = fileInfo2.OpenRead();
			try
			{
				if (!onDiskDefaultPictureLastTimeModifiedSet)
				{
					onDiskDefaultPictureLastTimeModified = fileInfo.LastWriteTimeUtc;
					onDiskDefaultPictureLastTimeModifiedSet = true;
				}
				if (DateTime.Compare(onDiskDefaultPictureLastTimeModified, defaultPictureLastTimeModified) <= 0)
				{
					return pictureUrl;
				}
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						pictureUrl = PeopleManager.SetUsersPicture(defaultPictureStream, defaultLargePictureStream, accountName, ht, allowUnsafeUpdates: true);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			finally
			{
				if (defaultLargePictureStream != null)
				{
					((IDisposable)defaultLargePictureStream).Dispose();
				}
			}
		}
		finally
		{
			if (defaultPictureStream != null)
			{
				((IDisposable)defaultPictureStream).Dispose();
			}
		}
		return pictureUrl;
	}

	public void ProcessPictureRequest(string picturePath = null, SPWeb pictureWeb = null)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected O, but got Unknown
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("PictureHttpModule: ProcessPictureRequest", 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
			{
				(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
				(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter()
			});
			try
			{
				bool needToCleanUpPicturePath = false;
				if (picturePath != null)
				{
					path = picturePath;
				}
				if (pictureWeb != null)
				{
					web = pictureWeb;
				}
				if (BailOut(out needToCleanUpPicturePath))
				{
					if (needToCleanUpPicturePath && SPUtility.IsCompatibilityLevel15Up)
					{
						UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile(bCreateIfNotExist: false);
						if (userProfile != null && userProfile.PictureImportEnabled)
						{
							string text = userProfile["PictureURL"].Value as string;
							if (!string.IsNullOrWhiteSpace(text) && HttpUtility.UrlDecode(text).IndexOf(path, StringComparison.OrdinalIgnoreCase) >= 0)
							{
								string text2 = userProfile["AccountName"].Value as string;
								SetDefaultPictureForUser(text2);
								ULS.SendTraceTag(5018184u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "ProcessPictureRequest: Picture file doesn't exist. Set new default picture for user {0}.", text2);
							}
						}
					}
					ULS.SendTraceTag(22376990u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ProcessPictureRequest:BailOut");
					return;
				}
				if (IsPictureCacheRecent())
				{
					ULS.SendTraceTag(22376991u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ProcessPictureRequest:PictureCacheIsRecent");
					return;
				}
				email = ExchangeUtility.GetUserEmail();
				if (email == null)
				{
					ULS.SendTraceTag(2192733u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "ProcessPictureRequest: ExchangeUtility.GetUserEmail() is null. FilePath = {0}", path);
					return;
				}
				string text3 = (string)file.GetProperty((object)"ExternalPhotosUrl");
				object property = file.GetProperty((object)"PictureLastTimeModified");
				bool flag = property != null && spPicDate != (DateTime)property;
				if (!string.IsNullOrEmpty(text3))
				{
					string ecpPhotoUrl = (string)file.GetProperty((object)"ExternalEcpPhotoUrl");
					string onlineUser = (string)file.GetProperty((object)"UserMSOnline");
					if (EnsurePictureIsFresh(text3, ecpPhotoUrl, onlineUser, flag))
					{
						ULS.SendTraceTag(3716676u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ProcessPictureRequest, isCurrentPhotoFromExchange = {0}, execution time = {1}", flag, GetExecutionTime(val));
						return;
					}
				}
				AutoDiscoverPhotoUrls(out var photosUri, out var ecpPhotoUri, out var onlineUser2);
				string photosUrl = ((photosUri == null) ? string.Empty : photosUri.ToString());
				string ecpPhotoUrl2 = ((ecpPhotoUri == null) ? string.Empty : ecpPhotoUri.ToString());
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					//IL_0026: Unknown result type (might be due to invalid IL or missing references)
					//IL_002c: Expected O, but got Unknown
					bool flag2 = IsDefaultPicture();
					bool flag3 = !string.IsNullOrEmpty(ecpPhotoUrl2);
					SPSite val2 = new SPSite(mySiteHostUrl);
					try
					{
						SPWeb rootWeb = val2.RootWeb;
						SPFile val3 = rootWeb.GetFile(file.ServerRelativeUrl);
						val3.SetProperty((object)"ExternalPhotosUrl", (object)photosUrl);
						val3.SetProperty((object)"ExternalEcpPhotoUrl", (object)ecpPhotoUrl2);
						if (onlineUser2 != null)
						{
							val3.SetProperty((object)"UserMSOnline", (object)onlineUser2);
						}
						val3.SetProperty((object)"PictureLastTimeErrorRecorded", (object)DateTime.UtcNow);
						val3.Web.AllowUnsafeUpdates = true;
						val3.Update();
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
					if (UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos)
					{
						UserProfile userProfile2 = ProfileLoader.GetProfileLoader().GetUserProfile();
						if (userProfile2 != null)
						{
							bool flag4 = false;
							if (flag2 && !userProfile2.HasPlaceholderPicture)
							{
								userProfile2.HasPlaceholderPicture = true;
								flag4 = true;
							}
							if (flag3 != userProfile2.PictureImportEnabled)
							{
								userProfile2.PictureImportEnabled = flag3;
								flag4 = true;
							}
							if (flag4)
							{
								userProfile2.Commit(allowUnsafeUpdates: true);
							}
						}
					}
				});
				ULS.SendTraceTag(3716677u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ProcessPictureRequest execution time = {0}", GetExecutionTime(val));
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2192734u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Application error in SpecialHandlingForPictureUrls for {0}, Error={1}", path, ex);
		}
	}
}
