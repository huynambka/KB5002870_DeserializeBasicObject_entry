using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint;

internal static class SPServerToAppServerAccessTokenManager
{
	private const string DefaultCacheName = "ServerToAppServerAccessTokenCache";

	private const string KeyExp = "exp";

	private const double CacheExpirationFactor = 0.75;

	private const string KeyPrefixInHttpContext = "_spAccessToken_";

	private static SPServerToAppServerAccessTokenCache s_cache;

	private static readonly SPReaderWriterLock s_lock = new SPReaderWriterLock("ServerToAppServerAccessTokenCache", LockRecursionPolicy.SupportsRecursion, 5000);

	private static bool? s_appDeploymentCheckAppPrincipalAccessToken;

	private static bool? s_useDistributedCache;

	private static SPServerToAppServerAccessTokenCache Cache
	{
		get
		{
			if (s_cache == null)
			{
				using (s_lock.AcquireWriterLock())
				{
					if (s_cache == null)
					{
						s_cache = new SPServerToAppServerAccessTokenCache("ServerToAppServerAccessTokenCache");
					}
				}
			}
			return s_cache;
		}
	}

	internal static bool ShouldAppDeploymentCheckAppPrincipalAccessToken
	{
		get
		{
			bool? flag = s_appDeploymentCheckAppPrincipalAccessToken;
			if (!flag.HasValue)
			{
				flag = (s_appDeploymentCheckAppPrincipalAccessToken = GetSettingsFromRegistry("AppDeploymentCheckAppPrincipalAccessToken"));
			}
			return flag.Value;
		}
	}

	private static bool UseDistributedCache
	{
		get
		{
			bool? flag = s_useDistributedCache;
			if (!flag.HasValue)
			{
				flag = (s_useDistributedCache = SPDistributedCacheClusterConfigHelper.ShouldUseDistributedCache() && GetUseDistributedCacheSettingsFromRegistry());
			}
			return flag.Value;
		}
	}

	private static bool GetUseDistributedCacheSettingsFromRegistry()
	{
		return GetSettingsFromRegistry("ServerToAppServerTokenCache");
	}

	private static bool GetSettingsFromRegistry(string registryValueName)
	{
		bool result = true;
		using (SecurityContext.RevertToSelf())
		{
			using RegistryKey registryKey = Registry.LocalMachine;
			using RegistryKey registryKey2 = registryKey.OpenSubKey("Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS");
			if (registryKey2 != null)
			{
				object value = registryKey2.GetValue(registryValueName);
				if (value == null || !(value is int num))
				{
					ULS.SendTraceTag(1706189u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "There is no {0} registry settings", registryValueName);
				}
				else
				{
					ULS.SendTraceTag(1706190u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "{0}={1}", registryValueName, num);
					result = num == 1;
				}
			}
		}
		return result;
	}

	public static string GetAccessToken(SPServiceContext serviceContext, string appId, Uri appEndpointUrl, SPApplicationContextAccessTokenType tokenType)
	{
		return GetAccessTokenFromThreadIdentityOrUserToken(serviceContext, appId, appEndpointUrl, tokenType, null, useThreadIdentity: true, null);
	}

	public static string GetAccessToken(SPServiceContext serviceContext, string appId, Uri appEndpointUrl, SPApplicationContextAccessTokenType tokenType, SPUserToken userToken)
	{
		if (userToken == null)
		{
			throw new ArgumentNullException("userToken");
		}
		return GetAccessTokenFromThreadIdentityOrUserToken(serviceContext, appId, appEndpointUrl, tokenType, null, useThreadIdentity: false, userToken);
	}

	internal static string GetAccessToken(SPServiceContext serviceContext, string appId, Uri appEndpointUrl, SPApplicationContextAccessTokenType tokenType, SPAppPrincipalInfo appPrincipal)
	{
		return GetAccessTokenFromThreadIdentityOrUserToken(serviceContext, appId, appEndpointUrl, tokenType, appPrincipal, useThreadIdentity: true, null);
	}

	private static string GetAccessTokenFromThreadIdentityOrUserToken(SPServiceContext serviceContext, string appId, Uri appEndpointUrl, SPApplicationContextAccessTokenType tokenType, SPAppPrincipalInfo appPrincipal, bool useThreadIdentity, SPUserToken userToken)
	{
		if (appPrincipal != null && !string.Equals(appId, appPrincipal.Name, StringComparison.Ordinal))
		{
			throw new ArgumentException("appId does not match appPrincipal.Name");
		}
		if (serviceContext == null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (string.IsNullOrWhiteSpace(appId))
		{
			throw new ArgumentNullException("appId");
		}
		if (appEndpointUrl == null)
		{
			throw new ArgumentNullException("appEndpointUrl");
		}
		if (!appEndpointUrl.IsAbsoluteUri)
		{
			ULS.SendTraceTag(1946369u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "The app id appEndpointUrl is not absolute URL.");
			throw SPUtility.GetStandardArgumentException("appEndpointUrl");
		}
		appId = SPAppPrincipalInfo.NormalizeAppIdentifier(serviceContext, appId);
		if (SPAppPrincipalInfo.IsInternalAppPrincipal(appId))
		{
			ULS.SendTraceTag(1579221u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.VerboseEx, "The app id {0} is internal app principal. Return empty access token.", appId);
			return string.Empty;
		}
		if (useThreadIdentity)
		{
			if (!SPUtilityInternal.IsUserAuthenticated)
			{
				ULS.SendTraceTag(1855881u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.VerboseEx, "The user is not authenticated. Return empty access token.");
				return string.Empty;
			}
		}
		else
		{
			if (userToken == null)
			{
				ULS.SendTraceTag(2418646u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "userToken is null");
				throw new ArgumentNullException("userToken");
			}
			if (userToken.IsAnonymous)
			{
				ULS.SendTraceTag(2418647u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The userToken.IsAnonymous is true. Return empty access token.");
				return string.Empty;
			}
		}
		return GetAccessTokenPrivate(serviceContext, appId, appEndpointUrl, appPrincipal, tokenType, useThreadIdentity, userToken);
	}

	private static string GetAccessTokenPrivate(SPServiceContext serviceContext, string appId, Uri appEndpointUrl, SPAppPrincipalInfo appPrincipal, SPApplicationContextAccessTokenType tokenType, bool useThreadIdentity, SPUserToken userToken)
	{
		string internalCacheKey = GetInternalCacheKey(serviceContext, appId, appEndpointUrl, tokenType, useThreadIdentity, userToken);
		SPServerToAppServerAccessTokenCacheEntry sPServerToAppServerAccessTokenCacheEntry = null;
		if (UseDistributedCache)
		{
			try
			{
				using (new SPSimpleUsageMonitoredScope("Auth.SPServerToAppServerAccessTokenManager.GetTokenFromVelocity"))
				{
					sPServerToAppServerAccessTokenCacheEntry = Cache.GetObject<SPServerToAppServerAccessTokenCacheEntry>(internalCacheKey);
				}
			}
			catch (SPDistributedCacheException ex)
			{
				ULS.SendTraceTag(874058u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Unexpected Error in getting {0} - Exception {1}.", internalCacheKey, ex.ToString());
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(874059u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Unexpected Error in getting {0} - Exception {1}.", internalCacheKey, ex2.ToString());
				if (SPUtility.FIsFatalException(ex2))
				{
					throw;
				}
			}
		}
		else if (HttpContext.Current != null)
		{
			sPServerToAppServerAccessTokenCacheEntry = HttpContext.Current.Items["_spAccessToken_" + internalCacheKey] as SPServerToAppServerAccessTokenCacheEntry;
		}
		if (sPServerToAppServerAccessTokenCacheEntry != null && sPServerToAppServerAccessTokenCacheEntry.ExpirationDateTime > DateTime.UtcNow)
		{
			ULS.SendTraceTag(2128029u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Return IFrameToken which is retrieved with correlation id {0}. TokenValue={1}", sPServerToAppServerAccessTokenCacheEntry.CorrelationId, sPServerToAppServerAccessTokenCacheEntry.Token);
			return sPServerToAppServerAccessTokenCacheEntry.Token;
		}
		if (appPrincipal == null)
		{
			AppRegistration appRegistration = new AppRegistration(serviceContext);
			appPrincipal = appRegistration.GetAppInfo(appId);
		}
		if (appPrincipal.EndpointAuthorities.Count == 0)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppHasNoRealm", appId));
		}
		if (!appPrincipal.DoesEndpointMatchAuthority(appEndpointUrl))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppEndpointDoesNotMatchRealm", appEndpointUrl.ToString(), appPrincipal.GetCommaSeparatedEndpointAuthorities()));
		}
		string text = appId;
		if (SPClaimEncodingManager.IsEncodedClaim(text))
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(text);
			Microsoft.SharePoint.Authentication.SPApplicationPrincipalName sPApplicationPrincipalName = Microsoft.SharePoint.Authentication.SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, sPClaim.Value);
			text = sPApplicationPrincipalName.ApplicationIdentifier;
		}
		string accessTokenValue;
		try
		{
			using (new SPSimpleUsageMonitoredScope("Auth.SPServerToAppServerAccessTokenManager.GetContextToken"))
			{
				using (new SPServiceContextScope(serviceContext))
				{
					SPIdentityContext userIdentityContext = ((!useThreadIdentity) ? SPIdentityContext.Create(userToken) : SPIdentityContext.Current);
					SPApplicationContextAccessToken sPApplicationContextAccessToken = SPSecurityContext.SecurityTokenForApplicationContext(userIdentityContext, text, appEndpointUrl, tokenType, SPApplicationDelegationConsentType.User);
					accessTokenValue = sPApplicationContextAccessToken.AccessTokenValue;
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(874060u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "Error when get token for app {0}, exception: {1}", appId, ex3.ToString());
			throw;
		}
		DateTime cacheExiprationDateTime;
		TimeSpan cacheExpiration = GetCacheExpiration(accessTokenValue, out cacheExiprationDateTime);
		SPServerToAppServerAccessTokenCacheEntry sPServerToAppServerAccessTokenCacheEntry2 = new SPServerToAppServerAccessTokenCacheEntry();
		sPServerToAppServerAccessTokenCacheEntry2.Token = accessTokenValue;
		sPServerToAppServerAccessTokenCacheEntry2.ExpirationDateTime = cacheExiprationDateTime;
		sPServerToAppServerAccessTokenCacheEntry2.CorrelationId = ULS.CorrelationGetVisibleID().ToString();
		sPServerToAppServerAccessTokenCacheEntry = sPServerToAppServerAccessTokenCacheEntry2;
		if (UseDistributedCache)
		{
			try
			{
				using (new SPSimpleUsageMonitoredScope("Auth.SPServerToAppServerAccessTokenManager.PutTokenInVelocity"))
				{
					Cache.Put(internalCacheKey, sPServerToAppServerAccessTokenCacheEntry, cacheExpiration);
				}
			}
			catch (SPDistributedCacheException ex4)
			{
				ULS.SendTraceTag(874061u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Unexpected Error in putting {0} - Exception {1}.", internalCacheKey, ex4.ToString());
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(874062u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Unexpected Error in putting {0} - Exception {1}.", internalCacheKey, ex5.ToString());
				if (SPUtility.FIsFatalException(ex5))
				{
					throw;
				}
			}
		}
		else if (HttpContext.Current != null)
		{
			HttpContext.Current.Items["_spAccessToken_" + internalCacheKey] = sPServerToAppServerAccessTokenCacheEntry;
		}
		ULS.SendTraceTag(2128030u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Return IFrameToken which is retrieved with correlation id {0}. TokenValue={1}", sPServerToAppServerAccessTokenCacheEntry.CorrelationId, sPServerToAppServerAccessTokenCacheEntry.Token);
		return sPServerToAppServerAccessTokenCacheEntry.Token;
	}

	private static string GetInternalCacheKey(SPServiceContext serviceContext, string appId, Uri appEndpointUrl, SPApplicationContextAccessTokenType tokenType, bool useThreadIdentity, SPUserToken userToken)
	{
		string text = SPAppPrincipalInfo.NormalizeAppIdentifier(serviceContext, appId);
		text = text + "-" + SPUtility.GetShortGuid(serviceContext.SiteSubscriptionId.Id);
		if (useThreadIdentity)
		{
			IClaimsIdentity claimsIdentityFromContext = SPSecurityContext.GetClaimsIdentityFromContext();
			if (claimsIdentityFromContext == null)
			{
				ULS.SendTraceTag(1053122u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "There is no claims identity. The web application may not configured to use claims authentication.");
				string strMessage = SPResource.GetString("NoClaimsIdentity");
				throw new SPException(strMessage);
			}
			text = text + "-" + ((IIdentity)claimsIdentityFromContext).Name;
		}
		else
		{
			if (userToken == null)
			{
				ULS.SendTraceTag(2418648u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "The userToken is null.");
				throw new ArgumentNullException("userToken");
			}
			string claimsUserLoginName = userToken.GetClaimsUserLoginName();
			ULS.SendTraceTag(2418649u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.VerboseEx, "GetClaimsUserLoginName returns {0}", claimsUserLoginName);
			if (claimsUserLoginName == null)
			{
				ULS.SendTraceTag(2418650u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "There is no claims user login name in the usertoken.");
				throw new InvalidOperationException();
			}
			string accountName = SPUtility.GetAccountName(claimsUserLoginName);
			text = text + "-" + accountName;
		}
		text = text + "-" + appEndpointUrl.Authority;
		return text + "-" + tokenType;
	}

	private static DateTime GetTokenExpirationDateTime(string token)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		string[] array = token.Split('.');
		if (array.Length != 3)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidAccessToken"));
		}
		string s = SPHttpUtility.Base64UrlDecode(array[1]);
		using TextReader textReader = new StringReader(s);
		JsonReader val = new JsonReader(textReader, (ClientRuntimeContext)null);
		try
		{
			Dictionary<string, object> dictionary = val.ReadDictionary();
			if (dictionary == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidAccessToken"));
			}
			if (!dictionary.TryGetValue("exp", out var value) || value == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidAccessToken"));
			}
			long num = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			return JsonWriter.MinDate.AddSeconds(num);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static TimeSpan GetCacheExpiration(string token, out DateTime cacheExiprationDateTime)
	{
		DateTime tokenExpirationDateTime = GetTokenExpirationDateTime(token);
		cacheExiprationDateTime = DateTime.UtcNow;
		TimeSpan timeSpan = tokenExpirationDateTime - cacheExiprationDateTime;
		if (timeSpan < TimeSpan.Zero)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidAccessToken"));
		}
		long value = (long)((double)timeSpan.Ticks * 0.75);
		TimeSpan timeSpan2 = TimeSpan.FromTicks(value);
		cacheExiprationDateTime += timeSpan2;
		return timeSpan2;
	}

	internal static bool IsAccessTokenServiceAvailable(SPServiceContext serviceContext)
	{
		if (serviceContext == null)
		{
			return false;
		}
		if (SPAzureAccessControlServiceApplicationProxy.GetServiceApplicationProxy(serviceContext) == null)
		{
			return false;
		}
		return true;
	}

	internal static string GetAccessTokenForDeploymentTask(Guid siteId, SPUserToken userToken, string appPrincipalId)
	{
		string result = null;
		using (SPSite site = new SPSite(siteId))
		{
			SPServiceContext context = SPServiceContext.GetContext(site);
			AppRegistration appRegistration = new AppRegistration(context);
			SPAppPrincipalInfo appInfo = appRegistration.GetAppInfo(appPrincipalId);
			Uri uri = null;
			if (appInfo.EndpointAuthorities.Count > 0)
			{
				uri = new Uri("https://" + appInfo.EndpointAuthorities[0]);
			}
			using (new SPServiceContextScope(context))
			{
				string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(appInfo.Name);
				if (SPSecurity.SPAppAllowRunAsSystemAccountScope.AllowRunAsSystemAccount)
				{
					result = GetSecurityTokenInElevatedMode(clientIdFromAppPrincipalEncodedClaim, uri, SPApplicationContextAccessTokenType.BrowserHostedAppToken);
				}
				else
				{
					SPIdentityContext userIdentityContext = SPIdentityContext.Create(userToken);
					SPApplicationContextAccessToken sPApplicationContextAccessToken = SPSecurityContext.SecurityTokenForApplicationContext(userIdentityContext, clientIdFromAppPrincipalEncodedClaim, uri, SPApplicationContextAccessTokenType.BrowserHostedAppToken, SPApplicationDelegationConsentType.User);
					result = sPApplicationContextAccessToken.AccessTokenValue;
				}
			}
		}
		return result;
	}

	internal static string GetSecurityTokenInElevatedMode(string clientId, Uri endpointUri, SPApplicationContextAccessTokenType contextTokenType)
	{
		string accessToken = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			SPIdentityContext current = SPIdentityContext.Current;
			SPApplicationContextAccessToken sPApplicationContextAccessToken = SPSecurityContext.SecurityTokenForApplicationContext(current, clientId, endpointUri, contextTokenType, SPApplicationDelegationConsentType.User);
			accessToken = sPApplicationContextAccessToken.AccessTokenValue;
		});
		return accessToken;
	}
}
