using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Security;
using System.Security.Cryptography;
using System.Threading;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Search.ContentPush;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.ContentPush;

public class SearchContentServiceClientHelper
{
	public const string ExternalPushEndpointPropertyKey = "SearchContentService_ExternalPushEndpoint";

	public const string EndpointPropertyKey = "SearchContentService_Endpoint";

	public const string MigrationEndpointPropertyKey = "SearchContentService_MigrationEndpoint";

	public const string ContentFarmIdPropertyKey = "SearchContentService_ContentFarmId";

	public const string FarmIdPropertyKey = "SearchContentService_FarmId";

	public const string EchoFarmIdPropertyKey = "SearchContentService_EchoFarmId";

	public const string FlowsPropertyKey = "SearchContentService_Flows";

	public const string ProfileFlowsKey = "SearchContentService_ProfileFlows";

	public const string GetWorkThreadsPropertyKey = "SearchContentService_GetWorkThreads";

	public const string SendUpdateThreadsPropertyKey = "SearchContentService_SendUpdateThreads";

	public const string TestIdPropertyKey = "SearchContentService_TestId";

	public const string ServiceTenantPropertyKey = "SearchContentService_ServiceTenant";

	public const string FrontendServiceTenantPropertyKey = "SPOServiceTenantID";

	public const string AuthRealmPropertyKey = "AuthRealm";

	public const string PushServiceLocationPropertyKey = "PushServiceLocation";

	public const string ServiceInfoIsOnboardedKey = "IsOnboarded";

	private const int CacheSize = 100;

	private const string PushServiceCacheUpdateTimeKey = "SCS_PushServiceInfo_LastUpdateTimeInUtc";

	private const string PushServiceCacheKey = "SCS_PushServiceInfo";

	private readonly Lazy<TimedMemoryCache<string, SearchContentServiceClientInfo>> cacheByPortalUrl = new Lazy<TimedMemoryCache<string, SearchContentServiceClientInfo>>(() => new TimedMemoryCache<string, SearchContentServiceClientInfo>(100, CacheLifeTime));

	private readonly Stopwatch stopWatch = Stopwatch.StartNew();

	private static readonly long CacheLifeTime = (long)TimeSpan.FromHours(1.0).TotalMilliseconds;

	private static Guid RetryCredentialsKillSwitch = new Guid("32562949-0C8B-4A36-AD4E-9C689DD9AEC8");

	public static ICredentials GetCredentials(string realm, string serviceTenantId)
	{
		int num = 0;
		while (true)
		{
			try
			{
				return GetCredentialsInternal(realm, serviceTenantId);
			}
			catch (ThreadInterruptedException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
				throw;
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(24946697u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Failed to get credentials for servicetenant: {0}: {1}", new object[2] { serviceTenantId, ex4 });
				if (SPKillSwitch.IsActivated(RetryCredentialsKillSwitch, "2017-09-20", "FAST GPS COD") || ++num > 60)
				{
					ULS.SendTraceTag(24946698u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "Giving up getting gredentials.");
					throw;
				}
				Thread.Sleep(TimeSpan.FromSeconds(10.0));
			}
		}
	}

	private static ICredentials GetCredentialsInternal(string realm, string serviceTenantId)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		CodeToRunElevated val = null;
		CodeToRunElevated val2 = null;
		CodeToRunElevated val3 = null;
		ICredentials credentials = null;
		if ("systemtenant".Equals(serviceTenantId, StringComparison.OrdinalIgnoreCase))
		{
			SPServiceContextScope val4 = new SPServiceContextScope(SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, new SPSiteSubscriptionIdentifier(SPSiteSubscriptionIdentifier.op_Implicit(SPSiteSubscriptionIdentifier.Default))));
			try
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						credentials = (ICredentials)SPOAuth2BearerCredentials.Create(SPIdentityContext.SystemTenant, (string)null, realm);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		else if ("systemtenantevo".Equals(serviceTenantId, StringComparison.OrdinalIgnoreCase))
		{
			SPServiceContextScope val5 = new SPServiceContextScope(SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, new SPSiteSubscriptionIdentifier(SPSiteSubscriptionIdentifier.op_Implicit(SPSiteSubscriptionIdentifier.Default))));
			try
			{
				if (val2 == null)
				{
					val2 = (CodeToRunElevated)delegate
					{
						credentials = (ICredentials)SPOAuth2BearerCredentials.CreateESTSCredential(SPIdentityContext.SystemTenant, (string)null, realm);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val2);
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
		else
		{
			Guid result;
			SPSiteSubscriptionIdentifier val6 = ((string.IsNullOrEmpty(serviceTenantId) || !Guid.TryParse(serviceTenantId, out result)) ? new SPSiteSubscriptionIdentifier(SPSiteSubscriptionIdentifier.op_Implicit(SPSiteSubscriptionIdentifier.Default)) : new SPSiteSubscriptionIdentifier(result));
			SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, val6);
			SPServiceContextScope val7 = new SPServiceContextScope(context);
			try
			{
				if (val3 == null)
				{
					val3 = (CodeToRunElevated)delegate
					{
						if (!string.IsNullOrEmpty(serviceTenantId) && serviceTenantId.EndsWith("evo", StringComparison.InvariantCultureIgnoreCase))
						{
							credentials = (ICredentials)SPOAuth2BearerCredentials.CreateESTSCredential((SPIdentityContext)null, realm);
						}
						else
						{
							credentials = (ICredentials)SPOAuth2BearerCredentials.Create((string)null, realm);
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val3);
			}
			finally
			{
				((IDisposable)val7)?.Dispose();
			}
		}
		return credentials;
	}

	public static string GetFarmOwnerIdentity()
	{
		SPFarm local = SPFarm.Local;
		SPFarmInitializationSettings initializationSettings = local.InitializationSettings;
		string value = initializationSettings.GetValue<string>("GridNetworkId");
		string text = null;
		if (((SPPersistedObject)local).Properties.ContainsKey("FarmLabel"))
		{
			text = ((SPPersistedObject)local).Properties["FarmLabel"] as string;
		}
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		return $"{text}_{value}";
	}

	public static ClientContext GetAppClientContext(string contextUrl)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		SPServiceContext val = SPServiceContext.Current ?? SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
		SPServiceContextScope val2 = new SPServiceContextScope(val);
		try
		{
			ClientContext val3 = new ClientContext(contextUrl);
			try
			{
				ICredentials credentials = null;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					credentials = (ICredentials)SPOAuth2BearerCredentials.Create();
				});
				((ClientRuntimeContext)val3).Credentials = credentials;
				val3.FormDigestHandlingEnabled = false;
				((ClientRuntimeContext)val3).ExecutingWebRequest += delegate(object sndr, WebRequestEventArgs request)
				{
					request.WebRequestExecutor.RequestHeaders.Add(HttpRequestHeader.Authorization, "Bearer");
					request.WebRequestExecutor.WebRequest.PreAuthenticate = true;
				};
				ClientContext result = val3;
				val3 = null;
				return result;
			}
			finally
			{
				if (val3 != null)
				{
					((ClientRuntimeContext)val3).Dispose();
				}
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public static SearchContentServiceClientInfo GetServiceInfoByPortalUrlCsom(string portalUrl)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		SearchContentServiceClientInfo searchContentServiceClientInfo = null;
		ClientContext appClientContext = GetAppClientContext(portalUrl);
		try
		{
			PushTenantManager val = new PushTenantManager((ClientRuntimeContext)(object)appClientContext);
			PushTenantServiceInfo pushServiceInfo = val.GetPushServiceInfo();
			((ClientObject)pushServiceInfo).Retrieve(new string[1] { "AuthenticationRealm" });
			((ClientObject)pushServiceInfo).Retrieve(new string[1] { "TenantId" });
			((ClientObject)pushServiceInfo).Retrieve(new string[1] { "EndpointAddress" });
			((ClientObject)pushServiceInfo).Retrieve(new string[1] { "ValidContentEncryptionCertificates" });
			((ClientObject)pushServiceInfo).Retrieve(new string[1] { "ServiceProperties" });
			((ClientObject)pushServiceInfo).Retrieve(new string[1] { "ValidUntil" });
			((ClientRuntimeContext)appClientContext).ExecuteQuery();
			return new SearchContentServiceClientInfo(pushServiceInfo);
		}
		finally
		{
			((IDisposable)appClientContext)?.Dispose();
		}
	}

	public SearchContentServiceClientInfo GetServiceInfoByPortalUrl(string portalUrl)
	{
		TimedMemoryCache<string, SearchContentServiceClientInfo> value = cacheByPortalUrl.Value;
		CacheEntry<string, SearchContentServiceClientInfo> cacheEntry = value.Get(portalUrl, stopWatch.ElapsedMilliseconds);
		if (cacheEntry == null)
		{
			SearchContentServiceClientInfo serviceInfoByPortalUrlCsom = GetServiceInfoByPortalUrlCsom(portalUrl);
			cacheEntry = value.Update(portalUrl, serviceInfoByPortalUrlCsom, stopWatch.ElapsedMilliseconds);
		}
		return cacheEntry.Value;
	}

	internal static bool EnsureApplicationPrincipal(string portalUrl, string appId, IEnumerable<string> endpointAuthorities)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		return EnsureApplicationPrincipal(new SPSite(portalUrl), appId, endpointAuthorities);
	}

	internal static bool EnsureApplicationPrincipal(SPSite tenantSite, string appId, IEnumerable<string> endpointAuthorities)
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		SPWeb rootWeb = tenantSite.RootWeb;
		SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(rootWeb);
		bool flag = false;
		SPAppPrincipal val = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(appId));
		List<string> list = endpointAuthorities.ToList();
		if (val == null)
		{
			ULS.SendTraceTag(9245002u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "EnsureApplicationPrincipal for URL {0}: App principal {1} does not exist, creating", new object[2] { tenantSite.PortalUrl, appId });
			byte[] array = new byte[32];
			using (RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create())
			{
				randomNumberGenerator.GetBytes(array);
			}
			char[] array2 = new char[44];
			Convert.ToBase64CharArray(array, 0, 32, array2, 0);
			DateTime utcNow = DateTime.UtcNow;
			DateTime dateTime = utcNow + TimeSpan.FromDays(30.0);
			SecureString secureString = new SecureString();
			char[] array3 = array2;
			foreach (char c in array3)
			{
				secureString.AppendChar(c);
			}
			SPAppPrincipalCredential val2 = SPAppPrincipalCredential.CreateFromSymmetricKey(secureString, utcNow, dateTime);
			SPExternalAppPrincipalCreationParameters val3 = new SPExternalAppPrincipalCreationParameters(appId, "Search Content Service", list, val2);
			val3.TrustedForDelegation = false;
			SPExternalAppPrincipalCreationParameters val4 = val3;
			manager.CreateAppPrincipal(val4);
			flag = true;
			ULS.SendTraceTag(9245003u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "EnsureApplicationPrincipal for URL {0}: Created new app principal {1}", new object[2] { tenantSite.PortalUrl, appId });
		}
		else
		{
			ULS.SendTraceTag(9245004u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "EnsureApplicationPrincipal for URL {0}: Found existing app principal {1}", new object[2] { tenantSite.PortalUrl, appId });
			SPAppPrincipalConfiguration appPrincipalConfiguration = manager.GetAppPrincipalConfiguration(val);
			foreach (string item in list)
			{
				if (!appPrincipalConfiguration.ApplicationEndpointAuthorities.Contains(item))
				{
					ULS.SendTraceTag(9245005u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "EnsureApplicationPrincipal for URL {0}: App principal {1} lacks endpoint authority {2}, adding", new object[3] { tenantSite.PortalUrl, appId, item });
					appPrincipalConfiguration.ApplicationEndpointAuthorities.Add(item);
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(9245006u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "EnsureApplicationPrincipal for URL {0}: App principal {1} already has endpoint authority {2}", new object[3] { tenantSite.PortalUrl, appId, item });
				}
			}
			if (flag)
			{
				manager.SetAppPrincipalConfiguration(appPrincipalConfiguration);
				ULS.SendTraceTag(9245007u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "EnsureApplicationPrincipal for URL {0}: App principal {1} changed", new object[2] { tenantSite.PortalUrl, appId });
			}
		}
		return flag;
	}
}
