using System;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020038A8 RID: 14504
	internal class AppRegistration
	{
		// Token: 0x060219B6 RID: 137654 RVA: 0x00BBA311 File Offset: 0x00BB8511
		public AppRegistration(SPServiceContext serviceContext)
		{
			if (serviceContext == null)
			{
				throw new ArgumentNullException("serviceContext");
			}
			this.m_serviceContext = serviceContext;
		}

		// Token: 0x060219B7 RID: 137655 RVA: 0x00BBA334 File Offset: 0x00BB8534
		public SPAppPrincipalInfo GetAppInfo(string appId)
		{
			return this.GetAppInfo(appId, true);
		}

		// Token: 0x060219B8 RID: 137656 RVA: 0x00BBA33E File Offset: 0x00BB853E
		internal SPAppPrincipalInfo GetAppInfo(SPAppPrincipalIdentifier appPrincipalIdentifier, bool throwIfNotExists)
		{
			if (appPrincipalIdentifier == null)
			{
				throw new ArgumentNullException("appPrincipalIdentifier");
			}
			return this.GetAppInfo(appPrincipalIdentifier.EncodedNameIdentifier, throwIfNotExists);
		}

		// Token: 0x060219B9 RID: 137657 RVA: 0x00BBA35C File Offset: 0x00BB855C
		internal SPAppPrincipalInfo GetAppInfo(string appId, bool throwIfNotExists)
		{
			if (SPClaimEncodingManager.IsEncodedClaim(appId) && appId.IndexOf("<RealmPlaceHolder>", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				appId = SPAppPrincipalInfo.BuildEncodeClaim(appId, this.m_serviceContext);
			}
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			SPAppPrincipalInfo spappPrincipalInfo2;
			using (new SPServiceContextScope(this.m_serviceContext))
			{
				SPAppPrincipalInfo spappPrincipalInfo = proxy.GetApp(appId);
				if (spappPrincipalInfo == null || (spappPrincipalInfo.Flag & 8) != 0)
				{
					SPAppPrincipal spappPrincipal = this.AddIfWellKnownAppPrincipal(appId);
					if (spappPrincipal != null)
					{
						spappPrincipalInfo = spappPrincipal.AppPrincipalInfo;
					}
				}
				else
				{
					appId = SPAppPrincipalInfo.NormalizeAppIdentifier(this.m_serviceContext, appId);
					if (SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(appId) == SPAppPrincipalIdentityProvider.External)
					{
						string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(appId);
						SPWellKnownAppPrincipal spwellKnownAppPrincipal = null;
						if (SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal(clientIdFromAppPrincipalEncodedClaim, out spwellKnownAppPrincipal))
						{
							if (spwellKnownAppPrincipal.AllowAppOnlyPolicy)
							{
								ULS.SendTraceTag(4796643U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "App '{0}' is a well known app principal and has AllowAppOnlyPolicy set as true.", new object[] { appId });
								spappPrincipalInfo.Flag |= 4;
							}
							else
							{
								ULS.SendTraceTag(4796672U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "App '{0}' is a well known app principal and has AllowAppOnlyPolicy set as false.", new object[] { appId });
								spappPrincipalInfo.Flag ^= 4;
							}
						}
					}
				}
				if (spappPrincipalInfo == null && throwIfNotExists)
				{
					ULS.SendTraceTag(3486627U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Cannot find app with id '{0}'.", new object[] { appId });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppNotExists", new object[] { appId }));
				}
				spappPrincipalInfo2 = spappPrincipalInfo;
			}
			return spappPrincipalInfo2;
		}

		// Token: 0x060219BA RID: 137658 RVA: 0x00BBA4F4 File Offset: 0x00BB86F4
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
			appInfo.EnsureAppPrincipalRealm(this.ServiceContext);
			ULS.SendTraceTag(20017350U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Add or update app no permission check");
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			using (new SPServiceContextScope(this.ServiceContext))
			{
				proxy.PutApp(appInfo);
			}
		}

		// Token: 0x060219BB RID: 137659 RVA: 0x00BBA598 File Offset: 0x00BB8798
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
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			using (new SPServiceContextScope(this.ServiceContext))
			{
				proxy.UpdateAppPrincipalFlags(appId, SPAppPrincipalFlag.Deleted, deleted);
			}
		}

		// Token: 0x060219BC RID: 137660 RVA: 0x00BBA608 File Offset: 0x00BB8808
		public SPAppPrincipalWithTenantPermissions GetAppPermissions(string appId, Guid? providerTypeId)
		{
			return this.GetAppPermissions(appId, providerTypeId, true);
		}

		// Token: 0x060219BD RID: 137661 RVA: 0x00BBA614 File Offset: 0x00BB8814
		public ReadOnlyCollection<SPAppPrincipalInfo> GetAppPrincipalsHavingPermissions(int maxItemCountToFetch)
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			ReadOnlyCollection<SPAppPrincipalInfo> appPrincipalsHavingPermissions;
			using (new SPServiceContextScope(this.m_serviceContext))
			{
				appPrincipalsHavingPermissions = proxy.GetAppPrincipalsHavingPermissions(maxItemCountToFetch);
			}
			return appPrincipalsHavingPermissions;
		}

		// Token: 0x060219BE RID: 137662 RVA: 0x00BBA65C File Offset: 0x00BB885C
		public SPAppPrincipalWithTenantPermissions GetAppPermissions(string appId, Guid? providerTypeId, bool throwIfNotExists)
		{
			return this.GetAppPermissions(appId, providerTypeId, throwIfNotExists, true, false);
		}

		// Token: 0x060219BF RID: 137663 RVA: 0x00BBA669 File Offset: 0x00BB8869
		internal SPAppPrincipalWithTenantPermissions GetAppPermissions(string appId, Guid? providerTypeId, bool throwIfNotExists, bool shouldCheckSharePointAppPrincipal, bool allowDelegateAppPartitionKey)
		{
			return this.GetAppPermissions(appId, providerTypeId, throwIfNotExists, shouldCheckSharePointAppPrincipal, allowDelegateAppPartitionKey, string.Empty);
		}

		// Token: 0x060219C0 RID: 137664 RVA: 0x00BBA680 File Offset: 0x00BB8880
		internal SPAppPrincipalWithTenantPermissions GetAppPermissions(string appId, Guid? providerTypeId, bool throwIfNotExists, bool shouldCheckSharePointAppPrincipal, bool allowDelegateAppPartitionKey, string appPrincipalPerms)
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			appId = SPAppPrincipalInfo.NormalizeAppIdentifier(this.m_serviceContext, appId);
			SPAppPrincipalWithTenantPermissions spappPrincipalWithTenantPermissions2;
			using (new SPServiceContextScope(this.m_serviceContext))
			{
				SPAppPrincipalWithTenantPermissions spappPrincipalWithTenantPermissions = proxy.GetAppPermissions(appId, providerTypeId, allowDelegateAppPartitionKey, appPrincipalPerms);
				bool flag = false;
				bool flag2 = false;
				if (shouldCheckSharePointAppPrincipal && SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(appId) == SPAppPrincipalIdentityProvider.External)
				{
					string text;
					flag = this.IsTenantSharePointAppPrincipal(appId, out text);
					string text2;
					flag2 = this.IsFarmSharePointAppPrincipal(appId, out text2);
					if (spappPrincipalWithTenantPermissions == null && flag)
					{
						ULS.SendTraceTag(1946335U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "{0} is the local tenant SharePoint app id and it does not exist in the AppManagement database. Trying to add it lookup it from the app identity provider.", new object[] { appId });
						SPAppPrincipal spappPrincipal = null;
						try
						{
							SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(this.ServiceContext);
							spappPrincipal = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(text));
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1946336U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Monitorable, "Error when lookup {0} from identity provider. Exception={1}", new object[] { text, ex });
							if (SPUtility.FIsFatalException(ex))
							{
								throw;
							}
						}
						if (spappPrincipal == null)
						{
							ULS.SendTraceTag(1946337U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Cannot lookup {0} from identity provider. Use AppRegistration API to add app {1}.", new object[] { text, appId });
							this.AddOrUpdateAppNoPermissionCheck(new SPAppPrincipalInfo(appId)
							{
								Title = SPResource.GetString(SPGlobal.ServerCulture, "SharePointAppDisplayName", new object[0])
							});
							spappPrincipalWithTenantPermissions = proxy.GetAppPermissions(appId, providerTypeId, allowDelegateAppPartitionKey, appPrincipalPerms);
						}
						else
						{
							spappPrincipalWithTenantPermissions = proxy.GetAppPermissions(spappPrincipal.AppPrincipalInfo.Name, providerTypeId, false, appPrincipalPerms);
						}
					}
					else if (spappPrincipalWithTenantPermissions == null && flag2)
					{
						ULS.SendTraceTag(1946338U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "{0} is the local farm SharePoint app id and it does not exist in the AppManagement database. Adding it to AppManagement service", new object[] { appId });
						this.AddOrUpdateAppNoPermissionCheck(new SPAppPrincipalInfo(text2)
						{
							Title = SPResource.GetString(SPGlobal.ServerCulture, "SharePointAppDisplayName", new object[0])
						});
						spappPrincipalWithTenantPermissions = proxy.GetAppPermissions(appId, providerTypeId, false, appPrincipalPerms);
					}
					else if (spappPrincipalWithTenantPermissions == null)
					{
						SPAppPrincipal spappPrincipal2 = this.AddIfWellKnownAppPrincipal(appId);
						if (spappPrincipal2 != null)
						{
							spappPrincipalWithTenantPermissions = proxy.GetAppPermissions(appId, providerTypeId, allowDelegateAppPartitionKey);
						}
					}
				}
				if (spappPrincipalWithTenantPermissions == null && (this.IsNativeClient(appId) || !string.IsNullOrWhiteSpace(appPrincipalPerms)))
				{
					try
					{
						SPAppPrincipalIdentifier spappPrincipalIdentifier = SPAppPrincipalIdentifier.CreateFromEncodedNameId(appId);
						SPAppPrincipalManager manager2 = SPAppPrincipalManager.GetManager(this.ServiceContext);
						SPAppPrincipal spappPrincipal3 = manager2.LookupAppPrincipal(spappPrincipalIdentifier);
						spappPrincipalWithTenantPermissions = proxy.GetAppPermissions(spappPrincipal3.AppPrincipalInfo.Name, providerTypeId, false, appPrincipalPerms);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(4478218U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Monitorable, "Error when looking up '{0}' from identity provider. Exception: {1}", new object[] { appId, ex2 });
						if (SPUtility.FIsFatalException(ex2))
						{
							throw;
						}
					}
				}
				if (spappPrincipalWithTenantPermissions == null)
				{
					ULS.SendTraceTag(3526918U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot get app principal permission information. AppId={0}", new object[] { appId });
					if (throwIfNotExists)
					{
						ULS.SendTraceTag(3486656U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "App with identity '{0}' does not exist.", new object[] { appId });
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppNotExists", new object[] { appId }));
					}
				}
				if (spappPrincipalWithTenantPermissions != null && (flag || flag2))
				{
					ULS.SendTraceTag(1946339U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "{0} is the local SharePoint app id, grant it with FullControl permission and AllowAppOnlyPolicy.", new object[] { appId });
					spappPrincipalWithTenantPermissions.HasFullControl = true;
					spappPrincipalWithTenantPermissions.AppPrincipal.Flag |= 4;
				}
				spappPrincipalWithTenantPermissions2 = spappPrincipalWithTenantPermissions;
			}
			return spappPrincipalWithTenantPermissions2;
		}

		// Token: 0x060219C1 RID: 137665 RVA: 0x00BBAA38 File Offset: 0x00BB8C38
		private bool IsNativeClient(string appId)
		{
			bool flag = false;
			SPAppPrincipalIdentityProvider identityProviderForEncodedAppIdentifier;
			if (string.IsNullOrWhiteSpace(appId))
			{
				ULS.SendTraceTag(4478219U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsNativeClient: No, appId is null or empty.");
			}
			else if ((identityProviderForEncodedAppIdentifier = SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(appId)) == null)
			{
				ULS.SendTraceTag(4478220U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsNativeClient: No, couldn't get SPAppPrincipalIdentyProvider from appId. AppId: '{0}'.", new object[] { appId });
			}
			else if (SPAppPrincipalIdentityProvider.Native != identityProviderForEncodedAppIdentifier)
			{
				ULS.SendTraceTag(4478221U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsNativeClient: No, SPAppPrincipalIdentityProvider is not Native. Actual: '{0}'.", new object[] { identityProviderForEncodedAppIdentifier.ToString() });
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x060219C2 RID: 137666 RVA: 0x00BBAACC File Offset: 0x00BB8CCC
		private SPAppPrincipal AddIfWellKnownAppPrincipal(string appId)
		{
			SPAppPrincipal spappPrincipal = null;
			if (SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(appId) != SPAppPrincipalIdentityProvider.External)
			{
				ULS.SendTraceTag(4796674U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "AppId {0} is not an external app principal", new object[] { appId });
				return spappPrincipal;
			}
			string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(appId);
			SPWellKnownAppPrincipal spwellKnownAppPrincipal = null;
			if (!SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal(clientIdFromAppPrincipalEncodedClaim, out spwellKnownAppPrincipal))
			{
				ULS.SendTraceTag(4030732U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "ClientId {0} is not a well known app principal", new object[] { clientIdFromAppPrincipalEncodedClaim });
				return spappPrincipal;
			}
			string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(this.m_serviceContext);
			SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(appId);
			SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, spclaim.Value);
			if (string.Equals(spapplicationPrincipalName.Realm, text, StringComparison.OrdinalIgnoreCase))
			{
				SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(this.m_serviceContext);
				SPAppPrincipalName spappPrincipalName = SPAppPrincipalName.CreateFromAppPrincipalIdentifier(spapplicationPrincipalName.ApplicationIdentifier);
				ULS.SendTraceTag(4030733U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Adding well-known app principal: {0} to realm: {1} claim: {2}", new object[] { clientIdFromAppPrincipalEncodedClaim, text, spclaim });
				spappPrincipal = manager.LookupAppPrincipalInternal(SPAppPrincipalIdentityProvider.External, spappPrincipalName, true);
			}
			if (spappPrincipal != null && spwellKnownAppPrincipal.AllowAppOnlyPolicy)
			{
				spappPrincipal.AppPrincipalInfo.Flag |= 4;
			}
			return spappPrincipal;
		}

		// Token: 0x060219C3 RID: 137667 RVA: 0x00BBABF8 File Offset: 0x00BB8DF8
		private bool IsTenantSharePointAppPrincipal(string encodedAppId, out string clientId)
		{
			string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(this.m_serviceContext);
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			clientId = (localOrThrow.PidEnabled ? "00000003-0000-0ff1-ce00-000000000000" : "microsoft.sharepoint");
			string text2 = SPAppPrincipalIdentityProvider.External.BuildEncodedClaimValue(clientId, text);
			return string.Equals(encodedAppId, text2, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x1700A8DD RID: 43229
		// (get) Token: 0x060219C4 RID: 137668 RVA: 0x00BBAC43 File Offset: 0x00BB8E43
		private string LocalFarmSharePointAppPrincipalNameIdentifier
		{
			get
			{
				return SPSecurityTokenServiceManager.LocalOrThrow.NameIdentifier;
			}
		}

		// Token: 0x060219C5 RID: 137669 RVA: 0x00BBAC50 File Offset: 0x00BB8E50
		private bool IsFarmSharePointAppPrincipal(string encodedAppId, out string encodedNameIdentifer)
		{
			string localFarmSharePointAppPrincipalNameIdentifier = this.LocalFarmSharePointAppPrincipalNameIdentifier;
			encodedNameIdentifer = SPAppPrincipalIdentityProvider.External.BuildEncodedClaimValue(localFarmSharePointAppPrincipalNameIdentifier);
			return string.Equals(encodedAppId, encodedNameIdentifer, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x1700A8DE RID: 43230
		// (get) Token: 0x060219C6 RID: 137670 RVA: 0x00BBAC7A File Offset: 0x00BB8E7A
		protected SPServiceContext ServiceContext
		{
			get
			{
				return this.m_serviceContext;
			}
		}

		// Token: 0x060219C7 RID: 137671 RVA: 0x00BBAC82 File Offset: 0x00BB8E82
		protected AppManagementServiceApplicationProxy GetProxy()
		{
			return AppRegistration.GetProxy(this.m_serviceContext);
		}

		// Token: 0x060219C8 RID: 137672 RVA: 0x00BBAC90 File Offset: 0x00BB8E90
		protected static AppManagementServiceApplicationProxy GetProxy(SPServiceContext serviceContext)
		{
			AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(serviceContext);
			if (proxy == null)
			{
				ULS.SendTraceTag(3486657U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Monitorable, "App Management Shared Service Proxy is not installed.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable", new object[0]));
			}
			return proxy;
		}

		// Token: 0x0401B0DA RID: 110810
		private SPServiceContext m_serviceContext;
	}
}
