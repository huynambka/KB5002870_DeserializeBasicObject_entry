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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppPrincipalPermissionsManager
{
	private const int DefaultMaxListsAccessedByApp = 100;

	private const string CanQueryAsUserIgnoreAppPrincipalProviderTypeId = "E35199BF-3211-4334-A279-A8752D370E55";

	private static readonly byte[] CanQueryAsUserIgnoreAppPrincipalPermission = new byte[5] { 1, 0, 0, 0, 1 };

	private SPWeb m_web;

	public SPAppPrincipalPermissionsManager(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		m_web = web;
	}

	internal void EnsureInSite(SPAppPrincipalInfo appInfo)
	{
		appInfo.EnsureAppPrincipalRealm(m_web);
		EnsureInSite(appInfo, m_web.Site);
	}

	internal static void EnsureInSite(SPAppPrincipalInfo appInfo, SPSite site)
	{
		if (appInfo == null)
		{
			throw new ArgumentNullException("appInfo");
		}
		if (!(appInfo.SiteId != site.ID) && appInfo.SiteAppPrincipalId != 0)
		{
			return;
		}
		if ((appInfo.Source & SPAppPrincipalInfoSource.AppManagementDatabase) == 0)
		{
			SPAppPrincipalInfo appInfo2 = new AppRegistration(SPServiceContext.GetContext(site)).GetAppInfo(appInfo.Name);
			appInfo.CopyFrom(appInfo2);
		}
		SqlParameter AppPrincipalId;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecAddAppPrincipal(site.ID, appInfo.Name, appInfo.Title, out AppPrincipalId);
		site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue == 0)
		{
			appInfo.SiteId = site.ID;
			appInfo.SiteAppPrincipalId = (int)AppPrincipalId.Value;
			return;
		}
		ULS.SendTraceTag(1345430u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Unexpected return value {0} from proc_SecAddAppPrincipal when add app name={1}, title={2}", sPSqlCommand.ReturnValue, appInfo.Name, appInfo.Title);
		throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "GenericUnexpectedError"));
	}

	public void UpdateAppOnlyPolicy(SPAppPrincipal appPrincipal, bool allowAppOnlyPolicy)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		UpdateAppOnlyPolicy(appPrincipal.AppPrincipalInfo, allowAppOnlyPolicy);
	}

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
		appPrincipal.EnsureAppPrincipalRealm(m_web);
		DemandSiteAdmin();
		AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(m_web);
		SPAppPrincipalWithTenantPermissions appPermissions = appRegistrationAdmin.GetAppPermissions(appPrincipal.Name, null, throwIfNotExists: true);
		if (appPermissions.Permissions.Count > 0 && !tenantRightsAutoApproved)
		{
			DemandTenantAdmin();
		}
		appRegistrationAdmin.UpdateAllowAppOnlyPolicy(appPrincipal.Name, allowAppOnlyPolicy);
	}

	internal void UpdateAppOnlyPolicy(SPAppPrincipalInfo appPrincipal, bool allowAppOnlyPolicy)
	{
		UpdateAppOnlyPolicyCore(appPrincipal, allowAppOnlyPolicy, tenantRightsAutoApproved: false);
	}

	public void AddSiteSubscriptionPermission(SPAppPrincipal appPrincipal, Guid providerTypeId, SPAppPrincipalPermissionKind permission)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		AddSiteSubscriptionPermission(appPrincipal.AppPrincipalInfo, providerTypeId, permission);
	}

	public void AddSiteSubscriptionPermission(SPAppPrincipal appPrincipal, Guid providerTypeId, byte[] permission)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		AddSiteSubscriptionPermission(appPrincipal.AppPrincipalInfo, providerTypeId, permission);
	}

	internal void AddSiteSubscriptionPermission(SPAppPrincipalInfo appPrincipal, Guid providerTypeId, SPAppPrincipalPermissionKind permission)
	{
		SPAppPrincipalPermission sPAppPrincipalPermission = new SPAppPrincipalPermission(permission);
		byte[] permission2 = sPAppPrincipalPermission.ToBinary();
		AddSiteSubscriptionPermission(appPrincipal, providerTypeId, permission2);
	}

	internal void AddSiteSubscriptionPermission(SPAppPrincipalInfo appPrincipal, Guid providerTypeId, byte[] permission)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		appPrincipal.EnsureAppPrincipalRealm(m_web);
		DemandSiteAdmin();
		DemandTenantAdmin();
		AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(m_web);
		SPAppPrincipalTenantPermissionInfo sPAppPrincipalTenantPermissionInfo = new SPAppPrincipalTenantPermissionInfo(appPrincipal, providerTypeId);
		sPAppPrincipalTenantPermissionInfo.Perm = permission;
		appRegistrationAdmin.PutAppPermission(sPAppPrincipalTenantPermissionInfo);
	}

	public void RemoveSiteSubscriptionPermission(SPAppPrincipal appPrincipal, Guid providerTypeId)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		RemoveSiteSubscriptionPermission(appPrincipal.AppPrincipalInfo, providerTypeId);
	}

	internal void RemoveSiteSubscriptionPermission(SPAppPrincipalInfo appPrincipal, Guid providerTypeId)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		appPrincipal.EnsureAppPrincipalRealm(m_web);
		DemandSiteAdmin();
		DemandTenantAdmin();
		AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(m_web);
		appRegistrationAdmin.RemoveAppPermission(appPrincipal.Name, providerTypeId);
	}

	public void AddSiteSubscriptionContentPermission(SPAppPrincipal appPrincipal, SPAppPrincipalPermissionKind permission)
	{
		AddSiteSubscriptionContentPermission(appPrincipal.AppPrincipalInfo, permission);
	}

	internal void AddSiteSubscriptionContentPermission(SPAppPrincipalInfo appPrincipal, SPAppPrincipalPermissionKind permission)
	{
		AddSiteSubscriptionPermission(appPrincipal, new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"), permission);
	}

	public void RemoveSiteSubscriptionContentPermission(SPAppPrincipal appPrincipal)
	{
		RemoveSiteSubscriptionContentPermission(appPrincipal.AppPrincipalInfo);
	}

	internal void RemoveSiteSubscriptionContentPermission(SPAppPrincipalInfo appPrincipal)
	{
		RemoveSiteSubscriptionPermission(appPrincipal, new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"));
	}

	public void AddAppPrincipalToSite(SPAppPrincipal appPrincipal, SPAppPrincipalPermissionKind permission)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		AddAppPrincipalToSite(appPrincipal.AppPrincipalInfo, permission);
	}

	internal void AddAppPrincipalToSite(SPAppPrincipalInfo appPrincipal, SPAppPrincipalPermissionKind permission)
	{
		appPrincipal.EnsureAppPrincipalRealm(m_web);
		AddAppPrincipalToSite(appPrincipal, new SPAppPrincipalPermission(permission));
	}

	internal void AddAppPrincipalToSite(SPAppPrincipalInfo appPrincipal, SPAppPrincipalPermission permission)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		appPrincipal.EnsureAppPrincipalRealm(m_web);
		DemandSiteAdmin();
		EnsureInSite(appPrincipal);
		AddOrUpdateAppPrincipalScopePerm(appPrincipal.SiteAppPrincipalId, appPrincipal.Name, Guid.Empty, Guid.Empty, permission.ToStorage());
	}

	public void RemoveAppPrincipalPermissionFromSite(SPAppPrincipal appPrincipal, bool removePermissionsFromSubtree)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		RemoveAppPrincipalPermissionFromSite(appPrincipal.AppPrincipalInfo, removePermissionsFromSubtree);
	}

	internal void RemoveAppPrincipalPermissionFromSite(SPAppPrincipalInfo appPrincipal, bool removePermissionsFromSubtree)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		appPrincipal.EnsureAppPrincipalRealm(m_web);
		DemandSiteAdmin();
		if (removePermissionsFromSubtree)
		{
			RemoveAppPrincipalScopePerm(appPrincipal.Name, null, null);
		}
		else
		{
			RemoveAppPrincipalScopePerm(appPrincipal.Name, Guid.Empty, Guid.Empty);
		}
	}

	public void AddAppPrincipalToWeb(SPAppPrincipal appPrincipal, SPAppPrincipalPermissionKind permission)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		AddAppPrincipalToWeb(appPrincipal.AppPrincipalInfo, permission);
	}

	internal void AddAppPrincipalToWeb(SPAppPrincipalInfo appPrincipal, SPAppPrincipalPermissionKind permission)
	{
		appPrincipal.EnsureAppPrincipalRealm(m_web);
		AddAppPrincipalToWeb(appPrincipal, new SPAppPrincipalPermission(permission));
	}

	internal void AddAppInstanceAppPrincipalToAppWeb(Guid appInstanceId)
	{
		DemandWebAdmin();
		SPAppInstance appInstanceById = m_web.GetAppInstanceById(appInstanceId);
		if (!(appInstanceById.AppWebRelativeUrl == null))
		{
			string strUrl = appInstanceById.AppWebRelativeUrl.ToString();
			Guid iD;
			using (SPWeb sPWeb = m_web.Site.OpenWeb(strUrl))
			{
				iD = sPWeb.ID;
			}
			SPAppPrincipalInfo sPAppPrincipalInfo = new SPAppPrincipalInfo(appInstanceById.AppPrincipalId);
			sPAppPrincipalInfo.EnsureAppPrincipalRealm(m_web);
			EnsureInSite(sPAppPrincipalInfo);
			AddOrUpdateAppPrincipalScopePerm(sPAppPrincipalInfo.SiteAppPrincipalId, sPAppPrincipalInfo.Name, iD, Guid.Empty, 5);
		}
	}

	internal void AddAppPrincipalToWeb(SPAppPrincipalInfo appPrincipal, SPAppPrincipalPermission permission)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		appPrincipal.EnsureAppPrincipalRealm(m_web);
		DemandWebAdmin();
		EnsureInSite(appPrincipal);
		if (!SPKillSwitch.IsActivated(AppPrincipalHelper.LogAppPermissionsCreation, "2/15/2018", "Log app permission creation"))
		{
			ULS.SendTraceTag(36246163u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Adding permisison {0} to web {1}", permission.PermissionKind.ToString(), m_web.ID);
		}
		AddOrUpdateAppPrincipalScopePerm(appPrincipal.SiteAppPrincipalId, appPrincipal.Name, m_web.ID, Guid.Empty, permission.ToStorage());
	}

	public void RemoveAppPrincipalPermissionFromWeb(SPAppPrincipal appPrincipal, bool removePermissionFromSubtree)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		RemoveAppPrincipalPermissionFromWeb(appPrincipal.AppPrincipalInfo, removePermissionFromSubtree);
	}

	internal void RemoveAppPrincipalPermissionFromWeb(SPAppPrincipalInfo appPrincipal, bool removePermissionFromSubtree)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		appPrincipal.EnsureAppPrincipalRealm(m_web);
		DemandWebAdmin();
		if (removePermissionFromSubtree)
		{
			RemoveAppPrincipalScopePerm(appPrincipal.Name, m_web.ID, null);
		}
		else
		{
			RemoveAppPrincipalScopePerm(appPrincipal.Name, m_web.ID, Guid.Empty);
		}
	}

	public void AddAppPrincipalToList(SPAppPrincipal appPrincipal, SPList list, SPAppPrincipalPermissionKind permission)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		AddAppPrincipalToList(appPrincipal.AppPrincipalInfo, list, permission);
	}

	internal void AddAppPrincipalToList(SPAppPrincipalInfo appPrincipal, SPList list, SPAppPrincipalPermissionKind permission)
	{
		appPrincipal.EnsureAppPrincipalRealm(m_web);
		AddAppPrincipalToList(appPrincipal, list, new SPAppPrincipalPermission(permission));
	}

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
		appPrincipal.EnsureAppPrincipalRealm(m_web);
		DemandListAdmin(list);
		EnsureInSite(appPrincipal);
		AddOrUpdateAppPrincipalScopePerm(appPrincipal.SiteAppPrincipalId, appPrincipal.Name, list.ParentWeb.ID, list.ID, permission.ToStorage());
	}

	public void RemoveAppPrincipalPermissionFromList(SPAppPrincipal appPrincipal, SPList list)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		RemoveAppPrincipalPermissionFromList(appPrincipal.AppPrincipalInfo, list);
	}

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
		appPrincipal.EnsureAppPrincipalRealm(m_web);
		DemandListAdmin(list);
		RemoveAppPrincipalScopePerm(appPrincipal.Name, m_web.ID, list.ID);
	}

	public SPAppPrincipalPermissionKind GetAppPrincipalSiteSubscriptionContentPermission(SPAppPrincipal appPrincipal)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		byte[] appPrincipalSiteSubscriptionPermission = GetAppPrincipalSiteSubscriptionPermission(appPrincipal, new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"));
		if (appPrincipalSiteSubscriptionPermission == null)
		{
			return SPAppPrincipalPermissionKind.None;
		}
		return SPAppPrincipalPermission.FromBinary(appPrincipalSiteSubscriptionPermission).PermissionKind;
	}

	public byte[] GetAppPrincipalSiteSubscriptionPermission(SPAppPrincipal appPrincipal, Guid appPermissionProviderId)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		AppRegistration appRegistration = new AppRegistration(SPServiceContext.GetContext(m_web.Site));
		return appRegistration.GetAppPermissions(appPrincipal.AppPrincipalInfo.Name, appPermissionProviderId)?.Permissions.FirstOrDefault((SPAppPrincipalTenantPermissionInfo p) => p.ProviderTypeId == appPermissionProviderId)?.GetPermBinary();
	}

	public SPAppPrincipalPermissionKind GetAppPrincipalSitePermission(SPAppPrincipal appPrincipal)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		SPAppPrincipalWithContentPermissions appPrincipalAndPermissions = GetAppPrincipalAndPermissions(appPrincipal.AppPrincipalInfo.Name);
		if (appPrincipalAndPermissions == null)
		{
			return SPAppPrincipalPermissionKind.None;
		}
		return appPrincipalAndPermissions.Permissions.FirstOrDefault((SPAppPrincipalScopedPermission p) => p.WebId == Guid.Empty && p.ListId == Guid.Empty)?.Permission.PermissionKind ?? SPAppPrincipalPermissionKind.None;
	}

	public SPAppPrincipalPermissionKind GetAppPrincipalWebPermission(SPAppPrincipal appPrincipal)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		SPAppPrincipalWithContentPermissions appPrincipalAndPermissions = GetAppPrincipalAndPermissions(appPrincipal.AppPrincipalInfo.Name);
		if (appPrincipalAndPermissions == null)
		{
			return SPAppPrincipalPermissionKind.None;
		}
		return appPrincipalAndPermissions.Permissions.FirstOrDefault((SPAppPrincipalScopedPermission p) => p.WebId == m_web.ID && p.ListId == Guid.Empty)?.Permission.PermissionKind ?? SPAppPrincipalPermissionKind.None;
	}

	internal SPAppPrincipalWithContentPermissions GetAppPrincipalAndPermissions(string appPrincipalName)
	{
		if (string.IsNullOrEmpty(appPrincipalName))
		{
			throw new ArgumentNullException("appPrincipalName");
		}
		SPServiceContext context = SPServiceContext.GetContext(m_web.Site);
		appPrincipalName = SPAppPrincipalInfo.NormalizeAppIdentifier(context, appPrincipalName);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetAppPrincipalAndPerms(m_web.Site.ID, appPrincipalName, m_web.ID);
		using SqlDataReader sqlDataReader = m_web.Site.SqlSession.ExecuteReader(sPSqlCommand);
		if (sqlDataReader.Read())
		{
			int ordinal = 0;
			if (sqlDataReader.IsDBNull(ordinal))
			{
				return null;
			}
			SPAppPrincipalInfo appPrincipal = CreateAppPrincipalInfo(sqlDataReader, m_web.Site.ID);
			if (!sqlDataReader.NextResult())
			{
				throw new SPException();
			}
			List<SPAppPrincipalScopedPermission> list = new List<SPAppPrincipalScopedPermission>();
			while (sqlDataReader.Read())
			{
				list.Add(CreateAppScopedPermission(sqlDataReader));
			}
			return new SPAppPrincipalWithContentPermissions(appPrincipal, list.AsReadOnly());
		}
		return null;
	}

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
		Dictionary<string, SPAppPrincipalWithContentPermissions> appPrincipalWithContentPermissions = GetAppPrincipalWithContentPermissions(web, list);
		foreach (string item in list)
		{
			permissions[item] = false;
			if (appPrincipalWithContentPermissions.TryGetValue(item, out var value))
			{
				bool disabled = false;
				if (DoesAppHaveContentPermission(value, web.ID, listId, requiredPerm, out disabled))
				{
					permissions[item] = true;
					continue;
				}
				if (disabled)
				{
					continue;
				}
			}
			if (DoesAppHaveWebPermissionFromTenantData(web, item, requiredPerm))
			{
				permissions[item] = true;
			}
		}
	}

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
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.AppendQuery("DECLARE @WebId uniqueidentifier; DECLARE @SiteId uniqueidentifier; SET @SiteId = ");
		sPSqlCommand.AppendGuid(web.Site.ID);
		sPSqlCommand.AppendQuery("; SET @WebId = ");
		sPSqlCommand.AppendGuid(web.ID);
		sPSqlCommand.AppendQuery(";");
		foreach (string appPrincipalId in appPrincipalIds)
		{
			sPSqlCommand.AppendQuery("EXEC proc_SecGetAppPrincipalAndPerms @SiteId, ");
			sPSqlCommand.AppendLiteral(appPrincipalId, bAddComma: true);
			sPSqlCommand.AppendQuery("@WebId;");
		}
		using SqlDataReader sqlDataReader = web.Site.SqlSession.ExecuteReader(sPSqlCommand);
		do
		{
			if (sqlDataReader.Read())
			{
				SPAppPrincipalInfo sPAppPrincipalInfo = CreateAppPrincipalInfo(sqlDataReader, web.Site.ID);
				if (!sqlDataReader.NextResult())
				{
					ULS.SendTraceTag(2744396u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "Unable to get the expected permission rowset for app {0}", sPAppPrincipalInfo.Name);
					throw new SPException();
				}
				List<SPAppPrincipalScopedPermission> list = new List<SPAppPrincipalScopedPermission>();
				while (sqlDataReader.Read())
				{
					list.Add(CreateAppScopedPermission(sqlDataReader));
				}
				dictionary[sPAppPrincipalInfo.Name] = new SPAppPrincipalWithContentPermissions(sPAppPrincipalInfo, list.AsReadOnly());
			}
		}
		while (sqlDataReader.NextResult());
		return dictionary;
	}

	private static bool DoesAppHaveContentPermission(SPAppPrincipalWithContentPermissions appPrincipalWithContentPermissions, Guid webId, Guid listId, SPAppPrincipalPermissionKind requiredPerm, out bool disabled)
	{
		if (appPrincipalWithContentPermissions == null)
		{
			throw new ArgumentNullException("appPrincipalWithContentPermissions");
		}
		disabled = false;
		if ((appPrincipalWithContentPermissions.AppPrincipal.Flag & 1) != 0)
		{
			ULS.SendTraceTag(2744397u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app {0} is disabled", appPrincipalWithContentPermissions.AppPrincipal.Name);
			disabled = true;
			return false;
		}
		SPAppPrincipalScopedPermission sPAppPrincipalScopedPermission = appPrincipalWithContentPermissions.Permissions.FirstOrDefault((SPAppPrincipalScopedPermission perm) => perm.WebId == Guid.Empty);
		SPAppPrincipalScopedPermission sPAppPrincipalScopedPermission2 = appPrincipalWithContentPermissions.Permissions.FirstOrDefault((SPAppPrincipalScopedPermission perm) => perm.WebId == webId && perm.ListId == Guid.Empty);
		SPAppPrincipalScopedPermission sPAppPrincipalScopedPermission3 = null;
		if (listId != Guid.Empty)
		{
			sPAppPrincipalScopedPermission3 = appPrincipalWithContentPermissions.Permissions.FirstOrDefault((SPAppPrincipalScopedPermission perm) => perm.WebId == webId && perm.ListId == listId);
		}
		if (sPAppPrincipalScopedPermission != null && sPAppPrincipalScopedPermission.Permission.PermissionKind >= requiredPerm)
		{
			ULS.SendTraceTag(2744398u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "The app {0} has permission {1} on SPSite.", appPrincipalWithContentPermissions.AppPrincipal.Name, sPAppPrincipalScopedPermission.Permission.PermissionKind);
			return true;
		}
		if (sPAppPrincipalScopedPermission2 != null && sPAppPrincipalScopedPermission2.Permission.PermissionKind >= requiredPerm)
		{
			ULS.SendTraceTag(2744399u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "The app {0} has permission {1} on SPWeb.", appPrincipalWithContentPermissions.AppPrincipal.Name, sPAppPrincipalScopedPermission2.Permission.PermissionKind);
			return true;
		}
		if (sPAppPrincipalScopedPermission3 != null && sPAppPrincipalScopedPermission3.Permission.PermissionKind >= requiredPerm)
		{
			ULS.SendTraceTag(2744400u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "The app {0} has permission {1} on SPList with id {2}.", appPrincipalWithContentPermissions.AppPrincipal.Name, sPAppPrincipalScopedPermission3.Permission.PermissionKind, listId);
			return true;
		}
		if (listId == Guid.Empty)
		{
			ULS.SendTraceTag(2744401u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app {0} does not have required permission {1}. SitePerm={2}, WebPerm={3}", appPrincipalWithContentPermissions.AppPrincipal.Name, requiredPerm, (sPAppPrincipalScopedPermission == null) ? "None" : sPAppPrincipalScopedPermission.Permission.PermissionKind.ToString(), (sPAppPrincipalScopedPermission2 == null) ? "None" : sPAppPrincipalScopedPermission2.Permission.PermissionKind.ToString());
		}
		else
		{
			ULS.SendTraceTag(2744402u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app {0} does not have required permission {1} on list {2}. SitePerm={3}, WebPerm={4}, ListPerm={5}", appPrincipalWithContentPermissions.AppPrincipal.Name, requiredPerm, listId, (sPAppPrincipalScopedPermission == null) ? "None" : sPAppPrincipalScopedPermission.Permission.PermissionKind.ToString(), (sPAppPrincipalScopedPermission2 == null) ? "None" : sPAppPrincipalScopedPermission2.Permission.PermissionKind.ToString(), (sPAppPrincipalScopedPermission3 == null) ? "None" : sPAppPrincipalScopedPermission3.Permission.PermissionKind.ToString());
		}
		return false;
	}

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
		SPAppPrincipalWithTenantPermissions appPermissions = appRegistration.GetAppPermissions(appPrincipalId, new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"), throwIfNotExists: false);
		if (appPermissions == null)
		{
			ULS.SendTraceTag(2744403u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app {0} does not exists in AppManagement service", appPrincipalId);
			return false;
		}
		if ((appPermissions.AppPrincipal.Flag & 1) != 0)
		{
			ULS.SendTraceTag(2744404u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app {0} is disabled.", appPrincipalId);
			return false;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		SPAppPrincipalTenantPermissionInfo sPAppPrincipalTenantPermissionInfo = appPermissions.Permissions.FirstOrDefault((SPAppPrincipalTenantPermissionInfo p) => p.ProviderTypeId == new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"));
		if (sPAppPrincipalTenantPermissionInfo != null && sPAppPrincipalTenantPermissionInfo.Perm != null)
		{
			num = BitConverter.ToInt32(sPAppPrincipalTenantPermissionInfo.Perm, 0);
			if (num >= (int)requiredPerm)
			{
				ULS.SendTraceTag(2744405u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "The app {0} has tenant permission {1}.", appPrincipalId, num);
				return true;
			}
		}
		if (appPermissions.AppInstanceId.HasValue && !string.IsNullOrEmpty(appPermissions.DeploymentData) && appPermissions.AppInstanceId.HasValue && !string.IsNullOrEmpty(appPermissions.DeploymentData))
		{
			SPTenantAppInstanceData sPTenantAppInstanceData = null;
			try
			{
				sPTenantAppInstanceData = SPUtilityInternal.GetDataContractObjectFromXmlString<SPTenantAppInstanceData>(appPermissions.DeploymentData);
			}
			catch (SerializationException)
			{
				ULS.SendTraceTag(2744406u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "Failed to deserialize tenant app data. AppId={0}, DeploymentData={1}", appPrincipalId, appPermissions.DeploymentData);
			}
			if (sPTenantAppInstanceData != null)
			{
				string text = web.Site.Url;
				string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(web.Site.ServerRelativePath);
				Guid iD = web.Site.ID;
				int webTemplateId = web.WebTemplateId;
				int configuration = web.Configuration;
				if (text != null && text.EndsWith("/", StringComparison.Ordinal))
				{
					text = text.Substring(0, text.Length - 1);
				}
				if (sPTenantAppInstanceData.ShouldApplyTo(decodedUrlOrDefault, text, iD, SPTenantAppInstanceData.CombineWebTemplateName(webTemplateId, configuration)))
				{
					ULS.SendTraceTag(2744407u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The SitePerm={0} and WebPerm={1} will be applied to to app {2} as deployment data is applicable to webTemplateId={3}, webTemplateConfigurationId={4} serverRelativeUrl={5}, fullUrl={6}", sPTenantAppInstanceData.SitePermission, sPTenantAppInstanceData.WebPermission, appPrincipalId, webTemplateId, configuration, decodedUrlOrDefault, text);
					num2 = sPTenantAppInstanceData.SitePermission;
					num3 = sPTenantAppInstanceData.WebPermission;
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
					ULS.SendTraceTag(2744408u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app's deployment data for app {0} is not applied to webTemplateId={1}, webTemplateConfigurationId={2} serverRelativeUrl={3}, fullUrl={4}", appPrincipalId, webTemplateId, configuration, decodedUrlOrDefault, text);
				}
			}
		}
		ULS.SendTraceTag(2744409u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The app {0} does not have required perm {1} from tenant data. TenantPerm={2},SitePerm={3},WebPerm={4}", appPrincipalId, requiredPerm, num, num2, num3);
		return false;
	}

	internal ReadOnlyCollection<SPAppPrincipalInfo> GetAppPrincipalsHavingPermissionInSite()
	{
		DemandSiteAdmin();
		List<SPAppPrincipalInfo> list = new List<SPAppPrincipalInfo>();
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetAppPrincipalHavingPermsInSite(m_web.Site.ID))
		{
			using SqlDataReader sqlDataReader = m_web.Site.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				SPAppPrincipalInfo item = CreateAppPrincipalInfo(sqlDataReader, m_web.Site.ID);
				list.Add(item);
			}
		}
		return list.AsReadOnly();
	}

	internal ReadOnlyCollection<SPAppPrincipalInfo> GetAppPrincipalsHavingPermissionInWeb()
	{
		DemandWebAdmin();
		List<SPAppPrincipalInfo> list = new List<SPAppPrincipalInfo>();
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetAppPrincipalHavingPermsInWeb(m_web.Site.ID, m_web.ID))
		{
			using SqlDataReader sqlDataReader = m_web.Site.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				SPAppPrincipalInfo item = CreateAppPrincipalInfo(sqlDataReader, m_web.Site.ID);
				list.Add(item);
			}
		}
		return list.AsReadOnly();
	}

	public bool IsAppOnlyPolicyAllowed(SPAppPrincipal appPrincipal)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		return IsAppOnlyPolicyAllowed(appPrincipal.AppPrincipalInfo);
	}

	internal bool IsAppOnlyPolicyAllowed(SPAppPrincipalInfo appPrincipalInfo)
	{
		if (appPrincipalInfo == null)
		{
			throw new ArgumentNullException("appPrincipalInfo");
		}
		appPrincipalInfo.EnsureAppPrincipalRealm(m_web);
		AppRegistration appRegistration = new AppRegistration(SPServiceContext.GetContext(m_web.Site));
		SPAppPrincipalInfo appInfo = appRegistration.GetAppInfo(appPrincipalInfo.Name);
		return 0 != (appInfo.Flag & 4);
	}

	internal static bool IsCurrentUserTenantAdministrator()
	{
		bool flag = false;
		if (SPFarm.Local != null)
		{
			flag = SPFarm.Local.CurrentUserIsAdministrator(allowContentApplicationAccess: true);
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
			if (!flag && !SPTenantAdmin.IsCurrentUserTenantAdministrator() && !SPTenantAdmin.IsCurrentUserMemberOfTenantAdminsGroup())
			{
				return IsDelegatedTenantAdminForApps();
			}
			return true;
		}
		string key = "SPAppPrincipalPermissionsManager.IsCurrentUserTenantAdministrator";
		object obj = HttpContext.Current.Items[key];
		if (obj == null)
		{
			obj = flag || SPTenantAdmin.IsCurrentUserTenantAdministrator() || SPTenantAdmin.IsCurrentUserMemberOfTenantAdminsGroup() || IsDelegatedTenantAdminForApps();
			HttpContext.Current.Items[key] = obj;
		}
		return (bool)obj;
	}

	internal static bool IsDelegatedTenantAdminForApps()
	{
		if (!SPContext.IsCurrentContextInitialized)
		{
			ULS.SendTraceTag(5566682u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "Context is not intialized.");
			return false;
		}
		if (SPContext.Current == null || SPContext.Current.Site == null)
		{
			ULS.SendTraceTag(5566683u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "Context is intialized, but context object is null or current site is null.");
			return false;
		}
		if (SPContext.Current.Site.SiteSubscription != null && SPContext.Current.Site.SiteSubscription.Id != null && SPContext.Current.Site.SiteSubscription.Id.Id != SPSiteSubscriptionIdentifier.Default.Id)
		{
			ULS.SendTraceTag(5566684u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Verbose, "SPSite has subscription, so not checking WebApplication Acl for AppUser permissions.");
			return false;
		}
		if (SPContext.Current.Site.WebApplication == null)
		{
			ULS.SendTraceTag(5566685u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "WebApplication for current context site is null, so not checking WebApplication Acl for AppUser permissions.");
			return false;
		}
		ULS.SendTraceTag(5566686u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Verbose, "SPSite does not have subscription so using WebApplication Acl for AppUser permissions.");
		return SPContext.Current.Site.WebApplication.AppUserAcl.DoesUserHavePermissions(SPAppUserRights.TenantAdmin);
	}

	internal static bool IsUserWebAdmin(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.CurrentUser == null)
		{
			return false;
		}
		if (!SPAppAdministrationSecurityContext.IsUserWebAdminIgnoreAcp(web))
		{
			return IsCurrentUserTenantAdministrator();
		}
		return true;
	}

	internal static void DemandWebAdmin(SPWeb web)
	{
		if (!IsUserWebAdmin(web))
		{
			UnauthorizedAccessException ex = new UnauthorizedAccessException();
			SPGlobal.HandleUnauthorizedAccessException(ex);
			throw ex;
		}
	}

	private void DemandWebAdmin()
	{
		DemandWebAdmin(m_web);
	}

	private void DemandTenantAdmin()
	{
		if (!IsCurrentUserTenantAdministrator())
		{
			UnauthorizedAccessException ex = new UnauthorizedAccessException();
			SPGlobal.HandleUnauthorizedAccessException(ex);
			throw ex;
		}
	}

	internal static bool IsUserSiteAdmin(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.CurrentUser == null)
		{
			return false;
		}
		if (!web.UserIsSiteAdmin)
		{
			return IsCurrentUserTenantAdministrator();
		}
		return true;
	}

	private void DemandSiteAdmin()
	{
		if (!IsUserSiteAdmin(m_web))
		{
			UnauthorizedAccessException ex = new UnauthorizedAccessException();
			SPGlobal.HandleUnauthorizedAccessException(ex);
			throw ex;
		}
	}

	private static bool IsUserListAdmin(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (!list.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
		{
			return IsCurrentUserTenantAdministrator();
		}
		return true;
	}

	private void DemandListAdmin(SPList list)
	{
		if (!IsUserListAdmin(list))
		{
			UnauthorizedAccessException ex = new UnauthorizedAccessException();
			SPGlobal.HandleUnauthorizedAccessException(ex);
			throw ex;
		}
	}

	private static SPAppPrincipalInfo CreateAppPrincipalInfo(SqlDataReader reader, Guid siteId)
	{
		int num = 0;
		int @int = reader.GetInt32(num++);
		string name = reader.GetString(num++);
		string title = reader.GetString(num++);
		int int2 = reader.GetInt32(num++);
		SPAppPrincipalInfo sPAppPrincipalInfo = new SPAppPrincipalInfo(name);
		sPAppPrincipalInfo.Title = title;
		sPAppPrincipalInfo.Flag = int2;
		sPAppPrincipalInfo.SiteAppPrincipalId = @int;
		sPAppPrincipalInfo.SiteId = siteId;
		sPAppPrincipalInfo.Source = SPAppPrincipalInfoSource.ContentDatabase;
		return sPAppPrincipalInfo;
	}

	private static SPAppPrincipalScopedPermission CreateAppScopedPermission(SqlDataReader reader)
	{
		int num = 0;
		Guid guid = reader.GetGuid(num++);
		Guid guid2 = reader.GetGuid(num++);
		int @int = reader.GetInt32(num++);
		return new SPAppPrincipalScopedPermission(guid, guid2, SPAppPrincipalPermission.FromStorage(@int));
	}

	private void AddOrUpdateAppPrincipalScopePerm(int appPrincipalId, string appName, Guid webId, Guid listId, int perm)
	{
		SPUtility.ValidateFormDigest();
		int num = SPWebService.ContentService.MaxListsAccessedByApp;
		if (num <= 0)
		{
			num = 100;
		}
		ULS.SendTraceTag(6047874u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppId={0}, SiteId={1}, WebId= {2}, ListId = {3}, Perm = {4}, User = {5}", appName, m_web.Site.ID, webId, listId, perm, m_web.CurrentUser.LoginName);
		if (AppRegistrationAdmin.IsAppAuditEnabled(m_web.Site))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "<PermissionGrant><AppId>{0}</AppId><WebId>{1}</WebId><ListId>{2}</ListId><Perm>{3}</Perm></PermissionGrant>", SPHttpUtility.HtmlEncode(appName), webId, listId, perm);
			AppRegistrationAdmin.LogAppPermissionInformation(m_web, message, SPAuditEventType.AppPermissionGrant);
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecAddOrUpdateAppPrincipalPerm(m_web.Site.ID, appPrincipalId, webId, listId, perm, num);
		m_web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			if (sPSqlCommand.ReturnValue == 4)
			{
				ULS.SendTraceTag(2359309u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "The app {0} was granted permission to too many individual lists", appName);
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "TooManyListScopePermission", appName, num));
			}
			ULS.SendTraceTag(1345431u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Unexpected return value {0} from proc_SecAddOrUpdateAppPrincipalPerm when grant permission to app name={1}", sPSqlCommand.ReturnValue, appName);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "GenericUnexpectedError"));
		}
	}

	private void RemoveAppPrincipalScopePerm(string appPrincipalName, Guid? webId, Guid? listId)
	{
		SPUtility.ValidateFormDigest();
		ULS.SendTraceTag(6047875u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppId={0}, SiteId={1}, WebId= {2}, ListId = {3}, User = {4}", appPrincipalName, m_web.Site.ID, webId, listId, m_web.CurrentUser.LoginName);
		if (AppRegistrationAdmin.IsAppAuditEnabled(m_web.Site))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "<PermissionRemoved><AppId>{0}</AppId><WebId>{1}</WebId><ListId>{2}</ListId></PermissionRemoved>", new object[3]
			{
				SPHttpUtility.HtmlEncode(appPrincipalName),
				webId,
				listId
			});
			AppRegistrationAdmin.LogAppPermissionInformation(m_web, message, SPAuditEventType.AppPermissionDelete);
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecRemoveAppPrincipalPerms(m_web.Site.ID, appPrincipalName, webId, listId);
		m_web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal static string SuperuserUpdateAppPrincipalFlags(SqlSession sqlSession, Guid appInstanceId, Guid siteId, SPAppPrincipalFlag flag, bool setOrClearFlags)
	{
		SPAppAdministrationSecurityContext.DemandFarmAdminRights();
		SPUtility.ValidateFormDigest();
		SqlParameter AppPrincipalName;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateAppPrincipalFlags(siteId, appInstanceId, (int)flag, setOrClearFlags, out AppPrincipalName);
		sqlSession.ExecuteNonQuery(sPSqlCommand);
		return (string)AppPrincipalName.Value;
	}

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
		string text = null;
		SPAppPermissionRequestXmlAppInfo sPAppPermissionRequestXmlAppInfo = SPAppPermissionProvider.ParseAppPermissionRequestXmlAppInfo(xeAppPermissionRequests, xeAppPrincipal);
		text = sPAppPermissionRequestXmlAppInfo.AppPrincipal;
		if (string.IsNullOrEmpty(text))
		{
			text = Guid.NewGuid().ToString("D");
			bool internalAppPrincipal = sPAppPermissionRequestXmlAppInfo.InternalAppPrincipal;
			List<string> list = new List<string>(sPAppPermissionRequestXmlAppInfo.EndpointAuthorities);
			if (list.Count == 0 && !internalAppPrincipal)
			{
				list.Add(text);
			}
			string redirectUrl = sPAppPermissionRequestXmlAppInfo.RedirectUrl;
			SecureString clientSecret = null;
			if (!string.IsNullOrEmpty(sPAppPermissionRequestXmlAppInfo.AppSecret))
			{
				clientSecret = SPSecureString.FromString(sPAppPermissionRequestXmlAppInfo.AppSecret);
			}
			SPAppPrincipalInfo sPAppPrincipalInfo = CreateAppPrincipal(web, text, appTitle, list, redirectUrl, internalAppPrincipal, clientSecret, sPAppPermissionRequestXmlAppInfo.AutoDeployed);
			return sPAppPrincipalInfo.Name;
		}
		SPAppPrincipalIdentifier appPrincipalIdentifier = SPAppPrincipalIdentifier.CreateFromClientId(text, SPAppPrincipalIdentityProvider.External, SPServiceContext.GetContext(web.Site));
		SPAppPrincipal sPAppPrincipal = SPMarketplaceAppPrincipalManager.GetManager(web).LookupAppPrincipalOrCreateUsingMarketplaceData(appPrincipalIdentifier);
		if (sPAppPrincipal == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AzureAccessControlApplicationIdentifierNotExists", text));
		}
		return sPAppPrincipal.AppPrincipalInfo.Name;
	}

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
		SPAppPrincipal sPAppPrincipal = null;
		SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(web);
		if (bInternalApp)
		{
			SPInternalAppPrincipalCreationParameters sPInternalAppPrincipalCreationParameters = new SPInternalAppPrincipalCreationParameters(appId, title);
			sPInternalAppPrincipalCreationParameters.ApplicationEndpointAuthorities.AddRange(endpointAuthorities);
			if (!string.IsNullOrEmpty(redirectUrl))
			{
				sPInternalAppPrincipalCreationParameters.RedirectAddresses.Add(new Uri(redirectUrl));
			}
			sPAppPrincipal = manager.CreateAppPrincipal(sPInternalAppPrincipalCreationParameters);
		}
		else
		{
			SecureString secureString = clientSecret;
			if (secureString == null)
			{
				secureString = SPApplicationSecretManager.GenerateSecret(32);
			}
			SPAppPrincipalCredential credential = SPAppPrincipalCredential.CreateFromSymmetricKey(secureString, DateTime.UtcNow, DateTime.UtcNow.AddYears(1));
			SPExternalAppPrincipalCreationParameters sPExternalAppPrincipalCreationParameters = new SPExternalAppPrincipalCreationParameters(appId, title, endpointAuthorities, credential);
			if (!string.IsNullOrEmpty(redirectUrl))
			{
				sPExternalAppPrincipalCreationParameters.RedirectAddresses.Add(new Uri(redirectUrl));
			}
			sPAppPrincipal = manager.CreateAppPrincipal(sPExternalAppPrincipalCreationParameters);
		}
		if (bAutoDeployed)
		{
			AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(web);
			ULS.SendTraceTag(2359310u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Updating app principal {0}'s AutoDeployed flag", sPAppPrincipal.AppPrincipalInfo.Name);
			appRegistrationAdmin.UpdateAppPrincipalFlags(sPAppPrincipal.AppPrincipalInfo.Name, SPAppPrincipalFlag.AutoDeployed, setOrClearFlags: true);
		}
		return sPAppPrincipal.AppPrincipalInfo;
	}

	internal static void CleanupAppPrincipalPermissionsOnAppUninstall(SqlSession sqlSession, Guid siteId, Guid webId, Guid appInstanceId, string appPrincipalId, bool deleteAutoDeployedAppPrincipal)
	{
		if (string.IsNullOrEmpty(appPrincipalId))
		{
			ULS.SendTraceTag(2413081u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "There is no app principal for AppInstanceId={0}, do not need to cleanup app principal's permission when the app is uninstalled", appInstanceId.ToString());
			return;
		}
		if (SPServiceContext.Current == null)
		{
			ULS.SendTraceTag(2359311u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "There is no service context while cleanup app principal permission for (AppId={0}, AppInstanceId={1})", appPrincipalId, appInstanceId.ToString());
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoServiceContext"));
		}
		AppRegistration appRegistration = new AppRegistration(SPServiceContext.Current);
		bool flag = false;
		SPAppPrincipalInfo appInfo = appRegistration.GetAppInfo(appPrincipalId, throwIfNotExists: false);
		if (appInfo == null)
		{
			ULS.SendTraceTag(2359312u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app principal {0} cannot be found in the AppManagement service.", appPrincipalId);
		}
		else if ((appInfo.Flag & 0x10) != 0)
		{
			if ((appInfo.Flag & 8) == 0)
			{
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(2359313u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app principal {0} is already marked as deleted, do not need to delete it again.", appPrincipalId);
			}
		}
		SprocWrappers.RemoveAppInstancePerms(sqlSession, siteId, appInstanceId, webId, appPrincipalId);
		AppRegistrationAdmin.RemoveAppPrincipalAppInstancePerms(appPrincipalId, appInstanceId);
		if (!deleteAutoDeployedAppPrincipal || !flag)
		{
			return;
		}
		ULS.SendTraceTag(2359314u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Deleting the auto deployed principal {0}.", appPrincipalId);
		try
		{
			SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
			string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(appPrincipalId);
			SPAppPrincipal sPAppPrincipal = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(clientIdFromAppPrincipalEncodedClaim));
			if (sPAppPrincipal == null)
			{
				ULS.SendTraceTag(2359315u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app principal {0} cannot be found in the app principal directory. Do not need to delete it from app principal directory.", appPrincipalId);
			}
			else
			{
				manager.DeleteAppPrincipal(sPAppPrincipal);
				ULS.SendTraceTag(2359316u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Deleted the auto deployed principal {0}.", appPrincipalId);
			}
		}
		catch (Exception ex)
		{
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(2359317u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Error while deleting app principal {0}. Exception={1}. The exception is ignored.", appInstanceId, ex.ToString());
		}
	}

	public void AddSiteSubscriptionQueryAsUserPermission(SPAppPrincipal appPrincipal)
	{
		Guid providerTypeId = new Guid("E35199BF-3211-4334-A279-A8752D370E55");
		AddSiteSubscriptionPermission(appPrincipal, providerTypeId, CanQueryAsUserIgnoreAppPrincipalPermission);
		ULS.SendTraceTag(3962837u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Added SiteSubscriptionQuery permission for App Principal, new status: {0}", GetSiteSubscriptionQueryAsUserPermission(appPrincipal));
	}

	public bool GetSiteSubscriptionQueryAsUserPermission(SPAppPrincipal appPrincipal)
	{
		return GetAppPrincipalSiteSubscriptionPermission(appPrincipal, Guid.Parse("E35199BF-3211-4334-A279-A8752D370E55"))?.SequenceEqual(CanQueryAsUserIgnoreAppPrincipalPermission) ?? false;
	}

	public void RemoveSiteSubscriptionQueryAsUserPermission(SPAppPrincipal appPrincipal)
	{
		Guid providerTypeId = new Guid("E35199BF-3211-4334-A279-A8752D370E55");
		RemoveSiteSubscriptionPermission(appPrincipal, providerTypeId);
		ULS.SendTraceTag(3962838u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Removed SiteSubscriptionQuery permission for App Principal, new status: {0}", GetSiteSubscriptionQueryAsUserPermission(appPrincipal));
	}
}
