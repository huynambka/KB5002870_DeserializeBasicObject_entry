using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPSecurity
{
	public class SuppressAccessDeniedRedirectInScope : IDisposable
	{
		private bool originalCatchAccessDeniedSetting;

		private bool disposed;

		public SuppressAccessDeniedRedirectInScope()
		{
			originalCatchAccessDeniedSetting = CatchAccessDeniedException;
			CatchAccessDeniedException = false;
		}

		public void Dispose()
		{
			if (!disposed)
			{
				disposed = true;
				CatchAccessDeniedException = originalCatchAccessDeniedSetting;
				GC.SuppressFinalize(this);
			}
		}
	}

	internal class SuppressFarmAdminCheckInScope : IDisposable
	{
		private bool previousValue;

		private bool disposed;

		public SuppressFarmAdminCheckInScope()
		{
			previousValue = SuppressFarmAdminCheck;
			SuppressFarmAdminCheck = true;
		}

		public void Dispose()
		{
			if (!disposed)
			{
				SuppressFarmAdminCheck = previousValue;
				disposed = true;
				GC.SuppressFinalize(this);
			}
		}
	}

	internal class SPPermissionsAdded
	{
		internal SPBasePermissions Permissions { get; set; }
	}

	[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class GrantAdditionalPermissionsInScope : IDisposable
	{
		private SPBasePermissions m_permsAddedSav;

		private SPPermissionsAdded m_paSav;

		private bool m_bDisposed;

		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public GrantAdditionalPermissionsInScope(SPBasePermissions permsAdded)
		{
			ULS.SendTraceTag(18405511u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GrantAdditionalPermissionsInScope() created. PermsAdded: {0}", permsAdded.ToString());
			m_paSav = PermissionsAdded;
			m_permsAddedSav = m_paSav.Permissions;
			m_paSav.Permissions = permsAdded;
		}

		public void Dispose()
		{
			if (!m_bDisposed)
			{
				m_bDisposed = true;
				ULS.SendTraceTag(18405512u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GrantAdditionalPermissionsInScope() disposed. PermsAdded: {0}", m_paSav.Permissions.ToString());
				m_paSav.Permissions = m_permsAddedSav;
				GC.SuppressFinalize(this);
			}
		}

		internal static void EnsureScopesClearedAtRequestEnd()
		{
			if (s_pa != null && s_pa.Permissions != SPBasePermissions.EmptyMask)
			{
				ULS.SendTraceTag(18453472u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GrantAdditionalPermissionsInScope() scope leaked. This should not be happening. PermsAdded: {0}", s_pa.Permissions.ToString());
				s_pa.Permissions = SPBasePermissions.EmptyMask;
			}
		}
	}

	public delegate void CodeToRunElevated();

	internal delegate void CodeToRunWithElevatedSiteOnly(SPSite elevatedSite);

	internal delegate void CodeToRunWithElevatedSite(SPSite elevatedSite, SPWeb elevatedWeb);

	private struct SPOperationEntry
	{
		public SPOperationCode m_code;

		public SPOperationType m_type;

		public bool m_bSiteAdmin;

		public bool m_bSlowOprations;

		public SPBasePermissions m_perm;

		public SPOperationEntry(SPOperationCode code, SPOperationType type, bool bSiteAdmin, bool bSlowOprations, SPBasePermissions perm)
		{
			m_code = code;
			m_type = type;
			m_bSiteAdmin = bSiteAdmin;
			m_perm = perm;
			m_bSlowOprations = bSlowOprations;
		}
	}

	private enum SPOperationType
	{
		DatabaseRead,
		DatabaseWrite
	}

	internal enum SPOperationCode
	{
		Min = 0,
		GetCheckedOutFiles = 0,
		TakeOverCheckedOutFiles = 1,
		SetWebNavigationUseShared = 2,
		GetWebExtendedProperties = 3,
		ManageFeature = 4,
		AccessFeatureListAndProps = 5,
		ManageWebFeature = 6,
		ManageSiteUserCustomAction = 7,
		ManageWebUserCustomAction = 8,
		ManageListUserCustomAction = 9,
		ReadUserCustomActions = 10,
		UpdateWebUserResources = 11,
		UpdateListUserResources = 12,
		OpenObject = 13,
		ExportWebUserResources = 14,
		ReadOnlyNoPermissionCheck = 15,
		ReadOnlyOpenPermissionCheck = 16,
		UpgradeSite = 17,
		GetUserRegionalSettings = 18,
		UpdateSiteProperties = 19,
		Max = 20
	}

	private sealed class SPImpersonationContext : IDisposable
	{
		private IPrincipal _threadPrincipal;

		private SPApplicationPrincipalIdentity _appPrincipal;

		private SPAppPrincipalToken _appToken;

		private SPUserToken _userToken;

		private int _threadId;

		private bool _disposed;

		private readonly object _syncObject = new object();

		internal SPImpersonationContext()
		{
			_threadId = Thread.CurrentThread.ManagedThreadId;
			SaveCurrentIdentity();
		}

		public void Dispose()
		{
			lock (_syncObject)
			{
				if (_disposed)
				{
					throw new ObjectDisposedException("SPImpersonationContext");
				}
				_disposed = true;
				if (Thread.CurrentThread.ManagedThreadId != _threadId)
				{
					throw new InvalidOperationException("Impersonation context must be disposed on the managed thread where it was created.");
				}
				RestoreCurrentIdentity();
			}
		}

		private void SaveCurrentIdentity()
		{
			_threadPrincipal = Thread.CurrentPrincipal;
			_appPrincipal = ApplicationPrincipal;
			_appToken = CurrentAppPrincipalToken;
			_userToken = s_UserToken;
		}

		private void RestoreCurrentIdentity()
		{
			Thread.CurrentPrincipal = _threadPrincipal;
			ApplicationPrincipal = _appPrincipal;
			SetCurrentAppPrincipalToken(_appToken);
			s_UserToken = _userToken;
		}
	}

	internal class IdentityLoggingInfo
	{
		public static readonly IdentityLoggingInfo AnonymousLoggingInfo = new IdentityLoggingInfo("anonymous", "anonymous");

		public string Name { get; private set; }

		public string UserKey { get; private set; }

		public IdentityLoggingInfo(string name, string userKey)
		{
			if (name != null && userKey != null)
			{
				SPUtility.ModifyTOAAUserInfoForLogging(ref name, ref userKey);
			}
			Name = name;
			UserKey = userKey;
		}
	}

	private sealed class SPAppPrincipalAdditionalPermissionsScope : IDisposable
	{
		private SPAppPrincipalTokenScope m_appPrincipalTokenScope;

		private bool m_previousTenantPermissionsInited;

		private string m_previousAppPrincipalPermission;

		private bool m_disposed;

		public SPAppPrincipalAdditionalPermissionsScope(string additionalAppPrincipalPerms)
		{
			if (string.IsNullOrEmpty(additionalAppPrincipalPerms))
			{
				ULS.SendTraceTag(18374734u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "AdditionalAppPrincipalPerms is null or empty, not granting any additional app principal perms in the scope.");
				return;
			}
			SPAppRequestContext sPAppRequestContext = SPAppRequestContext.PeekCurrent();
			SPAppPrincipalToken currentAppPrincipalToken = CurrentAppPrincipalToken;
			if (currentAppPrincipalToken == null || string.IsNullOrEmpty(currentAppPrincipalToken.Name) || string.IsNullOrEmpty(currentAppPrincipalToken.AppPrincipalPerms) || sPAppRequestContext == null)
			{
				ULS.SendTraceTag(18374735u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "CurrentAppPrincipalToken and/or current AppRequestContext is null or not set correctly, not granting any additional app principal perms in the scope.");
				return;
			}
			SPAppPrincipalToken token = SPAppPrincipalToken.FromAppPrincipalName(currentAppPrincipalToken.Name, currentAppPrincipalToken.AppPrincipalPerms + " " + additionalAppPrincipalPerms);
			m_appPrincipalTokenScope = new SPAppPrincipalTokenScope(token, suppress: false);
			m_previousTenantPermissionsInited = sPAppRequestContext.TenantPermissionsInited;
			m_previousAppPrincipalPermission = sPAppRequestContext.AppPrincipalPermission;
			sPAppRequestContext.AppPrincipalPermission = sPAppRequestContext.AppPrincipalPermission + " " + additionalAppPrincipalPerms;
			sPAppRequestContext.TenantPermissionsInited = false;
		}

		public void Dispose()
		{
			if (!m_disposed)
			{
				if (m_appPrincipalTokenScope != null)
				{
					m_appPrincipalTokenScope.Dispose();
				}
				SPAppRequestContext sPAppRequestContext = SPAppRequestContext.PeekCurrent();
				if (sPAppRequestContext != null)
				{
					sPAppRequestContext.TenantPermissionsInited = m_previousTenantPermissionsInited;
					sPAppRequestContext.AppPrincipalPermission = m_previousAppPrincipalPermission;
				}
				else
				{
					ULS.SendTraceTag(18374736u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The previous AppRequestContext is null.");
				}
				m_disposed = true;
			}
		}
	}

	private sealed class SPAppPrincipalSuppressionScope : IDisposable
	{
		private SPAppPrincipalTokenScope m_principalTokenScope;

		private SPAppRequestContext m_previousAppRequestContext;

		private bool m_disposed;

		public SPAppPrincipalSuppressionScope()
		{
			m_previousAppRequestContext = SPAppRequestContext.PeekCurrent();
			m_principalTokenScope = new SPAppPrincipalTokenScope(null, suppress: true);
			SPAppRequestContext.SetCurrent(null);
		}

		public void Dispose()
		{
			if (!m_disposed)
			{
				if (SPAppRequestContext.PeekCurrent() != null)
				{
					ULS.SendTraceTag(2359307u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The current app principal token is not null.");
					throw new InvalidOperationException();
				}
				SPAppRequestContext.SetCurrent(m_previousAppRequestContext);
				m_principalTokenScope.Dispose();
				m_disposed = true;
			}
		}
	}

	private class SPAppPrincipalTokenScope : IDisposable
	{
		private SPAppPrincipalToken m_previousToken;

		private SPAppPrincipalToken m_token;

		private bool m_previousSuppressed;

		private bool m_disposed;

		public SPAppPrincipalTokenScope(SPAppPrincipalToken token, bool suppress)
		{
			if (suppress && token != null)
			{
				ULS.SendTraceTag(1392907u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The app principal token is suppressed, but the app principal token is not null.");
				throw SPUtility.GetStandardArgumentException("token");
			}
			m_previousToken = CurrentAppPrincipalToken;
			m_previousSuppressed = CurrentAppPrincipalTokenSuppressed;
			if (m_previousSuppressed && m_previousToken != null)
			{
				ULS.SendTraceTag(1392908u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The current app principal token is suppressed, but the current app principal token is not null.");
				throw new InvalidOperationException();
			}
			m_token = token;
			SetCurrentAppPrincipalToken(token);
			CurrentAppPrincipalTokenSuppressed = suppress;
		}

		public void Dispose()
		{
			if (!m_disposed)
			{
				if (m_token != CurrentAppPrincipalToken)
				{
					ULS.SendTraceTag(2359308u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The current app principal token is not same as the one stored.");
					throw new InvalidOperationException();
				}
				SetCurrentAppPrincipalToken(m_previousToken);
				CurrentAppPrincipalTokenSuppressed = m_previousSuppressed;
				m_disposed = true;
			}
		}
	}

	internal class SPAppAllowRunAsSystemAccountScope : IDisposable
	{
		private bool m_previousAllowRunAsSystemAccount;

		[ThreadStatic]
		private static bool allowRunAsSystemAccount;

		private bool m_disposed;

		internal static bool AllowRunAsSystemAccount
		{
			get
			{
				return allowRunAsSystemAccount;
			}
			private set
			{
				allowRunAsSystemAccount = value;
			}
		}

		public SPAppAllowRunAsSystemAccountScope()
		{
			m_previousAllowRunAsSystemAccount = AllowRunAsSystemAccount;
			AllowRunAsSystemAccount = true;
			ULS.SendTraceTag(4063263u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Entering Allow Run as System Account scope for apps. Previous value was {0}", m_previousAllowRunAsSystemAccount);
		}

		public void Dispose()
		{
			if (!m_disposed)
			{
				AllowRunAsSystemAccount = m_previousAllowRunAsSystemAccount;
				m_disposed = true;
			}
		}
	}

	internal const SPBasePermissions ApplicationPrincipalDefaultMaxRights = SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ApproveItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.CancelCheckout | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseRemoteAPIs;

	private const string strCatchAccessDenied = "CatchAccessDenied";

	private const string SHAREPOINT_SYSTEM_LOGIN = "SHAREPOINT\\system";

	private const string SPAppPrincipalTokenThreadContextKey = "_SPAppPrincipalToken";

	private const string SPAppPrincipalTokenSuppressedThreadContextKey = "_SPAppPrincipalTokenSuppressed";

	private const string SPAppPrincipalIdentityContextKey = "_SPAppPrincipalIdentity";

	private static bool m_bWebConfigLoaded;

	private static AuthenticationMode m_AuthMode = AuthenticationMode.Windows;

	private static TimeSpan m_FormsAuthenticationTimeout;

	private static bool m_AllowAnonymous = true;

	private static object m_Lock = new object();

	internal static string CookieWssKeepSessionAuthenticated = "WSS_KeepSessionAuthenticated";

	internal static string CookieWssKeepAuthenticated = "MSOWebPartPage_AnonymousAccessCookie";

	internal static int CookieExpirationMinutes = 30;

	[ThreadStatic]
	private static int s_ImpersonateSelfCount;

	internal static string SuppressFarmAdminCheckKey = "SPSecurity.SuppressFarmAdminCheckInScope";

	[ThreadStatic]
	private static SPPermissionsAdded s_pa;

	private static bool? m_bProcessIdIsGlobalAdmin = null;

	internal static bool? s_AdministrationAllowedInCurrentProcess = null;

	private static bool? s_RunningInSecurityTokenServiceContext = null;

	private static SPOperationEntry[] vrgspoe = new SPOperationEntry[20]
	{
		new SPOperationEntry(SPOperationCode.Min, SPOperationType.DatabaseRead, bSiteAdmin: false, bSlowOprations: true, SPBasePermissions.CancelCheckout),
		new SPOperationEntry(SPOperationCode.TakeOverCheckedOutFiles, SPOperationType.DatabaseWrite, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.CancelCheckout),
		new SPOperationEntry(SPOperationCode.SetWebNavigationUseShared, SPOperationType.DatabaseWrite, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.ManageLists),
		new SPOperationEntry(SPOperationCode.GetWebExtendedProperties, SPOperationType.DatabaseRead, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.Open),
		new SPOperationEntry(SPOperationCode.ManageFeature, SPOperationType.DatabaseWrite, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.ManageWeb),
		new SPOperationEntry(SPOperationCode.AccessFeatureListAndProps, SPOperationType.DatabaseRead, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.EmptyMask),
		new SPOperationEntry(SPOperationCode.ManageWebFeature, SPOperationType.DatabaseWrite, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.ManageWeb),
		new SPOperationEntry(SPOperationCode.ManageSiteUserCustomAction, SPOperationType.DatabaseWrite, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.ManageWeb),
		new SPOperationEntry(SPOperationCode.ManageWebUserCustomAction, SPOperationType.DatabaseWrite, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.ManageWeb),
		new SPOperationEntry(SPOperationCode.ManageListUserCustomAction, SPOperationType.DatabaseWrite, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.ManageLists),
		new SPOperationEntry(SPOperationCode.ReadUserCustomActions, SPOperationType.DatabaseRead, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.EmptyMask),
		new SPOperationEntry(SPOperationCode.UpdateWebUserResources, SPOperationType.DatabaseWrite, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.ManageWeb),
		new SPOperationEntry(SPOperationCode.UpdateListUserResources, SPOperationType.DatabaseWrite, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.ManageLists),
		new SPOperationEntry(SPOperationCode.OpenObject, SPOperationType.DatabaseRead, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.Open),
		new SPOperationEntry(SPOperationCode.ExportWebUserResources, SPOperationType.DatabaseRead, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.ManageWeb),
		new SPOperationEntry(SPOperationCode.ReadOnlyNoPermissionCheck, SPOperationType.DatabaseRead, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.EmptyMask),
		new SPOperationEntry(SPOperationCode.ReadOnlyOpenPermissionCheck, SPOperationType.DatabaseRead, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.Open),
		new SPOperationEntry(SPOperationCode.UpgradeSite, SPOperationType.DatabaseWrite, bSiteAdmin: true, bSlowOprations: false, SPBasePermissions.ManageWeb),
		new SPOperationEntry(SPOperationCode.GetUserRegionalSettings, SPOperationType.DatabaseRead, bSiteAdmin: false, bSlowOprations: false, SPBasePermissions.BrowseUserInfo),
		new SPOperationEntry(SPOperationCode.UpdateSiteProperties, SPOperationType.DatabaseWrite, bSiteAdmin: true, bSlowOprations: false, SPBasePermissions.ManageWeb)
	};

	[ThreadStatic]
	private static SPUserToken s_UserToken;

	[ThreadStatic]
	private static SPUserToken s_OriginatingUserToken;

	[ThreadStatic]
	private static IIdentity s_OriginatingIdentity;

	private static bool m_bProcessInfoLoaded;

	private static string m_strProcessName;

	private static int m_ProcessId;

	private static DateTime s_ProcessStartTimeUTC;

	private static string s_ProcessApplicationPool;

	private static string s_ProcessSequenceNumberPoolIdentifier;

	private static IdentityLoggingInfo s_ProcessIdentityLoggingInfo;

	private static bool s_EnvironmentInfoLoaded;

	private static string s_EnvironmentUserName;

	internal static bool ImpersonatingSelf => s_ImpersonateSelfCount > 0;

	public static AuthenticationMode AuthenticationMode
	{
		get
		{
			InitWebConfig();
			AuthenticationMode result = m_AuthMode;
			if (AuthenticationMode.Windows != m_AuthMode && ImpersonatingSelf)
			{
				result = AuthenticationMode.Windows;
			}
			return result;
		}
	}

	internal static TimeSpan FormsAuthenticationTimeout
	{
		get
		{
			InitWebConfig();
			return m_FormsAuthenticationTimeout;
		}
	}

	internal static bool UseMembershipUserKey => true;

	public static bool CatchAccessDeniedException
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return false;
			}
			string text = (string)current.Items["CatchAccessDenied"];
			if (!string.IsNullOrEmpty(text))
			{
				return text.Equals("TRUE", StringComparison.InvariantCulture);
			}
			return true;
		}
		set
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				current.Items["CatchAccessDenied"] = (value ? "TRUE" : "FALSE");
			}
		}
	}

	internal static bool SuppressFarmAdminCheck
	{
		get
		{
			object obj = SPThreadContext.Get(SuppressFarmAdminCheckKey);
			if (obj == null || !(obj is bool))
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			SPThreadContext.Set(SuppressFarmAdminCheckKey, value);
		}
	}

	internal static SPPermissionsAdded PermissionsAdded
	{
		get
		{
			if (s_pa == null)
			{
				s_pa = new SPPermissionsAdded();
			}
			return s_pa;
		}
	}

	public static bool WebConfigAllowsAnonymous
	{
		get
		{
			InitWebConfig();
			return m_AllowAnonymous;
		}
	}

	internal static bool ProcessIdIsGlobalAdmin
	{
		get
		{
			if (m_bProcessIdIsGlobalAdmin.HasValue)
			{
				return m_bProcessIdIsGlobalAdmin.Value;
			}
			return false;
		}
	}

	internal static bool AdministrationAllowedInCurrentProcess
	{
		get
		{
			if (!s_AdministrationAllowedInCurrentProcess.HasValue)
			{
				string processName = ProcessName;
				if (SPUtility.StsCompareStrings(processName, "SPUCHostService") || SPUtility.StsCompareStrings(processName, "SPUCWorkerProcess") || SPUtility.StsCompareStrings(processName, "SPUCWorkerProcessProxy"))
				{
					s_AdministrationAllowedInCurrentProcess = false;
				}
				else
				{
					s_AdministrationAllowedInCurrentProcess = true;
				}
			}
			return s_AdministrationAllowedInCurrentProcess.Value;
		}
	}

	internal static bool RunningInSecurityTokenServiceContext
	{
		get
		{
			if (!s_RunningInSecurityTokenServiceContext.HasValue)
			{
				string iisApplicationPoolName = null;
				try
				{
					RunWithElevatedPrivileges(delegate
					{
						iisApplicationPoolName = Environment.GetEnvironmentVariable("APP_POOL_ID", EnvironmentVariableTarget.Process);
					});
					if (string.IsNullOrEmpty(iisApplicationPoolName))
					{
						ULS.SendTraceTag(6366477u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Value for application pool name is null or empty.");
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6296132u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception while initializing RunningInSecurityTokenServiceContext. Exception: '{0}'.", ex.ToString());
					iisApplicationPoolName = null;
				}
				if (iisApplicationPoolName != null && string.Equals(iisApplicationPoolName, "SecurityTokenServiceApplicationPool", StringComparison.OrdinalIgnoreCase))
				{
					s_RunningInSecurityTokenServiceContext = true;
				}
				else
				{
					s_RunningInSecurityTokenServiceContext = false;
				}
				ULS.SendTraceTag(6296133u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Initializing RunningInSecurityTokenServiceContext. Value: '{0}'.", s_RunningInSecurityTokenServiceContext.Value);
			}
			return s_RunningInSecurityTokenServiceContext.Value;
		}
	}

	private static SPUserToken UserToken => s_UserToken;

	internal static bool RunAsUserInProgress => s_UserToken != null;

	internal static SPUserToken OriginatingUserToken => s_OriginatingUserToken;

	internal static IIdentity OriginatingIdentity => s_OriginatingIdentity;

	internal static SPApplicationPrincipalIdentity ApplicationPrincipal
	{
		get
		{
			return SPThreadContext.Items["SPSecurity_ApplicationPrincipal"] as SPApplicationPrincipalIdentity;
		}
		set
		{
			SPThreadContext.Items["SPSecurity_ApplicationPrincipal"] = value;
		}
	}

	internal static string ProcessName
	{
		get
		{
			if (!m_bProcessInfoLoaded)
			{
				InitProcessInfo();
			}
			return m_strProcessName;
		}
	}

	internal static int ProcessId
	{
		get
		{
			if (!m_bProcessInfoLoaded)
			{
				InitProcessInfo();
			}
			return m_ProcessId;
		}
	}

	internal static DateTime ProcessStartTimeUTC
	{
		get
		{
			if (!m_bProcessInfoLoaded)
			{
				InitProcessInfo();
			}
			return s_ProcessStartTimeUTC;
		}
	}

	internal static string ProcessApplicationPool
	{
		get
		{
			if (!m_bProcessInfoLoaded)
			{
				InitProcessInfo();
			}
			return s_ProcessApplicationPool;
		}
	}

	internal static string ProcessSequenceNumberPoolIdentifier
	{
		get
		{
			if (s_ProcessSequenceNumberPoolIdentifier == null)
			{
				s_ProcessSequenceNumberPoolIdentifier = GetCurrentProcessSequenceIdentifier();
			}
			return s_ProcessSequenceNumberPoolIdentifier;
		}
	}

	private static IdentityLoggingInfo ProcessIdentityLoggingInfo
	{
		get
		{
			if (!m_bProcessInfoLoaded)
			{
				InitProcessInfo();
			}
			return s_ProcessIdentityLoggingInfo;
		}
	}

	private static string EnvironmentUserName
	{
		get
		{
			if (!s_EnvironmentInfoLoaded)
			{
				InitEnvironmentUserName();
			}
			return s_EnvironmentUserName;
		}
	}

	internal static SPAppPrincipalToken CurrentAppPrincipalToken => SPThreadContext.Get("_SPAppPrincipalToken") as SPAppPrincipalToken;

	internal static bool CurrentAppPrincipalTokenSuppressed
	{
		get
		{
			object obj = SPThreadContext.Get("_SPAppPrincipalTokenSuppressed");
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		private set
		{
			SPThreadContext.Set("_SPAppPrincipalTokenSuppressed", value);
		}
	}

	private static void InitWebConfig()
	{
		if (m_bWebConfigLoaded || HttpContext.Current == null)
		{
			return;
		}
		lock (m_Lock)
		{
			if (m_bWebConfigLoaded)
			{
				return;
			}
			Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
			{
				try
				{
					AuthenticationSection authenticationSection = (AuthenticationSection)WebConfigurationManager.GetSection("system.web/authentication", "/");
					m_AuthMode = authenticationSection.Mode;
					AuthorizationSection authorizationSection = (AuthorizationSection)WebConfigurationManager.GetSection("system.web/authorization");
					foreach (AuthorizationRule rule in authorizationSection.Rules)
					{
						if (rule.Users.Contains("?") && rule.Action == AuthorizationRuleAction.Deny)
						{
							m_AllowAnonymous = false;
							break;
						}
					}
					if (m_AuthMode == AuthenticationMode.Forms && authenticationSection.Forms != null)
					{
						m_FormsAuthenticationTimeout = authenticationSection.Forms.Timeout;
					}
				}
				catch (InvalidOperationException)
				{
					m_AuthMode = AuthenticationMode.Windows;
				}
				m_bWebConfigLoaded = true;
			});
		}
	}

	internal static void SetListInHttpContext(HttpContext context, string listGuid)
	{
		if (context != null && CatchAccessDeniedException && !string.IsNullOrEmpty(listGuid))
		{
			context.Items["CatchAccessDeniedType"] = SPObjectType.List;
			context.Items["CatchAccessDeniedName"] = listGuid;
		}
	}

	internal static string GetRolesForUser(out uint roleCount)
	{
		GetRolesForUser(out roleCount, out var roles);
		return roles;
	}

	internal static void GetRolesForUser(out uint roleCount, out string roles)
	{
		IIdentity currentUserIdentity = SPUtilityInternal.CurrentUserIdentity;
		if (currentUserIdentity.IsAuthenticated && !(currentUserIdentity is WindowsIdentity) && Roles.Enabled)
		{
			GetRolesForUser(null, currentUserIdentity.Name, out roleCount, out roles);
			return;
		}
		roleCount = 0u;
		roles = null;
	}

	internal static string GetClaimsUserEmail()
	{
		try
		{
			if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity is IClaimsIdentity)
			{
				SPIdentityContext current = SPIdentityContext.Current;
				if (current != null)
				{
					IEnumerable<Claim> smtpClaims = current.GetSmtpClaims();
					Claim val = smtpClaims.FirstOrDefault();
					if (val != null)
					{
						return val.Value;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3495186u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception getting email claim. Exception: '{0}'. Stack: '{1}'.", ex, ex.StackTrace);
		}
		return string.Empty;
	}

	internal static Guid GetClaimsUserSubscriptionId()
	{
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			return Guid.Empty;
		}
		ULSTraceLevel level = (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SiteSubscriptionContextLogging) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose);
		SPServiceContext cachedContext = SPServiceContext.CachedContext;
		Guid guid = Guid.Empty;
		if (cachedContext != null)
		{
			ULS.SendTraceTag(18412099u, ULSCat.msoulscat_WSS_ClaimsAuthentication, level, "GetClaimsUserSubscriptionId: Got subscription id from cached context: '{0}'. Correlation id: '{1}'.", cachedContext.SiteSubscriptionId.Id, cachedContext.CorrelationId);
			guid = cachedContext.SiteSubscriptionId.Id;
		}
		else if (HttpContext.Current != null)
		{
			ULS.SendTraceTag(18412100u, ULSCat.msoulscat_WSS_ClaimsAuthentication, level, "GetClaimsUserSubscriptionId: Did not find cached context. Getting from web.");
			SPWeb sPWeb = SPControl.TryGetContextWeb(HttpContext.Current);
			if (sPWeb != null && sPWeb.Site.SiteSubscription != null)
			{
				guid = sPWeb.Site.SiteSubscription.Id.Id;
				ULS.SendTraceTag(18412101u, ULSCat.msoulscat_WSS_ClaimsAuthentication, level, "GetClaimsUserSubscriptionId: Did not find cached context. Got it from the web: '{0}'.", guid);
			}
		}
		return guid;
	}

	internal static void GetRolesForUser(string roleManagerName, string userName, out uint roleCount, out string roles)
	{
		string text = roleManagerName?.ToLower(CultureInfo.InvariantCulture);
		roleCount = 0u;
		roles = null;
		try
		{
			string[] rolesForUser;
			if (text == null)
			{
				rolesForUser = Roles.GetRolesForUser(userName);
				text = Roles.Provider.Name.ToLower(CultureInfo.InvariantCulture);
			}
			else
			{
				rolesForUser = Roles.Providers[text].GetRolesForUser(userName);
			}
			roleCount = (uint)rolesForUser.Length;
			roles = GetRolesString(text, rolesForUser);
		}
		catch (Exception ex)
		{
			if (text == null)
			{
				ULS.SendTraceTag(2187718u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception getting roles. Exception: '{0}'. Stack: '{1}'.", ex, ex.StackTrace);
				return;
			}
			if (string.Equals(text, "c", StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					string[] rolesForUserBestEffort = SPClaimsAuthRoleProvider.GetRolesForUserBestEffort(userName);
					roleCount = (uint)rolesForUserBestEffort.Length;
					roles = GetRolesString(text, rolesForUserBestEffort);
					return;
				}
				catch
				{
					SPUserUtility.ReportMissingProvider(text, isRole: true);
					return;
				}
			}
			SPUserUtility.ReportMissingProvider(text, isRole: true);
		}
	}

	internal static string GetRolesString(string providerName, string[] roleNames)
	{
		int num = roleNames.Length;
		if (num > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < num; i++)
			{
				stringBuilder.Append(providerName);
				stringBuilder.Append(":");
				stringBuilder.Append(roleNames[i].ToLower(CultureInfo.InvariantCulture));
				stringBuilder.Append(",");
			}
			return stringBuilder.ToString();
		}
		return null;
	}

	internal static string ResolveUser(string userName, ref string displayName, ref byte[] sidBytes)
	{
		string empty = string.Empty;
		if (string.IsNullOrEmpty(userName))
		{
			throw new SPException(SPResource.GetString("PolicyNamesNotGiven"));
		}
		if (!userName.Contains(":"))
		{
			SecurityIdentifier securityIdentifier = null;
			try
			{
				securityIdentifier = (SecurityIdentifier)new NTAccount(userName).Translate(typeof(SecurityIdentifier));
				empty = securityIdentifier.Translate(typeof(NTAccount)).Value;
			}
			catch (IdentityNotMappedException)
			{
				throw new SPException(SPResource.GetString("PolicyUserNotFound"));
			}
			if (string.IsNullOrEmpty(displayName))
			{
				try
				{
					displayName = SPUtility.GetFullNameFromLoginEx(empty, out var bIsDL);
					if (bIsDL)
					{
						throw new SPException(SPResource.GetString("PolicyNoDL"));
					}
				}
				catch
				{
				}
				if (string.IsNullOrEmpty(displayName))
				{
					displayName = empty;
				}
			}
			sidBytes = new byte[securityIdentifier.BinaryLength];
			securityIdentifier.GetBinaryForm(sidBytes, 0);
		}
		else
		{
			sidBytes = null;
			if (string.IsNullOrEmpty(displayName))
			{
				displayName = SPUtility.GetAccountName(userName);
			}
			empty = userName.ToLowerInvariant();
		}
		if (empty.Length > 251 || displayName.Length > 255)
		{
			throw new SPException(SPResource.GetString("PolicyValuesTooLong"));
		}
		return empty;
	}

	internal static byte[] GetSidFromAccountName(string accountName)
	{
		SecurityIdentifier securityIdentifier = ((!SPUtility.StsCompareStrings(accountName, "SHAREPOINT\\system")) ? ((SecurityIdentifier)new NTAccount(accountName).Translate(typeof(SecurityIdentifier))) : new SecurityIdentifier(WellKnownSidType.NullSid, null));
		byte[] array = new byte[securityIdentifier.BinaryLength];
		securityIdentifier.GetBinaryForm(array, 0);
		return array;
	}

	internal static bool IsRole(string login, SPWebApplication webapp)
	{
		if (SPUser.IsWindowsAccount(login))
		{
			return false;
		}
		if (null != webapp)
		{
			if (Roles.RoleExists(login))
			{
				return true;
			}
			foreach (SPIisSettings value in webapp.IisSettings.Values)
			{
				string membershipProviderName = value.MembershipProviderName;
				if (membershipProviderName != null && Roles.Providers[membershipProviderName].RoleExists(login))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static void CodeToRunElevatedWrapper(object state)
	{
		((CodeToRunElevated)state)();
	}

	internal static void BlockNonadministrativeCallers()
	{
		if (!AdministrationAllowedInCurrentProcess)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable))
			{
				ULS.SendTraceTag(6870860u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Blocked caller: {0}", SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable));
			}
			SPFarm.CheckFlag((ServerDebugFlags)11001);
		}
	}

	[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static void RunWithElevatedPrivileges(CodeToRunElevated secureCode)
	{
		RunWithElevatedPrivileges(CodeToRunElevatedWrapper, secureCode);
	}

	[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
	internal static void RunWithElevatedPrivileges(WaitCallback secureCode, object param)
	{
		using (CreateAppPrincipalSuppressionScope())
		{
			bool flag = false;
			SPApplicationPrincipalIdentity applicationPrincipal = ApplicationPrincipal;
			SPUserToken userToken = UserToken;
			SPUserToken originatingUserToken = OriginatingUserToken;
			IIdentity originatingIdentity = OriginatingIdentity;
			if (secureCode == null)
			{
				throw new ArgumentNullException("secureCode");
			}
			try
			{
				s_UserToken = null;
				ApplicationPrincipal = null;
				EnsureOriginatingUserToken();
				s_ImpersonateSelfCount++;
				flag = true;
				ULS.SendTraceTag(8722394u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "RunWithElevated: {0}", SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose));
				Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
				{
					if (!SPAdvApi32.UnsafeNativeMethods.Win32ImpersonateSelf(SPAdvApi32.SECURITY_IMPERSONATION_LEVEL.SecurityImpersonation))
					{
						int lastWin32Error = Marshal.GetLastWin32Error();
						throw new Win32Exception(lastWin32Error);
					}
					if (!m_bProcessIdIsGlobalAdmin.HasValue)
					{
						if (CurrentProcessIsSharepointSystemProcess())
						{
							m_bProcessIdIsGlobalAdmin = false;
						}
						else if (null != SPFarm.Local)
						{
							m_bProcessIdIsGlobalAdmin = SPFarm.Local.CurrentUserIsAdministrator();
						}
					}
					secureCode(param);
				});
			}
			catch
			{
				if (flag)
				{
					s_ImpersonateSelfCount--;
					flag = false;
				}
				throw;
			}
			finally
			{
				s_UserToken = userToken;
				s_OriginatingUserToken = originatingUserToken;
				s_OriginatingIdentity = originatingIdentity;
				ApplicationPrincipal = applicationPrincipal;
				if (flag)
				{
					s_ImpersonateSelfCount--;
				}
			}
		}
	}

	internal static void RunWithElevatedSite(SPSite originalSite, CodeToRunWithElevatedSiteOnly secureCode)
	{
		if (originalSite.UserToken != null && originalSite.UserToken.IsSystemAccount && !originalSite.HasAppPrincipalContext)
		{
			secureCode(originalSite);
			return;
		}
		RunWithElevatedPrivileges(delegate
		{
			using SPSite elevatedSite = new SPSite(originalSite.ID, originalSite.Zone);
			secureCode(elevatedSite);
		});
	}

	internal static void RunWithElevatedSiteAndWeb(SPWeb originalWeb, CodeToRunWithElevatedSite secureCode)
	{
		if (originalWeb.CurrentUser != null && originalWeb.CurrentUser.ID == 1073741823 && !originalWeb.Site.HasAppPrincipalContext)
		{
			secureCode(originalWeb.Site, originalWeb);
			return;
		}
		RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(originalWeb.Site.ID, originalWeb.Site.Zone);
			using SPWeb elevatedWeb = sPSite.OpenWeb(originalWeb.ID);
			secureCode(sPSite, elevatedWeb);
		});
	}

	internal static void RunWithSystemSiteAndWeb(SPWeb originalWeb, CodeToRunWithElevatedSite secureCode)
	{
		if (originalWeb.CurrentUser != null && originalWeb.CurrentUser.ID == 1073741823 && !originalWeb.Site.HasAppPrincipalContext)
		{
			secureCode(originalWeb.Site, originalWeb);
			return;
		}
		RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(originalWeb.Site.ID, originalWeb.Site.Zone, SPUserToken.SystemAccount);
			using SPWeb sPWeb = sPSite.OpenWeb(originalWeb.ID);
			if (originalWeb.Site.AllowUnsafeUpdates)
			{
				sPSite.AllowUnsafeUpdates = true;
			}
			if (originalWeb.AllowUnsafeUpdates)
			{
				sPWeb.AllowUnsafeUpdates = true;
			}
			secureCode(sPSite, sPWeb);
		});
	}

	internal static void RunWithAllowUnsafeUpdates(SPWeb web, Action secureCode)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (secureCode == null)
		{
			throw new ArgumentNullException("secureCode");
		}
		bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
		try
		{
			web.AllowUnsafeUpdates = true;
			secureCode();
		}
		catch
		{
			throw;
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	internal static void RunWithSystemSiteAndWeb(SPItemEventProperties properties, CodeToRunWithElevatedSite secureCode)
	{
		properties.OpenSite();
		RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(properties.SiteId, properties.Zone, SPUserToken.SystemAccount);
			using SPWeb elevatedWeb = sPSite.OpenWeb(properties.RelativeWebPath.DecodedUrl);
			secureCode(sPSite, elevatedWeb);
		});
	}

	[Obsolete("Use SetApplicationCredentialKey method instead.")]
	public static void SetApplicationCendentialKey(SecureString password)
	{
		SPCredentialManager.CreateApplicationCrendentialKey(password);
	}

	public static void SetApplicationCredentialKey(SecureString password)
	{
		SPCredentialManager.CreateApplicationCrendentialKey(password);
	}

	private static bool IgnoreOperationThrottling(SPOperationCode code, SPWeb web, SPList list)
	{
		SPWebApplication webApplication = web.Site.WebApplication;
		if (webApplication.CurrentUserIgnoreThrottle())
		{
			return true;
		}
		if (code != SPOperationCode.Min)
		{
			return false;
		}
		if (list == null)
		{
			return false;
		}
		if (SPFarm.CheckFlag((ServerDebugFlags)5008))
		{
			return false;
		}
		uint maxItemsPerThrottledOperation = webApplication.MaxItemsPerThrottledOperation;
		maxItemsPerThrottledOperation = Math.Max(maxItemsPerThrottledOperation, maxItemsPerThrottledOperation * 30);
		bool flag = (uint)list.ItemCount <= maxItemsPerThrottledOperation;
		if (flag)
		{
			ULS.SendTraceTag(8156484u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Allowing operation '{0}' on large list. Item count: {1}.", code, list.ItemCount);
		}
		return flag;
	}

	internal static void ValidateSecurityOnOperation(SPOperationCode code, SPSecurableObject obj)
	{
		SPWeb sPWeb = null;
		SPList sPList = null;
		bool flag = false;
		if (code < SPOperationCode.Min || code >= SPOperationCode.Max)
		{
			throw new ArgumentException();
		}
		sPWeb = obj as SPWeb;
		if (sPWeb == null)
		{
			sPList = obj as SPList;
			if (sPList == null)
			{
				if (!(obj is SPListItem sPListItem))
				{
					SPNoCheckSecurableObject sPNoCheckSecurableObject = obj as SPNoCheckSecurableObject;
					if (sPNoCheckSecurableObject == null)
					{
						throw new ArgumentException();
					}
				}
				else
				{
					sPWeb = sPListItem.Web;
				}
			}
			else
			{
				sPWeb = sPList.ParentWeb;
				flag = sPList.IsThrottled;
			}
		}
		SPOperationEntry sPOperationEntry = vrgspoe[(int)code];
		if (sPOperationEntry.m_type == SPOperationType.DatabaseWrite)
		{
			if (sPWeb == null)
			{
				throw new ArgumentException();
			}
			if (!sPWeb.ValidateFormDigest())
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
			}
			if (SPContext.Current != null && SPContext.Current.HttpRequestContext != null && SPContext.Current.HttpRequestContext.Request != null)
			{
				HttpRequest request = SPContext.Current.HttpRequestContext.Request;
				if (!sPWeb.AllowUnsafeUpdates && request.RequestType.Equals("GET", StringComparison.OrdinalIgnoreCase))
				{
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
				}
			}
		}
		if (sPOperationEntry.m_bSiteAdmin)
		{
			if (sPWeb == null)
			{
				throw new ArgumentException();
			}
			if (!sPWeb.UserIsSiteAdmin)
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
			}
		}
		else
		{
			obj.CheckPermissions(sPOperationEntry.m_perm);
		}
		if (sPOperationEntry.m_bSlowOprations && flag)
		{
			if (sPWeb == null)
			{
				throw new ArgumentException();
			}
			if (!IgnoreOperationThrottling(code, sPWeb, sPList))
			{
				throw new SPQueryThrottledException();
			}
		}
	}

	internal static SPUserCodeToken GetUserCodeToken()
	{
		SPUserCodeToken sPUserCodeToken = null;
		if (SPProxyThreadEnabler.InProxyCall)
		{
			byte[] array = (byte[])SPThreadContext.Get("SPUSERCODETOKEN_KEY");
			ULS.SendTraceTag(1719154531u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "GetUserCodeTokenFromContext Key={0}, Length={1}", SPCallContextId.Current, (array != null) ? array.Length : 0);
			if (array != null)
			{
				sPUserCodeToken = SPUserCodeToken.TryParse(array, SPUserCodeContext.Current.Salt);
				if (sPUserCodeToken == null)
				{
					throw new SPException(SPResource.GetString("InvalidUserCodeToken"));
				}
			}
			else
			{
				ULS.SendTraceTag(18720025u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "A user token was not found during a sandbox call in the proxy. Stack: {0}", Environment.StackTrace);
			}
		}
		return sPUserCodeToken;
	}

	internal static SPUserToken GetDefaultUserTokenForWorkerProcessProxy()
	{
		SPUserToken sPUserToken = GetDefaultUserToken();
		if (sPUserToken == null)
		{
			SPUserCodeToken userCodeToken = GetUserCodeToken();
			if (userCodeToken != null)
			{
				sPUserToken = userCodeToken.UserToken;
			}
		}
		return sPUserToken;
	}

	internal static SPUserToken GetDefaultUserToken()
	{
		if (s_UserToken != null)
		{
			return s_UserToken;
		}
		if (ApplicationPrincipal != null)
		{
			return ApplicationPrincipal.DelegatedUserToken;
		}
		return null;
	}

	[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
	private static SPUserToken GetCurrentUserToken(out IIdentity identity)
	{
		identity = null;
		if (ApplicationPrincipal != null)
		{
			return ApplicationPrincipal.DelegatedUserToken;
		}
		return GetCurrentUserTokenNoApplicationPrincipalDelegated(null, null, out identity);
	}

	[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
	internal static SPUserToken GetCurrentUserTokenNoApplicationPrincipalDelegated()
	{
		IIdentity identity;
		return GetCurrentUserTokenNoApplicationPrincipalDelegated(null, null, out identity);
	}

	[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
	internal static SPUserToken GetCurrentUserTokenNoApplicationPrincipalDelegated(SPWebApplication webApp, Uri siteUrl, out IIdentity identity)
	{
		SPUserToken sPUserToken = null;
		IIdentity identity2 = (identity = SPUtilityInternal.CurrentUserIdentity);
		bool isAuthenticated = identity2.IsAuthenticated;
		IClaimsIdentity val = null;
		if (isAuthenticated)
		{
			byte[] token = null;
			bool flag = identity2 is WindowsIdentity;
			string bstrAppPrincipal = null;
			bool bIsHostHeaderAppPrincipal = false;
			string bstrAppPerms = string.Empty;
			if (CurrentAppPrincipalToken != null)
			{
				bstrAppPrincipal = CurrentAppPrincipalToken.Name;
				bIsHostHeaderAppPrincipal = CurrentAppPrincipalToken.IsHostHeaderAppPrincipal;
				bstrAppPerms = CurrentAppPrincipalToken.AppPrincipalPerms;
			}
			if (flag && WindowsIdentity.GetCurrent(ifImpersonating: true) == null)
			{
				try
				{
					using (((WindowsIdentity)identity2).Impersonate())
					{
						using SPRequestAny sPRequestAny = SPFarm.RequestAny;
						token = sPRequestAny.Request.GetTokenOfCurrentUser(flag, null, null, null, 0u, bstrAppPrincipal, bIsHostHeaderAppPrincipal, bstrAppPerms);
					}
				}
				catch
				{
					throw;
				}
			}
			else if (webApp != null && siteUrl != null && (val = (IClaimsIdentity)((identity2 is IClaimsIdentity) ? identity2 : null)) != null && !webApp.UseClaimsAuthentication && val.Claims.Exists((Predicate<Claim>)((Claim c) => SPClaimTypes.Equals(c.ClaimType, "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarysid"))))
			{
				token = new SPUserToken((IIdentity)val, siteUrl).BinaryToken;
				token = SPUserToken.AttachAppPrincipalToken(token, CurrentAppPrincipalToken, CurrentAppPrincipalTokenSuppressed);
			}
			else
			{
				string bstrLogin = null;
				string bstrUserKey = null;
				uint roleCount = 0u;
				string bstrRoles = null;
				if (!flag)
				{
					bstrLogin = identity2.Name.ToLowerInvariant();
					bstrRoles = GetRolesForUser(out roleCount);
					if (UseMembershipUserKey)
					{
						bstrUserKey = SPUtility.GetFullUserKeyFromIdentity(identity2);
					}
				}
				using SPRequestAny sPRequestAny2 = SPFarm.RequestAny;
				token = sPRequestAny2.Request.GetTokenOfCurrentUser(flag, bstrLogin, bstrUserKey, bstrRoles, roleCount, bstrAppPrincipal, bIsHostHeaderAppPrincipal, bstrAppPerms);
			}
			return new SPUserToken(token);
		}
		return new SPUserToken(null);
	}

	private static void EnsureOriginatingUserToken()
	{
		if (s_OriginatingUserToken == null)
		{
			if (ImpersonatingSelf || UserToken != null)
			{
				throw new InvalidOperationException();
			}
			s_OriginatingUserToken = GetCurrentUserToken(out var identity);
			s_OriginatingIdentity = identity;
		}
	}

	private static IIdentity GetOriginatingAuthenticatedIdentity()
	{
		IIdentity identity = OriginatingIdentity;
		if (identity == null)
		{
			identity = SPUtilityInternal.CurrentUserIdentity;
		}
		if (identity == null || !identity.IsAuthenticated)
		{
			ULS.SendTraceTag(23081300u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GetAuthenticatedOriginatingIdentity: originalIdentity is {0}", (identity == null) ? "null." : "is not authenticated.");
			return null;
		}
		return identity;
	}

	internal static bool IsOriginatingUser(byte[] userToken, string userName, string userKey)
	{
		if (userToken == null && userName == null && userKey == null)
		{
			ULS.SendTraceTag(23081301u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsOriginatingUser: Parameters [userToken,  userName and userKey] are all null.");
			return false;
		}
		if (ApplicationPrincipal != null)
		{
			ULS.SendTraceTag(23081302u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsOriginatingUser: application principal.");
			return false;
		}
		IIdentity originatingAuthenticatedIdentity = GetOriginatingAuthenticatedIdentity();
		if (originatingAuthenticatedIdentity == null)
		{
			return false;
		}
		if (userToken != null)
		{
			SPUserToken sPUserToken = new SPUserToken(userToken);
			if (sPUserToken.IsSystemAccount || sPUserToken.IsAppAccount)
			{
				ULS.SendTraceTag(23081303u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsOriginatingUser: userToken = '{0}'.", sPUserToken.IsSystemAccount ? "IsSystemAccount" : "IsAppAccount");
				return false;
			}
			return sPUserToken.CompareWithIdentity(originatingAuthenticatedIdentity);
		}
		ULS.SendTraceTag(23081304u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsOriginatingUser: userToken is null. Checking userName / userKey against original identity.");
		IdentityLoggingInfo loggingInfoFromIdentity = SPUtility.GetLoggingInfoFromIdentity(originatingAuthenticatedIdentity);
		if (loggingInfoFromIdentity != null)
		{
			if (string.Compare(loggingInfoFromIdentity.Name, userName, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return string.Compare(loggingInfoFromIdentity.UserKey, userKey, StringComparison.OrdinalIgnoreCase) == 0;
			}
			return true;
		}
		ULS.SendTraceTag(23081305u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "IsOriginatingUser: GetLoggingInfoFromIdentity(originalIdentity) returned null.");
		return false;
	}

	internal static void InitApplicationPrincipalAndUserPrincipal(HttpContext context)
	{
		ClearApplicationPrincipal();
		if (SPWebService.ContentService.ExternalApplicationSettings.Enabled && context != null && context.User.Identity.IsAuthenticated && context.Request.Headers["X-RequestToken"] != null)
		{
			InitApplicationPrincipalAndUserPrincipal(context.User.Identity, context.Request.Headers["X-RequestToken"]);
		}
	}

	private static void InitApplicationPrincipalAndUserPrincipal(IIdentity currentIdentity, string strRequestToken)
	{
		if (!currentIdentity.IsAuthenticated || string.IsNullOrEmpty(strRequestToken))
		{
			return;
		}
		ClientExternalApplicationRequestToken clientExternalApplicationRequestToken = ClientExternalApplicationRequestToken.TryParse(strRequestToken);
		if (clientExternalApplicationRequestToken == null || !SPExternalApplicationRequestToken.ValidateToken(currentIdentity, clientExternalApplicationRequestToken))
		{
			throw new SPException(SPResource.GetString("InvalidRequestToken"));
		}
		byte[] array = null;
		SPApplicationPrincipalInfoFromUserInfoTable sPApplicationPrincipalInfoFromUserInfoTable = new SPApplicationPrincipalInfoFromUserInfoTable();
		sPApplicationPrincipalInfoFromUserInfoTable.Id = -1;
		sPApplicationPrincipalInfoFromUserInfoTable.IsActive = false;
		sPApplicationPrincipalInfoFromUserInfoTable.Title = string.Empty;
		sPApplicationPrincipalInfoFromUserInfoTable.Email = string.Empty;
		sPApplicationPrincipalInfoFromUserInfoTable.STSToken = null;
		sPApplicationPrincipalInfoFromUserInfoTable.Flags = 0;
		SPSiteLookupInfo sPSiteLookupInfo = SPSiteCache.LookupById(clientExternalApplicationRequestToken.SiteId, SPFarm.Local);
		SPContentDatabase sPContentDatabase = SPWebService.ContentService.WebApplications[sPSiteLookupInfo.ApplicationId].ContentDatabases[sPSiteLookupInfo.DatabaseId];
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetApplicationPrincipalAndUserToken(clientExternalApplicationRequestToken.SiteId, clientExternalApplicationRequestToken.ApplicationPrincipalLogOnName, (clientExternalApplicationRequestToken.UserId > 0) ? new int?(clientExternalApplicationRequestToken.UserId) : ((int?)null)))
		{
			using SqlDataReader sqlDataReader = sPContentDatabase.SqlSession.ExecuteReader(sPSqlCommand);
			if (!sqlDataReader.Read())
			{
				throw new SPException(SPResource.GetString("ApplicationPrincipalDoesNotExist"), -2130575150);
			}
			int num = 0;
			sPApplicationPrincipalInfoFromUserInfoTable.Id = sqlDataReader.GetInt32(num++);
			sPApplicationPrincipalInfoFromUserInfoTable.IsActive = sqlDataReader.GetBoolean(num++);
			sPApplicationPrincipalInfoFromUserInfoTable.Title = sqlDataReader.GetString(num++);
			sPApplicationPrincipalInfoFromUserInfoTable.Email = sqlDataReader.GetString(num++);
			sPApplicationPrincipalInfoFromUserInfoTable.STSToken = sqlDataReader.GetValue(num++) as byte[];
			sPApplicationPrincipalInfoFromUserInfoTable.Flags = sqlDataReader.GetInt32(num++);
			if ((sPApplicationPrincipalInfoFromUserInfoTable.Flags & 1) == 0)
			{
				throw new SPException(SPResource.GetString("ApplicationPrincipalDoesNotExist"), -2130575150);
			}
			if (clientExternalApplicationRequestToken.UserId > 0)
			{
				if (!sqlDataReader.NextResult())
				{
					throw new SPException(SPResource.GetString("InvalidRequestToken"));
				}
				if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(0))
				{
					array = (byte[])sqlDataReader.GetValue(0);
				}
				if (array == null)
				{
					throw new SPException(SPResource.GetString("InvalidRequestToken"));
				}
			}
		}
		SPUserToken delegatedUserToken = new SPUserToken(array);
		SPUserToken currentUserTokenNoApplicationPrincipalDelegated = GetCurrentUserTokenNoApplicationPrincipalDelegated();
		if (SPControl.FreeContextObjects(HttpContext.Current))
		{
			ULS.SendTraceTag(963080558u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "There are existing context object.");
		}
		ApplicationPrincipal = new SPApplicationPrincipalIdentity(currentIdentity, currentUserTokenNoApplicationPrincipalDelegated, delegatedUserToken, sPApplicationPrincipalInfoFromUserInfoTable, clientExternalApplicationRequestToken);
	}

	[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal static void ClearApplicationPrincipal(bool freeContextSite)
	{
		if (ApplicationPrincipal != null)
		{
			ApplicationPrincipal = null;
			if (freeContextSite)
			{
				SPControl.FreeContextObjects(HttpContext.Current);
			}
		}
	}

	internal static void ClearApplicationPrincipal()
	{
		ClearApplicationPrincipal(freeContextSite: true);
	}

	internal static void ValidateApplicationPrincipalAgainstContextSite(SPSite site)
	{
		if (ApplicationPrincipal == null || !(ApplicationPrincipal.RequestToken.SiteId != site.ID))
		{
			return;
		}
		throw new SPException(SPResource.GetString("InvalidRequestToken"));
	}

	internal static void RunAsUser(SPUserToken userToken, CodeToRunElevated code)
	{
		RunAsUser(userToken, bResetContext: true, CodeToRunElevatedWrapper, code);
	}

	internal static void RunAsUser(SPUserToken userToken, CodeToRunElevated code, bool bSetMonitoredScope)
	{
		RunAsUser(userToken, bResetContext: true, bSetMonitoredScope, CodeToRunElevatedWrapper, code);
	}

	internal static void RunAsUser(SPUserToken userToken, bool bResetContext, CodeToRunElevated code)
	{
		RunAsUser(userToken, bResetContext, CodeToRunElevatedWrapper, code);
	}

	internal static void RunAsUser(SPUserToken userToken, bool bResetContext, WaitCallback code, object param)
	{
		RunAsUser(userToken, bResetContext, bSetMonitoredScope: false, code, param);
	}

	[SecurityPermission(SecurityAction.Assert, Unrestricted = true)]
	internal static void RunAsUser(SPUserToken userToken, bool bResetContext, bool bSetMonitoredScope, WaitCallback code, object param)
	{
		HttpContext current = HttpContext.Current;
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		IDictionary dictionary = null;
		SPRequestManager objectValue = null;
		SPFeatureActivationContext objectValue2 = null;
		SPMonitoredScope objectValue3 = null;
		Guid currentThreadLockerId = Guid.Empty;
		if (bResetContext && current != null)
		{
			SPWeb sPWeb = (SPWeb)current.Items["HttpHandlerSPWeb"];
			SPRequestManager instance = SPRequestManager.Instance;
			SPFeatureActivationContext current2 = SPFeatureActivationContext.Current;
			SPMonitoredScope objectValue4 = (bSetMonitoredScope ? SPMonitoredScope.Current : null);
			currentThreadLockerId = SPUtility.GetCurrentThreadLockerId();
			HttpContext.Current = null;
			if (sPWeb != null)
			{
				dictionary = SPThreadContext.Items;
				dictionary["ContextSPRequestAnyWeb"] = sPWeb;
			}
			objectValue = SPThreadContext.GetWithoutCreating<SPRequestManager>();
			SPThreadContext.Set(instance);
			objectValue2 = SPThreadContext.GetWithoutCreating<SPFeatureActivationContext>();
			SPThreadContext.Set(current2);
			if (bSetMonitoredScope)
			{
				objectValue3 = SPThreadContext.GetWithoutCreating<SPMonitoredScope>();
				SPThreadContext.Set(objectValue4);
			}
			SPUtility.SetCurrentThreadLockerId(currentThreadLockerId);
		}
		Thread.CurrentPrincipal = null;
		SPUserToken sPUserToken = null;
		SPUserToken originatingUserToken = OriginatingUserToken;
		IIdentity originatingIdentity = OriginatingIdentity;
		try
		{
			sPUserToken = UserToken;
			EnsureOriginatingUserToken();
			s_UserToken = userToken;
			code(param);
		}
		catch
		{
			throw;
		}
		finally
		{
			s_UserToken = sPUserToken;
			s_OriginatingUserToken = originatingUserToken;
			s_OriginatingIdentity = originatingIdentity;
			Thread.CurrentPrincipal = currentPrincipal;
			if (bResetContext && current != null)
			{
				if (dictionary != null)
				{
					dictionary["ContextSPRequestAnyWeb"] = null;
				}
				SPThreadContext.Set(objectValue);
				SPThreadContext.Set(objectValue2);
				if (bSetMonitoredScope)
				{
					SPThreadContext.Set(objectValue3);
				}
				SPUtility.SetCurrentThreadLockerId(currentThreadLockerId);
				HttpContext.Current = current;
			}
		}
	}

	internal static IDisposable Impersonate(IClaimsIdentity userIdentity, SPAppPrincipalToken appPrincipalToken)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		IDisposable disposable = new SPImpersonationContext();
		try
		{
			ClaimsPrincipal currentPrincipal = null;
			if (userIdentity != null)
			{
				currentPrincipal = new ClaimsPrincipal((IEnumerable<IClaimsIdentity>)(object)new IClaimsIdentity[1] { userIdentity });
			}
			Thread.CurrentPrincipal = (IPrincipal)currentPrincipal;
			ApplicationPrincipal = null;
			SetCurrentAppPrincipalToken(appPrincipalToken);
			s_UserToken = null;
			return disposable;
		}
		catch
		{
			disposable.Dispose();
			throw;
		}
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	private static void InitProcessInfo()
	{
		if (m_bProcessInfoLoaded)
		{
			return;
		}
		lock (m_Lock)
		{
			if (m_bProcessInfoLoaded)
			{
				return;
			}
			Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
			{
				Process currentProcess = Process.GetCurrentProcess();
				m_strProcessName = currentProcess.ProcessName;
				m_ProcessId = currentProcess.Id;
				s_ProcessStartTimeUTC = currentProcess.StartTime.ToUniversalTime();
				s_ProcessApplicationPool = (IsProcessWebServer(currentProcess.ProcessName) ? GetCurrentProcessApplicationPool() : null);
				m_bProcessInfoLoaded = true;
				using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
				s_ProcessIdentityLoggingInfo = new IdentityLoggingInfo(windowsIdentity.Name, windowsIdentity.User.Value);
			});
		}
	}

	internal static bool IsSystemAccountName(string login)
	{
		return string.Equals("SHAREPOINT\\system", login, StringComparison.OrdinalIgnoreCase);
	}

	internal static bool CurrentProcessIsSharepointSystemProcess()
	{
		string processName = ProcessName;
		if (!CurrentProcessIsWebServer() && !CurrentProcessIsTimerService() && !SPUtility.StsCompareStrings(processName, "SPUCHostService") && !SPUtility.StsCompareStrings(processName, "SPUCWorkerProcess"))
		{
			return SPUtility.StsCompareStrings(processName, "SPUCWorkerProcessProxy");
		}
		return true;
	}

	private static bool CurrentProcessIsSearchHostController()
	{
		string processName = ProcessName;
		return string.Equals(processName, "NODERUNNER", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsProcessWebServer(string processName)
	{
		return string.Equals(processName, "W3WP", StringComparison.OrdinalIgnoreCase);
	}

	internal static bool CurrentProcessIsWebServer()
	{
		return IsProcessWebServer(ProcessName);
	}

	internal static bool CurrentProcessIsTimerService()
	{
		string processName = ProcessName;
		return string.Equals(processName, "OWSTIMER", StringComparison.OrdinalIgnoreCase);
	}

	internal static bool CurrentProcessIsRemotePowershell()
	{
		string processName = ProcessName;
		return string.Equals(processName, "WSMPROVHOST", StringComparison.OrdinalIgnoreCase);
	}

	internal static void SetBypassUseRemoteApis(HttpContext context)
	{
		if (context != null)
		{
			context.Items["_spBypassUseRemoteApis"] = true;
		}
	}

	internal static bool GetBypassUseRemoteApis(HttpContext context)
	{
		if (context != null && context.Items["_spBypassUseRemoteApis"] != null)
		{
			return true;
		}
		return false;
	}

	private static void InitEnvironmentUserName()
	{
		if (s_EnvironmentInfoLoaded)
		{
			return;
		}
		lock (m_Lock)
		{
			if (!s_EnvironmentInfoLoaded)
			{
				s_EnvironmentUserName = Environment.UserDomainName + "\\" + Environment.UserName;
				s_EnvironmentInfoLoaded = true;
			}
		}
	}

	private static string GetCurrentProcessApplicationPool()
	{
		try
		{
			int num = Environment.CommandLine.IndexOf("-ap ", StringComparison.OrdinalIgnoreCase) + 5;
			return Environment.CommandLine.Substring(num, Environment.CommandLine.IndexOf('"', num) - num);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19670621u, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.High, "Unable to parse Application Pool from command line: {0}, with exception: {1}", Environment.CommandLine, ex.ToString());
			return null;
		}
	}

	private static string GetCurrentProcessSequenceIdentifier()
	{
		return ProcessName + ((!string.IsNullOrEmpty(ProcessApplicationPool)) ? ("_" + ProcessApplicationPool) : string.Empty) + "_" + AppDomain.CurrentDomain.Id;
	}

	internal static string GetCurrentThreadUserLoginFallbackToEnvironment()
	{
		string text = SPUtility.GetCurrentThreadUserLogin();
		if (text == null)
		{
			text = EnvironmentUserName;
		}
		return text;
	}

	internal static IdentityLoggingInfo GetCurrentIdentityLoggingInfo(bool useAnonymousLoggingInfo = true)
	{
		if (!CurrentProcessIsWebServer() && !CurrentProcessIsSearchHostController())
		{
			return ProcessIdentityLoggingInfo;
		}
		IdentityLoggingInfo identityLoggingInfo = SPUtility.GetCurrentThreadUserLoggingInfo();
		if (identityLoggingInfo == null && useAnonymousLoggingInfo)
		{
			identityLoggingInfo = IdentityLoggingInfo.AnonymousLoggingInfo;
		}
		return identityLoggingInfo;
	}

	internal static bool CanOperateOnItem(SPWeb web, byte[] oAcl, SPListPropertyFlags listFlags, SPFileLevel level, SPReadSecurity readSecurity, SPWriteSecurity writeSecurity, int? deletedByID, int? authorID, int? editorID, bool? isRestricted, long? accessControlFlags, SPBasePermissions permsAdditional = SPBasePermissions.EmptyMask)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.CurrentUser == null)
		{
			ULS.SendTraceTag(19498209u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Current web user is null");
			return false;
		}
		if (deletedByID.HasValue && web.CurrentUser.ID == deletedByID)
		{
			return true;
		}
		if (oAcl == null)
		{
			return false;
		}
		if (readSecurity != SPReadSecurity.AllItems && readSecurity != SPReadSecurity.MyItems && readSecurity != SPReadSecurity.NoItems)
		{
			return false;
		}
		if (writeSecurity != SPWriteSecurity.AllItems && writeSecurity != SPWriteSecurity.MyItems && writeSecurity != SPWriteSecurity.NoItems)
		{
			return false;
		}
		SPBasePermissions sPBasePermissions = SPBasePermissions.DeleteListItems | SPBasePermissions.OpenItems | permsAdditional;
		switch (level)
		{
		case SPFileLevel.Draft:
			if ((listFlags & SPListPropertyFlags.AuthorVisibility) == listFlags)
			{
				sPBasePermissions |= SPBasePermissions.EditListItems;
			}
			else if ((listFlags & SPListPropertyFlags.ApproverVisibility) == listFlags)
			{
				sPBasePermissions |= SPBasePermissions.ApproveItems;
			}
			break;
		case SPFileLevel.Checkout:
			sPBasePermissions |= SPBasePermissions.ViewVersions;
			break;
		}
		if (isRestricted.HasValue && isRestricted == true)
		{
			if (!authorID.HasValue && !editorID.HasValue)
			{
				return false;
			}
			if (authorID.HasValue && editorID.HasValue)
			{
				if (web.CurrentUser.ID != authorID && web.CurrentUser.ID != editorID)
				{
					return false;
				}
			}
			else if (!authorID.HasValue && editorID.HasValue)
			{
				if (web.CurrentUser.ID != editorID)
				{
					return false;
				}
			}
			else if (web.CurrentUser.ID != authorID)
			{
				return false;
			}
		}
		if (accessControlFlags.HasValue && accessControlFlags.Value != 0)
		{
			ULS.SendTraceTag(22832266u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Access-control policy flags were unexpected and will be ignored.");
		}
		if ((listFlags & SPListPropertyFlags.PrivateList) == listFlags || (listFlags & SPListPropertyFlags.IsCatalog) == listFlags)
		{
			sPBasePermissions |= SPBasePermissions.ManageLists | SPBasePermissions.AddAndCustomizePages;
		}
		if (readSecurity == SPReadSecurity.MyItems || writeSecurity == SPWriteSecurity.MyItems)
		{
			sPBasePermissions |= SPBasePermissions.CancelCheckout | SPBasePermissions.ManageLists;
		}
		if (readSecurity == SPReadSecurity.NoItems || writeSecurity == SPWriteSecurity.NoItems)
		{
			return false;
		}
		SPBasePermissions effectiveRightsForAcl = web.Site.GetEffectiveRightsForAcl(new SPReusableAcl(0uL, oAcl), web);
		return (effectiveRightsForAcl & sPBasePermissions) == sPBasePermissions;
	}

	internal static bool CanOperateOnApp(SPWeb web, SPRecycleBinItemType type, int? deletedByID)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (type != SPRecycleBinItemType.App)
		{
			return false;
		}
		if (deletedByID.HasValue)
		{
			if (web.CurrentUser.ID == deletedByID)
			{
				return true;
			}
			ULS.SendTraceTag(22913307u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CanOperateOnApp CurrentUser != DeletedByUser");
			return false;
		}
		return false;
	}

	internal static bool CanOperateOnRecycleBinObject(SPWeb web, byte[] oAcl, SPRecycleBinItemType? type, SPListPropertyFlags? listFlags, SPFileLevel? level, SPReadSecurity? readSecurity, SPWriteSecurity? writeSecurity, int? deletedByID, int? authorID, int? editorID, bool? isRestricted, long? accessControlFlags, SPBasePermissions permsAdditional = SPBasePermissions.EmptyMask)
	{
		if (!listFlags.HasValue || !readSecurity.HasValue || !writeSecurity.HasValue || !type.HasValue || !level.HasValue)
		{
			return false;
		}
		if (!CanOperateOnApp(web, type.Value, deletedByID))
		{
			return CanOperateOnItem(web, oAcl, listFlags.Value, level.Value, readSecurity.Value, writeSecurity.Value, deletedByID, authorID, editorID, isRestricted, accessControlFlags, SPBasePermissions.EmptyMask);
		}
		return true;
	}

	internal static void GetCurrentAppPrincipal(out string name, out bool isHostHeaderAppPrincipal)
	{
		if (CurrentAppPrincipalToken == null)
		{
			name = null;
			isHostHeaderAppPrincipal = false;
		}
		else
		{
			name = CurrentAppPrincipalToken.Name;
			isHostHeaderAppPrincipal = CurrentAppPrincipalToken.IsHostHeaderAppPrincipal;
		}
	}

	internal static void SetCurrentAppPrincipalToken(SPAppPrincipalToken token)
	{
		SPThreadContext.Set("_SPAppPrincipalToken", token);
	}

	internal static IClaimsIdentity GetIncomingAppIdentity()
	{
		object obj = SPThreadContext.Get("_SPAppPrincipalIdentity");
		return (IClaimsIdentity)((obj is IClaimsIdentity) ? obj : null);
	}

	internal static void SetIncomingAppIdentity(IClaimsIdentity appIdentity)
	{
		SPThreadContext.Set("_SPAppPrincipalIdentity", appIdentity);
	}

	internal static bool TryGetOriginatingUserData(out IdentityLoggingInfo info)
	{
		bool result = false;
		info = null;
		IIdentity originatingIdentity = OriginatingIdentity;
		if (originatingIdentity == null)
		{
			return result;
		}
		try
		{
			info = SPUtility.GetLoggingInfoFromIdentity(originatingIdentity);
			if (info == null)
			{
				ULS.SendTraceTag(17647773u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Could not extract the identity information.");
			}
			else if (string.IsNullOrEmpty(info.Name) || string.IsNullOrEmpty(info.UserKey))
			{
				ULS.SendTraceTag(17647774u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Partial success in parsing the IIdentity object. FoundName: '{0}'. FoundKey: '{1}'.", string.IsNullOrEmpty(info.Name), string.IsNullOrEmpty(info.UserKey));
			}
			else
			{
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17647775u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Failed to parse IIdentity object. Ex: '{0}'.", ex.ToString());
		}
		return result;
	}

	internal static IDisposable CreateAppPrincipalTokenScope(SPAppPrincipalToken token)
	{
		return new SPAppPrincipalTokenScope(token, suppress: false);
	}

	internal static IDisposable CreateSPAppPrincipalAdditionalPermissionsScope(string additionalAppPrincipalPerms)
	{
		return new SPAppPrincipalAdditionalPermissionsScope(additionalAppPrincipalPerms);
	}

	public static IDisposable CreateAppPrincipalSuppressionScope()
	{
		return new SPAppPrincipalSuppressionScope();
	}
}
