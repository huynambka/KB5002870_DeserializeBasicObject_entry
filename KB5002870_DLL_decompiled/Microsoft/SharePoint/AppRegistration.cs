using System;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class AppRegistration
{
	private SPServiceContext m_serviceContext;

	private string LocalFarmSharePointAppPrincipalNameIdentifier => SPSecurityTokenServiceManager.LocalOrThrow.NameIdentifier;

	protected SPServiceContext ServiceContext => m_serviceContext;

	public AppRegistration(SPServiceContext serviceContext)
	{
		if (serviceContext == null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		m_serviceContext = serviceContext;
	}

	public SPAppPrincipalInfo GetAppInfo(string appId)
	{
		return GetAppInfo(appId, throwIfNotExists: true);
	}

	internal SPAppPrincipalInfo GetAppInfo(SPAppPrincipalIdentifier appPrincipalIdentifier, bool throwIfNotExists)
	{
		if (appPrincipalIdentifier == null)
		{
			throw new ArgumentNullException("appPrincipalIdentifier");
		}
		return GetAppInfo(appPrincipalIdentifier.EncodedNameIdentifier, throwIfNotExists);
	}

	internal SPAppPrincipalInfo GetAppInfo(string appId, bool throwIfNotExists)
	{
		if (SPClaimEncodingManager.IsEncodedClaim(appId) && appId.IndexOf("<RealmPlaceHolder>", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			appId = SPAppPrincipalInfo.BuildEncodeClaim(appId, m_serviceContext);
		}
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(m_serviceContext))
		{
			SPAppPrincipalInfo sPAppPrincipalInfo = proxy.GetApp(appId);
			if (sPAppPrincipalInfo == null || (sPAppPrincipalInfo.Flag & 8) != 0)
			{
				SPAppPrincipal sPAppPrincipal = AddIfWellKnownAppPrincipal(appId);
				if (sPAppPrincipal != null)
				{
					sPAppPrincipalInfo = sPAppPrincipal.AppPrincipalInfo;
				}
			}
			else
			{
				appId = SPAppPrincipalInfo.NormalizeAppIdentifier(m_serviceContext, appId);
				if (SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(appId) == SPAppPrincipalIdentityProvider.External)
				{
					string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(appId);
					SPWellKnownAppPrincipal wellKnownAppPrincipal = null;
					if (SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal(clientIdFromAppPrincipalEncodedClaim, out wellKnownAppPrincipal))
					{
						if (wellKnownAppPrincipal.AllowAppOnlyPolicy)
						{
							ULS.SendTraceTag(4796643u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "App '{0}' is a well known app principal and has AllowAppOnlyPolicy set as true.", appId);
							sPAppPrincipalInfo.Flag |= 4;
						}
						else
						{
							ULS.SendTraceTag(4796672u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "App '{0}' is a well known app principal and has AllowAppOnlyPolicy set as false.", appId);
							sPAppPrincipalInfo.Flag ^= 4;
						}
					}
				}
			}
			if (sPAppPrincipalInfo == null && throwIfNotExists)
			{
				ULS.SendTraceTag(3486627u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Cannot find app with id '{0}'.", appId);
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppNotExists", appId));
			}
			return sPAppPrincipalInfo;
		}
	}

	internal void AddOrUpdateAppNoPermissionCheck(SPAppPrincipalInfo appInfo)
	{
		if (appInfo == null)
		{
			throw new ArgumentNullException("appInfo");
		}
		if (string.IsNullOrEmpty(appInfo.Name))
		{
			throw SPUtility.GetStandardArgumentException("appInfo.Name");
		}
		if (string.IsNullOrEmpty(appInfo.Title))
		{
			throw SPUtility.GetStandardArgumentException("appInfo.Title");
		}
		appInfo.EnsureAppPrincipalRealm(ServiceContext);
		ULS.SendTraceTag(20017350u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Add or update app no permission check");
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(ServiceContext))
		{
			proxy.PutApp(appInfo);
		}
	}

	internal void UpdateDeletedFlagNoPermissionsCheck(SPAppPrincipalIdentityProvider identityProvider, string appId, bool deleted)
	{
		if (identityProvider == null)
		{
			throw new ArgumentNullException("identityProvider");
		}
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		appId = identityProvider.BuildEncodedClaimValue(appId);
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(ServiceContext))
		{
			proxy.UpdateAppPrincipalFlags(appId, SPAppPrincipalFlag.Deleted, deleted);
		}
	}

	public SPAppPrincipalWithTenantPermissions GetAppPermissions(string appId, Guid? providerTypeId)
	{
		return GetAppPermissions(appId, providerTypeId, throwIfNotExists: true);
	}

	public ReadOnlyCollection<SPAppPrincipalInfo> GetAppPrincipalsHavingPermissions(int maxItemCountToFetch)
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(m_serviceContext))
		{
			return proxy.GetAppPrincipalsHavingPermissions(maxItemCountToFetch);
		}
	}

	public SPAppPrincipalWithTenantPermissions GetAppPermissions(string appId, Guid? providerTypeId, bool throwIfNotExists)
	{
		return GetAppPermissions(appId, providerTypeId, throwIfNotExists, shouldCheckSharePointAppPrincipal: true, allowDelegateAppPartitionKey: false);
	}

	internal SPAppPrincipalWithTenantPermissions GetAppPermissions(string appId, Guid? providerTypeId, bool throwIfNotExists, bool shouldCheckSharePointAppPrincipal, bool allowDelegateAppPartitionKey)
	{
		return GetAppPermissions(appId, providerTypeId, throwIfNotExists, shouldCheckSharePointAppPrincipal, allowDelegateAppPartitionKey, string.Empty);
	}

	internal SPAppPrincipalWithTenantPermissions GetAppPermissions(string appId, Guid? providerTypeId, bool throwIfNotExists, bool shouldCheckSharePointAppPrincipal, bool allowDelegateAppPartitionKey, string appPrincipalPerms)
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		appId = SPAppPrincipalInfo.NormalizeAppIdentifier(m_serviceContext, appId);
		using (new SPServiceContextScope(m_serviceContext))
		{
			SPAppPrincipalWithTenantPermissions appPermissions = proxy.GetAppPermissions(appId, providerTypeId, allowDelegateAppPartitionKey, appPrincipalPerms);
			bool flag = false;
			bool flag2 = false;
			if (shouldCheckSharePointAppPrincipal && SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(appId) == SPAppPrincipalIdentityProvider.External)
			{
				flag = IsTenantSharePointAppPrincipal(appId, out var clientId);
				flag2 = IsFarmSharePointAppPrincipal(appId, out var encodedNameIdentifer);
				if (appPermissions == null && flag)
				{
					ULS.SendTraceTag(1946335u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "{0} is the local tenant SharePoint app id and it does not exist in the AppManagement database. Trying to add it lookup it from the app identity provider.", appId);
					SPAppPrincipal sPAppPrincipal = null;
					try
					{
						SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(ServiceContext);
						sPAppPrincipal = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(clientId));
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1946336u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Monitorable, "Error when lookup {0} from identity provider. Exception={1}", clientId, ex);
						if (SPUtility.FIsFatalException(ex))
						{
							throw;
						}
					}
					if (sPAppPrincipal == null)
					{
						ULS.SendTraceTag(1946337u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Cannot lookup {0} from identity provider. Use AppRegistration API to add app {1}.", clientId, appId);
						SPAppPrincipalInfo sPAppPrincipalInfo = new SPAppPrincipalInfo(appId);
						sPAppPrincipalInfo.Title = SPResource.GetString(SPGlobal.ServerCulture, "SharePointAppDisplayName");
						AddOrUpdateAppNoPermissionCheck(sPAppPrincipalInfo);
						appPermissions = proxy.GetAppPermissions(appId, providerTypeId, allowDelegateAppPartitionKey, appPrincipalPerms);
					}
					else
					{
						appPermissions = proxy.GetAppPermissions(sPAppPrincipal.AppPrincipalInfo.Name, providerTypeId, allowDelegateAppPartitionKey: false, appPrincipalPerms);
					}
				}
				else if (appPermissions == null && flag2)
				{
					ULS.SendTraceTag(1946338u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "{0} is the local farm SharePoint app id and it does not exist in the AppManagement database. Adding it to AppManagement service", appId);
					SPAppPrincipalInfo sPAppPrincipalInfo2 = new SPAppPrincipalInfo(encodedNameIdentifer);
					sPAppPrincipalInfo2.Title = SPResource.GetString(SPGlobal.ServerCulture, "SharePointAppDisplayName");
					AddOrUpdateAppNoPermissionCheck(sPAppPrincipalInfo2);
					appPermissions = proxy.GetAppPermissions(appId, providerTypeId, allowDelegateAppPartitionKey: false, appPrincipalPerms);
				}
				else if (appPermissions == null)
				{
					SPAppPrincipal sPAppPrincipal2 = AddIfWellKnownAppPrincipal(appId);
					if (sPAppPrincipal2 != null)
					{
						appPermissions = proxy.GetAppPermissions(appId, providerTypeId, allowDelegateAppPartitionKey);
					}
				}
			}
			if (appPermissions == null && (IsNativeClient(appId) || !string.IsNullOrWhiteSpace(appPrincipalPerms)))
			{
				SPAppPrincipal sPAppPrincipal3 = null;
				SPAppPrincipalIdentifier sPAppPrincipalIdentifier = null;
				try
				{
					sPAppPrincipalIdentifier = SPAppPrincipalIdentifier.CreateFromEncodedNameId(appId);
					SPAppPrincipalManager manager2 = SPAppPrincipalManager.GetManager(ServiceContext);
					sPAppPrincipal3 = manager2.LookupAppPrincipal(sPAppPrincipalIdentifier);
					appPermissions = proxy.GetAppPermissions(sPAppPrincipal3.AppPrincipalInfo.Name, providerTypeId, allowDelegateAppPartitionKey: false, appPrincipalPerms);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(4478218u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Monitorable, "Error when looking up '{0}' from identity provider. Exception: {1}", appId, ex2);
					if (SPUtility.FIsFatalException(ex2))
					{
						throw;
					}
				}
			}
			if (appPermissions == null)
			{
				ULS.SendTraceTag(3526918u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot get app principal permission information. AppId={0}", appId);
				if (throwIfNotExists)
				{
					ULS.SendTraceTag(3486656u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "App with identity '{0}' does not exist.", appId);
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppNotExists", appId));
				}
			}
			if (appPermissions != null && (flag || flag2))
			{
				ULS.SendTraceTag(1946339u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "{0} is the local SharePoint app id, grant it with FullControl permission and AllowAppOnlyPolicy.", appId);
				appPermissions.HasFullControl = true;
				appPermissions.AppPrincipal.Flag |= 4;
			}
			return appPermissions;
		}
	}

	private bool IsNativeClient(string appId)
	{
		bool result = false;
		SPAppPrincipalIdentityProvider identityProviderForEncodedAppIdentifier;
		if (string.IsNullOrWhiteSpace(appId))
		{
			ULS.SendTraceTag(4478219u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsNativeClient: No, appId is null or empty.");
		}
		else if ((identityProviderForEncodedAppIdentifier = SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(appId)) == null)
		{
			ULS.SendTraceTag(4478220u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsNativeClient: No, couldn't get SPAppPrincipalIdentyProvider from appId. AppId: '{0}'.", appId);
		}
		else if (SPAppPrincipalIdentityProvider.Native != identityProviderForEncodedAppIdentifier)
		{
			ULS.SendTraceTag(4478221u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsNativeClient: No, SPAppPrincipalIdentityProvider is not Native. Actual: '{0}'.", identityProviderForEncodedAppIdentifier.ToString());
		}
		else
		{
			result = true;
		}
		return result;
	}

	private SPAppPrincipal AddIfWellKnownAppPrincipal(string appId)
	{
		SPAppPrincipal sPAppPrincipal = null;
		if (SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(appId) != SPAppPrincipalIdentityProvider.External)
		{
			ULS.SendTraceTag(4796674u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "AppId {0} is not an external app principal", appId);
			return sPAppPrincipal;
		}
		string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(appId);
		SPWellKnownAppPrincipal wellKnownAppPrincipal = null;
		if (!SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal(clientIdFromAppPrincipalEncodedClaim, out wellKnownAppPrincipal))
		{
			ULS.SendTraceTag(4030732u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "ClientId {0} is not a well known app principal", clientIdFromAppPrincipalEncodedClaim);
			return sPAppPrincipal;
		}
		string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(m_serviceContext);
		SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(appId);
		SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, sPClaim.Value);
		if (string.Equals(sPApplicationPrincipalName.Realm, text, StringComparison.OrdinalIgnoreCase))
		{
			SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(m_serviceContext);
			SPAppPrincipalName appPrincipalName = SPAppPrincipalName.CreateFromAppPrincipalIdentifier(sPApplicationPrincipalName.ApplicationIdentifier);
			ULS.SendTraceTag(4030733u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Adding well-known app principal: {0} to realm: {1} claim: {2}", clientIdFromAppPrincipalEncodedClaim, text, sPClaim);
			sPAppPrincipal = manager.LookupAppPrincipalInternal(SPAppPrincipalIdentityProvider.External, appPrincipalName, onlyInExternalDirectory: true);
		}
		if (sPAppPrincipal != null && wellKnownAppPrincipal.AllowAppOnlyPolicy)
		{
			sPAppPrincipal.AppPrincipalInfo.Flag |= 4;
		}
		return sPAppPrincipal;
	}

	private bool IsTenantSharePointAppPrincipal(string encodedAppId, out string clientId)
	{
		string realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(m_serviceContext);
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		clientId = (localOrThrow.PidEnabled ? "00000003-0000-0ff1-ce00-000000000000" : "microsoft.sharepoint");
		string b = SPAppPrincipalIdentityProvider.External.BuildEncodedClaimValue(clientId, realm);
		return string.Equals(encodedAppId, b, StringComparison.OrdinalIgnoreCase);
	}

	private bool IsFarmSharePointAppPrincipal(string encodedAppId, out string encodedNameIdentifer)
	{
		string localFarmSharePointAppPrincipalNameIdentifier = LocalFarmSharePointAppPrincipalNameIdentifier;
		encodedNameIdentifer = SPAppPrincipalIdentityProvider.External.BuildEncodedClaimValue(localFarmSharePointAppPrincipalNameIdentifier);
		return string.Equals(encodedAppId, encodedNameIdentifer, StringComparison.OrdinalIgnoreCase);
	}

	protected AppManagementServiceApplicationProxy GetProxy()
	{
		return GetProxy(m_serviceContext);
	}

	protected static AppManagementServiceApplicationProxy GetProxy(SPServiceContext serviceContext)
	{
		AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(serviceContext);
		if (proxy == null)
		{
			ULS.SendTraceTag(3486657u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Monitorable, "App Management Shared Service Proxy is not installed.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable"));
		}
		return proxy;
	}
}
