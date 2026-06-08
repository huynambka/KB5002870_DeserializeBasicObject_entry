using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020038A9 RID: 14505
	internal class AppRegistrationAdmin : AppRegistration
	{
		// Token: 0x060219C9 RID: 137673 RVA: 0x00BBACDF File Offset: 0x00BB8EDF
		public AppRegistrationAdmin(SPWeb web)
			: base((web == null) ? null : SPServiceContext.GetContext(web.Site))
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.m_web = web;
		}

		// Token: 0x060219CA RID: 137674 RVA: 0x00BBAD10 File Offset: 0x00BB8F10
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
			this.CheckPermission();
			appInfo.EnsureAppPrincipalRealm(this.m_web);
			AppManagementServiceApplicationProxy proxy = base.GetProxy();
			using (new SPServiceContextScope(base.ServiceContext))
			{
				proxy.PutApp(appInfo);
			}
		}

		// Token: 0x060219CB RID: 137675 RVA: 0x00BBADA4 File Offset: 0x00BB8FA4
		public void PutAppPermission(SPAppPrincipalTenantPermissionInfo perm)
		{
			if (perm == null)
			{
				throw new ArgumentNullException("perm");
			}
			this.CheckPermission();
			AppManagementServiceApplicationProxy proxy = base.GetProxy();
			using (new SPServiceContextScope(base.ServiceContext))
			{
				proxy.PutAppPermission(perm);
			}
		}

		// Token: 0x060219CC RID: 137676 RVA: 0x00BBADFC File Offset: 0x00BB8FFC
		public void RemoveAppPermission(string appId, Guid? providerTypeId)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			this.CheckPermission();
			AppManagementServiceApplicationProxy proxy = base.GetProxy();
			using (new SPServiceContextScope(base.ServiceContext))
			{
				proxy.RemoveAppPermission(appId, providerTypeId);
			}
		}

		// Token: 0x060219CD RID: 137677 RVA: 0x00BBAE5C File Offset: 0x00BB905C
		internal void UpdateAllowAppOnlyPolicy(string appId, bool allowAppOnlyPolicy)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			this.CheckPermission();
			AppManagementServiceApplicationProxy proxy = base.GetProxy();
			using (new SPServiceContextScope(base.ServiceContext))
			{
				proxy.UpdateAppPrincipalFlags(appId, SPAppPrincipalFlag.AllowAppOnlyPolicy, allowAppOnlyPolicy);
			}
		}

		// Token: 0x060219CE RID: 137678 RVA: 0x00BBAEBC File Offset: 0x00BB90BC
		internal void UpdateDeletedFlag(string appId, bool deleted)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			this.CheckPermission();
			AppManagementServiceApplicationProxy proxy = base.GetProxy();
			using (new SPServiceContextScope(base.ServiceContext))
			{
				proxy.UpdateAppPrincipalFlags(appId, SPAppPrincipalFlag.Deleted, deleted);
			}
		}

		// Token: 0x060219CF RID: 137679 RVA: 0x00BBAF1C File Offset: 0x00BB911C
		internal void UpdateAppDeploymentData(string appId, Guid? appInstanceId, string deploymentData)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			if (appInstanceId == null)
			{
				deploymentData = null;
			}
			this.CheckPermission();
			AppManagementServiceApplicationProxy proxy = base.GetProxy();
			using (new SPServiceContextScope(base.ServiceContext))
			{
				proxy.UpdateAppPrincipalAppDeploymentData(appId, appInstanceId, deploymentData);
			}
		}

		// Token: 0x060219D0 RID: 137680 RVA: 0x00BBAF88 File Offset: 0x00BB9188
		internal static void ClearAppDeploymentData(string appId, Guid appInstanceId)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			if (SPServiceContext.Current == null)
			{
				ULS.SendTraceTag(2196564U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "There is no service context. Deployment data for (AppId={0}, AppInstanceId={1}) is not removed from app management database", new object[]
				{
					appId,
					appInstanceId.ToString()
				});
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoServiceContext", new object[0]));
			}
			AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			proxy.ClearAppPrincipalAppDeploymentData(appId, appInstanceId);
		}

		// Token: 0x060219D1 RID: 137681 RVA: 0x00BBB018 File Offset: 0x00BB9218
		internal static void PutAppPrincipalAppInstance(string appId, Guid appInstanceId, Guid productId, string assetId, string contentMarket, SPAppSource appSource)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			if (SPServiceContext.Current == null)
			{
				ULS.SendTraceTag(2196565U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "There is no service context. (AppId={0}, AppInstanceId={1}) pair is not added to app management database", new object[]
				{
					appId,
					appInstanceId.ToString()
				});
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoServiceContext", new object[0]));
			}
			AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			proxy.PutAppPrincipalAppInstance(appId, appInstanceId, productId, assetId, contentMarket, appSource);
		}

		// Token: 0x060219D2 RID: 137682 RVA: 0x00BBB0AC File Offset: 0x00BB92AC
		internal static void RemoveAppPrincipalAppInstancePerms(string appId, Guid appInstanceId)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			if (SPServiceContext.Current == null)
			{
				ULS.SendTraceTag(2196566U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "There is no service context. (AppId={0}, AppInstanceId={1}) pair is not removed from app management database", new object[]
				{
					appId,
					appInstanceId.ToString()
				});
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoServiceContext", new object[0]));
			}
			AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			proxy.RemoveAppPrincipalAppInstancePerms(appId, appInstanceId);
		}

		// Token: 0x060219D3 RID: 137683 RVA: 0x00BBB139 File Offset: 0x00BB9339
		internal static void SuperuserUpdateAppPrincipalFlags(SPServiceContext serviceContext, string appId, SPAppPrincipalFlag flag, bool setOrClearFlags)
		{
			SPAppAdministrationSecurityContext.DemandFarmAdminRights();
			AppRegistrationAdmin.UpdateAppPrincipalFlags(serviceContext, appId, flag, setOrClearFlags);
		}

		// Token: 0x060219D4 RID: 137684 RVA: 0x00BBB149 File Offset: 0x00BB9349
		public void UpdateAppPrincipalFlags(string appId, SPAppPrincipalFlag flag, bool setOrClearFlags)
		{
			if (appId == null)
			{
				throw new ArgumentNullException("appId");
			}
			this.CheckPermission();
			AppRegistrationAdmin.UpdateAppPrincipalFlags(base.ServiceContext, appId, flag, setOrClearFlags);
		}

		// Token: 0x060219D5 RID: 137685 RVA: 0x00BBB170 File Offset: 0x00BB9370
		public static bool IsAppIdDisabled(string appId)
		{
			if (SPClaimEncodingManager.IsEncodedClaim(appId))
			{
				appId = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(appId);
			}
			Guid guid;
			if (!Guid.TryParse(appId, out guid))
			{
				return false;
			}
			SPAppStateQueryJobDefinition child = SPFarm.LocalOrThrow.TimerService.GetChild<SPAppStateQueryJobDefinition>("job-spapp-statequery");
			if (child == null)
			{
				return false;
			}
			SPAppStateTimerJobState timerJobState = child.TimerJobState;
			return timerJobState.RevokedClientIds.Contains(guid);
		}

		// Token: 0x060219D6 RID: 137686 RVA: 0x00BBB1CC File Offset: 0x00BB93CC
		private void CheckPermission()
		{
			if (!SPAppAdministrationSecurityContext.IsUserWebAdminIgnoreAcp(this.m_web) && !this.IsAdminScope())
			{
				SPUtility.HandleAccessDenied(new UnauthorizedAccessException());
			}
		}

		// Token: 0x060219D7 RID: 137687 RVA: 0x00BBB1ED File Offset: 0x00BB93ED
		private bool IsAdminScope()
		{
			return this.m_web.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration || SPFarm.Local.CurrentUserIsAdministrator();
		}

		// Token: 0x060219D8 RID: 137688 RVA: 0x00BBB210 File Offset: 0x00BB9410
		private static void UpdateAppPrincipalFlags(SPServiceContext serviceContext, string appId, SPAppPrincipalFlag flag, bool setOrClearFlags)
		{
			AppManagementServiceApplicationProxy proxy = AppRegistration.GetProxy(serviceContext);
			using (new SPServiceContextScope(serviceContext))
			{
				proxy.UpdateAppPrincipalFlags(appId, flag, setOrClearFlags);
			}
		}

		// Token: 0x060219D9 RID: 137689 RVA: 0x00BBB250 File Offset: 0x00BB9450
		internal static void LogAppPermissionInformation(SPWeb web, string message, SPAuditEventType eventType)
		{
			if (string.IsNullOrWhiteSpace(message))
			{
				return;
			}
			if (web != null)
			{
				SPAudit.WriteAuditEvent(web, web.Url, SPAuditItemType.Site, eventType, "AppPermissions", "AppAuthorization", message);
			}
		}

		// Token: 0x060219DA RID: 137690 RVA: 0x00BBB278 File Offset: 0x00BB9478
		internal static bool IsAppAuditEnabled(SPSite site)
		{
			bool flag = false;
			if (site != null && (site.Audit.AuditFlags & SPAuditMaskType.SecurityChange) != SPAuditMaskType.None)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0401B0DB RID: 110811
		private SPWeb m_web;
	}
}
