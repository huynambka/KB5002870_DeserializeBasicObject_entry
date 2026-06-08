using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint
{
	// Token: 0x02001648 RID: 5704
	internal static class SPServerToAppServerAccessTokenManager
	{
		// Token: 0x170046D2 RID: 18130
		// (get) Token: 0x0600E81A RID: 59418 RVA: 0x005B05DC File Offset: 0x005AE7DC
		private static SPServerToAppServerAccessTokenCache Cache
		{
			get
			{
				if (SPServerToAppServerAccessTokenManager.s_cache == null)
				{
					using (SPServerToAppServerAccessTokenManager.s_lock.AcquireWriterLock())
					{
						if (SPServerToAppServerAccessTokenManager.s_cache == null)
						{
							SPServerToAppServerAccessTokenManager.s_cache = new SPServerToAppServerAccessTokenCache("ServerToAppServerAccessTokenCache");
						}
					}
				}
				return SPServerToAppServerAccessTokenManager.s_cache;
			}
		}

		// Token: 0x170046D3 RID: 18131
		// (get) Token: 0x0600E81B RID: 59419 RVA: 0x005B0634 File Offset: 0x005AE834
		internal static bool ShouldAppDeploymentCheckAppPrincipalAccessToken
		{
			get
			{
				bool? flag = SPServerToAppServerAccessTokenManager.s_appDeploymentCheckAppPrincipalAccessToken;
				if (flag == null)
				{
					flag = new bool?(SPServerToAppServerAccessTokenManager.GetSettingsFromRegistry("AppDeploymentCheckAppPrincipalAccessToken"));
					SPServerToAppServerAccessTokenManager.s_appDeploymentCheckAppPrincipalAccessToken = flag;
				}
				return flag.Value;
			}
		}

		// Token: 0x170046D4 RID: 18132
		// (get) Token: 0x0600E81C RID: 59420 RVA: 0x005B0670 File Offset: 0x005AE870
		private static bool UseDistributedCache
		{
			get
			{
				bool? flag = SPServerToAppServerAccessTokenManager.s_useDistributedCache;
				if (flag == null)
				{
					flag = new bool?(SPDistributedCacheClusterConfigHelper.ShouldUseDistributedCache() && SPServerToAppServerAccessTokenManager.GetUseDistributedCacheSettingsFromRegistry());
					SPServerToAppServerAccessTokenManager.s_useDistributedCache = flag;
				}
				return flag.Value;
			}
		}

		// Token: 0x0600E81D RID: 59421 RVA: 0x005B06AF File Offset: 0x005AE8AF
		private static bool GetUseDistributedCacheSettingsFromRegistry()
		{
			return SPServerToAppServerAccessTokenManager.GetSettingsFromRegistry("ServerToAppServerTokenCache");
		}

		// Token: 0x0600E81E RID: 59422 RVA: 0x005B06BC File Offset: 0x005AE8BC
		private static bool GetSettingsFromRegistry(string registryValueName)
		{
			bool flag = true;
			using (SecurityContext.RevertToSelf())
			{
				using (RegistryKey localMachine = Registry.LocalMachine)
				{
					using (RegistryKey registryKey = localMachine.OpenSubKey("Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS"))
					{
						if (registryKey != null)
						{
							object value = registryKey.GetValue(registryValueName);
							if (value == null || !(value is int))
							{
								ULS.SendTraceTag(1706189U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "There is no {0} registry settings", new object[] { registryValueName });
							}
							else
							{
								int num = (int)value;
								ULS.SendTraceTag(1706190U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "{0}={1}", new object[] { registryValueName, num });
								flag = num == 1;
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0600E81F RID: 59423 RVA: 0x005B07B0 File Offset: 0x005AE9B0
		public static string GetAccessToken(SPServiceContext serviceContext, string appId, Uri appEndpointUrl, SPApplicationContextAccessTokenType tokenType)
		{
			return SPServerToAppServerAccessTokenManager.GetAccessTokenFromThreadIdentityOrUserToken(serviceContext, appId, appEndpointUrl, tokenType, null, true, null);
		}

		// Token: 0x0600E820 RID: 59424 RVA: 0x005B07BE File Offset: 0x005AE9BE
		public static string GetAccessToken(SPServiceContext serviceContext, string appId, Uri appEndpointUrl, SPApplicationContextAccessTokenType tokenType, SPUserToken userToken)
		{
			if (userToken == null)
			{
				throw new ArgumentNullException("userToken");
			}
			return SPServerToAppServerAccessTokenManager.GetAccessTokenFromThreadIdentityOrUserToken(serviceContext, appId, appEndpointUrl, tokenType, null, false, userToken);
		}

		// Token: 0x0600E821 RID: 59425 RVA: 0x005B07DC File Offset: 0x005AE9DC
		internal static string GetAccessToken(SPServiceContext serviceContext, string appId, Uri appEndpointUrl, SPApplicationContextAccessTokenType tokenType, SPAppPrincipalInfo appPrincipal)
		{
			return SPServerToAppServerAccessTokenManager.GetAccessTokenFromThreadIdentityOrUserToken(serviceContext, appId, appEndpointUrl, tokenType, appPrincipal, true, null);
		}

		// Token: 0x0600E822 RID: 59426 RVA: 0x005B07EC File Offset: 0x005AE9EC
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
				ULS.SendTraceTag(1946369U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "The app id appEndpointUrl is not absolute URL.");
				throw SPUtility.GetStandardArgumentException("appEndpointUrl");
			}
			appId = SPAppPrincipalInfo.NormalizeAppIdentifier(serviceContext, appId);
			if (SPAppPrincipalInfo.IsInternalAppPrincipal(appId))
			{
				ULS.SendTraceTag(1579221U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.VerboseEx, "The app id {0} is internal app principal. Return empty access token.", new object[] { appId });
				return string.Empty;
			}
			if (useThreadIdentity)
			{
				if (!SPUtilityInternal.IsUserAuthenticated)
				{
					ULS.SendTraceTag(1855881U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.VerboseEx, "The user is not authenticated. Return empty access token.");
					return string.Empty;
				}
			}
			else
			{
				if (userToken == null)
				{
					ULS.SendTraceTag(2418646U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "userToken is null");
					throw new ArgumentNullException("userToken");
				}
				if (userToken.IsAnonymous)
				{
					ULS.SendTraceTag(2418647U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The userToken.IsAnonymous is true. Return empty access token.");
					return string.Empty;
				}
			}
			return SPServerToAppServerAccessTokenManager.GetAccessTokenPrivate(serviceContext, appId, appEndpointUrl, appPrincipal, tokenType, useThreadIdentity, userToken);
		}

		// Token: 0x0600E823 RID: 59427 RVA: 0x005B0940 File Offset: 0x005AEB40
		private static string GetAccessTokenPrivate(SPServiceContext serviceContext, string appId, Uri appEndpointUrl, SPAppPrincipalInfo appPrincipal, SPApplicationContextAccessTokenType tokenType, bool useThreadIdentity, SPUserToken userToken)
		{
			string internalCacheKey = SPServerToAppServerAccessTokenManager.GetInternalCacheKey(serviceContext, appId, appEndpointUrl, tokenType, useThreadIdentity, userToken);
			SPServerToAppServerAccessTokenCacheEntry spserverToAppServerAccessTokenCacheEntry = null;
			if (SPServerToAppServerAccessTokenManager.UseDistributedCache)
			{
				try
				{
					using (new SPSimpleUsageMonitoredScope("Auth.SPServerToAppServerAccessTokenManager.GetTokenFromVelocity"))
					{
						spserverToAppServerAccessTokenCacheEntry = SPServerToAppServerAccessTokenManager.Cache.GetObject<SPServerToAppServerAccessTokenCacheEntry>(internalCacheKey);
					}
					goto IL_00DB;
				}
				catch (SPDistributedCacheException ex)
				{
					ULS.SendTraceTag(874058U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Unexpected Error in getting {0} - Exception {1}.", new object[]
					{
						internalCacheKey,
						ex.ToString()
					});
					goto IL_00DB;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(874059U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Unexpected Error in getting {0} - Exception {1}.", new object[]
					{
						internalCacheKey,
						ex2.ToString()
					});
					if (SPUtility.FIsFatalException(ex2))
					{
						throw;
					}
					goto IL_00DB;
				}
			}
			if (HttpContext.Current != null)
			{
				spserverToAppServerAccessTokenCacheEntry = HttpContext.Current.Items["_spAccessToken_" + internalCacheKey] as SPServerToAppServerAccessTokenCacheEntry;
			}
			IL_00DB:
			if (spserverToAppServerAccessTokenCacheEntry != null && spserverToAppServerAccessTokenCacheEntry.ExpirationDateTime > DateTime.UtcNow)
			{
				ULS.SendTraceTag(2128029U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Return IFrameToken which is retrieved with correlation id {0}. TokenValue={1}", new object[] { spserverToAppServerAccessTokenCacheEntry.CorrelationId, spserverToAppServerAccessTokenCacheEntry.Token });
				return spserverToAppServerAccessTokenCacheEntry.Token;
			}
			if (appPrincipal == null)
			{
				AppRegistration appRegistration = new AppRegistration(serviceContext);
				appPrincipal = appRegistration.GetAppInfo(appId);
			}
			if (appPrincipal.EndpointAuthorities.Count == 0)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppHasNoRealm", new object[] { appId }));
			}
			if (!appPrincipal.DoesEndpointMatchAuthority(appEndpointUrl))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppEndpointDoesNotMatchRealm", new object[]
				{
					appEndpointUrl.ToString(),
					appPrincipal.GetCommaSeparatedEndpointAuthorities()
				}));
			}
			string text = appId;
			if (SPClaimEncodingManager.IsEncodedClaim(text))
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(text);
				Microsoft.SharePoint.Authentication.SPApplicationPrincipalName spapplicationPrincipalName = Microsoft.SharePoint.Authentication.SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, spclaim.Value);
				text = spapplicationPrincipalName.ApplicationIdentifier;
			}
			string accessTokenValue;
			try
			{
				using (new SPSimpleUsageMonitoredScope("Auth.SPServerToAppServerAccessTokenManager.GetContextToken"))
				{
					using (new SPServiceContextScope(serviceContext))
					{
						SPIdentityContext spidentityContext;
						if (useThreadIdentity)
						{
							spidentityContext = SPIdentityContext.Current;
						}
						else
						{
							spidentityContext = SPIdentityContext.Create(userToken);
						}
						SPApplicationContextAccessToken spapplicationContextAccessToken = SPSecurityContext.SecurityTokenForApplicationContext(spidentityContext, text, appEndpointUrl, tokenType, SPApplicationDelegationConsentType.User);
						accessTokenValue = spapplicationContextAccessToken.AccessTokenValue;
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(874060U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "Error when get token for app {0}, exception: {1}", new object[]
				{
					appId,
					ex3.ToString()
				});
				throw;
			}
			DateTime dateTime;
			TimeSpan cacheExpiration = SPServerToAppServerAccessTokenManager.GetCacheExpiration(accessTokenValue, out dateTime);
			spserverToAppServerAccessTokenCacheEntry = new SPServerToAppServerAccessTokenCacheEntry
			{
				Token = accessTokenValue,
				ExpirationDateTime = dateTime,
				CorrelationId = ULS.CorrelationGetVisibleID().ToString()
			};
			if (SPServerToAppServerAccessTokenManager.UseDistributedCache)
			{
				try
				{
					using (new SPSimpleUsageMonitoredScope("Auth.SPServerToAppServerAccessTokenManager.PutTokenInVelocity"))
					{
						SPServerToAppServerAccessTokenManager.Cache.Put(internalCacheKey, spserverToAppServerAccessTokenCacheEntry, cacheExpiration);
					}
					goto IL_037D;
				}
				catch (SPDistributedCacheException ex4)
				{
					ULS.SendTraceTag(874061U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Unexpected Error in putting {0} - Exception {1}.", new object[]
					{
						internalCacheKey,
						ex4.ToString()
					});
					goto IL_037D;
				}
				catch (Exception ex5)
				{
					ULS.SendTraceTag(874062U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Unexpected Error in putting {0} - Exception {1}.", new object[]
					{
						internalCacheKey,
						ex5.ToString()
					});
					if (SPUtility.FIsFatalException(ex5))
					{
						throw;
					}
					goto IL_037D;
				}
			}
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["_spAccessToken_" + internalCacheKey] = spserverToAppServerAccessTokenCacheEntry;
			}
			IL_037D:
			ULS.SendTraceTag(2128030U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Return IFrameToken which is retrieved with correlation id {0}. TokenValue={1}", new object[] { spserverToAppServerAccessTokenCacheEntry.CorrelationId, spserverToAppServerAccessTokenCacheEntry.Token });
			return spserverToAppServerAccessTokenCacheEntry.Token;
		}

		// Token: 0x0600E824 RID: 59428 RVA: 0x005B0D74 File Offset: 0x005AEF74
		private static string GetInternalCacheKey(SPServiceContext serviceContext, string appId, Uri appEndpointUrl, SPApplicationContextAccessTokenType tokenType, bool useThreadIdentity, SPUserToken userToken)
		{
			string text = SPAppPrincipalInfo.NormalizeAppIdentifier(serviceContext, appId);
			text = text + "-" + SPUtility.GetShortGuid(serviceContext.SiteSubscriptionId.Id);
			if (useThreadIdentity)
			{
				IClaimsIdentity claimsIdentityFromContext = SPSecurityContext.GetClaimsIdentityFromContext();
				if (claimsIdentityFromContext == null)
				{
					ULS.SendTraceTag(1053122U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "There is no claims identity. The web application may not configured to use claims authentication.");
					string @string = SPResource.GetString("NoClaimsIdentity", new object[0]);
					throw new SPException(@string);
				}
				text = text + "-" + claimsIdentityFromContext.Name;
			}
			else
			{
				if (userToken == null)
				{
					ULS.SendTraceTag(2418648U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "The userToken is null.");
					throw new ArgumentNullException("userToken");
				}
				string claimsUserLoginName = userToken.GetClaimsUserLoginName();
				ULS.SendTraceTag(2418649U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.VerboseEx, "GetClaimsUserLoginName returns {0}", new object[] { claimsUserLoginName });
				if (claimsUserLoginName == null)
				{
					ULS.SendTraceTag(2418650U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "There is no claims user login name in the usertoken.");
					throw new InvalidOperationException();
				}
				string accountName = SPUtility.GetAccountName(claimsUserLoginName);
				text = text + "-" + accountName;
			}
			text = text + "-" + appEndpointUrl.Authority;
			return text + "-" + tokenType.ToString();
		}

		// Token: 0x0600E825 RID: 59429 RVA: 0x005B0EAC File Offset: 0x005AF0AC
		private static DateTime GetTokenExpirationDateTime(string token)
		{
			string[] array = token.Split(new char[] { '.' });
			if (array.Length != 3)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidAccessToken", new object[0]));
			}
			string text = SPHttpUtility.Base64UrlDecode(array[1]);
			DateTime dateTime;
			using (TextReader textReader = new StringReader(text))
			{
				using (JsonReader jsonReader = new JsonReader(textReader, null))
				{
					Dictionary<string, object> dictionary = jsonReader.ReadDictionary();
					if (dictionary == null)
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidAccessToken", new object[0]));
					}
					object obj;
					if (!dictionary.TryGetValue("exp", out obj) || obj == null)
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidAccessToken", new object[0]));
					}
					long num = Convert.ToInt64(obj, CultureInfo.InvariantCulture);
					dateTime = JsonWriter.MinDate.AddSeconds((double)num);
				}
			}
			return dateTime;
		}

		// Token: 0x0600E826 RID: 59430 RVA: 0x005B0FB8 File Offset: 0x005AF1B8
		private static TimeSpan GetCacheExpiration(string token, out DateTime cacheExiprationDateTime)
		{
			DateTime tokenExpirationDateTime = SPServerToAppServerAccessTokenManager.GetTokenExpirationDateTime(token);
			cacheExiprationDateTime = DateTime.UtcNow;
			TimeSpan timeSpan = tokenExpirationDateTime - cacheExiprationDateTime;
			if (timeSpan < TimeSpan.Zero)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidAccessToken", new object[0]));
			}
			long num = (long)((double)timeSpan.Ticks * 0.75);
			TimeSpan timeSpan2 = TimeSpan.FromTicks(num);
			cacheExiprationDateTime += timeSpan2;
			return timeSpan2;
		}

		// Token: 0x0600E827 RID: 59431 RVA: 0x005B103A File Offset: 0x005AF23A
		internal static bool IsAccessTokenServiceAvailable(SPServiceContext serviceContext)
		{
			return !(serviceContext == null) && !(SPAzureAccessControlServiceApplicationProxy.GetServiceApplicationProxy(serviceContext) == null);
		}

		// Token: 0x0600E828 RID: 59432 RVA: 0x005B1058 File Offset: 0x005AF258
		internal static string GetAccessTokenForDeploymentTask(Guid siteId, SPUserToken userToken, string appPrincipalId)
		{
			string text = null;
			using (SPSite spsite = new SPSite(siteId))
			{
				SPServiceContext context = SPServiceContext.GetContext(spsite);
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
						text = SPServerToAppServerAccessTokenManager.GetSecurityTokenInElevatedMode(clientIdFromAppPrincipalEncodedClaim, uri, SPApplicationContextAccessTokenType.BrowserHostedAppToken);
					}
					else
					{
						SPIdentityContext spidentityContext = SPIdentityContext.Create(userToken);
						SPApplicationContextAccessToken spapplicationContextAccessToken = SPSecurityContext.SecurityTokenForApplicationContext(spidentityContext, clientIdFromAppPrincipalEncodedClaim, uri, SPApplicationContextAccessTokenType.BrowserHostedAppToken, SPApplicationDelegationConsentType.User);
						text = spapplicationContextAccessToken.AccessTokenValue;
					}
				}
			}
			return text;
		}

		// Token: 0x0600E829 RID: 59433 RVA: 0x005B117C File Offset: 0x005AF37C
		internal static string GetSecurityTokenInElevatedMode(string clientId, Uri endpointUri, SPApplicationContextAccessTokenType contextTokenType)
		{
			string accessToken = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				SPIdentityContext spidentityContext = SPIdentityContext.Current;
				SPApplicationContextAccessToken spapplicationContextAccessToken = SPSecurityContext.SecurityTokenForApplicationContext(spidentityContext, clientId, endpointUri, contextTokenType, SPApplicationDelegationConsentType.User);
				accessToken = spapplicationContextAccessToken.AccessTokenValue;
			});
			return accessToken;
		}

		// Token: 0x040091FE RID: 37374
		private const string DefaultCacheName = "ServerToAppServerAccessTokenCache";

		// Token: 0x040091FF RID: 37375
		private const string KeyExp = "exp";

		// Token: 0x04009200 RID: 37376
		private const double CacheExpirationFactor = 0.75;

		// Token: 0x04009201 RID: 37377
		private const string KeyPrefixInHttpContext = "_spAccessToken_";

		// Token: 0x04009202 RID: 37378
		private static SPServerToAppServerAccessTokenCache s_cache;

		// Token: 0x04009203 RID: 37379
		private static readonly SPReaderWriterLock s_lock = new SPReaderWriterLock("ServerToAppServerAccessTokenCache", LockRecursionPolicy.SupportsRecursion, 5000);

		// Token: 0x04009204 RID: 37380
		private static bool? s_appDeploymentCheckAppPrincipalAccessToken;

		// Token: 0x04009205 RID: 37381
		private static bool? s_useDistributedCache;
	}
}
