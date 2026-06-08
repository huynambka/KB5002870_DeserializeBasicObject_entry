using System;
using System.Globalization;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPAppAdministrationSecurityContext
{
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
			ULS.SendTraceTag(561729u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "GetThreadCurrentPrincipalIdentityName failed. {0}", ex.ToString());
			text = "<error>";
		}
		return text;
	}

	private static string GetWindowsIdentityGetCurrentName()
	{
		string result = null;
		try
		{
			ULS.SendTraceTag(561730u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Checking WindowsIdentity>GetCurrent.");
			using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
			result = windowsIdentity.Name;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(561731u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "GetWindowsIdentityGetCurrentName failed. {0}", ex.ToString());
			result = "<error>";
		}
		return result;
	}

	private static string GetHttpContextCurrentUserIdentityName()
	{
		string text = null;
		try
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				text = "<null HttpContext.Current>";
			}
			else
			{
				IPrincipal user = current.User;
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
			ULS.SendTraceTag(561732u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "GetHttpContextCurrentUserIdentityName failed. {0}", ex.ToString());
			text = "<error>";
		}
		return text;
	}

	private static void DemandSiteNotReadOnly(SPSite site)
	{
		if (!CheckForSiteNotReadOnly(site))
		{
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SiteIsReadOnly");
			ULS.SendTraceTag(2119556u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for site to not be ReadOnly failed. This error message will be thrown: {0}.", text);
			throw new InvalidOperationException(text);
		}
	}

	private static bool CheckForSiteNotReadOnly(SPSite site)
	{
		bool readOnly = site.ReadOnly;
		ULS.SendTraceTag(2119557u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "CheckForSiteNotReadOnly: Site is ReadOnly: {0}. Will return the opposite of this.", readOnly);
		return !readOnly;
	}

	internal static void DemandInstallRights(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		DemandSiteNotReadOnly(web.Site);
		if (!CheckForInstallRights(web))
		{
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InsufficientPermissionsToInstallOrUninstall");
			ULS.SendTraceTag(561733u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for rights to install/uninstall apps failed. The user must be a web administrator. This error message will be thrown: {0}.", text);
			throw new UnauthorizedAccessException(text);
		}
		PerformWriteSecurityChecks();
	}

	internal static void DemandPackageManagementRights()
	{
		if (!CheckForPackageManagementRights())
		{
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InsufficientPermissionsToManagePackages");
			ULS.SendTraceTag(1415043u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for rights to manage packages failed. The user must be an administrator. This error message will be thrown: {0}.", text);
			throw new UnauthorizedAccessException(text);
		}
		PerformWriteSecurityChecks();
	}

	internal static void DemandContentDatabaseMetadataReadRights()
	{
		if (!CheckForContentDatabaseMetadataReadRights())
		{
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InsufficientPermissionsToReadContentDatabaseAppMetadata");
			ULS.SendTraceTag(1888481u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for rights to read content database App metadata failed. The user must be an administrator. This error message will be thrown: {0}.", text);
			throw new UnauthorizedAccessException(text);
		}
	}

	private static void LogUserIdentity()
	{
		string threadCurrentPrincipalIdentityName = GetThreadCurrentPrincipalIdentityName();
		string windowsIdentityGetCurrentName = GetWindowsIdentityGetCurrentName();
		string httpContextCurrentUserIdentityName = GetHttpContextCurrentUserIdentityName();
		SPUserEngagement.WriteLog("AppLifeCycleLogUserIdentity");
		ULS.SendTraceTag(561734u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "The current user has System.Threading.Thread.CurrentPrincipal.Identity.Name = {0}, System.Security.Principal.WindowsIdentity.GetCurrent().Name = {1}, System.Web.HttpContext.Current.User.Identity.Name = {2}.", threadCurrentPrincipalIdentityName, windowsIdentityGetCurrentName, httpContextCurrentUserIdentityName);
	}

	internal static void DemandFarmAdminRights()
	{
		if (!SPFarm.LocalOrThrow.CurrentUserIsAdministrator())
		{
			LogUserIdentity();
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InsufficientPermissionsToReadContentDatabaseAppMetadata");
			ULS.SendTraceTag(1979536u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for rights to list apps failed. The user must be Farm admin. This error message will be thrown: {0}", text);
			throw new UnauthorizedAccessException(text);
		}
	}

	internal static void DemandReadRights(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (!CheckForReadRights(web))
		{
			LogUserIdentity();
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InsufficientPermissionsToList");
			ULS.SendTraceTag(561735u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for rights to list apps failed. The user must have the ViewPages right. This error message will be thrown: {0}", text);
			throw new UnauthorizedAccessException(text);
		}
	}

	internal static void DemandResourceManagementRights()
	{
		if (!CheckForResourceManagementRights())
		{
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InsufficientPermissionsToManageResources");
			ULS.SendTraceTag(791624u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Demand for rights to install/uninstall apps failed. The user must be a web administrator. This error message will be thrown: {0}.", text);
			throw new UnauthorizedAccessException(text);
		}
		PerformWriteSecurityChecks();
	}

	private static void PerformWriteSecurityChecks()
	{
		HttpContext current = HttpContext.Current;
		if (current != null && !current.Request.HttpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase))
		{
			throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoStateChangeOnGet"));
		}
		ULS.SendTraceTag(1074201u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Verifying the form digest.");
		bool flag = SPUtility.ValidateFormDigest();
		ULS.SendTraceTag(1074202u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Verified the form digest.");
		if (!flag)
		{
			ULS.SendTraceTag(1074203u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ValidateFormDigest returned false.");
			throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_FormDigestValidationFailed"));
		}
	}

	internal static bool CheckForResourceManagementRights()
	{
		LogUserIdentity();
		LogStackTrace();
		return SPFarm.LocalOrThrow.CurrentUserIsAdministrator();
	}

	internal static bool CheckForPackageManagementRights()
	{
		LogUserIdentity();
		LogStackTrace();
		return SPFarm.LocalOrThrow.CurrentUserIsAdministrator();
	}

	internal static bool CheckForContentDatabaseMetadataReadRights()
	{
		LogUserIdentity();
		LogStackTrace();
		return SPFarm.LocalOrThrow.CurrentUserIsAdministrator();
	}

	internal static bool CheckForInstallRights(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		LogUserIdentity();
		LogStackTrace();
		if (CheckForSiteNotReadOnly(web.Site))
		{
			ULS.SendTraceTag(2119558u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "CheckForInstallRights: CheckForSiteNotReadOnly was true (site is not read only).");
		}
		else
		{
			ULS.SendTraceTag(2119559u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "CheckForInstallRights: CheckForSiteNotReadOnly was false (site is read only).");
		}
		return IsUserWebAdminIgnoreAcp(web);
	}

	internal static bool IsUserWebAdminIgnoreAcp(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return IsUserWebAdmin(web, SPBasePermissions.AddAndCustomizePages);
	}

	private static bool IsUserWebAdmin(SPWeb web, SPBasePermissions rightsToGrantIfDenied)
	{
		using (new SPMonitoredScope("SPAppAdministrationSecurityContext: IsUserWebAdmin"))
		{
			if ((web.Site.DenyPermissionsMask & rightsToGrantIfDenied) == rightsToGrantIfDenied)
			{
				ULS.SendTraceTag(2412547u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "IsUserConsideredWebAdmin: site.DenyPermissionsMask has value '{0}' that contains mask '{1}', elevating before calling UserIsWebAdmin.", web.Site.DenyPermissionsMask, rightsToGrantIfDenied);
				using (new SPSecurity.GrantAdditionalPermissionsInScope(rightsToGrantIfDenied))
				{
					return web.UserIsWebAdmin;
				}
			}
			ULS.SendTraceTag(2412548u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IsUserConsideredWebAdmin: site.DenyPermissionsMask has value '{0}' and does not contain mask '{1}'.", web.Site.DenyPermissionsMask, rightsToGrantIfDenied);
			return web.UserIsWebAdmin;
		}
	}

	internal static bool CheckForReadRights(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		LogUserIdentity();
		LogStackTrace();
		SPBasePermissions permissionMask = SPBasePermissions.ViewPages;
		return web.DoesUserHavePermissions(permissionMask);
	}

	private static void LogStackTrace()
	{
		ULS.SendTraceTag(1115526u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App security context stack trace:\n{0}.", Environment.StackTrace);
	}

	internal static bool CheckIfInClientRequest()
	{
		if (HttpContext.Current == null)
		{
			return false;
		}
		return Utility.IsClientQuery(HttpContext.Current);
	}

	internal static void DemandSiteIsRemoteDevelopmentEnabled(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (!SPAppCatalog.IsAppSideloadingEnabled(site))
		{
			throw new SPException(SPResource.GetString("AppSideLoadingNotEnabled"));
		}
	}

	internal static bool UserHasTenantAppAccess(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return web.DoesUserHavePermissions(SPBasePermissions.ViewPages);
	}

	internal static void ThrowIfSystemAccountIsNotAllowedAppOperations(SPUser user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (user.UserToken.IsSystemAccount)
		{
			if (!SPSecurity.SPAppAllowRunAsSystemAccountScope.AllowRunAsSystemAccount)
			{
				throw new InvalidOperationException(SPResource.GetString("AppLifecycleOM_FarmAccountCannotPerformThisAction"));
			}
			ULS.SendTraceTag(4063260u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Allowing system account to register app install tasks since code is in SPAppAllowRunAsSystemAccountScope.");
		}
	}
}
