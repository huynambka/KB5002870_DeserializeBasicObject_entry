using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200127C RID: 4732
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppPrincipalPermissionsManager
	{
		// Token: 0x0600BB4A RID: 47946 RVA: 0x004BF02F File Offset: 0x004BD22F
		public SPAppPrincipalPermissionsManager(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.m_web = web;
		}

		// Token: 0x0600BB4B RID: 47947 RVA: 0x004BF04C File Offset: 0x004BD24C
		internal void EnsureInSite(SPAppPrincipalInfo appInfo)
		{
			appInfo.EnsureAppPrincipalRealm(this.m_web);
			SPAppPrincipalPermissionsManager.EnsureInSite(appInfo, this.m_web.Site);
		}

		// Token: 0x0600BB4C RID: 47948 RVA: 0x004BF06C File Offset: 0x004BD26C
		internal static void EnsureInSite(SPAppPrincipalInfo appInfo, SPSite site)
		{
			if (appInfo == null)
			{
				throw new ArgumentNullException("appInfo");
			}
			if (appInfo.SiteId != site.ID || appInfo.SiteAppPrincipalId == 0)
			{
				if ((appInfo.Source & SPAppPrincipalInfoSource.AppManagementDatabase) == SPAppPrincipalInfoSource.None)
				{
					SPAppPrincipalInfo appInfo2 = new AppRegistration(SPServiceContext.GetContext(site)).GetAppInfo(appInfo.Name);
					appInfo.CopyFrom(appInfo2);
				}
				SqlParameter sqlParameter;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecAddAppPrincipal(new Guid?(site.ID), appInfo.Name, appInfo.Title, out sqlParameter))
				{
					site.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue != 0)
					{
						ULS.SendTraceTag(1345430U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Unexpected return value {0} from proc_SecAddAppPrincipal when add app name={1}, title={2}", new object[] { spsqlCommand.ReturnValue, appInfo.Name, appInfo.Title });
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "GenericUnexpectedError", new object[0]));
					}
					appInfo.SiteId = site.ID;
					appInfo.SiteAppPrincipalId = (int)sqlParameter.Value;
				}
			}
		}

		// Token: 0x0600BB4D RID: 47949 RVA: 0x004BF19C File Offset: 0x004BD39C
		public void UpdateAppOnlyPolicy(SPAppPrincipal appPrincipal, bool allowAppOnlyPolicy)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			this.UpdateAppOnlyPolicy(appPrincipal.AppPrincipalInfo, allowAppOnlyPolicy);
		}

		// Token: 0x0600BB4E RID: 47950 RVA: 0x004BF1BC File Offset: 0x004BD3BC
		internal void UpdateAppOnlyPolicyCore(SPAppPrincipalInfo appPrincipal, bool allowAppOnlyPolicy, bool tenantRightsAutoApproved)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			if (allowAppOnlyPolicy)
			{
				if ((appPrincipal.Flag & 4) == 4)
				{
					return;
				}
			}
			else if ((appPrincipal.Flag & 4) == 0)
			{
				return;
			}
			appPrincipal.EnsureAppPrincipalRealm(this.m_web);
			this.DemandSiteAdmin();
			AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(this.m_web);
			SPAppPrincipalWithTenantPermissions appPermissions = appRegistrationAdmin.GetAppPermissions(appPrincipal.Name, null, true);
			if (appPermissions.Permissions.Count > 0 && !tenantRightsAutoApproved)
			{
				this.DemandTenantAdmin();
			}
			appRegistrationAdmin.UpdateAllowAppOnlyPolicy(appPrincipal.Name, allowAppOnlyPolicy);
		}

		// Token: 0x0600BB4F RID: 47951 RVA: 0x004BF24A File Offset: 0x004BD44A
		internal void UpdateAppOnlyPolicy(SPAppPrincipalInfo appPrincipal, bool allowAppOnlyPolicy)
		{
			this.UpdateAppOnlyPolicyCore(appPrincipal, allowAppOnlyPolicy, false);
		}

		// Token: 0x0600BB50 RID: 47952 RVA: 0x004BF255 File Offset: 0x004BD455
		public void AddSiteSubscriptionPermission(SPAppPrincipal appPrincipal, Guid providerTypeId, SPAppPrincipalPermissionKind permission)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			this.AddSiteSubscriptionPermission(appPrincipal.AppPrincipalInfo, providerTypeId, permission);
		}

		// Token: 0x0600BB51 RID: 47953 RVA: 0x004BF273 File Offset: 0x004BD473
		public void AddSiteSubscriptionPermission(SPAppPrincipal appPrincipal, Guid providerTypeId, byte[] permission)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			this.AddSiteSubscriptionPermission(appPrincipal.AppPrincipalInfo, providerTypeId, permission);
		}

		// Token: 0x0600BB52 RID: 47954 RVA: 0x004BF294 File Offset: 0x004BD494
		internal void AddSiteSubscriptionPermission(SPAppPrincipalInfo appPrincipal, Guid providerTypeId, SPAppPrincipalPermissionKind permission)
		{
			SPAppPrincipalPermission spappPrincipalPermission = new SPAppPrincipalPermission(permission);
			byte[] array = spappPrincipalPermission.ToBinary();
			this.AddSiteSubscriptionPermission(appPrincipal, providerTypeId, array);
		}

		// Token: 0x0600BB53 RID: 47955 RVA: 0x004BF2B8 File Offset: 0x004BD4B8
		internal void AddSiteSubscriptionPermission(SPAppPrincipalInfo appPrincipal, Guid providerTypeId, byte[] permission)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			appPrincipal.EnsureAppPrincipalRealm(this.m_web);
			this.DemandSiteAdmin();
			this.DemandTenantAdmin();
			AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(this.m_web);
			appRegistrationAdmin.PutAppPermission(new SPAppPrincipalTenantPermissionInfo(appPrincipal, providerTypeId)
			{
				Perm = permission
			});
		}

		// Token: 0x0600BB54 RID: 47956 RVA: 0x004BF30D File Offset: 0x004BD50D
		public void RemoveSiteSubscriptionPermission(SPAppPrincipal appPrincipal, Guid providerTypeId)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			this.RemoveSiteSubscriptionPermission(appPrincipal.AppPrincipalInfo, providerTypeId);
		}

		// Token: 0x0600BB55 RID: 47957 RVA: 0x004BF32C File Offset: 0x004BD52C
		internal void RemoveSiteSubscriptionPermission(SPAppPrincipalInfo appPrincipal, Guid providerTypeId)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			appPrincipal.EnsureAppPrincipalRealm(this.m_web);
			this.DemandSiteAdmin();
			this.DemandTenantAdmin();
			AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(this.m_web);
			appRegistrationAdmin.RemoveAppPermission(appPrincipal.Name, new Guid?(providerTypeId));
		}

		// Token: 0x0600BB56 RID: 47958 RVA: 0x004BF37D File Offset: 0x004BD57D
		public void AddSiteSubscriptionContentPermission(SPAppPrincipal appPrincipal, SPAppPrincipalPermissionKind permission)
		{
			this.AddSiteSubscriptionContentPermission(appPrincipal.AppPrincipalInfo, permission);
		}

		// Token: 0x0600BB57 RID: 47959 RVA: 0x004BF38C File Offset: 0x004BD58C
		internal void AddSiteSubscriptionContentPermission(SPAppPrincipalInfo appPrincipal, SPAppPrincipalPermissionKind permission)
		{
			this.AddSiteSubscriptionPermission(appPrincipal, new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"), permission);
		}

		// Token: 0x0600BB58 RID: 47960 RVA: 0x004BF3A0 File Offset: 0x004BD5A0
		public void RemoveSiteSubscriptionContentPermission(SPAppPrincipal appPrincipal)
		{
			this.RemoveSiteSubscriptionContentPermission(appPrincipal.AppPrincipalInfo);
		}

		// Token: 0x0600BB59 RID: 47961 RVA: 0x004BF3AE File Offset: 0x004BD5AE
		internal void RemoveSiteSubscriptionContentPermission(SPAppPrincipalInfo appPrincipal)
		{
			this.RemoveSiteSubscriptionPermission(appPrincipal, new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"));
		}

		// Token: 0x0600BB5A RID: 47962 RVA: 0x004BF3C1 File Offset: 0x004BD5C1
		public void AddAppPrincipalToSite(SPAppPrincipal appPrincipal, SPAppPrincipalPermissionKind permission)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			this.AddAppPrincipalToSite(appPrincipal.AppPrincipalInfo, permission);
		}

		// Token: 0x0600BB5B RID: 47963 RVA: 0x004BF3DE File Offset: 0x004BD5DE
		internal void AddAppPrincipalToSite(SPAppPrincipalInfo appPrincipal, SPAppPrincipalPermissionKind permission)
		{
			appPrincipal.EnsureAppPrincipalRealm(this.m_web);
			this.AddAppPrincipalToSite(appPrincipal, new SPAppPrincipalPermission(permission));
		}

		// Token: 0x0600BB5C RID: 47964 RVA: 0x004BF3FC File Offset: 0x004BD5FC
		internal void AddAppPrincipalToSite(SPAppPrincipalInfo appPrincipal, SPAppPrincipalPermission permission)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			appPrincipal.EnsureAppPrincipalRealm(this.m_web);
			this.DemandSiteAdmin();
			this.EnsureInSite(appPrincipal);
			this.AddOrUpdateAppPrincipalScopePerm(appPrincipal.SiteAppPrincipalId, appPrincipal.Name, Guid.Empty, Guid.Empty, permission.ToStorage());
		}

		// Token: 0x0600BB5D RID: 47965 RVA: 0x004BF452 File Offset: 0x004BD652
		public void RemoveAppPrincipalPermissionFromSite(SPAppPrincipal appPrincipal, bool removePermissionsFromSubtree)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			this.RemoveAppPrincipalPermissionFromSite(appPrincipal.AppPrincipalInfo, removePermissionsFromSubtree);
		}

		// Token: 0x0600BB5E RID: 47966 RVA: 0x004BF470 File Offset: 0x004BD670
		internal void RemoveAppPrincipalPermissionFromSite(SPAppPrincipalInfo appPrincipal, bool removePermissionsFromSubtree)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			appPrincipal.EnsureAppPrincipalRealm(this.m_web);
			this.DemandSiteAdmin();
			if (removePermissionsFromSubtree)
			{
				this.RemoveAppPrincipalScopePerm(appPrincipal.Name, null, null);
				return;
			}
			this.RemoveAppPrincipalScopePerm(appPrincipal.Name, new Guid?(Guid.Empty), new Guid?(Guid.Empty));
		}

		// Token: 0x0600BB5F RID: 47967 RVA: 0x004BF4DF File Offset: 0x004BD6DF
		public void AddAppPrincipalToWeb(SPAppPrincipal appPrincipal, SPAppPrincipalPermissionKind permission)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			this.AddAppPrincipalToWeb(appPrincipal.AppPrincipalInfo, permission);
		}

		// Token: 0x0600BB60 RID: 47968 RVA: 0x004BF4FC File Offset: 0x004BD6FC
		internal void AddAppPrincipalToWeb(SPAppPrincipalInfo appPrincipal, SPAppPrincipalPermissionKind permission)
		{
			appPrincipal.EnsureAppPrincipalRealm(this.m_web);
			this.AddAppPrincipalToWeb(appPrincipal, new SPAppPrincipalPermission(permission));
		}

		// Token: 0x0600BB61 RID: 47969 RVA: 0x004BF518 File Offset: 0x004BD718
		internal void AddAppInstanceAppPrincipalToAppWeb(Guid appInstanceId)
		{
			this.DemandWebAdmin();
			SPAppInstance appInstanceById = this.m_web.GetAppInstanceById(appInstanceId);
			if (appInstanceById.AppWebRelativeUrl == null)
			{
				return;
			}
			string text = appInstanceById.AppWebRelativeUrl.ToString();
			Guid id;
			using (SPWeb spweb = this.m_web.Site.OpenWeb(text))
			{
				id = spweb.ID;
			}
			SPAppPrincipalInfo spappPrincipalInfo = new SPAppPrincipalInfo(appInstanceById.AppPrincipalId);
			spappPrincipalInfo.EnsureAppPrincipalRealm(this.m_web);
			this.EnsureInSite(spappPrincipalInfo);
			this.AddOrUpdateAppPrincipalScopePerm(spappPrincipalInfo.SiteAppPrincipalId, spappPrincipalInfo.Name, id, Guid.Empty, 5);
		}

		// Token: 0x0600BB62 RID: 47970 RVA: 0x004BF5C8 File Offset: 0x004BD7C8
		internal void AddAppPrincipalToWeb(SPAppPrincipalInfo appPrincipal, SPAppPrincipalPermission permission)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			appPrincipal.EnsureAppPrincipalRealm(this.m_web);
			this.DemandWebAdmin();
			this.EnsureInSite(appPrincipal);
			if (!SPKillSwitch.IsActivated(AppPrincipalHelper.LogAppPermissionsCreation, "2/15/2018", "Log app permission creation"))
			{
				ULS.SendTraceTag(36246163U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Adding permisison {0} to web {1}", new object[]
				{
					permission.PermissionKind.ToString(),
					this.m_web.ID
				});
			}
			this.AddOrUpdateAppPrincipalScopePerm(appPrincipal.SiteAppPrincipalId, appPrincipal.Name, this.m_web.ID, Guid.Empty, permission.ToStorage());
		}

		// Token: 0x0600BB63 RID: 47971 RVA: 0x004BF67E File Offset: 0x004BD87E
		public void RemoveAppPrincipalPermissionFromWeb(SPAppPrincipal appPrincipal, bool removePermissionFromSubtree)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			this.RemoveAppPrincipalPermissionFromWeb(appPrincipal.AppPrincipalInfo, removePermissionFromSubtree);
		}

		// Token: 0x0600BB64 RID: 47972 RVA: 0x004BF69C File Offset: 0x004BD89C
		internal void RemoveAppPrincipalPermissionFromWeb(SPAppPrincipalInfo appPrincipal, bool removePermissionFromSubtree)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			appPrincipal.EnsureAppPrincipalRealm(this.m_web);
			this.DemandWebAdmin();
			if (removePermissionFromSubtree)
			{
				this.RemoveAppPrincipalScopePerm(appPrincipal.Name, new Guid?(this.m_web.ID), null);
				return;
			}
			this.RemoveAppPrincipalScopePerm(appPrincipal.Name, new Guid?(this.m_web.ID), new Guid?(Guid.Empty));
		}

		// Token: 0x0600BB65 RID: 47973 RVA: 0x004BF718 File Offset: 0x004BD918
		public void AddAppPrincipalToList(SPAppPrincipal appPrincipal, SPList list, SPAppPrincipalPermissionKind permission)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			this.AddAppPrincipalToList(appPrincipal.AppPrincipalInfo, list, permission);
		}

		// Token: 0x0600BB66 RID: 47974 RVA: 0x004BF736 File Offset: 0x004BD936
		internal void AddAppPrincipalToList(SPAppPrincipalInfo appPrincipal, SPList list, SPAppPrincipalPermissionKind permission)
		{
			appPrincipal.EnsureAppPrincipalRealm(this.m_web);
			this.AddAppPrincipalToList(appPrincipal, list, new SPAppPrincipalPermission(permission));
		}

		// Token: 0x0600BB67 RID: 47975 RVA: 0x004BF754 File Offset: 0x004BD954
		internal void AddAppPrincipalToList(SPAppPrincipalInfo appPrincipal, SPList list, SPAppPrincipalPermission permission)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			appPrincipal.EnsureAppPrincipalRealm(this.m_web);
			this.DemandListAdmin(list);
			this.EnsureInSite(appPrincipal);
			this.AddOrUpdateAppPrincipalScopePerm(appPrincipal.SiteAppPrincipalId, appPrincipal.Name, list.ParentWeb.ID, list.ID, permission.ToStorage());
		}

		// Token: 0x0600BB68 RID: 47976 RVA: 0x004BF7C0 File Offset: 0x004BD9C0
		public void RemoveAppPrincipalPermissionFromList(SPAppPrincipal appPrincipal, SPList list)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			this.RemoveAppPrincipalPermissionFromList(appPrincipal.AppPrincipalInfo, list);
		}

		// Token: 0x0600BB69 RID: 47977 RVA: 0x004BF7E0 File Offset: 0x004BD9E0
		internal void RemoveAppPrincipalPermissionFromList(SPAppPrincipalInfo appPrincipal, SPList list)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			appPrincipal.EnsureAppPrincipalRealm(this.m_web);
			this.DemandListAdmin(list);
			this.RemoveAppPrincipalScopePerm(appPrincipal.Name, new Guid?(this.m_web.ID), new Guid?(list.ID));
		}

		// Token: 0x0600BB6A RID: 47978 RVA: 0x004BF844 File Offset: 0x004BDA44
		public SPAppPrincipalPermissionKind GetAppPrincipalSiteSubscriptionContentPermission(SPAppPrincipal appPrincipal)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			byte[] appPrincipalSiteSubscriptionPermission = this.GetAppPrincipalSiteSubscriptionPermission(appPrincipal, new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"));
			if (appPrincipalSiteSubscriptionPermission == null)
			{
				return SPAppPrincipalPermissionKind.None;
			}
			return SPAppPrincipalPermission.FromBinary(appPrincipalSiteSubscriptionPermission).PermissionKind;
		}

		// Token: 0x0600BB6B RID: 47979 RVA: 0x004BF89C File Offset: 0x004BDA9C
		public byte[] GetAppPrincipalSiteSubscriptionPermission(SPAppPrincipal appPrincipal, Guid appPermissionProviderId)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			AppRegistration appRegistration = new AppRegistration(SPServiceContext.GetContext(this.m_web.Site));
			SPAppPrincipalWithTenantPermissions appPermissions = appRegistration.GetAppPermissions(appPrincipal.AppPrincipalInfo.Name, new Guid?(appPermissionProviderId));
			if (appPermissions == null)
			{
				return null;
			}
			SPAppPrincipalTenantPermissionInfo spappPrincipalTenantPermissionInfo = appPermissions.Permissions.FirstOrDefault<SPAppPrincipalTenantPermissionInfo>((SPAppPrincipalTenantPermissionInfo p) => p.ProviderTypeId == appPermissionProviderId);
			if (spappPrincipalTenantPermissionInfo == null)
			{
				return null;
			}
			return spappPrincipalTenantPermissionInfo.GetPermBinary();
		}

		// Token: 0x0600BB6C RID: 47980 RVA: 0x004BF948 File Offset: 0x004BDB48
		public SPAppPrincipalPermissionKind GetAppPrincipalSitePermission(SPAppPrincipal appPrincipal)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			SPAppPrincipalWithContentPermissions appPrincipalAndPermissions = this.GetAppPrincipalAndPermissions(appPrincipal.AppPrincipalInfo.Name);
			if (appPrincipalAndPermissions == null)
			{
				return SPAppPrincipalPermissionKind.None;
			}
			SPAppPrincipalScopedPermission spappPrincipalScopedPermission = appPrincipalAndPermissions.Permissions.FirstOrDefault<SPAppPrincipalScopedPermission>((SPAppPrincipalScopedPermission p) => p.WebId == Guid.Empty && p.ListId == Guid.Empty);
			if (spappPrincipalScopedPermission == null)
			{
				return SPAppPrincipalPermissionKind.None;
			}
			return spappPrincipalScopedPermission.Permission.PermissionKind;
		}

		// Token: 0x0600BB6D RID: 47981 RVA: 0x004BF9E0 File Offset: 0x004BDBE0
		public SPAppPrincipalPermissionKind GetAppPrincipalWebPermission(SPAppPrincipal appPrincipal)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			SPAppPrincipalWithContentPermissions appPrincipalAndPermissions = this.GetAppPrincipalAndPermissions(appPrincipal.AppPrincipalInfo.Name);
			if (appPrincipalAndPermissions == null)
			{
				return SPAppPrincipalPermissionKind.None;
			}
			SPAppPrincipalScopedPermission spappPrincipalScopedPermission = appPrincipalAndPermissions.Permissions.FirstOrDefault<SPAppPrincipalScopedPermission>((SPAppPrincipalScopedPermission p) => p.WebId == this.m_web.ID && p.ListId == Guid.Empty);
			if (spappPrincipalScopedPermission == null)
			{
				return SPAppPrincipalPermissionKind.None;
			}
			return spappPrincipalScopedPermission.Permission.PermissionKind;
		}

		// Token: 0x0600BB6E RID: 47982 RVA: 0x004BFA3C File Offset: 0x004BDC3C
		internal SPAppPrincipalWithContentPermissions GetAppPrincipalAndPermissions(string appPrincipalName)
		{
			if (string.IsNullOrEmpty(appPrincipalName))
			{
				throw new ArgumentNullException("appPrincipalName");
			}
			SPServiceContext context = SPServiceContext.GetContext(this.m_web.Site);
			appPrincipalName = SPAppPrincipalInfo.NormalizeAppIdentifier(context, appPrincipalName);
			SPAppPrincipalWithContentPermissions spappPrincipalWithContentPermissions;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetAppPrincipalAndPerms(new Guid?(this.m_web.Site.ID), appPrincipalName, new Guid?(this.m_web.ID)))
			{
				using (SqlDataReader sqlDataReader = this.m_web.Site.SqlSession.ExecuteReader(spsqlCommand))
				{
					if (sqlDataReader.Read())
					{
						int num = 0;
						if (sqlDataReader.IsDBNull(num))
						{
							spappPrincipalWithContentPermissions = null;
						}
						else
						{
							SPAppPrincipalInfo spappPrincipalInfo = SPAppPrincipalPermissionsManager.CreateAppPrincipalInfo(sqlDataReader, this.m_web.Site.ID);
							if (!sqlDataReader.NextResult())
							{
								throw new SPException();
							}
							List<SPAppPrincipalScopedPermission> list = new List<SPAppPrincipalScopedPermission>();
							while (sqlDataReader.Read())
							{
								list.Add(SPAppPrincipalPermissionsManager.CreateAppScopedPermission(sqlDataReader));
							}
							spappPrincipalWithContentPermissions = new SPAppPrincipalWithContentPermissions(spappPrincipalInfo, list.AsReadOnly());
						}
					}
					else
					{
						spappPrincipalWithContentPermissions = null;
					}
				}
			}
			return spappPrincipalWithContentPermissions;
		}

		// Token: 0x0600BB6F RID: 47983 RVA: 0x004BFB64 File Offset: 0x004BDD64
		internal static void DoesAppHaveContentPermission(SPWeb web, Guid listId, SPAppPrincipalPermissionKind requiredPerm, Dictionary<string, bool> permissions)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (permissions == null || permissions.Count == 0)
			{
				return;
			}
			List<string> list = new List<string>(permissions.Keys);
			Dictionary<string, SPAppPrincipalWithContentPermissions> appPrincipalWithContentPermissions = SPAppPrincipalPermissionsManager.GetAppPrincipalWithContentPermissions(web, list);
			foreach (string text in list)
			{
				permissions[text] = false;
				SPAppPrincipalWithContentPermissions spappPrincipalWithContentPermissions;
				if (appPrincipalWithContentPermissions.TryGetValue(text, out spappPrincipalWithContentPermissions))
				{
					bool flag = false;
					if (SPAppPrincipalPermissionsManager.DoesAppHaveContentPermission(spappPrincipalWithContentPermissions, web.ID, listId, requiredPerm, out flag))
					{
						permissions[text] = true;
						continue;
					}
					if (flag)
					{
						continue;
					}
				}
				if (SPAppPrincipalPermissionsManager.DoesAppHaveWebPermissionFromTenantData(web, text, requiredPerm))
				{
					permissions[text] = true;
				}
			}
		}

		// Token: 0x0600BB70 RID: 47984 RVA: 0x004BFC24 File Offset: 0x004BDE24
		private static Dictionary<string, SPAppPrincipalWithContentPermissions> GetAppPrincipalWithContentPermissions(SPWeb web, ICollection<string> appPrincipalIds)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (appPrincipalIds == null)
			{
				throw new ArgumentNullException("appPrincipalIds");
			}
			Dictionary<string, SPAppPrincipalWithContentPermissions> dictionary = new Dictionary<string, SPAppPrincipalWithContentPermissions>(StringComparer.OrdinalIgnoreCase);
			if (appPrincipalIds.Count == 0)
			{
				return dictionary;
			}
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.AppendQuery("DECLARE @WebId uniqueidentifier; DECLARE @SiteId uniqueidentifier; SET @SiteId = ");
				spsqlCommand.AppendGuid(web.Site.ID);
				spsqlCommand.AppendQuery("; SET @WebId = ");
				spsqlCommand.AppendGuid(web.ID);
				spsqlCommand.AppendQuery(";");
				foreach (string text in appPrincipalIds)
				{
					spsqlCommand.AppendQuery("EXEC proc_SecGetAppPrincipalAndPerms @SiteId, ");
					spsqlCommand.AppendLiteral(text, true);
					spsqlCommand.AppendQuery("@WebId;");
				}
				using (SqlDataReader sqlDataReader = web.Site.SqlSession.ExecuteReader(spsqlCommand))
				{
					SPAppPrincipalInfo spappPrincipalInfo;
					for (;;)
					{
						if (sqlDataReader.Read())
						{
							spappPrincipalInfo = SPAppPrincipalPermissionsManager.CreateAppPrincipalInfo(sqlDataReader, web.Site.ID);
							if (!sqlDataReader.NextResult())
							{
								break;
							}
							List<SPAppPrincipalScopedPermission> list = new List<SPAppPrincipalScopedPermission>();
							while (sqlDataReader.Read())
							{
								list.Add(SPAppPrincipalPermissionsManager.CreateAppScopedPermission(sqlDataReader));
							}
							dictionary[spappPrincipalInfo.Name] = new SPAppPrincipalWithContentPermissions(spappPrincipalInfo, list.AsReadOnly());
						}
						if (!sqlDataReader.NextResult())
						{
							goto Block_15;
						}
					}
					ULS.SendTraceTag(2744396U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "Unable to get the expected permission rowset for app {0}", new object[] { spappPrincipalInfo.Name });
					throw new SPException();
					Block_15:;
				}
			}
			return dictionary;
		}

		// Token: 0x0600BB71 RID: 47985 RVA: 0x004BFE70 File Offset: 0x004BE070
		private static bool DoesAppHaveContentPermission(SPAppPrincipalWithContentPermissions appPrincipalWithContentPermissions, Guid webId, Guid listId, SPAppPrincipalPermissionKind requiredPerm, out bool disabled)
		{
			if (appPrincipalWithContentPermissions == null)
			{
				throw new ArgumentNullException("appPrincipalWithContentPermissions");
			}
			disabled = false;
			if ((appPrincipalWithContentPermissions.AppPrincipal.Flag & 1) != 0)
			{
				ULS.SendTraceTag(2744397U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app {0} is disabled", new object[] { appPrincipalWithContentPermissions.AppPrincipal.Name });
				disabled = true;
				return false;
			}
			SPAppPrincipalScopedPermission spappPrincipalScopedPermission = appPrincipalWithContentPermissions.Permissions.FirstOrDefault<SPAppPrincipalScopedPermission>((SPAppPrincipalScopedPermission perm) => perm.WebId == Guid.Empty);
			SPAppPrincipalScopedPermission spappPrincipalScopedPermission2 = appPrincipalWithContentPermissions.Permissions.FirstOrDefault<SPAppPrincipalScopedPermission>((SPAppPrincipalScopedPermission perm) => perm.WebId == webId && perm.ListId == Guid.Empty);
			SPAppPrincipalScopedPermission spappPrincipalScopedPermission3 = null;
			if (listId != Guid.Empty)
			{
				spappPrincipalScopedPermission3 = appPrincipalWithContentPermissions.Permissions.FirstOrDefault<SPAppPrincipalScopedPermission>((SPAppPrincipalScopedPermission perm) => perm.WebId == webId && perm.ListId == listId);
			}
			if (spappPrincipalScopedPermission != null && spappPrincipalScopedPermission.Permission.PermissionKind >= requiredPerm)
			{
				ULS.SendTraceTag(2744398U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "The app {0} has permission {1} on SPSite.", new object[]
				{
					appPrincipalWithContentPermissions.AppPrincipal.Name,
					spappPrincipalScopedPermission.Permission.PermissionKind
				});
				return true;
			}
			if (spappPrincipalScopedPermission2 != null && spappPrincipalScopedPermission2.Permission.PermissionKind >= requiredPerm)
			{
				ULS.SendTraceTag(2744399U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "The app {0} has permission {1} on SPWeb.", new object[]
				{
					appPrincipalWithContentPermissions.AppPrincipal.Name,
					spappPrincipalScopedPermission2.Permission.PermissionKind
				});
				return true;
			}
			if (spappPrincipalScopedPermission3 != null && spappPrincipalScopedPermission3.Permission.PermissionKind >= requiredPerm)
			{
				ULS.SendTraceTag(2744400U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "The app {0} has permission {1} on SPList with id {2}.", new object[]
				{
					appPrincipalWithContentPermissions.AppPrincipal.Name,
					spappPrincipalScopedPermission3.Permission.PermissionKind,
					listId
				});
				return true;
			}
			if (listId == Guid.Empty)
			{
				ULS.SendTraceTag(2744401U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app {0} does not have required permission {1}. SitePerm={2}, WebPerm={3}", new object[]
				{
					appPrincipalWithContentPermissions.AppPrincipal.Name,
					requiredPerm,
					(spappPrincipalScopedPermission == null) ? "None" : spappPrincipalScopedPermission.Permission.PermissionKind.ToString(),
					(spappPrincipalScopedPermission2 == null) ? "None" : spappPrincipalScopedPermission2.Permission.PermissionKind.ToString()
				});
			}
			else
			{
				ULS.SendTraceTag(2744402U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app {0} does not have required permission {1} on list {2}. SitePerm={3}, WebPerm={4}, ListPerm={5}", new object[]
				{
					appPrincipalWithContentPermissions.AppPrincipal.Name,
					requiredPerm,
					listId,
					(spappPrincipalScopedPermission == null) ? "None" : spappPrincipalScopedPermission.Permission.PermissionKind.ToString(),
					(spappPrincipalScopedPermission2 == null) ? "None" : spappPrincipalScopedPermission2.Permission.PermissionKind.ToString(),
					(spappPrincipalScopedPermission3 == null) ? "None" : spappPrincipalScopedPermission3.Permission.PermissionKind.ToString()
				});
			}
			return false;
		}

		// Token: 0x0600BB72 RID: 47986 RVA: 0x004C01D8 File Offset: 0x004BE3D8
		private static bool DoesAppHaveWebPermissionFromTenantData(SPWeb web, string appPrincipalId, SPAppPrincipalPermissionKind requiredPerm)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (string.IsNullOrEmpty(appPrincipalId))
			{
				throw new ArgumentNullException("appPrincipalId");
			}
			AppRegistration appRegistration = new AppRegistration(SPServiceContext.GetContext(web.Site));
			SPAppPrincipalWithTenantPermissions appPermissions = appRegistration.GetAppPermissions(appPrincipalId, new Guid?(new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267")), false);
			if (appPermissions == null)
			{
				ULS.SendTraceTag(2744403U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app {0} does not exists in AppManagement service", new object[] { appPrincipalId });
				return false;
			}
			if ((appPermissions.AppPrincipal.Flag & 1) != 0)
			{
				ULS.SendTraceTag(2744404U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app {0} is disabled.", new object[] { appPrincipalId });
				return false;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			SPAppPrincipalTenantPermissionInfo spappPrincipalTenantPermissionInfo = appPermissions.Permissions.FirstOrDefault<SPAppPrincipalTenantPermissionInfo>((SPAppPrincipalTenantPermissionInfo p) => p.ProviderTypeId == new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"));
			if (spappPrincipalTenantPermissionInfo != null && spappPrincipalTenantPermissionInfo.Perm != null)
			{
				num = BitConverter.ToInt32(spappPrincipalTenantPermissionInfo.Perm, 0);
				if (num >= (int)requiredPerm)
				{
					ULS.SendTraceTag(2744405U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "The app {0} has tenant permission {1}.", new object[] { appPrincipalId, num });
					return true;
				}
			}
			if (appPermissions.AppInstanceId != null && !string.IsNullOrEmpty(appPermissions.DeploymentData) && appPermissions.AppInstanceId != null && !string.IsNullOrEmpty(appPermissions.DeploymentData))
			{
				SPTenantAppInstanceData sptenantAppInstanceData = null;
				try
				{
					sptenantAppInstanceData = SPUtilityInternal.GetDataContractObjectFromXmlString<SPTenantAppInstanceData>(appPermissions.DeploymentData);
				}
				catch (SerializationException)
				{
					ULS.SendTraceTag(2744406U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "Failed to deserialize tenant app data. AppId={0}, DeploymentData={1}", new object[] { appPrincipalId, appPermissions.DeploymentData });
				}
				if (sptenantAppInstanceData != null)
				{
					string text = web.Site.Url;
					string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(web.Site.ServerRelativePath);
					Guid id = web.Site.ID;
					int webTemplateId = web.WebTemplateId;
					int configuration = (int)web.Configuration;
					if (text != null && text.EndsWith("/", StringComparison.Ordinal))
					{
						text = text.Substring(0, text.Length - 1);
					}
					if (sptenantAppInstanceData.ShouldApplyTo(decodedUrlOrDefault, text, id, SPTenantAppInstanceData.CombineWebTemplateName(webTemplateId, configuration)))
					{
						ULS.SendTraceTag(2744407U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The SitePerm={0} and WebPerm={1} will be applied to to app {2} as deployment data is applicable to webTemplateId={3}, webTemplateConfigurationId={4} serverRelativeUrl={5}, fullUrl={6}", new object[] { sptenantAppInstanceData.SitePermission, sptenantAppInstanceData.WebPermission, appPrincipalId, webTemplateId, configuration, decodedUrlOrDefault, text });
						num2 = sptenantAppInstanceData.SitePermission;
						num3 = sptenantAppInstanceData.WebPermission;
						if (num2 >= (int)requiredPerm)
						{
							return true;
						}
						if (num3 >= (int)requiredPerm)
						{
							return true;
						}
					}
					else
					{
						ULS.SendTraceTag(2744408U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app's deployment data for app {0} is not applied to webTemplateId={1}, webTemplateConfigurationId={2} serverRelativeUrl={3}, fullUrl={4}", new object[] { appPrincipalId, webTemplateId, configuration, decodedUrlOrDefault, text });
					}
				}
			}
			ULS.SendTraceTag(2744409U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app {0} does not have required perm {1} from tenant data. TenantPerm={2},SitePerm={3},WebPerm={4}", new object[] { appPrincipalId, requiredPerm, num, num2, num3 });
			return false;
		}

		// Token: 0x0600BB73 RID: 47987 RVA: 0x004C054C File Offset: 0x004BE74C
		internal ReadOnlyCollection<SPAppPrincipalInfo> GetAppPrincipalsHavingPermissionInSite()
		{
			this.DemandSiteAdmin();
			List<SPAppPrincipalInfo> list = new List<SPAppPrincipalInfo>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetAppPrincipalHavingPermsInSite(new Guid?(this.m_web.Site.ID)))
			{
				using (SqlDataReader sqlDataReader = this.m_web.Site.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						SPAppPrincipalInfo spappPrincipalInfo = SPAppPrincipalPermissionsManager.CreateAppPrincipalInfo(sqlDataReader, this.m_web.Site.ID);
						list.Add(spappPrincipalInfo);
					}
				}
			}
			return list.AsReadOnly();
		}

		// Token: 0x0600BB74 RID: 47988 RVA: 0x004C0600 File Offset: 0x004BE800
		internal ReadOnlyCollection<SPAppPrincipalInfo> GetAppPrincipalsHavingPermissionInWeb()
		{
			this.DemandWebAdmin();
			List<SPAppPrincipalInfo> list = new List<SPAppPrincipalInfo>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetAppPrincipalHavingPermsInWeb(new Guid?(this.m_web.Site.ID), new Guid?(this.m_web.ID)))
			{
				using (SqlDataReader sqlDataReader = this.m_web.Site.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						SPAppPrincipalInfo spappPrincipalInfo = SPAppPrincipalPermissionsManager.CreateAppPrincipalInfo(sqlDataReader, this.m_web.Site.ID);
						list.Add(spappPrincipalInfo);
					}
				}
			}
			return list.AsReadOnly();
		}

		// Token: 0x0600BB75 RID: 47989 RVA: 0x004C06C4 File Offset: 0x004BE8C4
		public bool IsAppOnlyPolicyAllowed(SPAppPrincipal appPrincipal)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			return this.IsAppOnlyPolicyAllowed(appPrincipal.AppPrincipalInfo);
		}

		// Token: 0x0600BB76 RID: 47990 RVA: 0x004C06E0 File Offset: 0x004BE8E0
		internal bool IsAppOnlyPolicyAllowed(SPAppPrincipalInfo appPrincipalInfo)
		{
			if (appPrincipalInfo == null)
			{
				throw new ArgumentNullException("appPrincipalInfo");
			}
			appPrincipalInfo.EnsureAppPrincipalRealm(this.m_web);
			AppRegistration appRegistration = new AppRegistration(SPServiceContext.GetContext(this.m_web.Site));
			SPAppPrincipalInfo appInfo = appRegistration.GetAppInfo(appPrincipalInfo.Name);
			return 0 != (appInfo.Flag & 4);
		}

		// Token: 0x0600BB77 RID: 47991 RVA: 0x004C0738 File Offset: 0x004BE938
		internal static bool IsCurrentUserTenantAdministrator()
		{
			bool flag = false;
			if (SPFarm.Local != null)
			{
				flag = SPFarm.Local.CurrentUserIsAdministrator(true);
			}
			if (SPContext.Current == null || SPContext.Current.Site == null)
			{
				return flag;
			}
			if (SPContext.Current.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration)
			{
				return true;
			}
			if (HttpContext.Current == null)
			{
				return flag || SPTenantAdmin.IsCurrentUserTenantAdministrator() || SPTenantAdmin.IsCurrentUserMemberOfTenantAdminsGroup() || SPAppPrincipalPermissionsManager.IsDelegatedTenantAdminForApps();
			}
			string text = "SPAppPrincipalPermissionsManager.IsCurrentUserTenantAdministrator";
			object obj = HttpContext.Current.Items[text];
			if (obj == null)
			{
				obj = flag || SPTenantAdmin.IsCurrentUserTenantAdministrator() || SPTenantAdmin.IsCurrentUserMemberOfTenantAdminsGroup() || SPAppPrincipalPermissionsManager.IsDelegatedTenantAdminForApps();
				HttpContext.Current.Items[text] = obj;
			}
			return (bool)obj;
		}

		// Token: 0x0600BB78 RID: 47992 RVA: 0x004C07FC File Offset: 0x004BE9FC
		internal static bool IsDelegatedTenantAdminForApps()
		{
			if (!SPContext.IsCurrentContextInitialized)
			{
				ULS.SendTraceTag(5566682U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "Context is not intialized.");
				return false;
			}
			if (SPContext.Current == null || SPContext.Current.Site == null)
			{
				ULS.SendTraceTag(5566683U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "Context is intialized, but context object is null or current site is null.");
				return false;
			}
			if (SPContext.Current.Site.SiteSubscription != null && SPContext.Current.Site.SiteSubscription.Id != null && SPContext.Current.Site.SiteSubscription.Id.Id != SPSiteSubscriptionIdentifier.Default.Id)
			{
				ULS.SendTraceTag(5566684U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Verbose, "SPSite has subscription, so not checking WebApplication Acl for AppUser permissions.");
				return false;
			}
			if (SPContext.Current.Site.WebApplication == null)
			{
				ULS.SendTraceTag(5566685U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "WebApplication for current context site is null, so not checking WebApplication Acl for AppUser permissions.");
				return false;
			}
			ULS.SendTraceTag(5566686U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Verbose, "SPSite does not have subscription so using WebApplication Acl for AppUser permissions.");
			return SPContext.Current.Site.WebApplication.AppUserAcl.DoesUserHavePermissions(SPAppUserRights.TenantAdmin);
		}

		// Token: 0x0600BB79 RID: 47993 RVA: 0x004C0922 File Offset: 0x004BEB22
		internal static bool IsUserWebAdmin(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return web.CurrentUser != null && (SPAppAdministrationSecurityContext.IsUserWebAdminIgnoreAcp(web) || SPAppPrincipalPermissionsManager.IsCurrentUserTenantAdministrator());
		}

		// Token: 0x0600BB7A RID: 47994 RVA: 0x004C094C File Offset: 0x004BEB4C
		internal static void DemandWebAdmin(SPWeb web)
		{
			if (!SPAppPrincipalPermissionsManager.IsUserWebAdmin(web))
			{
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
		}

		// Token: 0x0600BB7B RID: 47995 RVA: 0x004C0970 File Offset: 0x004BEB70
		private void DemandWebAdmin()
		{
			SPAppPrincipalPermissionsManager.DemandWebAdmin(this.m_web);
		}

		// Token: 0x0600BB7C RID: 47996 RVA: 0x004C0980 File Offset: 0x004BEB80
		private void DemandTenantAdmin()
		{
			if (!SPAppPrincipalPermissionsManager.IsCurrentUserTenantAdministrator())
			{
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
		}

		// Token: 0x0600BB7D RID: 47997 RVA: 0x004C09A3 File Offset: 0x004BEBA3
		internal static bool IsUserSiteAdmin(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return web.CurrentUser != null && (web.UserIsSiteAdmin || SPAppPrincipalPermissionsManager.IsCurrentUserTenantAdministrator());
		}

		// Token: 0x0600BB7E RID: 47998 RVA: 0x004C09CC File Offset: 0x004BEBCC
		private void DemandSiteAdmin()
		{
			if (!SPAppPrincipalPermissionsManager.IsUserSiteAdmin(this.m_web))
			{
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
		}

		// Token: 0x0600BB7F RID: 47999 RVA: 0x004C09F5 File Offset: 0x004BEBF5
		private static bool IsUserListAdmin(SPList list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			return list.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) || SPAppPrincipalPermissionsManager.IsCurrentUserTenantAdministrator();
		}

		// Token: 0x0600BB80 RID: 48000 RVA: 0x004C0A1C File Offset: 0x004BEC1C
		private void DemandListAdmin(SPList list)
		{
			if (!SPAppPrincipalPermissionsManager.IsUserListAdmin(list))
			{
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
		}

		// Token: 0x0600BB81 RID: 48001 RVA: 0x004C0A40 File Offset: 0x004BEC40
		private static SPAppPrincipalInfo CreateAppPrincipalInfo(SqlDataReader reader, Guid siteId)
		{
			int num = 0;
			int @int = reader.GetInt32(num++);
			string @string = reader.GetString(num++);
			string string2 = reader.GetString(num++);
			int int2 = reader.GetInt32(num++);
			return new SPAppPrincipalInfo(@string)
			{
				Title = string2,
				Flag = int2,
				SiteAppPrincipalId = @int,
				SiteId = siteId,
				Source = SPAppPrincipalInfoSource.ContentDatabase
			};
		}

		// Token: 0x0600BB82 RID: 48002 RVA: 0x004C0AB4 File Offset: 0x004BECB4
		private static SPAppPrincipalScopedPermission CreateAppScopedPermission(SqlDataReader reader)
		{
			int num = 0;
			Guid guid = reader.GetGuid(num++);
			Guid guid2 = reader.GetGuid(num++);
			int @int = reader.GetInt32(num++);
			return new SPAppPrincipalScopedPermission(guid, guid2, SPAppPrincipalPermission.FromStorage(@int));
		}

		// Token: 0x0600BB83 RID: 48003 RVA: 0x004C0AF4 File Offset: 0x004BECF4
		private void AddOrUpdateAppPrincipalScopePerm(int appPrincipalId, string appName, Guid webId, Guid listId, int perm)
		{
			SPUtility.ValidateFormDigest();
			int num = SPWebService.ContentService.MaxListsAccessedByApp;
			if (num <= 0)
			{
				num = 100;
			}
			ULS.SendTraceTag(6047874U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppId={0}, SiteId={1}, WebId= {2}, ListId = {3}, Perm = {4}, User = {5}", new object[]
			{
				appName,
				this.m_web.Site.ID,
				webId,
				listId,
				perm,
				this.m_web.CurrentUser.LoginName
			});
			if (AppRegistrationAdmin.IsAppAuditEnabled(this.m_web.Site))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "<PermissionGrant><AppId>{0}</AppId><WebId>{1}</WebId><ListId>{2}</ListId><Perm>{3}</Perm></PermissionGrant>", new object[]
				{
					SPHttpUtility.HtmlEncode(appName),
					webId,
					listId,
					perm
				});
				AppRegistrationAdmin.LogAppPermissionInformation(this.m_web, text, SPAuditEventType.AppPermissionGrant);
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecAddOrUpdateAppPrincipalPerm(new Guid?(this.m_web.Site.ID), new int?(appPrincipalId), new Guid?(webId), new Guid?(listId), new int?(perm), new int?(num)))
			{
				this.m_web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue != 0)
				{
					if (spsqlCommand.ReturnValue == 4)
					{
						ULS.SendTraceTag(2359309U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "The app {0} was granted permission to too many individual lists", new object[] { appName });
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "TooManyListScopePermission", new object[] { appName, num }));
					}
					ULS.SendTraceTag(1345431U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Unexpected return value {0} from proc_SecAddOrUpdateAppPrincipalPerm when grant permission to app name={1}", new object[] { spsqlCommand.ReturnValue, appName });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "GenericUnexpectedError", new object[0]));
				}
			}
		}

		// Token: 0x0600BB84 RID: 48004 RVA: 0x004C0D10 File Offset: 0x004BEF10
		private void RemoveAppPrincipalScopePerm(string appPrincipalName, Guid? webId, Guid? listId)
		{
			SPUtility.ValidateFormDigest();
			ULS.SendTraceTag(6047875U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppId={0}, SiteId={1}, WebId= {2}, ListId = {3}, User = {4}", new object[]
			{
				appPrincipalName,
				this.m_web.Site.ID,
				webId,
				listId,
				this.m_web.CurrentUser.LoginName
			});
			if (AppRegistrationAdmin.IsAppAuditEnabled(this.m_web.Site))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "<PermissionRemoved><AppId>{0}</AppId><WebId>{1}</WebId><ListId>{2}</ListId></PermissionRemoved>", new object[]
				{
					SPHttpUtility.HtmlEncode(appPrincipalName),
					webId,
					listId
				});
				AppRegistrationAdmin.LogAppPermissionInformation(this.m_web, text, SPAuditEventType.AppPermissionDelete);
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecRemoveAppPrincipalPerms(new Guid?(this.m_web.Site.ID), appPrincipalName, webId, listId))
			{
				this.m_web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x0600BB85 RID: 48005 RVA: 0x004C0E2C File Offset: 0x004BF02C
		internal static string SuperuserUpdateAppPrincipalFlags(SqlSession sqlSession, Guid appInstanceId, Guid siteId, SPAppPrincipalFlag flag, bool setOrClearFlags)
		{
			SPAppAdministrationSecurityContext.DemandFarmAdminRights();
			SPUtility.ValidateFormDigest();
			SqlParameter sqlParameter;
			string text;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateAppPrincipalFlags(new Guid?(siteId), new Guid?(appInstanceId), new int?((int)flag), new bool?(setOrClearFlags), out sqlParameter))
			{
				sqlSession.ExecuteNonQuery(spsqlCommand);
				text = (string)sqlParameter.Value;
			}
			return text;
		}

		// Token: 0x0600BB86 RID: 48006 RVA: 0x004C0E9C File Offset: 0x004BF09C
		internal static string GetOrCreateAppPrincipal(SPWeb web, XElement xeAppPermissionRequests, XElement xeAppPrincipal, string appTitle)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (xeAppPermissionRequests == null && xeAppPrincipal == null)
			{
				throw new ArgumentNullException("xeAppPermissionRequests");
			}
			if (appTitle == null)
			{
				throw new ArgumentNullException("appTitle");
			}
			SPAppPermissionRequestXmlAppInfo spappPermissionRequestXmlAppInfo = SPAppPermissionProvider.ParseAppPermissionRequestXmlAppInfo(xeAppPermissionRequests, xeAppPrincipal);
			string text = spappPermissionRequestXmlAppInfo.AppPrincipal;
			if (string.IsNullOrEmpty(text))
			{
				text = Guid.NewGuid().ToString("D");
				bool internalAppPrincipal = spappPermissionRequestXmlAppInfo.InternalAppPrincipal;
				List<string> list = new List<string>(spappPermissionRequestXmlAppInfo.EndpointAuthorities);
				if (list.Count == 0 && !internalAppPrincipal)
				{
					list.Add(text);
				}
				string redirectUrl = spappPermissionRequestXmlAppInfo.RedirectUrl;
				SecureString secureString = null;
				if (!string.IsNullOrEmpty(spappPermissionRequestXmlAppInfo.AppSecret))
				{
					secureString = SPSecureString.FromString(spappPermissionRequestXmlAppInfo.AppSecret);
				}
				SPAppPrincipalInfo spappPrincipalInfo = SPAppPrincipalPermissionsManager.CreateAppPrincipal(web, text, appTitle, list, redirectUrl, internalAppPrincipal, secureString, spappPermissionRequestXmlAppInfo.AutoDeployed);
				text = spappPrincipalInfo.Name;
			}
			else
			{
				SPAppPrincipalIdentifier spappPrincipalIdentifier = SPAppPrincipalIdentifier.CreateFromClientId(text, SPAppPrincipalIdentityProvider.External, SPServiceContext.GetContext(web.Site));
				SPAppPrincipal spappPrincipal = SPMarketplaceAppPrincipalManager.GetManager(web).LookupAppPrincipalOrCreateUsingMarketplaceData(spappPrincipalIdentifier);
				if (spappPrincipal == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AzureAccessControlApplicationIdentifierNotExists", new object[] { text }));
				}
				text = spappPrincipal.AppPrincipalInfo.Name;
			}
			return text;
		}

		// Token: 0x0600BB87 RID: 48007 RVA: 0x004C0FCC File Offset: 0x004BF1CC
		internal static SPAppPrincipalInfo CreateAppPrincipal(SPWeb web, string appId, string title, List<string> endpointAuthorities, string redirectUrl, bool bInternalApp, SecureString clientSecret, bool bAutoDeployed)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			if (SPClaimEncodingManager.IsEncodedClaim(appId))
			{
				throw SPUtility.GetStandardArgumentException("appId");
			}
			if (endpointAuthorities == null)
			{
				endpointAuthorities = new List<string>();
			}
			SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(web);
			SPAppPrincipal spappPrincipal;
			if (bInternalApp)
			{
				SPInternalAppPrincipalCreationParameters spinternalAppPrincipalCreationParameters = new SPInternalAppPrincipalCreationParameters(appId, title);
				spinternalAppPrincipalCreationParameters.ApplicationEndpointAuthorities.AddRange(endpointAuthorities);
				if (!string.IsNullOrEmpty(redirectUrl))
				{
					spinternalAppPrincipalCreationParameters.RedirectAddresses.Add(new Uri(redirectUrl));
				}
				spappPrincipal = manager.CreateAppPrincipal(spinternalAppPrincipalCreationParameters);
			}
			else
			{
				SecureString secureString = clientSecret;
				if (secureString == null)
				{
					secureString = SPApplicationSecretManager.GenerateSecret(32);
				}
				SPAppPrincipalCredential spappPrincipalCredential = SPAppPrincipalCredential.CreateFromSymmetricKey(secureString, DateTime.UtcNow, DateTime.UtcNow.AddYears(1));
				SPExternalAppPrincipalCreationParameters spexternalAppPrincipalCreationParameters = new SPExternalAppPrincipalCreationParameters(appId, title, endpointAuthorities, spappPrincipalCredential);
				if (!string.IsNullOrEmpty(redirectUrl))
				{
					spexternalAppPrincipalCreationParameters.RedirectAddresses.Add(new Uri(redirectUrl));
				}
				spappPrincipal = manager.CreateAppPrincipal(spexternalAppPrincipalCreationParameters);
			}
			if (bAutoDeployed)
			{
				AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(web);
				ULS.SendTraceTag(2359310U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Updating app principal {0}'s AutoDeployed flag", new object[] { spappPrincipal.AppPrincipalInfo.Name });
				appRegistrationAdmin.UpdateAppPrincipalFlags(spappPrincipal.AppPrincipalInfo.Name, SPAppPrincipalFlag.AutoDeployed, true);
			}
			return spappPrincipal.AppPrincipalInfo;
		}

		// Token: 0x0600BB88 RID: 48008 RVA: 0x004C1110 File Offset: 0x004BF310
		internal static void CleanupAppPrincipalPermissionsOnAppUninstall(SqlSession sqlSession, Guid siteId, Guid webId, Guid appInstanceId, string appPrincipalId, bool deleteAutoDeployedAppPrincipal)
		{
			if (string.IsNullOrEmpty(appPrincipalId))
			{
				ULS.SendTraceTag(2413081U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "There is no app principal for AppInstanceId={0}, do not need to cleanup app principal's permission when the app is uninstalled", new object[] { appInstanceId.ToString() });
				return;
			}
			if (SPServiceContext.Current == null)
			{
				ULS.SendTraceTag(2359311U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "There is no service context while cleanup app principal permission for (AppId={0}, AppInstanceId={1})", new object[]
				{
					appPrincipalId,
					appInstanceId.ToString()
				});
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoServiceContext", new object[0]));
			}
			AppRegistration appRegistration = new AppRegistration(SPServiceContext.Current);
			bool flag = false;
			SPAppPrincipalInfo appInfo = appRegistration.GetAppInfo(appPrincipalId, false);
			if (appInfo == null)
			{
				ULS.SendTraceTag(2359312U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app principal {0} cannot be found in the AppManagement service.", new object[] { appPrincipalId });
			}
			else if ((appInfo.Flag & 16) != 0)
			{
				if ((appInfo.Flag & 8) == 0)
				{
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(2359313U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app principal {0} is already marked as deleted, do not need to delete it again.", new object[] { appPrincipalId });
				}
			}
			SprocWrappers.RemoveAppInstancePerms(sqlSession, siteId, appInstanceId, webId, appPrincipalId);
			AppRegistrationAdmin.RemoveAppPrincipalAppInstancePerms(appPrincipalId, appInstanceId);
			if (deleteAutoDeployedAppPrincipal && flag)
			{
				ULS.SendTraceTag(2359314U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Deleting the auto deployed principal {0}.", new object[] { appPrincipalId });
				try
				{
					SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
					string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(appPrincipalId);
					SPAppPrincipal spappPrincipal = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(clientIdFromAppPrincipalEncodedClaim));
					if (spappPrincipal == null)
					{
						ULS.SendTraceTag(2359315U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app principal {0} cannot be found in the app principal directory. Do not need to delete it from app principal directory.", new object[] { appPrincipalId });
					}
					else
					{
						manager.DeleteAppPrincipal(spappPrincipal);
						ULS.SendTraceTag(2359316U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Deleted the auto deployed principal {0}.", new object[] { appPrincipalId });
					}
				}
				catch (Exception ex)
				{
					if (SPUtility.FIsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(2359317U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Error while deleting app principal {0}. Exception={1}. The exception is ignored.", new object[]
					{
						appInstanceId,
						ex.ToString()
					});
				}
			}
		}

		// Token: 0x0600BB89 RID: 48009 RVA: 0x004C1358 File Offset: 0x004BF558
		public void AddSiteSubscriptionQueryAsUserPermission(SPAppPrincipal appPrincipal)
		{
			Guid guid = new Guid("E35199BF-3211-4334-A279-A8752D370E55");
			this.AddSiteSubscriptionPermission(appPrincipal, guid, SPAppPrincipalPermissionsManager.CanQueryAsUserIgnoreAppPrincipalPermission);
			ULS.SendTraceTag(3962837U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Added SiteSubscriptionQuery permission for App Principal, new status: {0}", new object[] { this.GetSiteSubscriptionQueryAsUserPermission(appPrincipal) });
		}

		// Token: 0x0600BB8A RID: 48010 RVA: 0x004C13AC File Offset: 0x004BF5AC
		public bool GetSiteSubscriptionQueryAsUserPermission(SPAppPrincipal appPrincipal)
		{
			byte[] appPrincipalSiteSubscriptionPermission = this.GetAppPrincipalSiteSubscriptionPermission(appPrincipal, Guid.Parse("E35199BF-3211-4334-A279-A8752D370E55"));
			return appPrincipalSiteSubscriptionPermission != null && appPrincipalSiteSubscriptionPermission.SequenceEqual<byte>(SPAppPrincipalPermissionsManager.CanQueryAsUserIgnoreAppPrincipalPermission);
		}

		// Token: 0x0600BB8B RID: 48011 RVA: 0x004C13DC File Offset: 0x004BF5DC
		public void RemoveSiteSubscriptionQueryAsUserPermission(SPAppPrincipal appPrincipal)
		{
			Guid guid = new Guid("E35199BF-3211-4334-A279-A8752D370E55");
			this.RemoveSiteSubscriptionPermission(appPrincipal, guid);
			ULS.SendTraceTag(3962838U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Removed SiteSubscriptionQuery permission for App Principal, new status: {0}", new object[] { this.GetSiteSubscriptionQueryAsUserPermission(appPrincipal) });
		}

		// Token: 0x04006E50 RID: 28240
		private const int DefaultMaxListsAccessedByApp = 100;

		// Token: 0x04006E51 RID: 28241
		private const string CanQueryAsUserIgnoreAppPrincipalProviderTypeId = "E35199BF-3211-4334-A279-A8752D370E55";

		// Token: 0x04006E52 RID: 28242
		private static readonly byte[] CanQueryAsUserIgnoreAppPrincipalPermission = new byte[] { 1, 0, 0, 0, 1 };

		// Token: 0x04006E53 RID: 28243
		private SPWeb m_web;
	}
}
