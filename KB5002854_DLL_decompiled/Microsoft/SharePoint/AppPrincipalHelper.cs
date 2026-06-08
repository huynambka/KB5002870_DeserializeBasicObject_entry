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

namespace Microsoft.SharePoint;

internal class AppPrincipalHelper
{
	private static Guid LogAppPrincipalDetails = new Guid("{33381C43-876D-4933-977C-4EAA15798C04}");

	internal static Guid LogAppPermissionsCreation = new Guid("{9792FE92-F4C1-4DC5-B285-68A5120EFC79}");

	private static Guid AlwaysCreateTenantPermissions = new Guid("{D92AE7EE-DD74-42A7-BB23-E5DCCF0B1C50}");

	private static SPAppPermissionRequestEventArgs s_EmptyAppPermissionArgs = new SPAppPermissionRequestEventArgs();

	internal static AppPrincipalDefinition GetAppInfoFromAppMetadataDetail(string title, string incomingPermissionXml, out string permissionXml)
	{
		AppPrincipalDefinition result = new AppPrincipalDefinition
		{
			Title = title
		};
		permissionXml = incomingPermissionXml;
		if (string.IsNullOrWhiteSpace(permissionXml))
		{
			permissionXml = SPAppPermissionProvider.EmptyPermissionRequestXml;
		}
		SPAppPermissionRequestXmlAppInfo sPAppPermissionRequestXmlAppInfo = SPAppPermissionProvider.ValidateAppPermissionRequestsAndExtractAppInfo(permissionXml);
		result.AppId = sPAppPermissionRequestXmlAppInfo.AppPrincipal;
		if (string.IsNullOrEmpty(result.AppId))
		{
			result.AppId = Guid.NewGuid().ToString("D");
		}
		result.InternalApp = sPAppPermissionRequestXmlAppInfo.InternalAppPrincipal;
		result.AutoDeployedApp = sPAppPermissionRequestXmlAppInfo.AutoDeployed;
		if (sPAppPermissionRequestXmlAppInfo.EndpointAuthorities.Count == 0 && !sPAppPermissionRequestXmlAppInfo.InternalAppPrincipal)
		{
			result.AppRealm = result.AppId;
		}
		else
		{
			result.AppRealm = SPAppPrincipalInfo.GetCommaSeparatedEndpointAuthorities(sPAppPermissionRequestXmlAppInfo.EndpointAuthorities);
		}
		if (!string.IsNullOrEmpty(sPAppPermissionRequestXmlAppInfo.RedirectUrl))
		{
			result.AppRedirectUrl = sPAppPermissionRequestXmlAppInfo.RedirectUrl;
		}
		else
		{
			result.AppRedirectUrl = string.Empty;
		}
		if (!string.IsNullOrEmpty(sPAppPermissionRequestXmlAppInfo.AppSecret))
		{
			result.AppSecret = sPAppPermissionRequestXmlAppInfo.AppSecret;
		}
		else
		{
			result.AppSecret = string.Empty;
		}
		result.AllowAppOnlyPolicy = sPAppPermissionRequestXmlAppInfo.AllowAppOnlyPolicy;
		return result;
	}

	internal static SPAppPrincipalInfo GetAppPrincipalInfo(AppPrincipalDefinition appPrincipalDefinition, SPWeb web, AppRegistrationAdmin appreg, bool createNewApp)
	{
		if (!SPKillSwitch.IsActivated(LogAppPrincipalDetails, "1/3/2018", "Kill switch for logging app principal details"))
		{
			ULS.SendTraceTag(34412435u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Getting app principal.  createNewApp: {0} AppId: {1} Title: {2} RedirectUrl: {3}", createNewApp, appPrincipalDefinition.AppId, appPrincipalDefinition.Title, appPrincipalDefinition.AppRedirectUrl);
		}
		if (createNewApp)
		{
			return CreateAppPrincipal(web, appPrincipalDefinition);
		}
		return UpdateAppPrincipal(appreg, appPrincipalDefinition);
	}

	private static SPAppPrincipalInfo CreateAppPrincipal(SPWeb web, AppPrincipalDefinition appPrincipalDefinition)
	{
		SecureString clientSecret = null;
		if (!string.IsNullOrEmpty(appPrincipalDefinition.AppSecret))
		{
			clientSecret = SPSecureString.FromString(appPrincipalDefinition.AppSecret);
		}
		return SPAppPrincipalPermissionsManager.CreateAppPrincipal(web, appPrincipalDefinition.AppId, appPrincipalDefinition.Title, SPAppPrincipalInfo.ParseCommaSeparatedEndpointAuthorities(appPrincipalDefinition.AppRealm), appPrincipalDefinition.AppRedirectUrl, appPrincipalDefinition.InternalApp, clientSecret, appPrincipalDefinition.AutoDeployedApp);
	}

	internal static void UpdateAppOnlyPolicy(SPAppPrincipalInfo appPrincipalInfo, SPWeb web, Guid productId, string fullPermissionXml)
	{
		SPAppPrincipalPermissionsManager sPAppPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(web);
		bool flag = false;
		if (SPAppApprovalUtility.IsAppPermissionRequestFlowEnabled(SPContext.Current))
		{
			flag = SPAppApprovalUtility.IsAppTenantRightRequestApproved(productId, fullPermissionXml, web);
			ULS.SendTraceTag(24511104u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Tenant rights request auto approved in GrantAppAccess(): {0}", flag);
		}
		sPAppPrincipalPermissionsManager.UpdateAppOnlyPolicyCore(appPrincipalInfo, allowAppOnlyPolicy: true, flag);
	}

	private static SPAppPrincipalInfo UpdateAppPrincipal(AppRegistrationAdmin appRegistration, AppPrincipalDefinition appPrincipalDefinition)
	{
		SPAppPrincipalInfo sPAppPrincipalInfo = new SPAppPrincipalInfo(appPrincipalDefinition.AppId);
		sPAppPrincipalInfo.Title = appPrincipalDefinition.Title;
		sPAppPrincipalInfo.RedirectUrl = SPAppPrincipalInfo.CreateUri(appPrincipalDefinition.AppRedirectUrl);
		sPAppPrincipalInfo.SetEndpointAuthoritiesFromCommaSeparatedEndpointAuthorities(appPrincipalDefinition.AppRealm);
		appRegistration.AddOrUpdateApp(sPAppPrincipalInfo);
		return sPAppPrincipalInfo;
	}

	internal static void GrantPermissionToProviders(IEnumerable<SPAppPermissionProvider> providers, SPAppPrincipal appPrincipal, AppRegistrationAdmin appReg, bool addTenantScopedPermissions)
	{
		SPAppPrincipalInfo appPrincipalInfo = appPrincipal.AppPrincipalInfo;
		bool flag = !SPKillSwitch.IsActivated(LogAppPermissionsCreation, "2/15/2018", "Log app permission creation");
		int num = 0;
		if (flag)
		{
			ULS.SendTraceTag(36246160u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Granting permission to providers");
		}
		foreach (SPAppPermissionProvider provider in providers)
		{
			provider.PermissionRequestContext.AppId = appPrincipalInfo.Name;
			provider.PermissionRequestContext.AppPrincipal = appPrincipal;
			provider.PermissionRequestContext.OnPermissionGranting(s_EmptyAppPermissionArgs);
			if (flag)
			{
				num++;
			}
		}
		foreach (SPAppPermissionProvider provider2 in providers)
		{
			provider2.PermissionRequestContext.OnPermissionGrant(s_EmptyAppPermissionArgs);
		}
		if (SPKillSwitch.IsActivated(AlwaysCreateTenantPermissions, "2/15/2018", "Always create tenant permissions") || addTenantScopedPermissions)
		{
			if (flag)
			{
				ULS.SendTraceTag(36246161u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Granting tenant permissions to providers");
			}
			foreach (SPAppPermissionProvider provider3 in providers)
			{
				if (provider3.PermissionRequestContext.GetTenantScopedPermissions() != null)
				{
					SPAppPrincipalTenantPermissionInfo sPAppPrincipalTenantPermissionInfo = new SPAppPrincipalTenantPermissionInfo(appPrincipalInfo, provider3.GetType().GUID);
					sPAppPrincipalTenantPermissionInfo.Perm = provider3.PermissionRequestContext.GetTenantScopedPermissions();
					appReg.PutAppPermission(sPAppPrincipalTenantPermissionInfo);
				}
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(36246162u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Granted permission to {0} providers", num);
		}
	}

	internal static ReadOnlyCollection<SPAppPermissionProvider> CreateProviders(string appId, string appPerms, bool bindGrantDelegatesWithoutUI, out XElement xePermissionRequests)
	{
		xePermissionRequests = SPAppPermissionProvider.CreatePermissionsXElement(appPerms);
		ReadOnlyCollection<SPAppPermissionProvider> readOnlyCollection = SPAppPermissionProvider.CreateProviders();
		foreach (SPAppPermissionProvider item in readOnlyCollection)
		{
			SPAppPermissionRequestContext sPAppPermissionRequestContext = new SPAppPermissionRequestContext();
			sPAppPermissionRequestContext.AppId = appId;
			sPAppPermissionRequestContext.PermissionRequestXml = xePermissionRequests;
			item.PermissionRequestContext = sPAppPermissionRequestContext;
			if (bindGrantDelegatesWithoutUI)
			{
				item.BindGrantDelegatesWithoutUI(sPAppPermissionRequestContext);
			}
		}
		return readOnlyCollection;
	}

	internal static void GrantContentServicePermissions(SPWeb web, SPAppPermissionRequestContext appPermRequestContext, SPAppPrincipalPermissionKind? tenantPerm, SPAppPrincipalPermissionKind? sitePerm, SPAppPrincipalPermissionKind? webPerm, SPAppPrincipalPermissionKind? listPerm, Guid listId)
	{
		SPAppPrincipalPermissionsManager sPAppPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(web);
		AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(web);
		SPAppPrincipalInfo appInfo = appRegistrationAdmin.GetAppInfo(appPermRequestContext.AppId);
		if (tenantPerm.HasValue)
		{
			SPAppPrincipalPermission sPAppPrincipalPermission = new SPAppPrincipalPermission(tenantPerm.Value);
			appPermRequestContext.SetTenantScopedPermissions(sPAppPrincipalPermission.ToBinary());
		}
		if (sitePerm.HasValue)
		{
			sPAppPrincipalPermissionsManager.AddAppPrincipalToSite(appInfo, new SPAppPrincipalPermission(sitePerm.Value));
		}
		if (webPerm.HasValue)
		{
			sPAppPrincipalPermissionsManager.AddAppPrincipalToWeb(appInfo, new SPAppPrincipalPermission(webPerm.Value));
		}
		bool flag = false;
		SPAppPrincipalWithContentPermissions appPrincipalAndPermissions = sPAppPrincipalPermissionsManager.GetAppPrincipalAndPermissions(appInfo.Name);
		if (appPrincipalAndPermissions != null)
		{
			SPAppPrincipalScopedPermission sPAppPrincipalScopedPermission = appPrincipalAndPermissions.Permissions.FirstOrDefault((SPAppPrincipalScopedPermission scopePerm) => scopePerm.WebId == web.ID && scopePerm.ListId == Guid.Empty);
			if (sPAppPrincipalScopedPermission != null)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			sPAppPrincipalPermissionsManager.AddAppPrincipalToWeb(appInfo, new SPAppPrincipalPermission(SPAppPrincipalPermissionKind.Guest));
		}
		if (listPerm.HasValue && listId != Guid.Empty)
		{
			SPList byId = web.Lists.GetById(listId);
			sPAppPrincipalPermissionsManager.AddAppPrincipalToList(appInfo, byId, new SPAppPrincipalPermission(listPerm.Value));
		}
	}
}
