using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.ServiceModel;
using System.Web;
using System.Web.Caching;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;

namespace Microsoft.Office.Project.Server.Base;

internal class PJSecurity
{
	private static ConcurrentDictionary<string, object> s_trustedUserCache = new ConcurrentDictionary<string, object>();

	internal static PSAuthentication AuthenticateFarmAdmin(string assignedUsername)
	{
		if (SPFarm.Local.CurrentUserIsAdministrator())
		{
			ULS.SendTraceTag(598993u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "AuthenticateFarmAdmin: Access granted");
			PSAuthentication pSAuthentication = new PSAuthentication();
			pSAuthentication.UserUid = Admin.ProjectServerSystemAccountResUid;
			pSAuthentication.UserAccount = assignedUsername;
			return pSAuthentication;
		}
		ULS.SendTraceTag(598994u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "AuthenticateFarmAdmin: Current user is not a farm admin");
		return null;
	}

	internal static bool IsProcessIdentityATrustedAccount(IPsiServiceApplication serviceApplication)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		bool isTrusted = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			isTrusted = IsCallingIdentityATrustedAccount(serviceApplication);
		});
		return isTrusted;
	}

	internal static bool IsCallingIdentityATrustedAccount(IPsiServiceApplication serviceApplication)
	{
		return IsIdentityATrustedAccount(serviceApplication, WindowsIdentity.GetCurrent());
	}

	private static bool IsIdentityATrustedAccount(IPsiServiceApplication serviceApplication, WindowsIdentity identity)
	{
		if (serviceApplication == null)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		string name = identity.Name;
		if (s_trustedUserCache.ContainsKey(name))
		{
			return true;
		}
		bool flag = IsUserAWebAppIdentity(name) || IsUserTheServiceAppIdentity(name, serviceApplication) || IsUserAProjectServiceIdentity(name) || IsUserTheTimerJobIdentity(name) || IsIdentityAFarmAdmin(identity);
		if (flag)
		{
			s_trustedUserCache[name] = null;
		}
		else
		{
			ULS.SendTraceTag(3989843u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "IsIdentityATrustedAccount returning false for identity '{0}'.", PIIUtility.FormatForPIIScrub(name));
		}
		return flag;
	}

	private static bool IsIdentityAFarmAdmin(WindowsIdentity identity)
	{
		using (identity.Impersonate())
		{
			try
			{
				return SPFarm.Local.CurrentUserIsAdministrator(true);
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		return false;
	}

	private static bool IsUserAWebAppIdentity(string userName)
	{
		return ((IEnumerable<SPWebApplication>)SPWebService.ContentService.WebApplications).Concat((IEnumerable<SPWebApplication>)SPWebService.AdministrationService.WebApplications).Any((SPWebApplication wa) => userName.Equals(((SPProcessIdentity)wa.ApplicationPool).Username, StringComparison.OrdinalIgnoreCase));
	}

	private static bool IsUserTheServiceAppIdentity(string userName, IPsiServiceApplication serviceApplication)
	{
		return userName.Equals(serviceApplication.Username, StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsUserTheTimerJobIdentity(string userName)
	{
		SPTimerService timerService = SPFarm.Local.TimerService;
		if ((SPPersistedObject)(object)timerService != (SPPersistedObject)null)
		{
			return userName.Equals(((SPWindowsService)timerService).ProcessIdentity.Username, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static bool IsUserAProjectServiceIdentity(string userName)
	{
		bool flag = false;
		PsiService local = PsiService.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			flag = userName.Equals(((SPWindowsService)local.QueueService).ProcessIdentity.Username, StringComparison.OrdinalIgnoreCase) || userName.Equals(((SPWindowsService)local.EventService).ProcessIdentity.Username, StringComparison.OrdinalIgnoreCase) || userName.Equals(((SPWindowsService)local.CalcService).ProcessIdentity.Username, StringComparison.OrdinalIgnoreCase);
		}
		if (!flag)
		{
			flag = WorkManagementServiceIdentityAdapter.GetServiceApplicationsIdentities().Any((WorkManagementServiceIdentityAdapter identity) => userName.Equals(identity.NewUsername, StringComparison.OrdinalIgnoreCase));
		}
		return flag;
	}

	internal static bool IsServiceSecurityIdentityATrustedAccount(IPsiServiceApplication serviceApplication)
	{
		if (serviceApplication == null)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		if (IsServiceSecurityContextIdentityAuthenticated())
		{
			return IsIdentityATrustedAccount(serviceApplication, ServiceSecurityContext.Current.WindowsIdentity);
		}
		return false;
	}

	private static bool IsServiceSecurityContextIdentityAuthenticated()
	{
		if (ServiceSecurityContext.Current == null)
		{
			ULS.SendTraceTag(1860419u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Unexpected, "IsServiceSecurityContextIdentityAuthenticated was invoked when there was not a valid current ServiceSecurityContext. Identity cannot be validated. {0}", new StackTrace());
			return false;
		}
		if (ServiceSecurityContext.Current.WindowsIdentity == null)
		{
			ULS.SendTraceTag(1860420u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "No windows identity was found in the current ServiceSecurityContext the identity cannot be validated.");
			return false;
		}
		if (!ServiceSecurityContext.Current.WindowsIdentity.IsAuthenticated)
		{
			ULS.SendTraceTag(1860421u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "The windows identity in the current ServiceSecurityContext is not authenticated, the identity cannot be validated.");
			return false;
		}
		return true;
	}

	internal static bool IsCallingUserTrustedForImpersonation(string siteUrl)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		Cache cache = null;
		if (HttpContext.Current != null)
		{
			cache = HttpContext.Current.Cache;
		}
		SPAcl<SPIisWebServiceApplicationRights> val = null;
		if (cache != null)
		{
			val = cache["PsiServiceApplication_Impersonation_Acl"] as SPAcl<SPIisWebServiceApplicationRights>;
		}
		if (val == null)
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					SPSite val2 = new SPSite(siteUrl);
					try
					{
						PsiServiceApplication sharedApplication = PlatformContextUtility.GetSharedApplication(val2);
						val = ((SPAclSecurity<SPIisWebServiceApplicationRights>)(object)((SPIisWebServiceApplication)sharedApplication).GetAccessControl()).ToAcl();
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(2171040u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Unable to find site for URI {0}", siteUrl);
				return false;
			}
			cache?.Insert("PsiServiceApplication_Impersonation_Acl", val, null, Cache.NoAbsoluteExpiration, new TimeSpan(0, 10, 0));
		}
		return val.DoesUserHavePermissions((SPIisWebServiceApplicationRights)(-1));
	}
}
