using System;
using System.Globalization;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200066E RID: 1646
	internal static class SPAppAdministrationSecurityContext
	{
		// Token: 0x060040DC RID: 16604 RVA: 0x00207AE0 File Offset: 0x00205CE0
		private static string GetThreadCurrentPrincipalIdentityName()
		{
			string text = null;
			try
			{
				IPrincipal currentPrincipal = Thread.CurrentPrincipal;
				IIdentity identity = currentPrincipal.Identity;
				if (identity == null)
				{
					text = "<null Thread.CurrentPrincipal.Identity>";
				}
				else
				{
					text = identity.Name;
					if (text == null)
					{
						text = "<null Thread.CurrentPrincipal.Identity.Name>";
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(561729U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "GetThreadCurrentPrincipalIdentityName failed. {0}", new object[] { ex.ToString() });
				text = "<error>";
			}
			return text;
		}

		// Token: 0x060040DD RID: 16605 RVA: 0x00207B60 File Offset: 0x00205D60
		private static string GetWindowsIdentityGetCurrentName()
		{
			string text = null;
			try
			{
				ULS.SendTraceTag(561730U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Checking WindowsIdentity>GetCurrent.");
				using (WindowsIdentity current = WindowsIdentity.GetCurrent())
				{
					text = current.Name;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(561731U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "GetWindowsIdentityGetCurrentName failed. {0}", new object[] { ex.ToString() });
				text = "<error>";
			}
			return text;
		}

		// Token: 0x060040DE RID: 16606 RVA: 0x00207BF0 File Offset: 0x00205DF0
		private static string GetHttpContextCurrentUserIdentityName()
		{
			string text = null;
			try
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					text = "<null HttpContext.Current>";
				}
				else
				{
					IPrincipal user = httpContext.User;
					if (user == null)
					{
						text = "<null HttpContext.Current.User>";
					}
					else
					{
						IIdentity identity = user.Identity;
						if (identity == null)
						{
							text = "<null HttpContext.Current.User.Identity>";
						}
						else
						{
							text = identity.Name;
							if (text == null)
							{
								text = "<null HttpContext.Current.User.Identity.Name>";
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(561732U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "GetHttpContextCurrentUserIdentityName failed. {0}", new object[] { ex.ToString() });
				text = "<error>";
			}
			return text;
		}

		// Token: 0x060040DF RID: 16607 RVA: 0x00207C8C File Offset: 0x00205E8C
		private static void DemandSiteNotReadOnly(SPSite site)
		{
			if (!SPAppAdministrationSecurityContext.CheckForSiteNotReadOnly(site))
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SiteIsReadOnly", new object[0]);
				ULS.SendTraceTag(2119556U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for site to not be ReadOnly failed. This error message will be thrown: {0}.", new object[] { @string });
				throw new InvalidOperationException(@string);
			}
		}

		// Token: 0x060040E0 RID: 16608 RVA: 0x00207CE0 File Offset: 0x00205EE0
		private static bool CheckForSiteNotReadOnly(SPSite site)
		{
			bool readOnly = site.ReadOnly;
			ULS.SendTraceTag(2119557U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "CheckForSiteNotReadOnly: Site is ReadOnly: {0}. Will return the opposite of this.", new object[] { readOnly });
			return !readOnly;
		}

		// Token: 0x060040E1 RID: 16609 RVA: 0x00207D20 File Offset: 0x00205F20
		internal static void DemandInstallRights(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPAppAdministrationSecurityContext.DemandSiteNotReadOnly(web.Site);
			if (!SPAppAdministrationSecurityContext.CheckForInstallRights(web))
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InsufficientPermissionsToInstallOrUninstall", new object[0]);
				ULS.SendTraceTag(561733U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for rights to install/uninstall apps failed. The user must be a web administrator. This error message will be thrown: {0}.", new object[] { @string });
				throw new UnauthorizedAccessException(@string);
			}
			SPAppAdministrationSecurityContext.PerformWriteSecurityChecks();
		}

		// Token: 0x060040E2 RID: 16610 RVA: 0x00207D94 File Offset: 0x00205F94
		internal static void DemandPackageManagementRights()
		{
			if (!SPAppAdministrationSecurityContext.CheckForPackageManagementRights())
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InsufficientPermissionsToManagePackages", new object[0]);
				ULS.SendTraceTag(1415043U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for rights to manage packages failed. The user must be an administrator. This error message will be thrown: {0}.", new object[] { @string });
				throw new UnauthorizedAccessException(@string);
			}
			SPAppAdministrationSecurityContext.PerformWriteSecurityChecks();
		}

		// Token: 0x060040E3 RID: 16611 RVA: 0x00207DEC File Offset: 0x00205FEC
		internal static void DemandContentDatabaseMetadataReadRights()
		{
			if (!SPAppAdministrationSecurityContext.CheckForContentDatabaseMetadataReadRights())
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InsufficientPermissionsToReadContentDatabaseAppMetadata", new object[0]);
				ULS.SendTraceTag(1888481U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for rights to read content database App metadata failed. The user must be an administrator. This error message will be thrown: {0}.", new object[] { @string });
				throw new UnauthorizedAccessException(@string);
			}
		}

		// Token: 0x060040E4 RID: 16612 RVA: 0x00207E40 File Offset: 0x00206040
		private static void LogUserIdentity()
		{
			string threadCurrentPrincipalIdentityName = SPAppAdministrationSecurityContext.GetThreadCurrentPrincipalIdentityName();
			string windowsIdentityGetCurrentName = SPAppAdministrationSecurityContext.GetWindowsIdentityGetCurrentName();
			string httpContextCurrentUserIdentityName = SPAppAdministrationSecurityContext.GetHttpContextCurrentUserIdentityName();
			SPUserEngagement.WriteLog("AppLifeCycleLogUserIdentity", null);
			ULS.SendTraceTag(561734U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "The current user has System.Threading.Thread.CurrentPrincipal.Identity.Name = {0}, System.Security.Principal.WindowsIdentity.GetCurrent().Name = {1}, System.Web.HttpContext.Current.User.Identity.Name = {2}.", new object[] { threadCurrentPrincipalIdentityName, windowsIdentityGetCurrentName, httpContextCurrentUserIdentityName });
		}

		// Token: 0x060040E5 RID: 16613 RVA: 0x00207E94 File Offset: 0x00206094
		internal static void DemandFarmAdminRights()
		{
			if (!SPFarm.LocalOrThrow.CurrentUserIsAdministrator())
			{
				SPAppAdministrationSecurityContext.LogUserIdentity();
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InsufficientPermissionsToReadContentDatabaseAppMetadata", new object[0]);
				ULS.SendTraceTag(1979536U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for rights to list apps failed. The user must be Farm admin. This error message will be thrown: {0}", new object[] { @string });
				throw new UnauthorizedAccessException(@string);
			}
		}

		// Token: 0x060040E6 RID: 16614 RVA: 0x00207EF4 File Offset: 0x002060F4
		internal static void DemandReadRights(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (!SPAppAdministrationSecurityContext.CheckForReadRights(web))
			{
				SPAppAdministrationSecurityContext.LogUserIdentity();
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InsufficientPermissionsToList", new object[0]);
				ULS.SendTraceTag(561735U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for rights to list apps failed. The user must have the ViewPages right. This error message will be thrown: {0}", new object[] { @string });
				throw new UnauthorizedAccessException(@string);
			}
		}

		// Token: 0x060040E7 RID: 16615 RVA: 0x00207F5C File Offset: 0x0020615C
		internal static void DemandResourceManagementRights()
		{
			if (!SPAppAdministrationSecurityContext.CheckForResourceManagementRights())
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InsufficientPermissionsToManageResources", new object[0]);
				ULS.SendTraceTag(791624U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for rights to install/uninstall apps failed. The user must be a web administrator. This error message will be thrown: {0}.", new object[] { @string });
				throw new UnauthorizedAccessException(@string);
			}
			SPAppAdministrationSecurityContext.PerformWriteSecurityChecks();
		}

		// Token: 0x060040E8 RID: 16616 RVA: 0x00207FB4 File Offset: 0x002061B4
		private static void PerformWriteSecurityChecks()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && !httpContext.Request.HttpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase))
			{
				throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoStateChangeOnGet", new object[0]));
			}
			ULS.SendTraceTag(1074201U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Verifying the form digest.");
			bool flag = SPUtility.ValidateFormDigest();
			ULS.SendTraceTag(1074202U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Verified the form digest.");
			if (!flag)
			{
				ULS.SendTraceTag(1074203U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ValidateFormDigest returned false.");
				throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_FormDigestValidationFailed", new object[0]));
			}
		}

		// Token: 0x060040E9 RID: 16617 RVA: 0x00208063 File Offset: 0x00206263
		internal static bool CheckForResourceManagementRights()
		{
			SPAppAdministrationSecurityContext.LogUserIdentity();
			SPAppAdministrationSecurityContext.LogStackTrace();
			return SPFarm.LocalOrThrow.CurrentUserIsAdministrator();
		}

		// Token: 0x060040EA RID: 16618 RVA: 0x00208079 File Offset: 0x00206279
		internal static bool CheckForPackageManagementRights()
		{
			SPAppAdministrationSecurityContext.LogUserIdentity();
			SPAppAdministrationSecurityContext.LogStackTrace();
			return SPFarm.LocalOrThrow.CurrentUserIsAdministrator();
		}

		// Token: 0x060040EB RID: 16619 RVA: 0x0020808F File Offset: 0x0020628F
		internal static bool CheckForContentDatabaseMetadataReadRights()
		{
			SPAppAdministrationSecurityContext.LogUserIdentity();
			SPAppAdministrationSecurityContext.LogStackTrace();
			return SPFarm.LocalOrThrow.CurrentUserIsAdministrator();
		}

		// Token: 0x060040EC RID: 16620 RVA: 0x002080A8 File Offset: 0x002062A8
		internal static bool CheckForInstallRights(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPAppAdministrationSecurityContext.LogUserIdentity();
			SPAppAdministrationSecurityContext.LogStackTrace();
			if (SPAppAdministrationSecurityContext.CheckForSiteNotReadOnly(web.Site))
			{
				ULS.SendTraceTag(2119558U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "CheckForInstallRights: CheckForSiteNotReadOnly was true (site is not read only).");
			}
			else
			{
				ULS.SendTraceTag(2119559U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "CheckForInstallRights: CheckForSiteNotReadOnly was false (site is read only).");
			}
			return SPAppAdministrationSecurityContext.IsUserWebAdminIgnoreAcp(web);
		}

		// Token: 0x060040ED RID: 16621 RVA: 0x0020810E File Offset: 0x0020630E
		internal static bool IsUserWebAdminIgnoreAcp(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return SPAppAdministrationSecurityContext.IsUserWebAdmin(web, SPBasePermissions.AddAndCustomizePages);
		}

		// Token: 0x060040EE RID: 16622 RVA: 0x0020812C File Offset: 0x0020632C
		private static bool IsUserWebAdmin(SPWeb web, SPBasePermissions rightsToGrantIfDenied)
		{
			bool userIsWebAdmin;
			using (new SPMonitoredScope("SPAppAdministrationSecurityContext: IsUserWebAdmin"))
			{
				if ((web.Site.DenyPermissionsMask & rightsToGrantIfDenied) == rightsToGrantIfDenied)
				{
					ULS.SendTraceTag(2412547U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "IsUserConsideredWebAdmin: site.DenyPermissionsMask has value '{0}' that contains mask '{1}', elevating before calling UserIsWebAdmin.", new object[]
					{
						web.Site.DenyPermissionsMask,
						rightsToGrantIfDenied
					});
					using (new SPSecurity.GrantAdditionalPermissionsInScope(rightsToGrantIfDenied))
					{
						return web.UserIsWebAdmin;
					}
				}
				ULS.SendTraceTag(2412548U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IsUserConsideredWebAdmin: site.DenyPermissionsMask has value '{0}' and does not contain mask '{1}'.", new object[]
				{
					web.Site.DenyPermissionsMask,
					rightsToGrantIfDenied
				});
				userIsWebAdmin = web.UserIsWebAdmin;
			}
			return userIsWebAdmin;
		}

		// Token: 0x060040EF RID: 16623 RVA: 0x00208218 File Offset: 0x00206418
		internal static bool CheckForReadRights(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPAppAdministrationSecurityContext.LogUserIdentity();
			SPAppAdministrationSecurityContext.LogStackTrace();
			SPBasePermissions spbasePermissions = SPBasePermissions.ViewPages;
			return web.DoesUserHavePermissions(spbasePermissions);
		}

		// Token: 0x060040F0 RID: 16624 RVA: 0x0020824C File Offset: 0x0020644C
		private static void LogStackTrace()
		{
			ULS.SendTraceTag(1115526U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App security context stack trace:\n{0}.", new object[] { Environment.StackTrace });
		}

		// Token: 0x060040F1 RID: 16625 RVA: 0x0020827F File Offset: 0x0020647F
		internal static bool CheckIfInClientRequest()
		{
			return HttpContext.Current != null && Utility.IsClientQuery(HttpContext.Current);
		}

		// Token: 0x060040F2 RID: 16626 RVA: 0x00208294 File Offset: 0x00206494
		internal static void DemandSiteIsRemoteDevelopmentEnabled(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (!SPAppCatalog.IsAppSideloadingEnabled(site))
			{
				throw new SPException(SPResource.GetString("AppSideLoadingNotEnabled", new object[0]));
			}
		}

		// Token: 0x060040F3 RID: 16627 RVA: 0x002082C2 File Offset: 0x002064C2
		internal static bool UserHasTenantAppAccess(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return web.DoesUserHavePermissions(SPBasePermissions.ViewPages);
		}

		// Token: 0x060040F4 RID: 16628 RVA: 0x002082E0 File Offset: 0x002064E0
		internal static void ThrowIfSystemAccountIsNotAllowedAppOperations(SPUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (!user.UserToken.IsSystemAccount)
			{
				return;
			}
			if (SPSecurity.SPAppAllowRunAsSystemAccountScope.AllowRunAsSystemAccount)
			{
				ULS.SendTraceTag(4063260U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Allowing system account to register app install tasks since code is in SPAppAllowRunAsSystemAccountScope.");
				return;
			}
			throw new InvalidOperationException(SPResource.GetString("AppLifecycleOM_FarmAccountCannotPerformThisAction", new object[0]));
		}
	}
}
