using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001271 RID: 4721
	internal class AppPrincipalHelper
	{
		// Token: 0x0600BAE9 RID: 47849 RVA: 0x004BD3E4 File Offset: 0x004BB5E4
		internal static AppPrincipalDefinition GetAppInfoFromAppMetadataDetail(string title, string incomingPermissionXml, out string permissionXml)
		{
			AppPrincipalDefinition appPrincipalDefinition = default(AppPrincipalDefinition);
			appPrincipalDefinition.Title = title;
			permissionXml = incomingPermissionXml;
			if (string.IsNullOrWhiteSpace(permissionXml))
			{
				permissionXml = SPAppPermissionProvider.EmptyPermissionRequestXml;
			}
			SPAppPermissionRequestXmlAppInfo spappPermissionRequestXmlAppInfo = SPAppPermissionProvider.ValidateAppPermissionRequestsAndExtractAppInfo(permissionXml);
			appPrincipalDefinition.AppId = spappPermissionRequestXmlAppInfo.AppPrincipal;
			if (string.IsNullOrEmpty(appPrincipalDefinition.AppId))
			{
				appPrincipalDefinition.AppId = Guid.NewGuid().ToString("D");
			}
			appPrincipalDefinition.InternalApp = spappPermissionRequestXmlAppInfo.InternalAppPrincipal;
			appPrincipalDefinition.AutoDeployedApp = spappPermissionRequestXmlAppInfo.AutoDeployed;
			if (spappPermissionRequestXmlAppInfo.EndpointAuthorities.Count == 0 && !spappPermissionRequestXmlAppInfo.InternalAppPrincipal)
			{
				appPrincipalDefinition.AppRealm = appPrincipalDefinition.AppId;
			}
			else
			{
				appPrincipalDefinition.AppRealm = SPAppPrincipalInfo.GetCommaSeparatedEndpointAuthorities(spappPermissionRequestXmlAppInfo.EndpointAuthorities);
			}
			if (!string.IsNullOrEmpty(spappPermissionRequestXmlAppInfo.RedirectUrl))
			{
				appPrincipalDefinition.AppRedirectUrl = spappPermissionRequestXmlAppInfo.RedirectUrl;
			}
			else
			{
				appPrincipalDefinition.AppRedirectUrl = string.Empty;
			}
			if (!string.IsNullOrEmpty(spappPermissionRequestXmlAppInfo.AppSecret))
			{
				appPrincipalDefinition.AppSecret = spappPermissionRequestXmlAppInfo.AppSecret;
			}
			else
			{
				appPrincipalDefinition.AppSecret = string.Empty;
			}
			appPrincipalDefinition.AllowAppOnlyPolicy = spappPermissionRequestXmlAppInfo.AllowAppOnlyPolicy;
			return appPrincipalDefinition;
		}

		// Token: 0x0600BAEA RID: 47850 RVA: 0x004BD500 File Offset: 0x004BB700
		internal static SPAppPrincipalInfo GetAppPrincipalInfo(AppPrincipalDefinition appPrincipalDefinition, SPWeb web, AppRegistrationAdmin appreg, bool createNewApp)
		{
			if (!SPKillSwitch.IsActivated(AppPrincipalHelper.LogAppPrincipalDetails, "1/3/2018", "Kill switch for logging app principal details"))
			{
				ULS.SendTraceTag(34412435U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Getting app principal.  createNewApp: {0} AppId: {1} Title: {2} RedirectUrl: {3}", new object[] { createNewApp, appPrincipalDefinition.AppId, appPrincipalDefinition.Title, appPrincipalDefinition.AppRedirectUrl });
			}
			SPAppPrincipalInfo spappPrincipalInfo;
			if (createNewApp)
			{
				spappPrincipalInfo = AppPrincipalHelper.CreateAppPrincipal(web, appPrincipalDefinition);
			}
			else
			{
				spappPrincipalInfo = AppPrincipalHelper.UpdateAppPrincipal(appreg, appPrincipalDefinition);
			}
			return spappPrincipalInfo;
		}

		// Token: 0x0600BAEB RID: 47851 RVA: 0x004BD580 File Offset: 0x004BB780
		private static SPAppPrincipalInfo CreateAppPrincipal(SPWeb web, AppPrincipalDefinition appPrincipalDefinition)
		{
			SecureString secureString = null;
			if (!string.IsNullOrEmpty(appPrincipalDefinition.AppSecret))
			{
				secureString = SPSecureString.FromString(appPrincipalDefinition.AppSecret);
			}
			return SPAppPrincipalPermissionsManager.CreateAppPrincipal(web, appPrincipalDefinition.AppId, appPrincipalDefinition.Title, SPAppPrincipalInfo.ParseCommaSeparatedEndpointAuthorities(appPrincipalDefinition.AppRealm), appPrincipalDefinition.AppRedirectUrl, appPrincipalDefinition.InternalApp, secureString, appPrincipalDefinition.AutoDeployedApp);
		}

		// Token: 0x0600BAEC RID: 47852 RVA: 0x004BD5E4 File Offset: 0x004BB7E4
		internal static void UpdateAppOnlyPolicy(SPAppPrincipalInfo appPrincipalInfo, SPWeb web, Guid productId, string fullPermissionXml)
		{
			SPAppPrincipalPermissionsManager spappPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(web);
			bool flag = false;
			if (SPAppApprovalUtility.IsAppPermissionRequestFlowEnabled(SPContext.Current))
			{
				flag = SPAppApprovalUtility.IsAppTenantRightRequestApproved(productId, fullPermissionXml, web);
				ULS.SendTraceTag(24511104U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Tenant rights request auto approved in GrantAppAccess(): {0}", new object[] { flag });
			}
			spappPrincipalPermissionsManager.UpdateAppOnlyPolicyCore(appPrincipalInfo, true, flag);
		}

		// Token: 0x0600BAED RID: 47853 RVA: 0x004BD640 File Offset: 0x004BB840
		private static SPAppPrincipalInfo UpdateAppPrincipal(AppRegistrationAdmin appRegistration, AppPrincipalDefinition appPrincipalDefinition)
		{
			SPAppPrincipalInfo spappPrincipalInfo = new SPAppPrincipalInfo(appPrincipalDefinition.AppId);
			spappPrincipalInfo.Title = appPrincipalDefinition.Title;
			spappPrincipalInfo.RedirectUrl = SPAppPrincipalInfo.CreateUri(appPrincipalDefinition.AppRedirectUrl);
			spappPrincipalInfo.SetEndpointAuthoritiesFromCommaSeparatedEndpointAuthorities(appPrincipalDefinition.AppRealm);
			appRegistration.AddOrUpdateApp(spappPrincipalInfo);
			return spappPrincipalInfo;
		}

		// Token: 0x0600BAEE RID: 47854 RVA: 0x004BD690 File Offset: 0x004BB890
		internal static void GrantPermissionToProviders(IEnumerable<SPAppPermissionProvider> providers, SPAppPrincipal appPrincipal, AppRegistrationAdmin appReg, bool addTenantScopedPermissions)
		{
			SPAppPrincipalInfo appPrincipalInfo = appPrincipal.AppPrincipalInfo;
			bool flag = !SPKillSwitch.IsActivated(AppPrincipalHelper.LogAppPermissionsCreation, "2/15/2018", "Log app permission creation");
			int num = 0;
			if (flag)
			{
				ULS.SendTraceTag(36246160U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Granting permission to providers");
			}
			foreach (SPAppPermissionProvider spappPermissionProvider in providers)
			{
				spappPermissionProvider.PermissionRequestContext.AppId = appPrincipalInfo.Name;
				spappPermissionProvider.PermissionRequestContext.AppPrincipal = appPrincipal;
				spappPermissionProvider.PermissionRequestContext.OnPermissionGranting(AppPrincipalHelper.s_EmptyAppPermissionArgs);
				if (flag)
				{
					num++;
				}
			}
			foreach (SPAppPermissionProvider spappPermissionProvider2 in providers)
			{
				spappPermissionProvider2.PermissionRequestContext.OnPermissionGrant(AppPrincipalHelper.s_EmptyAppPermissionArgs);
			}
			if (SPKillSwitch.IsActivated(AppPrincipalHelper.AlwaysCreateTenantPermissions, "2/15/2018", "Always create tenant permissions") || addTenantScopedPermissions)
			{
				if (flag)
				{
					ULS.SendTraceTag(36246161U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Granting tenant permissions to providers");
				}
				foreach (SPAppPermissionProvider spappPermissionProvider3 in providers)
				{
					if (spappPermissionProvider3.PermissionRequestContext.GetTenantScopedPermissions() != null)
					{
						appReg.PutAppPermission(new SPAppPrincipalTenantPermissionInfo(appPrincipalInfo, spappPermissionProvider3.GetType().GUID)
						{
							Perm = spappPermissionProvider3.PermissionRequestContext.GetTenantScopedPermissions()
						});
					}
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(36246162U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Granted permission to {0} providers", new object[] { num });
			}
		}

		// Token: 0x0600BAEF RID: 47855 RVA: 0x004BD860 File Offset: 0x004BBA60
		internal static ReadOnlyCollection<SPAppPermissionProvider> CreateProviders(string appId, string appPerms, bool bindGrantDelegatesWithoutUI, out XElement xePermissionRequests)
		{
			xePermissionRequests = SPAppPermissionProvider.CreatePermissionsXElement(appPerms);
			ReadOnlyCollection<SPAppPermissionProvider> readOnlyCollection = SPAppPermissionProvider.CreateProviders();
			foreach (SPAppPermissionProvider spappPermissionProvider in readOnlyCollection)
			{
				SPAppPermissionRequestContext spappPermissionRequestContext = new SPAppPermissionRequestContext();
				spappPermissionRequestContext.AppId = appId;
				spappPermissionRequestContext.PermissionRequestXml = xePermissionRequests;
				spappPermissionProvider.PermissionRequestContext = spappPermissionRequestContext;
				if (bindGrantDelegatesWithoutUI)
				{
					spappPermissionProvider.BindGrantDelegatesWithoutUI(spappPermissionRequestContext);
				}
			}
			return readOnlyCollection;
		}

		// Token: 0x0600BAF0 RID: 47856 RVA: 0x004BD90C File Offset: 0x004BBB0C
		internal static void GrantContentServicePermissions(SPWeb web, SPAppPermissionRequestContext appPermRequestContext, SPAppPrincipalPermissionKind? tenantPerm, SPAppPrincipalPermissionKind? sitePerm, SPAppPrincipalPermissionKind? webPerm, SPAppPrincipalPermissionKind? listPerm, Guid listId)
		{
			SPAppPrincipalPermissionsManager spappPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(web);
			AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(web);
			SPAppPrincipalInfo appInfo = appRegistrationAdmin.GetAppInfo(appPermRequestContext.AppId);
			if (tenantPerm != null)
			{
				SPAppPrincipalPermission spappPrincipalPermission = new SPAppPrincipalPermission(tenantPerm.Value);
				appPermRequestContext.SetTenantScopedPermissions(spappPrincipalPermission.ToBinary());
			}
			if (sitePerm != null)
			{
				spappPrincipalPermissionsManager.AddAppPrincipalToSite(appInfo, new SPAppPrincipalPermission(sitePerm.Value));
			}
			if (webPerm != null)
			{
				spappPrincipalPermissionsManager.AddAppPrincipalToWeb(appInfo, new SPAppPrincipalPermission(webPerm.Value));
			}
			bool flag = false;
			SPAppPrincipalWithContentPermissions appPrincipalAndPermissions = spappPrincipalPermissionsManager.GetAppPrincipalAndPermissions(appInfo.Name);
			if (appPrincipalAndPermissions != null)
			{
				SPAppPrincipalScopedPermission spappPrincipalScopedPermission = appPrincipalAndPermissions.Permissions.FirstOrDefault<SPAppPrincipalScopedPermission>((SPAppPrincipalScopedPermission scopePerm) => scopePerm.WebId == web.ID && scopePerm.ListId == Guid.Empty);
				if (spappPrincipalScopedPermission != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				spappPrincipalPermissionsManager.AddAppPrincipalToWeb(appInfo, new SPAppPrincipalPermission(SPAppPrincipalPermissionKind.Guest));
			}
			if (listPerm != null && listId != Guid.Empty)
			{
				SPList byId = web.Lists.GetById(listId);
				spappPrincipalPermissionsManager.AddAppPrincipalToList(appInfo, byId, new SPAppPrincipalPermission(listPerm.Value));
			}
		}

		// Token: 0x04006E26 RID: 28198
		private static Guid LogAppPrincipalDetails = new Guid("{33381C43-876D-4933-977C-4EAA15798C04}");

		// Token: 0x04006E27 RID: 28199
		internal static Guid LogAppPermissionsCreation = new Guid("{9792FE92-F4C1-4DC5-B285-68A5120EFC79}");

		// Token: 0x04006E28 RID: 28200
		private static Guid AlwaysCreateTenantPermissions = new Guid("{D92AE7EE-DD74-42A7-BB23-E5DCCF0B1C50}");

		// Token: 0x04006E29 RID: 28201
		private static SPAppPermissionRequestEventArgs s_EmptyAppPermissionArgs = new SPAppPermissionRequestEventArgs();
	}
}
