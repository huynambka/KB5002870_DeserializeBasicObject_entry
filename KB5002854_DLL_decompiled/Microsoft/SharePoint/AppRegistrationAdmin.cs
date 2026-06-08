using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class AppRegistrationAdmin : AppRegistration
{
	private SPWeb m_web;

	public AppRegistrationAdmin(SPWeb web)
		: base((web == null) ? null : SPServiceContext.GetContext(web.Site))
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		m_web = web;
	}

	public void AddOrUpdateApp(SPAppPrincipalInfo appInfo)
	{
		if (appInfo == null)
		{
			throw new ArgumentNullException("appInfo");
		}
		if (string.IsNullOrEmpty(appInfo.Name))
		{
			throw SPUtility.GetStandardArgumentException("appInfo.Id");
		}
		if (string.IsNullOrEmpty(appInfo.Title))
		{
			throw SPUtility.GetStandardArgumentException("appInfo.Title");
		}
		CheckPermission();
		appInfo.EnsureAppPrincipalRealm(m_web);
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(base.ServiceContext))
		{
			proxy.PutApp(appInfo);
		}
	}

	public void PutAppPermission(SPAppPrincipalTenantPermissionInfo perm)
	{
		if (perm == null)
		{
			throw new ArgumentNullException("perm");
		}
		CheckPermission();
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(base.ServiceContext))
		{
			proxy.PutAppPermission(perm);
		}
	}

	public void RemoveAppPermission(string appId, Guid? providerTypeId)
	{
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		CheckPermission();
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(base.ServiceContext))
		{
			proxy.RemoveAppPermission(appId, providerTypeId);
		}
	}

	internal void UpdateAllowAppOnlyPolicy(string appId, bool allowAppOnlyPolicy)
	{
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		CheckPermission();
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(base.ServiceContext))
		{
			proxy.UpdateAppPrincipalFlags(appId, SPAppPrincipalFlag.AllowAppOnlyPolicy, allowAppOnlyPolicy);
		}
	}

	internal void UpdateDeletedFlag(string appId, bool deleted)
	{
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		CheckPermission();
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(base.ServiceContext))
		{
			proxy.UpdateAppPrincipalFlags(appId, SPAppPrincipalFlag.Deleted, deleted);
		}
	}

	internal void UpdateAppDeploymentData(string appId, Guid? appInstanceId, string deploymentData)
	{
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		if (!appInstanceId.HasValue)
		{
			deploymentData = null;
		}
		CheckPermission();
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(base.ServiceContext))
		{
			proxy.UpdateAppPrincipalAppDeploymentData(appId, appInstanceId, deploymentData);
		}
	}

	internal static void ClearAppDeploymentData(string appId, Guid appInstanceId)
	{
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		if (SPServiceContext.Current == null)
		{
			ULS.SendTraceTag(2196564u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "There is no service context. Deployment data for (AppId={0}, AppInstanceId={1}) is not removed from app management database", appId, appInstanceId.ToString());
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoServiceContext"));
		}
		AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		proxy.ClearAppPrincipalAppDeploymentData(appId, appInstanceId);
	}

	internal static void PutAppPrincipalAppInstance(string appId, Guid appInstanceId, Guid productId, string assetId, string contentMarket, SPAppSource appSource)
	{
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		if (SPServiceContext.Current == null)
		{
			ULS.SendTraceTag(2196565u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "There is no service context. (AppId={0}, AppInstanceId={1}) pair is not added to app management database", appId, appInstanceId.ToString());
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoServiceContext"));
		}
		AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		proxy.PutAppPrincipalAppInstance(appId, appInstanceId, productId, assetId, contentMarket, appSource);
	}

	internal static void RemoveAppPrincipalAppInstancePerms(string appId, Guid appInstanceId)
	{
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		if (SPServiceContext.Current == null)
		{
			ULS.SendTraceTag(2196566u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "There is no service context. (AppId={0}, AppInstanceId={1}) pair is not removed from app management database", appId, appInstanceId.ToString());
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoServiceContext"));
		}
		AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		proxy.RemoveAppPrincipalAppInstancePerms(appId, appInstanceId);
	}

	internal static void SuperuserUpdateAppPrincipalFlags(SPServiceContext serviceContext, string appId, SPAppPrincipalFlag flag, bool setOrClearFlags)
	{
		SPAppAdministrationSecurityContext.DemandFarmAdminRights();
		UpdateAppPrincipalFlags(serviceContext, appId, flag, setOrClearFlags);
	}

	public void UpdateAppPrincipalFlags(string appId, SPAppPrincipalFlag flag, bool setOrClearFlags)
	{
		if (appId == null)
		{
			throw new ArgumentNullException("appId");
		}
		CheckPermission();
		UpdateAppPrincipalFlags(base.ServiceContext, appId, flag, setOrClearFlags);
	}

	public static bool IsAppIdDisabled(string appId)
	{
		if (SPClaimEncodingManager.IsEncodedClaim(appId))
		{
			appId = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(appId);
		}
		if (!Guid.TryParse(appId, out var result))
		{
			return false;
		}
		SPAppStateQueryJobDefinition child = SPFarm.LocalOrThrow.TimerService.GetChild<SPAppStateQueryJobDefinition>("job-spapp-statequery");
		if (child == null)
		{
			return false;
		}
		SPAppStateTimerJobState timerJobState = child.TimerJobState;
		return timerJobState.RevokedClientIds.Contains(result);
	}

	private void CheckPermission()
	{
		if (!SPAppAdministrationSecurityContext.IsUserWebAdminIgnoreAcp(m_web) && !IsAdminScope())
		{
			SPUtility.HandleAccessDenied(new UnauthorizedAccessException());
		}
	}

	private bool IsAdminScope()
	{
		if (m_web.Site.AdministrationSiteType != SPAdministrationSiteType.TenantAdministration)
		{
			return SPFarm.Local.CurrentUserIsAdministrator();
		}
		return true;
	}

	private static void UpdateAppPrincipalFlags(SPServiceContext serviceContext, string appId, SPAppPrincipalFlag flag, bool setOrClearFlags)
	{
		AppManagementServiceApplicationProxy proxy = AppRegistration.GetProxy(serviceContext);
		using (new SPServiceContextScope(serviceContext))
		{
			proxy.UpdateAppPrincipalFlags(appId, flag, setOrClearFlags);
		}
	}

	internal static void LogAppPermissionInformation(SPWeb web, string message, SPAuditEventType eventType)
	{
		if (!string.IsNullOrWhiteSpace(message) && web != null)
		{
			SPAudit.WriteAuditEvent(web, web.Url, SPAuditItemType.Site, eventType, "AppPermissions", "AppAuthorization", message);
		}
	}

	internal static bool IsAppAuditEnabled(SPSite site)
	{
		bool result = false;
		if (site != null && (site.Audit.AuditFlags & SPAuditMaskType.SecurityChange) != SPAuditMaskType.None)
		{
			result = true;
		}
		return result;
	}
}
