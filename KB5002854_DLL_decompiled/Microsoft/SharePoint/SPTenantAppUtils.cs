using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class SPTenantAppUtils
{
	private class TenantAppEtagRecord
	{
		public Guid TenantId;

		public DateTime LastChecked;

		public string Etag;
	}

	private static SPVolatileCache<string, TenantAppEtagRecord> _tenantAppEtags;

	private static SPVolatileCache<string, TenantAppEtagRecord> TenantAppEtags
	{
		get
		{
			if (_tenantAppEtags == null)
			{
				_tenantAppEtags = new SPVolatileCache<string, TenantAppEtagRecord>();
			}
			return _tenantAppEtags;
		}
	}

	private static TenantAppEtagRecord GetRecord(Guid tenantId)
	{
		string text = tenantId.ToString("D");
		if (!TenantAppEtags.ContainsKey(text))
		{
			TenantAppEtagRecord tenantAppEtagRecord = new TenantAppEtagRecord();
			tenantAppEtagRecord.TenantId = tenantId;
			tenantAppEtagRecord.LastChecked = DateTime.MinValue;
			tenantAppEtagRecord.Etag = "none";
			TenantAppEtags.FindAndAddValue(text, tenantAppEtagRecord);
		}
		if (!TenantAppEtags.ContainsKey(text))
		{
			ULS.SendTraceTag(1435138u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TenantAppEtag requested but we were unable to create a key in the cache.  Key: {0}", text);
			return null;
		}
		return TenantAppEtags[text];
	}

	private static TenantAppEtagRecord GetEtagRecord(SPWeb web)
	{
		Guid empty = Guid.Empty;
		if (web.Site.SiteSubscription != null)
		{
			empty = web.Site.SiteSubscription.Id.Id;
		}
		else
		{
			ULS.SendTraceTag(1435139u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "TenantAppEtag record requested but there is no sitesubscription or tenantId for site {0} so we will use the WebApp Id for the cache.", web.Site.ID.ToString());
			empty = web.Site.WebApplication.Id;
		}
		return GetRecord(empty);
	}

	internal static void SetTenantAppEtag(SPWeb web, uint hash)
	{
		TenantAppEtagRecord etagRecord = GetEtagRecord(web);
		if (etagRecord != null)
		{
			etagRecord.Etag = hash.ToString(CultureInfo.InvariantCulture);
			etagRecord.LastChecked = DateTime.Now;
		}
	}

	internal static void InvalidateTenantAppEtag(SPWeb web)
	{
		TenantAppEtagRecord etagRecord = GetEtagRecord(web);
		if (etagRecord != null)
		{
			etagRecord.LastChecked = DateTime.MinValue;
		}
	}

	internal static string GetTenantAppEtag(SPWeb web)
	{
		if (!SPAppAdministrationSecurityContext.UserHasTenantAppAccess(web))
		{
			return "none";
		}
		TenantAppEtagRecord etagRecord = GetEtagRecord(web);
		if (etagRecord == null)
		{
			return "none";
		}
		int num = ((SPWebService.ContentService != null) ? SPWebService.ContentService.CorporateCuratedGalleryAppQueryInterval : 1800);
		if (etagRecord.LastChecked.AddSeconds(num) < DateTime.Now)
		{
			RefreshEtag(etagRecord.TenantId, web);
		}
		return etagRecord.Etag;
	}

	private static void RefreshEtag(Guid tenantId, SPWeb web)
	{
		uint hash = 0u;
		TenantAppEtagRecord rec = TenantAppEtags[tenantId.ToString("D")];
		if (rec == null)
		{
			ULS.SendTraceTag(1435140u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Trying to get tenant app etag record for id: {0} in site: {1} failed unexpectedly.  The record should be there but is not.", tenantId.ToString("D"), web.Site.ID.ToString());
		}
		ULS.SendTraceTag(1435141u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Elevating priveledges to calculate tenant app etag for corp gallery site from site: {0}.", web.Site.ID.ToString());
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(web);
			if (settings == null)
			{
				ULS.SendTraceTag(1435142u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "No corporate gallery site found for site {0}.  So, the tenant etag cannot be generated.", web.Site.ID.ToString());
			}
			else
			{
				Guid? guid = null;
				try
				{
					guid = settings.HostSiteId;
				}
				catch (SPException)
				{
					ULS.SendTraceTag(1435143u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The corporate currated gallery is not enabled in this site: {0} in sitecollection: {1} .", web.ID, web.Site.ID);
					rec.LastChecked = DateTime.Now;
					rec.Etag = "none";
					return;
				}
				if (guid.HasValue && !(guid == Guid.Empty))
				{
					try
					{
						using SPSite sPSite = new SPSite(guid.Value);
						SqlSession sqlSession = sPSite.ContentDatabase.SqlSession;
						string connectionString = sqlSession.ConnectionString;
						ULS.SendTraceTag(1435145u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Opening corporate gallery content database with connection string: {0}.", connectionString);
						hash = SprocWrappers.GetTenantAppEtagInfo(sqlSession, sPSite, onlyUIVisibleApps: true);
						sPSite.Close();
						return;
					}
					catch (FileNotFoundException)
					{
						rec.LastChecked = DateTime.Now;
						rec.Etag = "none";
						return;
					}
				}
				ULS.SendTraceTag(1435144u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The corporate currated gallery is not enabled in this site: {0} in sitecollection: {1} .", web.ID, web.Site.ID);
				rec.LastChecked = DateTime.Now;
				rec.Etag = "none";
			}
		});
		ULS.SendTraceTag(1435146u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Returning etag: {0} for tenant or web app {1}.", hash.ToString(CultureInfo.InvariantCulture), tenantId);
		rec.Etag = hash.ToString(CultureInfo.InvariantCulture);
		rec.LastChecked = DateTime.Now;
	}

	internal static string ReplaceAppTokensAndFixLaunchUrl(string url, SPWeb web, SPAppInstance appInstance)
	{
		if (web.IsAppWeb && appInstance != null)
		{
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				using SPSite sPSite = new SPSite(web.Site.ID, web.Site.Zone);
				using SPWeb web2 = sPSite.OpenWeb(web.ParentWebId);
				return ReplaceAppTokensAndFixLaunchUrlCore(url, web2, appInstance);
			}
		}
		return ReplaceAppTokensAndFixLaunchUrlCore(url, web, appInstance);
	}

	private static string ReplaceAppTokensAndFixLaunchUrlCore(string url, SPWeb web, SPAppInstance appInstance)
	{
		bool flag = web.IsAppWeb && appInstance != null;
		string text = (flag ? web.NonHostHeaderUrl : web.Url);
		url = url.Replace("{HostUrl}", SPHttpUtility.UrlKeyValueEncode(text));
		url = url.Replace("{HostTitle}", SPHttpUtility.UrlKeyValueEncode(web.Title));
		string text2 = null;
		text2 = (string.IsNullOrEmpty(web.SiteLogoUrl) ? (text + "/" + SPUtility.GetLayoutsFolder(web) + "/images/siteicon.png") : ((!web.SiteLogoUrl.StartsWith("/", StringComparison.Ordinal)) ? web.SiteLogoUrl : ((!flag) ? (web.Site.ServerUrl + web.SiteLogoUrl) : web.Site.MakeNonAppHostHeaderUrl(web.SiteLogoUrl))));
		url = url.Replace("{HostLogoUrl}", SPHttpUtility.UrlKeyValueEncode(text2));
		url = url.Replace("{Language}", SPHttpUtility.UrlKeyValueEncode(GetLanguageTokenValue()));
		string appWebUrl = null;
		string remoteAppUrl = null;
		if (appInstance != null)
		{
			SPAppRuntimeMetadataCollection.GetUrlTokens(web, appInstance.Id, out appWebUrl, out remoteAppUrl);
		}
		if (appWebUrl != null)
		{
			url = url.Replace("{AppWebUrl}", SPHttpUtility.UrlKeyValueEncode(appWebUrl));
			url = url.Replace("~appWebUrl", appWebUrl);
		}
		if (remoteAppUrl != null)
		{
			url = url.Replace("{RemoteAppUrl}", SPHttpUtility.UrlKeyValueEncode(remoteAppUrl));
			url = url.Replace("~remoteAppUrl", remoteAppUrl);
		}
		if (url.Contains("{StandardTokens}"))
		{
			string text3 = "SPHostUrl=" + SPHttpUtility.UrlKeyValueEncode(text);
			text3 = text3 + "&SPLanguage=" + SPHttpUtility.UrlKeyValueEncode(GetLanguageTokenValue());
			text3 = text3 + "&SPClientTag=" + SPHttpUtility.UrlKeyValueEncode(web.ClientTag);
			text3 = text3 + "&SPProductNumber=" + SPHttpUtility.UrlKeyValueEncode(SPVersion.FullBuildVersion);
			if (appWebUrl != null)
			{
				text3 = text3 + "&SPAppWebUrl=" + SPHttpUtility.UrlKeyValueEncode(appWebUrl);
			}
			url = url.Replace("{StandardTokens}", text3);
		}
		if (appWebUrl != null && url.StartsWith(appWebUrl, StringComparison.OrdinalIgnoreCase) && ShouldUseAuthenticateAspx(web))
		{
			url = CreateAuthenticateAppWebUrl(url, appWebUrl, web);
		}
		return url;
	}

	internal static string GetLanguageTokenValue()
	{
		return Thread.CurrentThread.CurrentUICulture.Name;
	}

	internal static string ResolveAppLaunchUrl(string launchUrl, string remoteAppUrl, string appWebUrl)
	{
		return SPAppUtils.ResolveAppLaunchUrl(launchUrl, remoteAppUrl, appWebUrl);
	}

	internal static bool ShouldUseAuthenticateAspx(SPWeb web)
	{
		if (SPUtilityInternal.IsUserAuthenticated && web.Site.IISAllowsAnonymous)
		{
			return web.AnonymousState != SPWeb.WebAnonymousState.Disabled;
		}
		return false;
	}

	internal static string CreateAuthenticateAppWebUrl(string launchUrl, string appWebUrl, SPWeb web)
	{
		StringBuilder stringBuilder = new StringBuilder(appWebUrl);
		stringBuilder.Append("/");
		stringBuilder.Append(SPUtility.GetLayoutsFolder(web.Site.CompatibilityLevel));
		stringBuilder.Append("/authenticate.aspx?Source=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(launchUrl));
		return stringBuilder.ToString();
	}

	internal static void EnsureAppTokenRequestAllowed(SPWeb web, string appPrincipalId)
	{
		bool flag = MatchesExecutingAppPrincipal(appPrincipalId);
		if (!web.IsAppWeb && SPAppRequestContext.Current != null && !flag)
		{
			ULS.SendTraceTag(2146759u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "App with appPrincipalId: {0} tried to access appredirect.aspx or appinfo.aspx in site: {1} with client_id: {2}.  This is not allowed.", (SPAppRequestContext.Current == null) ? "noapp" : SPAppRequestContext.Current.AppIdentifier, web.ID.ToString(), appPrincipalId);
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
	}

	internal static bool MatchesExecutingAppPrincipal(string appPrincipalId)
	{
		if (appPrincipalId == null)
		{
			return false;
		}
		string b = SPAppPrincipalInfo.NormalizeAppIdentifier(SPServiceContext.Current, appPrincipalId);
		if (SPAppRequestContext.Current != null && string.Equals(SPAppRequestContext.Current.AppIdentifier, b))
		{
			return true;
		}
		return false;
	}

	internal static bool IsAppLaunchUrlPrefixValid(string url)
	{
		if (!url.StartsWith("http:", StringComparison.OrdinalIgnoreCase) && !url.StartsWith("https:", StringComparison.OrdinalIgnoreCase) && !url.StartsWith("~appWebUrl", StringComparison.Ordinal))
		{
			return url.StartsWith("~remoteAppUrl", StringComparison.Ordinal);
		}
		return true;
	}

	internal static string GetFullAppVersion(uint majorVersion, uint minorVersion, uint buildVersion, uint revisionVersion)
	{
		return majorVersion.ToString(CultureInfo.InvariantCulture) + "." + minorVersion.ToString(CultureInfo.InvariantCulture) + "." + buildVersion.ToString(CultureInfo.InvariantCulture) + "." + revisionVersion.ToString(CultureInfo.InvariantCulture);
	}

	internal static string GetAppLaunchHref(SPAppInstance instance, SPWeb web)
	{
		return SPAppUtils.GetTarget(instance, web);
	}

	internal static string GetAppRedirect(SPWeb web, string appPrincipalId, string launchUrl, bool isTenantScopedApp)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPHttpUtility.HtmlEncode(SPUtility.GetWebLayoutsFolder(web)));
		stringBuilder.Append("appredirect.aspx?client_id=");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(SPHttpUtility.UrlKeyValueEncode(appPrincipalId)));
		stringBuilder.Append("&redirect_uri=");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(SPHttpUtility.UrlKeyValueEncode(launchUrl)));
		if (isTenantScopedApp)
		{
			stringBuilder.Append("&tsapp=1");
		}
		return stringBuilder.ToString();
	}

	internal static void LogAppInstanceInfo(SPAppInstance instance, ULSTraceLevel traceLevel)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_AppManagement, traceLevel))
		{
			ULSCat msoulscat_WSS_AppManagement = ULSCat.msoulscat_WSS_AppManagement;
			object[] array = new object[26]
			{
				(instance.Title == null) ? "null" : instance.Title,
				instance.Id,
				(instance.LaunchUrl == null) ? "null" : instance.LaunchUrl.ToString(),
				instance.SiteId,
				instance.WebId,
				instance.Status,
				(instance.RemoteAppUrl == null) ? "null" : instance.RemoteAppUrl.ToString(),
				(instance.AppWebRelativeUrl == null) ? "null" : instance.AppWebRelativeUrl.ToString(),
				(instance.AppWebFullUrl == null) ? "null" : instance.AppWebFullUrl.ToString(),
				instance.InError,
				(instance.AppPrincipalId == null) ? "null" : instance.AppPrincipalId,
				instance.UtcCreationTime,
				instance.LastJobOperation,
				instance.WasLastJobCancelled,
				(instance.IconUrlRelative == null) ? "null" : instance.IconUrlRelative.ToString(),
				instance.CreatorId,
				(instance.App.GetFingerprint() == null) ? "null" : BitConverter.ToString(instance.App.GetFingerprint()),
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null
			};
			_ = instance.App.ProductId;
			array[17] = instance.App.ProductId.ToString();
			array[18] = ((instance.App.Version == null) ? "null" : instance.App.Version.ToString());
			array[19] = ((instance.App.AssetId == null) ? "null" : instance.App.AssetId.ToString());
			array[20] = ((instance.App.ContentMarket == null) ? "null" : instance.App.ContentMarket);
			array[21] = instance.App.IsUpdateAvailable;
			array[22] = instance.App.SourceState;
			array[23] = instance.App.IsDownloadInvalidated;
			array[24] = instance.App.SourceInfoId;
			array[25] = ((instance.App.IconFallbackUrlAbsolute == null) ? "null" : instance.App.IconFallbackUrlAbsolute);
			ULS.SendTraceTag(2172428u, msoulscat_WSS_AppManagement, traceLevel, "AppInstanceInfo: \nTitle: {0}\nId: {1}\nLaunchUrl: {2}\nSiteId: {3}\nWebId: {4}\nStatus: {5}\nRemoteAppUrl: {6}\nAppWebUrl: {7}\nAppWebFullUrl: {8}\nInError: {9}\nAppPrincipalId: {10}\nCreationTimeUtc: {11}\nLastJobOperation: {12}\nWasLastJobCancelled: {13}\nIconUrlRelative: {14}\nCreatorId: {15}\nFingerPrint: {16}\nProductId: {17}\nVersion: {18}\nAssetId: {19}\nContentMarket: {20}\nIsUpdateAvailable: {21}\nSourceState: {22}\nIsDownloadInvalidated: {23}\nSourceInfoId: {24}\nIconFallbackUrlAbsolute: {25}", array);
		}
	}
}
