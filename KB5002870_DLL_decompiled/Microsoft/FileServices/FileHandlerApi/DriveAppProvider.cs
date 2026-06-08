using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.FileHandlerApi;

internal static class DriveAppProvider
{
	private static readonly Guid AllowForceRefreshKillSwitch = new Guid("6AC339F4-05CD-4E72-AA99-7AE66AE4B86A");

	public static List<DriveApp> GetAppsUsingLegacyFileHandlerApi(SPUserToken userToken)
	{
		bool forceRefresh = false;
		if (!FeatureHelper.Instance.IsKilled(AllowForceRefreshKillSwitch, "08/01/2017", "AllowForceRefreshKillSwitch") && HttpContext.Current != null)
		{
			forceRefresh = SPRequestParameterUtility.GetValue<int>(HttpContext.Current.Request, "forceRefresh") == 1;
		}
		IDriveAppDataProvider driveAppDataProvider = new DriveAppDataProvider();
		IDriveAppCacheSettings settings = new DriveAppCacheSettings();
		Action scheduleAsyncDriveAppCacheUpdate = delegate
		{
			ScheduleAsyncDriveAppCacheUpdate(userToken, forceRefresh);
		};
		DriveAppCache driveAppCache = new DriveAppCache(driveAppDataProvider, settings, scheduleAsyncDriveAppCacheUpdate);
		List<DriveApp> driveApps = driveAppCache.GetDriveApps(forceRefresh);
		if (driveAppDataProvider is DriveAppDataProvider)
		{
			DriveAppDataProvider driveAppDataProvider2 = driveAppDataProvider as DriveAppDataProvider;
			driveAppDataProvider2.Dispose();
		}
		return driveApps;
	}

	private static void ScheduleAsyncDriveAppCacheUpdate(SPUserToken userToken, bool forceRefresh)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		string userPrincipalName = GetUserPrincipalName();
		Guid result = Guid.Empty;
		if (!Guid.TryParse(SPIdentityContext.Current.ObjectId, out result))
		{
			DirectorySession fbiSession = new DirectorySession("OneDriveAPI");
			IProfileProxy profileProxy = ProfileProxyProvider.GetProfileProxy();
			result = profileProxy.GetUserIdFromUpn(fbiSession, userPrincipalName);
		}
		DriveCacheRefreshContext driveCacheRefreshContext = new DriveCacheRefreshContext(SPDiagnosticsState.Current, userPrincipalName, result, forceRefresh);
		SPThreadPool.QueueUserWorkItemWithCurrentContext((WaitCallback)RefreshCacheCallback, (object)driveCacheRefreshContext, userToken);
	}

	private static void RefreshCacheCallback(object state)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected O, but got Unknown
		DriveAppDataProvider driveAppDataProvider = new DriveAppDataProvider();
		DriveCacheRefreshContext context = null;
		try
		{
			context = (DriveCacheRefreshContext)state;
			SPAsyncThreadDiagnosticsContext val = new SPAsyncThreadDiagnosticsContext(context.DiagnosticState);
			try
			{
				string objToWrite = null;
				DirectorySession forceRefreshUnawareFbiSession = new DirectorySession("OneDriveAPI");
				TenantRequestSchema tenantSchema = new TenantRequestSchema();
				((RequestSchema)tenantSchema).Properties.Add(Tenant.BuiltInSchema.Properties.AdminAssignedAppPrincipalIds);
				Tenant fbiTenant = null;
				DirectorySession forceRefreshAwareFbiSession = (context.ForceRefresh ? new DirectorySession("OneDriveAPI", (DirectorySessionOptions)256, (string)null) : new DirectorySession("OneDriveAPI"));
				UserRequestSchema userSchema = new UserRequestSchema();
				((RequestSchema)userSchema).Properties.Add(User.BuiltInSchema.Properties.AssignedAppPrincipalResourceIds);
				User fbiUser = null;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					fbiTenant = forceRefreshUnawareFbiSession.GetTenant(tenantSchema);
					fbiUser = forceRefreshAwareFbiSession.GetUser(context.ObjectId, userSchema);
				});
				IEnumerable<Guid> servicePrincipalIds = null;
				IEnumerable<ServicePrincipal> servicePrincipals = null;
				if (((IDirectoryObjectAttribute)((DirectoryObject)fbiTenant).GetProperty(Tenant.BuiltInSchema.Properties.AdminAssignedAppPrincipalIds)).Value is Collection<Guid> collection)
				{
					servicePrincipalIds = collection;
				}
				if (((IDirectoryObjectAttribute)((DirectoryObject)fbiUser).GetProperty(User.BuiltInSchema.Properties.AssignedAppPrincipalResourceIds)).Value is Collection<Guid> collection2)
				{
					servicePrincipalIds = ((servicePrincipalIds != null) ? servicePrincipalIds.Union(collection2) : collection2);
				}
				if (servicePrincipalIds != null)
				{
					ServicePrincipalRequestSchema servicePrincipalRequestSchema = new ServicePrincipalRequestSchema();
					((RequestSchema)servicePrincipalRequestSchema).Properties.Add(ServicePrincipal.BuiltInSchema.Properties.AppDisplayName);
					((RequestSchema)servicePrincipalRequestSchema).Properties.Add(ServicePrincipal.BuiltInSchema.Properties.AppPrincipalId);
					((RequestSchema)servicePrincipalRequestSchema).Properties.Add(ServicePrincipal.BuiltInSchema.Properties.AddIns);
					SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
					{
						servicePrincipals = forceRefreshUnawareFbiSession.GetServicePrincipals(servicePrincipalIds, servicePrincipalRequestSchema);
					});
					if (servicePrincipals != null)
					{
						servicePrincipals = servicePrincipals.Where((ServicePrincipal sp) => sp != null && sp.AddIns != null && sp.AddIns.Count > 0);
						objToWrite = ManifestSerializer.Serialize(servicePrincipals);
					}
				}
				driveAppDataProvider.WriteObject(objToWrite, "vti_vroom_fileHandlers", null);
				driveAppDataProvider.Dispose();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22639437u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Exception refreshing cache : {0}", new object[1] { ex.ToString() });
		}
	}

	private static string GetUserPrincipalName()
	{
		string text = null;
		SPUser val = null;
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			val = SPContext.Current.Web.CurrentUser;
		}
		bool flag = false;
		if (SPAppRequestContext.Current != null && SPAppRequestContext.Current.IsAppOnlyRequest)
		{
			flag = true;
		}
		if (!flag && val != null)
		{
			text = ((SPPrincipal)val).LoginName;
			if (text.Equals("sharepoint\\system", StringComparison.OrdinalIgnoreCase))
			{
				string name = Thread.CurrentPrincipal.Identity.Name;
				if (string.IsNullOrEmpty(name))
				{
					name = WindowsIdentity.GetCurrent().Name;
				}
				text = ((!SPClaimProviderManager.IsEncodedClaim(name)) ? name : SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(name));
			}
			if (((SPPrincipal)val).ParentWeb.Site != null && ((SPPrincipal)val).ParentWeb.Site.WebApplication.UseClaimsAuthentication && SPClaimProviderManager.IsEncodedClaim(text))
			{
				SPClaim val2 = SPClaimProviderManager.Local.DecodeClaim(text);
				if (val2 != null)
				{
					text = val2.Value;
				}
			}
		}
		return text;
	}
}
