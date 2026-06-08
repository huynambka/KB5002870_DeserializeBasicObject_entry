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

namespace Microsoft.SharePoint
{
	// Token: 0x02001628 RID: 5672
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPSecurity
	{
		// Token: 0x0600E720 RID: 59168 RVA: 0x005AA7E0 File Offset: 0x005A89E0
		private static void InitWebConfig()
		{
			if (!SPSecurity.m_bWebConfigLoaded && HttpContext.Current != null)
			{
				lock (SPSecurity.m_Lock)
				{
					if (!SPSecurity.m_bWebConfigLoaded)
					{
						Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
						{
							try
							{
								AuthenticationSection authenticationSection = (AuthenticationSection)WebConfigurationManager.GetSection("system.web/authentication", "/");
								SPSecurity.m_AuthMode = authenticationSection.Mode;
								AuthorizationSection authorizationSection = (AuthorizationSection)WebConfigurationManager.GetSection("system.web/authorization");
								foreach (object obj in authorizationSection.Rules)
								{
									AuthorizationRule authorizationRule = (AuthorizationRule)obj;
									if (authorizationRule.Users.Contains("?") && authorizationRule.Action == AuthorizationRuleAction.Deny)
									{
										SPSecurity.m_AllowAnonymous = false;
										break;
									}
								}
								if (SPSecurity.m_AuthMode == AuthenticationMode.Forms && authenticationSection.Forms != null)
								{
									SPSecurity.m_FormsAuthenticationTimeout = authenticationSection.Forms.Timeout;
								}
							}
							catch (InvalidOperationException)
							{
								SPSecurity.m_AuthMode = AuthenticationMode.Windows;
							}
							SPSecurity.m_bWebConfigLoaded = true;
						});
					}
				}
			}
		}

		// Token: 0x0600E721 RID: 59169 RVA: 0x005AA850 File Offset: 0x005A8A50
		internal static void SetListInHttpContext(HttpContext context, string listGuid)
		{
			if (context != null && SPSecurity.CatchAccessDeniedException && !string.IsNullOrEmpty(listGuid))
			{
				context.Items["CatchAccessDeniedType"] = SPObjectType.List;
				context.Items["CatchAccessDeniedName"] = listGuid;
			}
		}

		// Token: 0x170046A0 RID: 18080
		// (get) Token: 0x0600E722 RID: 59170 RVA: 0x005AA88B File Offset: 0x005A8A8B
		internal static bool ImpersonatingSelf
		{
			get
			{
				return SPSecurity.s_ImpersonateSelfCount > 0;
			}
		}

		// Token: 0x170046A1 RID: 18081
		// (get) Token: 0x0600E723 RID: 59171 RVA: 0x005AA898 File Offset: 0x005A8A98
		public static AuthenticationMode AuthenticationMode
		{
			get
			{
				SPSecurity.InitWebConfig();
				AuthenticationMode authenticationMode = SPSecurity.m_AuthMode;
				if (AuthenticationMode.Windows != SPSecurity.m_AuthMode && SPSecurity.ImpersonatingSelf)
				{
					authenticationMode = AuthenticationMode.Windows;
				}
				return authenticationMode;
			}
		}

		// Token: 0x170046A2 RID: 18082
		// (get) Token: 0x0600E724 RID: 59172 RVA: 0x005AA8C2 File Offset: 0x005A8AC2
		internal static TimeSpan FormsAuthenticationTimeout
		{
			get
			{
				SPSecurity.InitWebConfig();
				return SPSecurity.m_FormsAuthenticationTimeout;
			}
		}

		// Token: 0x170046A3 RID: 18083
		// (get) Token: 0x0600E725 RID: 59173 RVA: 0x005AA8CE File Offset: 0x005A8ACE
		internal static bool UseMembershipUserKey
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170046A4 RID: 18084
		// (get) Token: 0x0600E726 RID: 59174 RVA: 0x005AA8D4 File Offset: 0x005A8AD4
		// (set) Token: 0x0600E727 RID: 59175 RVA: 0x005AA918 File Offset: 0x005A8B18
		public static bool CatchAccessDeniedException
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					return false;
				}
				string text = (string)httpContext.Items["CatchAccessDenied"];
				return string.IsNullOrEmpty(text) || text.Equals("TRUE", StringComparison.InvariantCulture);
			}
			set
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					httpContext.Items["CatchAccessDenied"] = (value ? "TRUE" : "FALSE");
				}
			}
		}

		// Token: 0x170046A5 RID: 18085
		// (get) Token: 0x0600E728 RID: 59176 RVA: 0x005AA950 File Offset: 0x005A8B50
		// (set) Token: 0x0600E729 RID: 59177 RVA: 0x005AA97B File Offset: 0x005A8B7B
		internal static bool SuppressFarmAdminCheck
		{
			get
			{
				object obj = SPThreadContext.Get(SPSecurity.SuppressFarmAdminCheckKey);
				return obj != null && obj is bool && (bool)obj;
			}
			set
			{
				SPThreadContext.Set(SPSecurity.SuppressFarmAdminCheckKey, value);
			}
		}

		// Token: 0x170046A6 RID: 18086
		// (get) Token: 0x0600E72A RID: 59178 RVA: 0x005AA98D File Offset: 0x005A8B8D
		internal static SPSecurity.SPPermissionsAdded PermissionsAdded
		{
			get
			{
				if (SPSecurity.s_pa == null)
				{
					SPSecurity.s_pa = new SPSecurity.SPPermissionsAdded();
				}
				return SPSecurity.s_pa;
			}
		}

		// Token: 0x170046A7 RID: 18087
		// (get) Token: 0x0600E72B RID: 59179 RVA: 0x005AA9A5 File Offset: 0x005A8BA5
		public static bool WebConfigAllowsAnonymous
		{
			get
			{
				SPSecurity.InitWebConfig();
				return SPSecurity.m_AllowAnonymous;
			}
		}

		// Token: 0x0600E72C RID: 59180 RVA: 0x005AA9B4 File Offset: 0x005A8BB4
		internal static string GetRolesForUser(out uint roleCount)
		{
			string text;
			SPSecurity.GetRolesForUser(out roleCount, out text);
			return text;
		}

		// Token: 0x0600E72D RID: 59181 RVA: 0x005AA9CC File Offset: 0x005A8BCC
		internal static void GetRolesForUser(out uint roleCount, out string roles)
		{
			IIdentity currentUserIdentity = SPUtilityInternal.CurrentUserIdentity;
			if (currentUserIdentity.IsAuthenticated && !(currentUserIdentity is WindowsIdentity) && Roles.Enabled)
			{
				SPSecurity.GetRolesForUser(null, currentUserIdentity.Name, out roleCount, out roles);
				return;
			}
			roleCount = 0U;
			roles = null;
		}

		// Token: 0x0600E72E RID: 59182 RVA: 0x005AAA0C File Offset: 0x005A8C0C
		internal static string GetClaimsUserEmail()
		{
			try
			{
				if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity is IClaimsIdentity)
				{
					SPIdentityContext spidentityContext = SPIdentityContext.Current;
					if (spidentityContext != null)
					{
						IEnumerable<Claim> smtpClaims = spidentityContext.GetSmtpClaims();
						Claim claim = smtpClaims.FirstOrDefault<Claim>();
						if (claim != null)
						{
							return claim.Value;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3495186U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception getting email claim. Exception: '{0}'. Stack: '{1}'.", new object[] { ex, ex.StackTrace });
			}
			return string.Empty;
		}

		// Token: 0x0600E72F RID: 59183 RVA: 0x005AAAA4 File Offset: 0x005A8CA4
		internal static Guid GetClaimsUserSubscriptionId()
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				return Guid.Empty;
			}
			ULSTraceLevel ulstraceLevel = (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SiteSubscriptionContextLogging) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose);
			SPServiceContext cachedContext = SPServiceContext.CachedContext;
			Guid guid = Guid.Empty;
			if (cachedContext != null)
			{
				ULS.SendTraceTag(18412099U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ulstraceLevel, "GetClaimsUserSubscriptionId: Got subscription id from cached context: '{0}'. Correlation id: '{1}'.", new object[]
				{
					cachedContext.SiteSubscriptionId.Id,
					cachedContext.CorrelationId
				});
				guid = cachedContext.SiteSubscriptionId.Id;
			}
			else if (HttpContext.Current != null)
			{
				ULS.SendTraceTag(18412100U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ulstraceLevel, "GetClaimsUserSubscriptionId: Did not find cached context. Getting from web.");
				SPWeb spweb = SPControl.TryGetContextWeb(HttpContext.Current);
				if (spweb != null && spweb.Site.SiteSubscription != null)
				{
					guid = spweb.Site.SiteSubscription.Id.Id;
					ULS.SendTraceTag(18412101U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ulstraceLevel, "GetClaimsUserSubscriptionId: Did not find cached context. Got it from the web: '{0}'.", new object[] { guid });
				}
			}
			return guid;
		}

		// Token: 0x0600E730 RID: 59184 RVA: 0x005AABBC File Offset: 0x005A8DBC
		internal static void GetRolesForUser(string roleManagerName, string userName, out uint roleCount, out string roles)
		{
			string text = ((roleManagerName == null) ? null : roleManagerName.ToLower(CultureInfo.InvariantCulture));
			roleCount = 0U;
			roles = null;
			try
			{
				string[] array;
				if (text == null)
				{
					array = Roles.GetRolesForUser(userName);
					text = Roles.Provider.Name.ToLower(CultureInfo.InvariantCulture);
				}
				else
				{
					array = Roles.Providers[text].GetRolesForUser(userName);
				}
				roleCount = (uint)array.Length;
				roles = SPSecurity.GetRolesString(text, array);
			}
			catch (Exception ex)
			{
				if (text == null)
				{
					ULS.SendTraceTag(2187718U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception getting roles. Exception: '{0}'. Stack: '{1}'.", new object[] { ex, ex.StackTrace });
				}
				else
				{
					if (string.Equals(text, "c", StringComparison.OrdinalIgnoreCase))
					{
						try
						{
							string[] rolesForUserBestEffort = SPClaimsAuthRoleProvider.GetRolesForUserBestEffort(userName);
							roleCount = (uint)rolesForUserBestEffort.Length;
							roles = SPSecurity.GetRolesString(text, rolesForUserBestEffort);
							goto IL_00C6;
						}
						catch
						{
							SPUserUtility.ReportMissingProvider(text, true);
							goto IL_00C6;
						}
					}
					SPUserUtility.ReportMissingProvider(text, true);
				}
				IL_00C6:;
			}
		}

		// Token: 0x0600E731 RID: 59185 RVA: 0x005AACB0 File Offset: 0x005A8EB0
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

		// Token: 0x0600E732 RID: 59186 RVA: 0x005AAD14 File Offset: 0x005A8F14
		internal static string ResolveUser(string userName, ref string displayName, ref byte[] sidBytes)
		{
			string text = string.Empty;
			if (string.IsNullOrEmpty(userName))
			{
				throw new SPException(SPResource.GetString("PolicyNamesNotGiven", new object[0]));
			}
			if (!userName.Contains(":"))
			{
				SecurityIdentifier securityIdentifier = null;
				try
				{
					securityIdentifier = (SecurityIdentifier)new NTAccount(userName).Translate(typeof(SecurityIdentifier));
					text = securityIdentifier.Translate(typeof(NTAccount)).Value;
				}
				catch (IdentityNotMappedException)
				{
					throw new SPException(SPResource.GetString("PolicyUserNotFound", new object[0]));
				}
				if (string.IsNullOrEmpty(displayName))
				{
					try
					{
						bool flag;
						displayName = SPUtility.GetFullNameFromLoginEx(text, out flag);
						if (flag)
						{
							throw new SPException(SPResource.GetString("PolicyNoDL", new object[0]));
						}
					}
					catch
					{
					}
					if (string.IsNullOrEmpty(displayName))
					{
						displayName = text;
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
				text = userName.ToLowerInvariant();
			}
			if (text.Length > 251 || displayName.Length > 255)
			{
				throw new SPException(SPResource.GetString("PolicyValuesTooLong", new object[0]));
			}
			return text;
		}

		// Token: 0x0600E733 RID: 59187 RVA: 0x005AAE60 File Offset: 0x005A9060
		internal static byte[] GetSidFromAccountName(string accountName)
		{
			SecurityIdentifier securityIdentifier;
			if (SPUtility.StsCompareStrings(accountName, "SHAREPOINT\\system"))
			{
				securityIdentifier = new SecurityIdentifier(WellKnownSidType.NullSid, null);
			}
			else
			{
				securityIdentifier = (SecurityIdentifier)new NTAccount(accountName).Translate(typeof(SecurityIdentifier));
			}
			byte[] array = new byte[securityIdentifier.BinaryLength];
			securityIdentifier.GetBinaryForm(array, 0);
			return array;
		}

		// Token: 0x0600E734 RID: 59188 RVA: 0x005AAEB4 File Offset: 0x005A90B4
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
				foreach (SPIisSettings spiisSettings in webapp.IisSettings.Values)
				{
					string membershipProviderName = spiisSettings.MembershipProviderName;
					if (membershipProviderName != null && Roles.Providers[membershipProviderName].RoleExists(login))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600E735 RID: 59189 RVA: 0x005AAF48 File Offset: 0x005A9148
		private static void CodeToRunElevatedWrapper(object state)
		{
			((SPSecurity.CodeToRunElevated)state)();
		}

		// Token: 0x170046A8 RID: 18088
		// (get) Token: 0x0600E736 RID: 59190 RVA: 0x005AAF55 File Offset: 0x005A9155
		internal static bool ProcessIdIsGlobalAdmin
		{
			get
			{
				return SPSecurity.m_bProcessIdIsGlobalAdmin != null && SPSecurity.m_bProcessIdIsGlobalAdmin.Value;
			}
		}

		// Token: 0x170046A9 RID: 18089
		// (get) Token: 0x0600E737 RID: 59191 RVA: 0x005AAF70 File Offset: 0x005A9170
		internal static bool AdministrationAllowedInCurrentProcess
		{
			get
			{
				if (SPSecurity.s_AdministrationAllowedInCurrentProcess == null)
				{
					string processName = SPSecurity.ProcessName;
					if (SPUtility.StsCompareStrings(processName, "SPUCHostService") || SPUtility.StsCompareStrings(processName, "SPUCWorkerProcess") || SPUtility.StsCompareStrings(processName, "SPUCWorkerProcessProxy"))
					{
						SPSecurity.s_AdministrationAllowedInCurrentProcess = new bool?(false);
					}
					else
					{
						SPSecurity.s_AdministrationAllowedInCurrentProcess = new bool?(true);
					}
				}
				return SPSecurity.s_AdministrationAllowedInCurrentProcess.Value;
			}
		}

		// Token: 0x0600E738 RID: 59192 RVA: 0x005AAFD8 File Offset: 0x005A91D8
		internal static void BlockNonadministrativeCallers()
		{
			if (!SPSecurity.AdministrationAllowedInCurrentProcess)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable))
				{
					ULS.SendTraceTag(6870860U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Blocked caller: {0}", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable) });
				}
				SPFarm.CheckFlag(ServerDebugFlags.DisableBlockNonadministrativeCallers);
			}
		}

		// Token: 0x170046AA RID: 18090
		// (get) Token: 0x0600E739 RID: 59193 RVA: 0x005AB050 File Offset: 0x005A9250
		internal static bool RunningInSecurityTokenServiceContext
		{
			get
			{
				if (SPSecurity.s_RunningInSecurityTokenServiceContext == null)
				{
					string iisApplicationPoolName = null;
					try
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							iisApplicationPoolName = Environment.GetEnvironmentVariable("APP_POOL_ID", EnvironmentVariableTarget.Process);
						});
						if (string.IsNullOrEmpty(iisApplicationPoolName))
						{
							ULS.SendTraceTag(6366477U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Value for application pool name is null or empty.");
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6296132U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception while initializing RunningInSecurityTokenServiceContext. Exception: '{0}'.", new object[] { ex.ToString() });
						iisApplicationPoolName = null;
					}
					if (iisApplicationPoolName != null && string.Equals(iisApplicationPoolName, "SecurityTokenServiceApplicationPool", StringComparison.OrdinalIgnoreCase))
					{
						SPSecurity.s_RunningInSecurityTokenServiceContext = new bool?(true);
					}
					else
					{
						SPSecurity.s_RunningInSecurityTokenServiceContext = new bool?(false);
					}
					ULS.SendTraceTag(6296133U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Initializing RunningInSecurityTokenServiceContext. Value: '{0}'.", new object[] { SPSecurity.s_RunningInSecurityTokenServiceContext.Value });
				}
				return SPSecurity.s_RunningInSecurityTokenServiceContext.Value;
			}
		}

		// Token: 0x0600E73A RID: 59194 RVA: 0x005AB168 File Offset: 0x005A9368
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static void RunWithElevatedPrivileges(SPSecurity.CodeToRunElevated secureCode)
		{
			SPSecurity.RunWithElevatedPrivileges(new WaitCallback(SPSecurity.CodeToRunElevatedWrapper), secureCode);
		}

		// Token: 0x0600E73B RID: 59195 RVA: 0x005AB1F8 File Offset: 0x005A93F8
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		internal static void RunWithElevatedPrivileges(WaitCallback secureCode, object param)
		{
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				bool flag = false;
				SPApplicationPrincipalIdentity applicationPrincipal = SPSecurity.ApplicationPrincipal;
				SPUserToken userToken = SPSecurity.UserToken;
				SPUserToken originatingUserToken = SPSecurity.OriginatingUserToken;
				IIdentity originatingIdentity = SPSecurity.OriginatingIdentity;
				if (secureCode == null)
				{
					throw new ArgumentNullException("secureCode");
				}
				try
				{
					SPSecurity.s_UserToken = null;
					SPSecurity.ApplicationPrincipal = null;
					SPSecurity.EnsureOriginatingUserToken();
					SPSecurity.s_ImpersonateSelfCount++;
					flag = true;
					ULS.SendTraceTag(8722394U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "RunWithElevated: {0}", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose) });
					Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
					{
						if (!SPAdvApi32.UnsafeNativeMethods.Win32ImpersonateSelf(SPAdvApi32.SECURITY_IMPERSONATION_LEVEL.SecurityImpersonation))
						{
							int lastWin32Error = Marshal.GetLastWin32Error();
							throw new Win32Exception(lastWin32Error);
						}
						if (SPSecurity.m_bProcessIdIsGlobalAdmin == null)
						{
							if (SPSecurity.CurrentProcessIsSharepointSystemProcess())
							{
								SPSecurity.m_bProcessIdIsGlobalAdmin = new bool?(false);
							}
							else if (null != SPFarm.Local)
							{
								SPSecurity.m_bProcessIdIsGlobalAdmin = new bool?(SPFarm.Local.CurrentUserIsAdministrator());
							}
						}
						secureCode(param);
					});
				}
				catch
				{
					if (flag)
					{
						SPSecurity.s_ImpersonateSelfCount--;
						flag = false;
					}
					throw;
				}
				finally
				{
					SPSecurity.s_UserToken = userToken;
					SPSecurity.s_OriginatingUserToken = originatingUserToken;
					SPSecurity.s_OriginatingIdentity = originatingIdentity;
					SPSecurity.ApplicationPrincipal = applicationPrincipal;
					if (flag)
					{
						SPSecurity.s_ImpersonateSelfCount--;
					}
				}
			}
		}

		// Token: 0x0600E73C RID: 59196 RVA: 0x005AB394 File Offset: 0x005A9594
		internal static void RunWithElevatedSite(SPSite originalSite, SPSecurity.CodeToRunWithElevatedSiteOnly secureCode)
		{
			if (originalSite.UserToken != null && originalSite.UserToken.IsSystemAccount && !originalSite.HasAppPrincipalContext)
			{
				secureCode(originalSite);
				return;
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(originalSite.ID, originalSite.Zone))
				{
					secureCode(spsite);
				}
			});
		}

		// Token: 0x0600E73D RID: 59197 RVA: 0x005AB49C File Offset: 0x005A969C
		internal static void RunWithElevatedSiteAndWeb(SPWeb originalWeb, SPSecurity.CodeToRunWithElevatedSite secureCode)
		{
			if (originalWeb.CurrentUser != null && originalWeb.CurrentUser.ID == 1073741823 && !originalWeb.Site.HasAppPrincipalContext)
			{
				secureCode(originalWeb.Site, originalWeb);
				return;
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(originalWeb.Site.ID, originalWeb.Site.Zone))
				{
					using (SPWeb spweb = spsite.OpenWeb(originalWeb.ID))
					{
						secureCode(spsite, spweb);
					}
				}
			});
		}

		// Token: 0x0600E73E RID: 59198 RVA: 0x005AB5E8 File Offset: 0x005A97E8
		internal static void RunWithSystemSiteAndWeb(SPWeb originalWeb, SPSecurity.CodeToRunWithElevatedSite secureCode)
		{
			if (originalWeb.CurrentUser != null && originalWeb.CurrentUser.ID == 1073741823 && !originalWeb.Site.HasAppPrincipalContext)
			{
				secureCode(originalWeb.Site, originalWeb);
				return;
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(originalWeb.Site.ID, originalWeb.Site.Zone, SPUserToken.SystemAccount))
				{
					using (SPWeb spweb = spsite.OpenWeb(originalWeb.ID))
					{
						if (originalWeb.Site.AllowUnsafeUpdates)
						{
							spsite.AllowUnsafeUpdates = true;
						}
						if (originalWeb.AllowUnsafeUpdates)
						{
							spweb.AllowUnsafeUpdates = true;
						}
						secureCode(spsite, spweb);
					}
				}
			});
		}

		// Token: 0x0600E73F RID: 59199 RVA: 0x005AB674 File Offset: 0x005A9874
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

		// Token: 0x0600E740 RID: 59200 RVA: 0x005AB76C File Offset: 0x005A996C
		internal static void RunWithSystemSiteAndWeb(SPItemEventProperties properties, SPSecurity.CodeToRunWithElevatedSite secureCode)
		{
			properties.OpenSite();
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(properties.SiteId, properties.Zone, SPUserToken.SystemAccount))
				{
					using (SPWeb spweb = spsite.OpenWeb(properties.RelativeWebPath.DecodedUrl))
					{
						secureCode(spsite, spweb);
					}
				}
			});
		}

		// Token: 0x0600E741 RID: 59201 RVA: 0x005AB7AA File Offset: 0x005A99AA
		[Obsolete("Use SetApplicationCredentialKey method instead.")]
		public static void SetApplicationCendentialKey(SecureString password)
		{
			SPCredentialManager.CreateApplicationCrendentialKey(password);
		}

		// Token: 0x0600E742 RID: 59202 RVA: 0x005AB7B2 File Offset: 0x005A99B2
		public static void SetApplicationCredentialKey(SecureString password)
		{
			SPCredentialManager.CreateApplicationCrendentialKey(password);
		}

		// Token: 0x0600E743 RID: 59203 RVA: 0x005AB7BC File Offset: 0x005A99BC
		private static bool IgnoreOperationThrottling(SPSecurity.SPOperationCode code, SPWeb web, SPList list)
		{
			SPWebApplication webApplication = web.Site.WebApplication;
			if (webApplication.CurrentUserIgnoreThrottle())
			{
				return true;
			}
			if (code != SPSecurity.SPOperationCode.Min)
			{
				return false;
			}
			if (list == null)
			{
				return false;
			}
			if (SPFarm.CheckFlag(ServerDebugFlags.DisableAllowLargeManageCheckedOutFiles))
			{
				return false;
			}
			uint num = webApplication.MaxItemsPerThrottledOperation;
			num = Math.Max(num, num * 30U);
			bool flag = list.ItemCount <= (int)num;
			if (flag)
			{
				ULS.SendTraceTag(8156484U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Allowing operation '{0}' on large list. Item count: {1}.", new object[] { code, list.ItemCount });
			}
			return flag;
		}

		// Token: 0x0600E744 RID: 59204 RVA: 0x005AB850 File Offset: 0x005A9A50
		internal static void ValidateSecurityOnOperation(SPSecurity.SPOperationCode code, SPSecurableObject obj)
		{
			SPList splist = null;
			bool flag = false;
			if (code < SPSecurity.SPOperationCode.Min || code >= SPSecurity.SPOperationCode.Max)
			{
				throw new ArgumentException();
			}
			SPWeb spweb = obj as SPWeb;
			if (spweb == null)
			{
				splist = obj as SPList;
				if (splist == null)
				{
					SPListItem splistItem = obj as SPListItem;
					if (splistItem == null)
					{
						if (!(obj is SPNoCheckSecurableObject))
						{
							throw new ArgumentException();
						}
					}
					else
					{
						spweb = splistItem.Web;
					}
				}
				else
				{
					spweb = splist.ParentWeb;
					flag = splist.IsThrottled;
				}
			}
			SPSecurity.SPOperationEntry spoperationEntry = SPSecurity.vrgspoe[(int)code];
			if (spoperationEntry.m_type == SPSecurity.SPOperationType.DatabaseWrite)
			{
				if (spweb == null)
				{
					throw new ArgumentException();
				}
				if (!spweb.ValidateFormDigest())
				{
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
				}
				if (SPContext.Current != null && SPContext.Current.HttpRequestContext != null && SPContext.Current.HttpRequestContext.Request != null)
				{
					HttpRequest request = SPContext.Current.HttpRequestContext.Request;
					if (!spweb.AllowUnsafeUpdates && request.RequestType.Equals("GET", StringComparison.OrdinalIgnoreCase))
					{
						SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
					}
				}
			}
			if (spoperationEntry.m_bSiteAdmin)
			{
				if (spweb == null)
				{
					throw new ArgumentException();
				}
				if (!spweb.UserIsSiteAdmin)
				{
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
				}
			}
			else
			{
				obj.CheckPermissions(spoperationEntry.m_perm);
			}
			if (spoperationEntry.m_bSlowOprations && flag)
			{
				if (spweb == null)
				{
					throw new ArgumentException();
				}
				if (!SPSecurity.IgnoreOperationThrottling(code, spweb, splist))
				{
					throw new SPQueryThrottledException();
				}
			}
		}

		// Token: 0x0600E745 RID: 59205 RVA: 0x005AB9A8 File Offset: 0x005A9BA8
		internal static SPUserCodeToken GetUserCodeToken()
		{
			SPUserCodeToken spuserCodeToken = null;
			if (SPProxyThreadEnabler.InProxyCall)
			{
				byte[] array = (byte[])SPThreadContext.Get("SPUSERCODETOKEN_KEY");
				ULS.SendTraceTag(1719154531U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "GetUserCodeTokenFromContext Key={0}, Length={1}", new object[]
				{
					SPCallContextId.Current,
					(array == null) ? 0 : array.Length
				});
				if (array != null)
				{
					spuserCodeToken = SPUserCodeToken.TryParse(array, SPUserCodeContext.Current.Salt);
					if (spuserCodeToken == null)
					{
						throw new SPException(SPResource.GetString("InvalidUserCodeToken", new object[0]));
					}
				}
				else
				{
					ULS.SendTraceTag(18720025U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "A user token was not found during a sandbox call in the proxy. Stack: {0}", new object[] { Environment.StackTrace });
				}
			}
			return spuserCodeToken;
		}

		// Token: 0x0600E746 RID: 59206 RVA: 0x005ABA5C File Offset: 0x005A9C5C
		internal static SPUserToken GetDefaultUserTokenForWorkerProcessProxy()
		{
			SPUserToken spuserToken = SPSecurity.GetDefaultUserToken();
			if (spuserToken == null)
			{
				SPUserCodeToken userCodeToken = SPSecurity.GetUserCodeToken();
				if (userCodeToken != null)
				{
					spuserToken = userCodeToken.UserToken;
				}
			}
			return spuserToken;
		}

		// Token: 0x0600E747 RID: 59207 RVA: 0x005ABA83 File Offset: 0x005A9C83
		internal static SPUserToken GetDefaultUserToken()
		{
			if (SPSecurity.s_UserToken != null)
			{
				return SPSecurity.s_UserToken;
			}
			if (SPSecurity.ApplicationPrincipal != null)
			{
				return SPSecurity.ApplicationPrincipal.DelegatedUserToken;
			}
			return null;
		}

		// Token: 0x170046AB RID: 18091
		// (get) Token: 0x0600E748 RID: 59208 RVA: 0x005ABAA5 File Offset: 0x005A9CA5
		private static SPUserToken UserToken
		{
			get
			{
				return SPSecurity.s_UserToken;
			}
		}

		// Token: 0x170046AC RID: 18092
		// (get) Token: 0x0600E749 RID: 59209 RVA: 0x005ABAAC File Offset: 0x005A9CAC
		internal static bool RunAsUserInProgress
		{
			get
			{
				return SPSecurity.s_UserToken != null;
			}
		}

		// Token: 0x170046AD RID: 18093
		// (get) Token: 0x0600E74A RID: 59210 RVA: 0x005ABAB9 File Offset: 0x005A9CB9
		internal static SPUserToken OriginatingUserToken
		{
			get
			{
				return SPSecurity.s_OriginatingUserToken;
			}
		}

		// Token: 0x170046AE RID: 18094
		// (get) Token: 0x0600E74B RID: 59211 RVA: 0x005ABAC0 File Offset: 0x005A9CC0
		internal static IIdentity OriginatingIdentity
		{
			get
			{
				return SPSecurity.s_OriginatingIdentity;
			}
		}

		// Token: 0x0600E74C RID: 59212 RVA: 0x005ABAC7 File Offset: 0x005A9CC7
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
		private static SPUserToken GetCurrentUserToken(out IIdentity identity)
		{
			identity = null;
			if (SPSecurity.ApplicationPrincipal != null)
			{
				return SPSecurity.ApplicationPrincipal.DelegatedUserToken;
			}
			return SPSecurity.GetCurrentUserTokenNoApplicationPrincipalDelegated(null, null, out identity);
		}

		// Token: 0x0600E74D RID: 59213 RVA: 0x005ABAE8 File Offset: 0x005A9CE8
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
		internal static SPUserToken GetCurrentUserTokenNoApplicationPrincipalDelegated()
		{
			IIdentity identity;
			return SPSecurity.GetCurrentUserTokenNoApplicationPrincipalDelegated(null, null, out identity);
		}

		// Token: 0x0600E74E RID: 59214 RVA: 0x005ABB14 File Offset: 0x005A9D14
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
		internal static SPUserToken GetCurrentUserTokenNoApplicationPrincipalDelegated(SPWebApplication webApp, Uri siteUrl, out IIdentity identity)
		{
			IIdentity currentUserIdentity = SPUtilityInternal.CurrentUserIdentity;
			identity = currentUserIdentity;
			bool isAuthenticated = currentUserIdentity.IsAuthenticated;
			SPUserToken spuserToken;
			if (isAuthenticated)
			{
				byte[] array = null;
				bool flag = currentUserIdentity is WindowsIdentity;
				string text = null;
				bool flag2 = false;
				string text2 = string.Empty;
				if (SPSecurity.CurrentAppPrincipalToken != null)
				{
					text = SPSecurity.CurrentAppPrincipalToken.Name;
					flag2 = SPSecurity.CurrentAppPrincipalToken.IsHostHeaderAppPrincipal;
					text2 = SPSecurity.CurrentAppPrincipalToken.AppPrincipalPerms;
				}
				if (flag && WindowsIdentity.GetCurrent(true) == null)
				{
					try
					{
						using (((WindowsIdentity)currentUserIdentity).Impersonate())
						{
							using (SPRequestAny requestAny = SPFarm.RequestAny)
							{
								array = requestAny.Request.GetTokenOfCurrentUser(flag, null, null, null, 0U, text, flag2, text2);
							}
						}
						goto IL_0197;
					}
					catch
					{
						throw;
					}
				}
				IClaimsIdentity claimsIdentity;
				if (webApp != null && siteUrl != null && (claimsIdentity = currentUserIdentity as IClaimsIdentity) != null && !webApp.UseClaimsAuthentication)
				{
					if (claimsIdentity.Claims.Exists((Claim c) => SPClaimTypes.Equals(c.ClaimType, "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarysid")))
					{
						array = new SPUserToken(claimsIdentity, siteUrl).BinaryToken;
						array = SPUserToken.AttachAppPrincipalToken(array, SPSecurity.CurrentAppPrincipalToken, SPSecurity.CurrentAppPrincipalTokenSuppressed);
						goto IL_0197;
					}
				}
				string text3 = null;
				string text4 = null;
				uint num = 0U;
				string text5 = null;
				if (!flag)
				{
					text3 = currentUserIdentity.Name.ToLowerInvariant();
					text5 = SPSecurity.GetRolesForUser(out num);
					if (SPSecurity.UseMembershipUserKey)
					{
						text4 = SPUtility.GetFullUserKeyFromIdentity(currentUserIdentity);
					}
				}
				using (SPRequestAny requestAny2 = SPFarm.RequestAny)
				{
					array = requestAny2.Request.GetTokenOfCurrentUser(flag, text3, text4, text5, num, text, flag2, text2);
				}
				IL_0197:
				spuserToken = new SPUserToken(array);
			}
			else
			{
				spuserToken = new SPUserToken(null);
			}
			return spuserToken;
		}

		// Token: 0x0600E74F RID: 59215 RVA: 0x005ABD00 File Offset: 0x005A9F00
		private static void EnsureOriginatingUserToken()
		{
			if (SPSecurity.s_OriginatingUserToken == null)
			{
				if (SPSecurity.ImpersonatingSelf || SPSecurity.UserToken != null)
				{
					throw new InvalidOperationException();
				}
				IIdentity identity;
				SPSecurity.s_OriginatingUserToken = SPSecurity.GetCurrentUserToken(out identity);
				SPSecurity.s_OriginatingIdentity = identity;
			}
		}

		// Token: 0x0600E750 RID: 59216 RVA: 0x005ABD3C File Offset: 0x005A9F3C
		private static IIdentity GetOriginatingAuthenticatedIdentity()
		{
			IIdentity identity = SPSecurity.OriginatingIdentity;
			if (identity == null)
			{
				identity = SPUtilityInternal.CurrentUserIdentity;
			}
			if (identity == null || !identity.IsAuthenticated)
			{
				ULS.SendTraceTag(23081300U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GetAuthenticatedOriginatingIdentity: originalIdentity is {0}", new object[] { (identity == null) ? "null." : "is not authenticated." });
				return null;
			}
			return identity;
		}

		// Token: 0x0600E751 RID: 59217 RVA: 0x005ABD98 File Offset: 0x005A9F98
		internal static bool IsOriginatingUser(byte[] userToken, string userName, string userKey)
		{
			if (userToken == null && userName == null && userKey == null)
			{
				ULS.SendTraceTag(23081301U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsOriginatingUser: Parameters [userToken,  userName and userKey] are all null.");
				return false;
			}
			if (SPSecurity.ApplicationPrincipal != null)
			{
				ULS.SendTraceTag(23081302U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsOriginatingUser: application principal.");
				return false;
			}
			IIdentity originatingAuthenticatedIdentity = SPSecurity.GetOriginatingAuthenticatedIdentity();
			if (originatingAuthenticatedIdentity == null)
			{
				return false;
			}
			if (userToken != null)
			{
				SPUserToken spuserToken = new SPUserToken(userToken);
				if (spuserToken.IsSystemAccount || spuserToken.IsAppAccount)
				{
					ULS.SendTraceTag(23081303U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsOriginatingUser: userToken = '{0}'.", new object[] { spuserToken.IsSystemAccount ? "IsSystemAccount" : "IsAppAccount" });
					return false;
				}
				return spuserToken.CompareWithIdentity(originatingAuthenticatedIdentity);
			}
			else
			{
				ULS.SendTraceTag(23081304U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsOriginatingUser: userToken is null. Checking userName / userKey against original identity.");
				SPSecurity.IdentityLoggingInfo loggingInfoFromIdentity = SPUtility.GetLoggingInfoFromIdentity(originatingAuthenticatedIdentity);
				if (loggingInfoFromIdentity != null)
				{
					return string.Compare(loggingInfoFromIdentity.Name, userName, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(loggingInfoFromIdentity.UserKey, userKey, StringComparison.OrdinalIgnoreCase) == 0;
				}
				ULS.SendTraceTag(23081305U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "IsOriginatingUser: GetLoggingInfoFromIdentity(originalIdentity) returned null.");
				return false;
			}
		}

		// Token: 0x170046AF RID: 18095
		// (get) Token: 0x0600E752 RID: 59218 RVA: 0x005ABEA2 File Offset: 0x005AA0A2
		// (set) Token: 0x0600E753 RID: 59219 RVA: 0x005ABEB8 File Offset: 0x005AA0B8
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

		// Token: 0x0600E754 RID: 59220 RVA: 0x005ABECC File Offset: 0x005AA0CC
		internal static void InitApplicationPrincipalAndUserPrincipal(HttpContext context)
		{
			SPSecurity.ClearApplicationPrincipal();
			if (SPWebService.ContentService.ExternalApplicationSettings.Enabled && context != null && context.User.Identity.IsAuthenticated && context.Request.Headers["X-RequestToken"] != null)
			{
				SPSecurity.InitApplicationPrincipalAndUserPrincipal(context.User.Identity, context.Request.Headers["X-RequestToken"]);
			}
		}

		// Token: 0x0600E755 RID: 59221 RVA: 0x005ABF40 File Offset: 0x005AA140
		private static void InitApplicationPrincipalAndUserPrincipal(IIdentity currentIdentity, string strRequestToken)
		{
			if (currentIdentity.IsAuthenticated && !string.IsNullOrEmpty(strRequestToken))
			{
				ClientExternalApplicationRequestToken clientExternalApplicationRequestToken = ClientExternalApplicationRequestToken.TryParse(strRequestToken);
				if (clientExternalApplicationRequestToken == null || !SPExternalApplicationRequestToken.ValidateToken(currentIdentity, clientExternalApplicationRequestToken))
				{
					throw new SPException(SPResource.GetString("InvalidRequestToken", new object[0]));
				}
				byte[] array = null;
				SPApplicationPrincipalInfoFromUserInfoTable spapplicationPrincipalInfoFromUserInfoTable = new SPApplicationPrincipalInfoFromUserInfoTable();
				spapplicationPrincipalInfoFromUserInfoTable.Id = -1;
				spapplicationPrincipalInfoFromUserInfoTable.IsActive = false;
				spapplicationPrincipalInfoFromUserInfoTable.Title = string.Empty;
				spapplicationPrincipalInfoFromUserInfoTable.Email = string.Empty;
				spapplicationPrincipalInfoFromUserInfoTable.STSToken = null;
				spapplicationPrincipalInfoFromUserInfoTable.Flags = 0;
				SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(clientExternalApplicationRequestToken.SiteId, SPFarm.Local);
				SPContentDatabase spcontentDatabase = SPWebService.ContentService.WebApplications[spsiteLookupInfo.ApplicationId].ContentDatabases[spsiteLookupInfo.DatabaseId];
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetApplicationPrincipalAndUserToken(new Guid?(clientExternalApplicationRequestToken.SiteId), clientExternalApplicationRequestToken.ApplicationPrincipalLogOnName, (clientExternalApplicationRequestToken.UserId > 0) ? new int?(clientExternalApplicationRequestToken.UserId) : null))
				{
					using (SqlDataReader sqlDataReader = spcontentDatabase.SqlSession.ExecuteReader(spsqlCommand))
					{
						if (!sqlDataReader.Read())
						{
							throw new SPException(SPResource.GetString("ApplicationPrincipalDoesNotExist", new object[0]), -2130575150);
						}
						int num = 0;
						spapplicationPrincipalInfoFromUserInfoTable.Id = sqlDataReader.GetInt32(num++);
						spapplicationPrincipalInfoFromUserInfoTable.IsActive = sqlDataReader.GetBoolean(num++);
						spapplicationPrincipalInfoFromUserInfoTable.Title = sqlDataReader.GetString(num++);
						spapplicationPrincipalInfoFromUserInfoTable.Email = sqlDataReader.GetString(num++);
						spapplicationPrincipalInfoFromUserInfoTable.STSToken = sqlDataReader.GetValue(num++) as byte[];
						spapplicationPrincipalInfoFromUserInfoTable.Flags = sqlDataReader.GetInt32(num++);
						if ((spapplicationPrincipalInfoFromUserInfoTable.Flags & 1) == 0)
						{
							throw new SPException(SPResource.GetString("ApplicationPrincipalDoesNotExist", new object[0]), -2130575150);
						}
						if (clientExternalApplicationRequestToken.UserId > 0)
						{
							if (!sqlDataReader.NextResult())
							{
								throw new SPException(SPResource.GetString("InvalidRequestToken", new object[0]));
							}
							if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(0))
							{
								array = (byte[])sqlDataReader.GetValue(0);
							}
							if (array == null)
							{
								throw new SPException(SPResource.GetString("InvalidRequestToken", new object[0]));
							}
						}
					}
				}
				SPUserToken spuserToken = new SPUserToken(array);
				SPUserToken currentUserTokenNoApplicationPrincipalDelegated = SPSecurity.GetCurrentUserTokenNoApplicationPrincipalDelegated();
				bool flag = SPControl.FreeContextObjects(HttpContext.Current);
				if (flag)
				{
					ULS.SendTraceTag(963080558U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "There are existing context object.");
				}
				SPSecurity.ApplicationPrincipal = new SPApplicationPrincipalIdentity(currentIdentity, currentUserTokenNoApplicationPrincipalDelegated, spuserToken, spapplicationPrincipalInfoFromUserInfoTable, clientExternalApplicationRequestToken);
			}
		}

		// Token: 0x0600E756 RID: 59222 RVA: 0x005AC210 File Offset: 0x005AA410
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		internal static void ClearApplicationPrincipal(bool freeContextSite)
		{
			if (SPSecurity.ApplicationPrincipal == null)
			{
				return;
			}
			SPSecurity.ApplicationPrincipal = null;
			if (freeContextSite)
			{
				SPControl.FreeContextObjects(HttpContext.Current);
			}
		}

		// Token: 0x0600E757 RID: 59223 RVA: 0x005AC22E File Offset: 0x005AA42E
		internal static void ClearApplicationPrincipal()
		{
			SPSecurity.ClearApplicationPrincipal(true);
		}

		// Token: 0x0600E758 RID: 59224 RVA: 0x005AC236 File Offset: 0x005AA436
		internal static void ValidateApplicationPrincipalAgainstContextSite(SPSite site)
		{
			if (SPSecurity.ApplicationPrincipal == null)
			{
				return;
			}
			if (SPSecurity.ApplicationPrincipal.RequestToken.SiteId != site.ID)
			{
				throw new SPException(SPResource.GetString("InvalidRequestToken", new object[0]));
			}
		}

		// Token: 0x0600E759 RID: 59225 RVA: 0x005AC272 File Offset: 0x005AA472
		internal static void RunAsUser(SPUserToken userToken, SPSecurity.CodeToRunElevated code)
		{
			SPSecurity.RunAsUser(userToken, true, new WaitCallback(SPSecurity.CodeToRunElevatedWrapper), code);
		}

		// Token: 0x0600E75A RID: 59226 RVA: 0x005AC288 File Offset: 0x005AA488
		internal static void RunAsUser(SPUserToken userToken, SPSecurity.CodeToRunElevated code, bool bSetMonitoredScope)
		{
			SPSecurity.RunAsUser(userToken, true, bSetMonitoredScope, new WaitCallback(SPSecurity.CodeToRunElevatedWrapper), code);
		}

		// Token: 0x0600E75B RID: 59227 RVA: 0x005AC29F File Offset: 0x005AA49F
		internal static void RunAsUser(SPUserToken userToken, bool bResetContext, SPSecurity.CodeToRunElevated code)
		{
			SPSecurity.RunAsUser(userToken, bResetContext, new WaitCallback(SPSecurity.CodeToRunElevatedWrapper), code);
		}

		// Token: 0x0600E75C RID: 59228 RVA: 0x005AC2B5 File Offset: 0x005AA4B5
		internal static void RunAsUser(SPUserToken userToken, bool bResetContext, WaitCallback code, object param)
		{
			SPSecurity.RunAsUser(userToken, bResetContext, false, code, param);
		}

		// Token: 0x0600E75D RID: 59229 RVA: 0x005AC2C4 File Offset: 0x005AA4C4
		[SecurityPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static void RunAsUser(SPUserToken userToken, bool bResetContext, bool bSetMonitoredScope, WaitCallback code, object param)
		{
			HttpContext httpContext = HttpContext.Current;
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			IDictionary dictionary = null;
			SPRequestManager sprequestManager = null;
			SPFeatureActivationContext spfeatureActivationContext = null;
			SPMonitoredScope spmonitoredScope = null;
			Guid guid = Guid.Empty;
			if (bResetContext && httpContext != null)
			{
				SPWeb spweb = (SPWeb)httpContext.Items["HttpHandlerSPWeb"];
				SPRequestManager instance = SPRequestManager.Instance;
				SPFeatureActivationContext spfeatureActivationContext2 = SPFeatureActivationContext.Current;
				SPMonitoredScope spmonitoredScope2 = (bSetMonitoredScope ? SPMonitoredScope.Current : null);
				guid = SPUtility.GetCurrentThreadLockerId();
				HttpContext.Current = null;
				if (spweb != null)
				{
					dictionary = SPThreadContext.Items;
					dictionary["ContextSPRequestAnyWeb"] = spweb;
				}
				sprequestManager = SPThreadContext.GetWithoutCreating<SPRequestManager>();
				SPThreadContext.Set<SPRequestManager>(instance);
				spfeatureActivationContext = SPThreadContext.GetWithoutCreating<SPFeatureActivationContext>();
				SPThreadContext.Set<SPFeatureActivationContext>(spfeatureActivationContext2);
				if (bSetMonitoredScope)
				{
					spmonitoredScope = SPThreadContext.GetWithoutCreating<SPMonitoredScope>();
					SPThreadContext.Set<SPMonitoredScope>(spmonitoredScope2);
				}
				SPUtility.SetCurrentThreadLockerId(guid);
			}
			Thread.CurrentPrincipal = null;
			SPUserToken spuserToken = null;
			SPUserToken originatingUserToken = SPSecurity.OriginatingUserToken;
			IIdentity originatingIdentity = SPSecurity.OriginatingIdentity;
			try
			{
				spuserToken = SPSecurity.UserToken;
				SPSecurity.EnsureOriginatingUserToken();
				SPSecurity.s_UserToken = userToken;
				code(param);
			}
			catch
			{
				throw;
			}
			finally
			{
				SPSecurity.s_UserToken = spuserToken;
				SPSecurity.s_OriginatingUserToken = originatingUserToken;
				SPSecurity.s_OriginatingIdentity = originatingIdentity;
				Thread.CurrentPrincipal = currentPrincipal;
				if (bResetContext && httpContext != null)
				{
					if (dictionary != null)
					{
						dictionary["ContextSPRequestAnyWeb"] = null;
					}
					SPThreadContext.Set<SPRequestManager>(sprequestManager);
					SPThreadContext.Set<SPFeatureActivationContext>(spfeatureActivationContext);
					if (bSetMonitoredScope)
					{
						SPThreadContext.Set<SPMonitoredScope>(spmonitoredScope);
					}
					SPUtility.SetCurrentThreadLockerId(guid);
					HttpContext.Current = httpContext;
				}
			}
		}

		// Token: 0x0600E75E RID: 59230 RVA: 0x005AC42C File Offset: 0x005AA62C
		internal static IDisposable Impersonate(IClaimsIdentity userIdentity, SPAppPrincipalToken appPrincipalToken)
		{
			IDisposable disposable = new SPSecurity.SPImpersonationContext();
			try
			{
				ClaimsPrincipal claimsPrincipal = null;
				if (userIdentity != null)
				{
					claimsPrincipal = new ClaimsPrincipal(new IClaimsIdentity[] { userIdentity });
				}
				Thread.CurrentPrincipal = claimsPrincipal;
				SPSecurity.ApplicationPrincipal = null;
				SPSecurity.SetCurrentAppPrincipalToken(appPrincipalToken);
				SPSecurity.s_UserToken = null;
			}
			catch
			{
				disposable.Dispose();
				throw;
			}
			return disposable;
		}

		// Token: 0x0600E75F RID: 59231 RVA: 0x005AC528 File Offset: 0x005AA728
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		private static void InitProcessInfo()
		{
			if (!SPSecurity.m_bProcessInfoLoaded)
			{
				lock (SPSecurity.m_Lock)
				{
					if (!SPSecurity.m_bProcessInfoLoaded)
					{
						Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
						{
							Process currentProcess = Process.GetCurrentProcess();
							SPSecurity.m_strProcessName = currentProcess.ProcessName;
							SPSecurity.m_ProcessId = currentProcess.Id;
							SPSecurity.s_ProcessStartTimeUTC = currentProcess.StartTime.ToUniversalTime();
							SPSecurity.s_ProcessApplicationPool = (SPSecurity.IsProcessWebServer(currentProcess.ProcessName) ? SPSecurity.GetCurrentProcessApplicationPool() : null);
							SPSecurity.m_bProcessInfoLoaded = true;
							using (WindowsIdentity current = WindowsIdentity.GetCurrent())
							{
								SPSecurity.s_ProcessIdentityLoggingInfo = new SPSecurity.IdentityLoggingInfo(current.Name, current.User.Value);
							}
						});
					}
				}
			}
		}

		// Token: 0x170046B0 RID: 18096
		// (get) Token: 0x0600E760 RID: 59232 RVA: 0x005AC594 File Offset: 0x005AA794
		internal static string ProcessName
		{
			get
			{
				if (!SPSecurity.m_bProcessInfoLoaded)
				{
					SPSecurity.InitProcessInfo();
				}
				return SPSecurity.m_strProcessName;
			}
		}

		// Token: 0x170046B1 RID: 18097
		// (get) Token: 0x0600E761 RID: 59233 RVA: 0x005AC5A7 File Offset: 0x005AA7A7
		internal static int ProcessId
		{
			get
			{
				if (!SPSecurity.m_bProcessInfoLoaded)
				{
					SPSecurity.InitProcessInfo();
				}
				return SPSecurity.m_ProcessId;
			}
		}

		// Token: 0x170046B2 RID: 18098
		// (get) Token: 0x0600E762 RID: 59234 RVA: 0x005AC5BA File Offset: 0x005AA7BA
		internal static DateTime ProcessStartTimeUTC
		{
			get
			{
				if (!SPSecurity.m_bProcessInfoLoaded)
				{
					SPSecurity.InitProcessInfo();
				}
				return SPSecurity.s_ProcessStartTimeUTC;
			}
		}

		// Token: 0x170046B3 RID: 18099
		// (get) Token: 0x0600E763 RID: 59235 RVA: 0x005AC5CD File Offset: 0x005AA7CD
		internal static string ProcessApplicationPool
		{
			get
			{
				if (!SPSecurity.m_bProcessInfoLoaded)
				{
					SPSecurity.InitProcessInfo();
				}
				return SPSecurity.s_ProcessApplicationPool;
			}
		}

		// Token: 0x170046B4 RID: 18100
		// (get) Token: 0x0600E764 RID: 59236 RVA: 0x005AC5E0 File Offset: 0x005AA7E0
		internal static string ProcessSequenceNumberPoolIdentifier
		{
			get
			{
				if (SPSecurity.s_ProcessSequenceNumberPoolIdentifier == null)
				{
					SPSecurity.s_ProcessSequenceNumberPoolIdentifier = SPSecurity.GetCurrentProcessSequenceIdentifier();
				}
				return SPSecurity.s_ProcessSequenceNumberPoolIdentifier;
			}
		}

		// Token: 0x0600E765 RID: 59237 RVA: 0x005AC5F8 File Offset: 0x005AA7F8
		internal static bool IsSystemAccountName(string login)
		{
			return string.Equals("SHAREPOINT\\system", login, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600E766 RID: 59238 RVA: 0x005AC608 File Offset: 0x005AA808
		internal static bool CurrentProcessIsSharepointSystemProcess()
		{
			string processName = SPSecurity.ProcessName;
			return SPSecurity.CurrentProcessIsWebServer() || SPSecurity.CurrentProcessIsTimerService() || SPUtility.StsCompareStrings(processName, "SPUCHostService") || SPUtility.StsCompareStrings(processName, "SPUCWorkerProcess") || SPUtility.StsCompareStrings(processName, "SPUCWorkerProcessProxy");
		}

		// Token: 0x0600E767 RID: 59239 RVA: 0x005AC650 File Offset: 0x005AA850
		private static bool CurrentProcessIsSearchHostController()
		{
			string processName = SPSecurity.ProcessName;
			return string.Equals(processName, "NODERUNNER", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600E768 RID: 59240 RVA: 0x005AC66F File Offset: 0x005AA86F
		private static bool IsProcessWebServer(string processName)
		{
			return string.Equals(processName, "W3WP", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600E769 RID: 59241 RVA: 0x005AC67D File Offset: 0x005AA87D
		internal static bool CurrentProcessIsWebServer()
		{
			return SPSecurity.IsProcessWebServer(SPSecurity.ProcessName);
		}

		// Token: 0x0600E76A RID: 59242 RVA: 0x005AC68C File Offset: 0x005AA88C
		internal static bool CurrentProcessIsTimerService()
		{
			string processName = SPSecurity.ProcessName;
			return string.Equals(processName, "OWSTIMER", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600E76B RID: 59243 RVA: 0x005AC6AC File Offset: 0x005AA8AC
		internal static bool CurrentProcessIsRemotePowershell()
		{
			string processName = SPSecurity.ProcessName;
			return string.Equals(processName, "WSMPROVHOST", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600E76C RID: 59244 RVA: 0x005AC6CB File Offset: 0x005AA8CB
		internal static void SetBypassUseRemoteApis(HttpContext context)
		{
			if (context != null)
			{
				context.Items["_spBypassUseRemoteApis"] = true;
			}
		}

		// Token: 0x0600E76D RID: 59245 RVA: 0x005AC6E6 File Offset: 0x005AA8E6
		internal static bool GetBypassUseRemoteApis(HttpContext context)
		{
			return context != null && context.Items["_spBypassUseRemoteApis"] != null;
		}

		// Token: 0x170046B5 RID: 18101
		// (get) Token: 0x0600E76E RID: 59246 RVA: 0x005AC700 File Offset: 0x005AA900
		private static SPSecurity.IdentityLoggingInfo ProcessIdentityLoggingInfo
		{
			get
			{
				if (!SPSecurity.m_bProcessInfoLoaded)
				{
					SPSecurity.InitProcessInfo();
				}
				return SPSecurity.s_ProcessIdentityLoggingInfo;
			}
		}

		// Token: 0x0600E76F RID: 59247 RVA: 0x005AC714 File Offset: 0x005AA914
		private static void InitEnvironmentUserName()
		{
			if (!SPSecurity.s_EnvironmentInfoLoaded)
			{
				lock (SPSecurity.m_Lock)
				{
					if (!SPSecurity.s_EnvironmentInfoLoaded)
					{
						SPSecurity.s_EnvironmentUserName = Environment.UserDomainName + "\\" + Environment.UserName;
						SPSecurity.s_EnvironmentInfoLoaded = true;
					}
				}
			}
		}

		// Token: 0x0600E770 RID: 59248 RVA: 0x005AC77C File Offset: 0x005AA97C
		private static string GetCurrentProcessApplicationPool()
		{
			string text;
			try
			{
				int num = Environment.CommandLine.IndexOf("-ap ", StringComparison.OrdinalIgnoreCase) + 5;
				text = Environment.CommandLine.Substring(num, Environment.CommandLine.IndexOf('"', num) - num);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19670621U, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.High, "Unable to parse Application Pool from command line: {0}, with exception: {1}", new object[]
				{
					Environment.CommandLine,
					ex.ToString()
				});
				text = null;
			}
			return text;
		}

		// Token: 0x0600E771 RID: 59249 RVA: 0x005AC800 File Offset: 0x005AAA00
		private static string GetCurrentProcessSequenceIdentifier()
		{
			return string.Concat(new object[]
			{
				SPSecurity.ProcessName,
				(!string.IsNullOrEmpty(SPSecurity.ProcessApplicationPool)) ? ("_" + SPSecurity.ProcessApplicationPool) : string.Empty,
				"_",
				AppDomain.CurrentDomain.Id
			});
		}

		// Token: 0x170046B6 RID: 18102
		// (get) Token: 0x0600E772 RID: 59250 RVA: 0x005AC861 File Offset: 0x005AAA61
		private static string EnvironmentUserName
		{
			get
			{
				if (!SPSecurity.s_EnvironmentInfoLoaded)
				{
					SPSecurity.InitEnvironmentUserName();
				}
				return SPSecurity.s_EnvironmentUserName;
			}
		}

		// Token: 0x0600E773 RID: 59251 RVA: 0x005AC874 File Offset: 0x005AAA74
		internal static string GetCurrentThreadUserLoginFallbackToEnvironment()
		{
			string text = SPUtility.GetCurrentThreadUserLogin();
			if (text == null)
			{
				text = SPSecurity.EnvironmentUserName;
			}
			return text;
		}

		// Token: 0x0600E774 RID: 59252 RVA: 0x005AC894 File Offset: 0x005AAA94
		internal static SPSecurity.IdentityLoggingInfo GetCurrentIdentityLoggingInfo(bool useAnonymousLoggingInfo = true)
		{
			if (!SPSecurity.CurrentProcessIsWebServer() && !SPSecurity.CurrentProcessIsSearchHostController())
			{
				return SPSecurity.ProcessIdentityLoggingInfo;
			}
			SPSecurity.IdentityLoggingInfo identityLoggingInfo = SPUtility.GetCurrentThreadUserLoggingInfo();
			if (identityLoggingInfo == null && useAnonymousLoggingInfo)
			{
				identityLoggingInfo = SPSecurity.IdentityLoggingInfo.AnonymousLoggingInfo;
			}
			return identityLoggingInfo;
		}

		// Token: 0x0600E775 RID: 59253 RVA: 0x005AC8C8 File Offset: 0x005AAAC8
		internal static bool CanOperateOnItem(SPWeb web, byte[] oAcl, SPListPropertyFlags listFlags, SPFileLevel level, SPReadSecurity readSecurity, SPWriteSecurity writeSecurity, int? deletedByID, int? authorID, int? editorID, bool? isRestricted, long? accessControlFlags, SPBasePermissions permsAdditional = SPBasePermissions.EmptyMask)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (web.CurrentUser == null)
			{
				ULS.SendTraceTag(19498209U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Current web user is null");
				return false;
			}
			if (deletedByID != null && web.CurrentUser.ID == deletedByID)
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
			SPBasePermissions spbasePermissions = SPBasePermissions.DeleteListItems | SPBasePermissions.OpenItems | permsAdditional;
			if (level == SPFileLevel.Draft)
			{
				if ((listFlags & SPListPropertyFlags.AuthorVisibility) == listFlags)
				{
					spbasePermissions |= SPBasePermissions.EditListItems;
				}
				else if ((listFlags & SPListPropertyFlags.ApproverVisibility) == listFlags)
				{
					spbasePermissions |= SPBasePermissions.ApproveItems;
				}
			}
			else if (level == SPFileLevel.Checkout)
			{
				spbasePermissions |= SPBasePermissions.ViewVersions;
			}
			if (isRestricted != null && isRestricted == true)
			{
				if (authorID == null && editorID == null)
				{
					return false;
				}
				if (authorID != null && editorID != null)
				{
					if (web.CurrentUser.ID != authorID && web.CurrentUser.ID != editorID)
					{
						return false;
					}
				}
				else if (authorID == null && editorID != null)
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
			if (accessControlFlags != null && accessControlFlags.Value != 0L)
			{
				ULS.SendTraceTag(22832266U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Access-control policy flags were unexpected and will be ignored.");
			}
			if ((listFlags & SPListPropertyFlags.PrivateList) == listFlags || (listFlags & SPListPropertyFlags.IsCatalog) == listFlags)
			{
				spbasePermissions |= SPBasePermissions.ManageLists | SPBasePermissions.AddAndCustomizePages;
			}
			if (readSecurity == SPReadSecurity.MyItems || writeSecurity == SPWriteSecurity.MyItems)
			{
				spbasePermissions |= SPBasePermissions.CancelCheckout | SPBasePermissions.ManageLists;
			}
			if (readSecurity == SPReadSecurity.NoItems || writeSecurity == SPWriteSecurity.NoItems)
			{
				return false;
			}
			SPBasePermissions effectiveRightsForAcl = web.Site.GetEffectiveRightsForAcl(new SPReusableAcl(0UL, oAcl), web);
			return (effectiveRightsForAcl & spbasePermissions) == spbasePermissions;
		}

		// Token: 0x0600E776 RID: 59254 RVA: 0x005ACB30 File Offset: 0x005AAD30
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
			if (deletedByID == null)
			{
				return false;
			}
			if (web.CurrentUser.ID == deletedByID)
			{
				return true;
			}
			ULS.SendTraceTag(22913307U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CanOperateOnApp CurrentUser != DeletedByUser");
			return false;
		}

		// Token: 0x0600E777 RID: 59255 RVA: 0x005ACB9C File Offset: 0x005AAD9C
		internal static bool CanOperateOnRecycleBinObject(SPWeb web, byte[] oAcl, SPRecycleBinItemType? type, SPListPropertyFlags? listFlags, SPFileLevel? level, SPReadSecurity? readSecurity, SPWriteSecurity? writeSecurity, int? deletedByID, int? authorID, int? editorID, bool? isRestricted, long? accessControlFlags, SPBasePermissions permsAdditional = SPBasePermissions.EmptyMask)
		{
			return listFlags != null && readSecurity != null && writeSecurity != null && type != null && level != null && (SPSecurity.CanOperateOnApp(web, type.Value, deletedByID) || SPSecurity.CanOperateOnItem(web, oAcl, listFlags.Value, level.Value, readSecurity.Value, writeSecurity.Value, deletedByID, authorID, editorID, isRestricted, accessControlFlags, SPBasePermissions.EmptyMask));
		}

		// Token: 0x170046B7 RID: 18103
		// (get) Token: 0x0600E778 RID: 59256 RVA: 0x005ACC1A File Offset: 0x005AAE1A
		internal static SPAppPrincipalToken CurrentAppPrincipalToken
		{
			get
			{
				return SPThreadContext.Get("_SPAppPrincipalToken") as SPAppPrincipalToken;
			}
		}

		// Token: 0x0600E779 RID: 59257 RVA: 0x005ACC2B File Offset: 0x005AAE2B
		internal static void GetCurrentAppPrincipal(out string name, out bool isHostHeaderAppPrincipal)
		{
			if (SPSecurity.CurrentAppPrincipalToken == null)
			{
				name = null;
				isHostHeaderAppPrincipal = false;
				return;
			}
			name = SPSecurity.CurrentAppPrincipalToken.Name;
			isHostHeaderAppPrincipal = SPSecurity.CurrentAppPrincipalToken.IsHostHeaderAppPrincipal;
		}

		// Token: 0x0600E77A RID: 59258 RVA: 0x005ACC53 File Offset: 0x005AAE53
		internal static void SetCurrentAppPrincipalToken(SPAppPrincipalToken token)
		{
			SPThreadContext.Set("_SPAppPrincipalToken", token);
		}

		// Token: 0x0600E77B RID: 59259 RVA: 0x005ACC60 File Offset: 0x005AAE60
		internal static IClaimsIdentity GetIncomingAppIdentity()
		{
			return SPThreadContext.Get("_SPAppPrincipalIdentity") as IClaimsIdentity;
		}

		// Token: 0x0600E77C RID: 59260 RVA: 0x005ACC71 File Offset: 0x005AAE71
		internal static void SetIncomingAppIdentity(IClaimsIdentity appIdentity)
		{
			SPThreadContext.Set("_SPAppPrincipalIdentity", appIdentity);
		}

		// Token: 0x170046B8 RID: 18104
		// (get) Token: 0x0600E77D RID: 59261 RVA: 0x005ACC80 File Offset: 0x005AAE80
		// (set) Token: 0x0600E77E RID: 59262 RVA: 0x005ACCA3 File Offset: 0x005AAEA3
		internal static bool CurrentAppPrincipalTokenSuppressed
		{
			get
			{
				object obj = SPThreadContext.Get("_SPAppPrincipalTokenSuppressed");
				return obj != null && (bool)obj;
			}
			private set
			{
				SPThreadContext.Set("_SPAppPrincipalTokenSuppressed", value);
			}
		}

		// Token: 0x0600E77F RID: 59263 RVA: 0x005ACCB8 File Offset: 0x005AAEB8
		internal static bool TryGetOriginatingUserData(out SPSecurity.IdentityLoggingInfo info)
		{
			bool flag = false;
			info = null;
			IIdentity originatingIdentity = SPSecurity.OriginatingIdentity;
			if (originatingIdentity == null)
			{
				return flag;
			}
			try
			{
				info = SPUtility.GetLoggingInfoFromIdentity(originatingIdentity);
				if (info == null)
				{
					ULS.SendTraceTag(17647773U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Could not extract the identity information.");
				}
				else if (string.IsNullOrEmpty(info.Name) || string.IsNullOrEmpty(info.UserKey))
				{
					ULS.SendTraceTag(17647774U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Partial success in parsing the IIdentity object. FoundName: '{0}'. FoundKey: '{1}'.", new object[]
					{
						string.IsNullOrEmpty(info.Name),
						string.IsNullOrEmpty(info.UserKey)
					});
				}
				else
				{
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17647775U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Failed to parse IIdentity object. Ex: '{0}'.", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x0600E780 RID: 59264 RVA: 0x005ACDA0 File Offset: 0x005AAFA0
		internal static IDisposable CreateAppPrincipalTokenScope(SPAppPrincipalToken token)
		{
			return new SPSecurity.SPAppPrincipalTokenScope(token, false);
		}

		// Token: 0x0600E781 RID: 59265 RVA: 0x005ACDA9 File Offset: 0x005AAFA9
		internal static IDisposable CreateSPAppPrincipalAdditionalPermissionsScope(string additionalAppPrincipalPerms)
		{
			return new SPSecurity.SPAppPrincipalAdditionalPermissionsScope(additionalAppPrincipalPerms);
		}

		// Token: 0x0600E782 RID: 59266 RVA: 0x005ACDB1 File Offset: 0x005AAFB1
		public static IDisposable CreateAppPrincipalSuppressionScope()
		{
			return new SPSecurity.SPAppPrincipalSuppressionScope();
		}

		// Token: 0x04009158 RID: 37208
		internal const SPBasePermissions ApplicationPrincipalDefaultMaxRights = SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ApproveItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.CancelCheckout | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseRemoteAPIs;

		// Token: 0x04009159 RID: 37209
		private const string strCatchAccessDenied = "CatchAccessDenied";

		// Token: 0x0400915A RID: 37210
		private const string SHAREPOINT_SYSTEM_LOGIN = "SHAREPOINT\\system";

		// Token: 0x0400915B RID: 37211
		private const string SPAppPrincipalTokenThreadContextKey = "_SPAppPrincipalToken";

		// Token: 0x0400915C RID: 37212
		private const string SPAppPrincipalTokenSuppressedThreadContextKey = "_SPAppPrincipalTokenSuppressed";

		// Token: 0x0400915D RID: 37213
		private const string SPAppPrincipalIdentityContextKey = "_SPAppPrincipalIdentity";

		// Token: 0x0400915E RID: 37214
		private static bool m_bWebConfigLoaded;

		// Token: 0x0400915F RID: 37215
		private static AuthenticationMode m_AuthMode = AuthenticationMode.Windows;

		// Token: 0x04009160 RID: 37216
		private static TimeSpan m_FormsAuthenticationTimeout;

		// Token: 0x04009161 RID: 37217
		private static bool m_AllowAnonymous = true;

		// Token: 0x04009162 RID: 37218
		private static object m_Lock = new object();

		// Token: 0x04009163 RID: 37219
		internal static string CookieWssKeepSessionAuthenticated = "WSS_KeepSessionAuthenticated";

		// Token: 0x04009164 RID: 37220
		internal static string CookieWssKeepAuthenticated = "MSOWebPartPage_AnonymousAccessCookie";

		// Token: 0x04009165 RID: 37221
		internal static int CookieExpirationMinutes = 30;

		// Token: 0x04009166 RID: 37222
		[ThreadStatic]
		private static int s_ImpersonateSelfCount;

		// Token: 0x04009167 RID: 37223
		internal static string SuppressFarmAdminCheckKey = "SPSecurity.SuppressFarmAdminCheckInScope";

		// Token: 0x04009168 RID: 37224
		[ThreadStatic]
		private static SPSecurity.SPPermissionsAdded s_pa;

		// Token: 0x04009169 RID: 37225
		private static bool? m_bProcessIdIsGlobalAdmin = null;

		// Token: 0x0400916A RID: 37226
		internal static bool? s_AdministrationAllowedInCurrentProcess = null;

		// Token: 0x0400916B RID: 37227
		private static bool? s_RunningInSecurityTokenServiceContext = null;

		// Token: 0x0400916C RID: 37228
		private static SPSecurity.SPOperationEntry[] vrgspoe = new SPSecurity.SPOperationEntry[]
		{
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.Min, SPSecurity.SPOperationType.DatabaseRead, false, true, SPBasePermissions.CancelCheckout),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.TakeOverCheckedOutFiles, SPSecurity.SPOperationType.DatabaseWrite, false, false, SPBasePermissions.CancelCheckout),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.SetWebNavigationUseShared, SPSecurity.SPOperationType.DatabaseWrite, false, false, SPBasePermissions.ManageLists),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.GetWebExtendedProperties, SPSecurity.SPOperationType.DatabaseRead, false, false, SPBasePermissions.Open),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.ManageFeature, SPSecurity.SPOperationType.DatabaseWrite, false, false, SPBasePermissions.ManageWeb),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.AccessFeatureListAndProps, SPSecurity.SPOperationType.DatabaseRead, false, false, SPBasePermissions.EmptyMask),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.ManageWebFeature, SPSecurity.SPOperationType.DatabaseWrite, false, false, SPBasePermissions.ManageWeb),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.ManageSiteUserCustomAction, SPSecurity.SPOperationType.DatabaseWrite, false, false, SPBasePermissions.ManageWeb),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.ManageWebUserCustomAction, SPSecurity.SPOperationType.DatabaseWrite, false, false, SPBasePermissions.ManageWeb),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.ManageListUserCustomAction, SPSecurity.SPOperationType.DatabaseWrite, false, false, SPBasePermissions.ManageLists),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.ReadUserCustomActions, SPSecurity.SPOperationType.DatabaseRead, false, false, SPBasePermissions.EmptyMask),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.UpdateWebUserResources, SPSecurity.SPOperationType.DatabaseWrite, false, false, SPBasePermissions.ManageWeb),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.UpdateListUserResources, SPSecurity.SPOperationType.DatabaseWrite, false, false, SPBasePermissions.ManageLists),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.OpenObject, SPSecurity.SPOperationType.DatabaseRead, false, false, SPBasePermissions.Open),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.ExportWebUserResources, SPSecurity.SPOperationType.DatabaseRead, false, false, SPBasePermissions.ManageWeb),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, SPSecurity.SPOperationType.DatabaseRead, false, false, SPBasePermissions.EmptyMask),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, SPSecurity.SPOperationType.DatabaseRead, false, false, SPBasePermissions.Open),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.UpgradeSite, SPSecurity.SPOperationType.DatabaseWrite, true, false, SPBasePermissions.ManageWeb),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.GetUserRegionalSettings, SPSecurity.SPOperationType.DatabaseRead, false, false, SPBasePermissions.BrowseUserInfo),
			new SPSecurity.SPOperationEntry(SPSecurity.SPOperationCode.UpdateSiteProperties, SPSecurity.SPOperationType.DatabaseWrite, true, false, SPBasePermissions.ManageWeb)
		};

		// Token: 0x0400916D RID: 37229
		[ThreadStatic]
		private static SPUserToken s_UserToken;

		// Token: 0x0400916E RID: 37230
		[ThreadStatic]
		private static SPUserToken s_OriginatingUserToken;

		// Token: 0x0400916F RID: 37231
		[ThreadStatic]
		private static IIdentity s_OriginatingIdentity;

		// Token: 0x04009170 RID: 37232
		private static bool m_bProcessInfoLoaded;

		// Token: 0x04009171 RID: 37233
		private static string m_strProcessName;

		// Token: 0x04009172 RID: 37234
		private static int m_ProcessId;

		// Token: 0x04009173 RID: 37235
		private static DateTime s_ProcessStartTimeUTC;

		// Token: 0x04009174 RID: 37236
		private static string s_ProcessApplicationPool;

		// Token: 0x04009175 RID: 37237
		private static string s_ProcessSequenceNumberPoolIdentifier;

		// Token: 0x04009176 RID: 37238
		private static SPSecurity.IdentityLoggingInfo s_ProcessIdentityLoggingInfo;

		// Token: 0x04009177 RID: 37239
		private static bool s_EnvironmentInfoLoaded;

		// Token: 0x04009178 RID: 37240
		private static string s_EnvironmentUserName;

		// Token: 0x02001629 RID: 5673
		public class SuppressAccessDeniedRedirectInScope : IDisposable
		{
			// Token: 0x0600E787 RID: 59271 RVA: 0x005AD055 File Offset: 0x005AB255
			public SuppressAccessDeniedRedirectInScope()
			{
				this.originalCatchAccessDeniedSetting = SPSecurity.CatchAccessDeniedException;
				SPSecurity.CatchAccessDeniedException = false;
			}

			// Token: 0x0600E788 RID: 59272 RVA: 0x005AD06E File Offset: 0x005AB26E
			public void Dispose()
			{
				if (this.disposed)
				{
					return;
				}
				this.disposed = true;
				SPSecurity.CatchAccessDeniedException = this.originalCatchAccessDeniedSetting;
				GC.SuppressFinalize(this);
			}

			// Token: 0x0400917C RID: 37244
			private bool originalCatchAccessDeniedSetting;

			// Token: 0x0400917D RID: 37245
			private bool disposed;
		}

		// Token: 0x0200162A RID: 5674
		internal class SuppressFarmAdminCheckInScope : IDisposable
		{
			// Token: 0x0600E789 RID: 59273 RVA: 0x005AD091 File Offset: 0x005AB291
			public SuppressFarmAdminCheckInScope()
			{
				this.previousValue = SPSecurity.SuppressFarmAdminCheck;
				SPSecurity.SuppressFarmAdminCheck = true;
			}

			// Token: 0x0600E78A RID: 59274 RVA: 0x005AD0AA File Offset: 0x005AB2AA
			public void Dispose()
			{
				if (this.disposed)
				{
					return;
				}
				SPSecurity.SuppressFarmAdminCheck = this.previousValue;
				this.disposed = true;
				GC.SuppressFinalize(this);
			}

			// Token: 0x0400917E RID: 37246
			private bool previousValue;

			// Token: 0x0400917F RID: 37247
			private bool disposed;
		}

		// Token: 0x0200162B RID: 5675
		internal class SPPermissionsAdded
		{
			// Token: 0x170046B9 RID: 18105
			// (get) Token: 0x0600E78B RID: 59275 RVA: 0x005AD0CD File Offset: 0x005AB2CD
			// (set) Token: 0x0600E78C RID: 59276 RVA: 0x005AD0D5 File Offset: 0x005AB2D5
			internal SPBasePermissions Permissions { get; set; }
		}

		// Token: 0x0200162C RID: 5676
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public sealed class GrantAdditionalPermissionsInScope : IDisposable
		{
			// Token: 0x0600E78E RID: 59278 RVA: 0x005AD0E8 File Offset: 0x005AB2E8
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			public GrantAdditionalPermissionsInScope(SPBasePermissions permsAdded)
			{
				ULS.SendTraceTag(18405511U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GrantAdditionalPermissionsInScope() created. PermsAdded: {0}", new object[] { permsAdded.ToString() });
				this.m_paSav = SPSecurity.PermissionsAdded;
				this.m_permsAddedSav = this.m_paSav.Permissions;
				this.m_paSav.Permissions = permsAdded;
			}

			// Token: 0x0600E78F RID: 59279 RVA: 0x005AD150 File Offset: 0x005AB350
			public void Dispose()
			{
				if (this.m_bDisposed)
				{
					return;
				}
				this.m_bDisposed = true;
				ULS.SendTraceTag(18405512U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GrantAdditionalPermissionsInScope() disposed. PermsAdded: {0}", new object[] { this.m_paSav.Permissions.ToString() });
				this.m_paSav.Permissions = this.m_permsAddedSav;
				GC.SuppressFinalize(this);
			}

			// Token: 0x0600E790 RID: 59280 RVA: 0x005AD1BC File Offset: 0x005AB3BC
			internal static void EnsureScopesClearedAtRequestEnd()
			{
				if (SPSecurity.s_pa != null && SPSecurity.s_pa.Permissions != SPBasePermissions.EmptyMask)
				{
					ULS.SendTraceTag(18453472U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GrantAdditionalPermissionsInScope() scope leaked. This should not be happening. PermsAdded: {0}", new object[] { SPSecurity.s_pa.Permissions.ToString() });
					SPSecurity.s_pa.Permissions = SPBasePermissions.EmptyMask;
				}
			}

			// Token: 0x04009181 RID: 37249
			private SPBasePermissions m_permsAddedSav;

			// Token: 0x04009182 RID: 37250
			private SPSecurity.SPPermissionsAdded m_paSav;

			// Token: 0x04009183 RID: 37251
			private bool m_bDisposed;
		}

		// Token: 0x0200162D RID: 5677
		// (Invoke) Token: 0x0600E792 RID: 59282
		public delegate void CodeToRunElevated();

		// Token: 0x0200162E RID: 5678
		// (Invoke) Token: 0x0600E796 RID: 59286
		internal delegate void CodeToRunWithElevatedSiteOnly(SPSite elevatedSite);

		// Token: 0x0200162F RID: 5679
		// (Invoke) Token: 0x0600E79A RID: 59290
		internal delegate void CodeToRunWithElevatedSite(SPSite elevatedSite, SPWeb elevatedWeb);

		// Token: 0x02001630 RID: 5680
		private struct SPOperationEntry
		{
			// Token: 0x0600E79D RID: 59293 RVA: 0x005AD21F File Offset: 0x005AB41F
			public SPOperationEntry(SPSecurity.SPOperationCode code, SPSecurity.SPOperationType type, bool bSiteAdmin, bool bSlowOprations, SPBasePermissions perm)
			{
				this.m_code = code;
				this.m_type = type;
				this.m_bSiteAdmin = bSiteAdmin;
				this.m_perm = perm;
				this.m_bSlowOprations = bSlowOprations;
			}

			// Token: 0x04009184 RID: 37252
			public SPSecurity.SPOperationCode m_code;

			// Token: 0x04009185 RID: 37253
			public SPSecurity.SPOperationType m_type;

			// Token: 0x04009186 RID: 37254
			public bool m_bSiteAdmin;

			// Token: 0x04009187 RID: 37255
			public bool m_bSlowOprations;

			// Token: 0x04009188 RID: 37256
			public SPBasePermissions m_perm;
		}

		// Token: 0x02001631 RID: 5681
		private enum SPOperationType
		{
			// Token: 0x0400918A RID: 37258
			DatabaseRead,
			// Token: 0x0400918B RID: 37259
			DatabaseWrite
		}

		// Token: 0x02001632 RID: 5682
		internal enum SPOperationCode
		{
			// Token: 0x0400918D RID: 37261
			Min,
			// Token: 0x0400918E RID: 37262
			GetCheckedOutFiles = 0,
			// Token: 0x0400918F RID: 37263
			TakeOverCheckedOutFiles,
			// Token: 0x04009190 RID: 37264
			SetWebNavigationUseShared,
			// Token: 0x04009191 RID: 37265
			GetWebExtendedProperties,
			// Token: 0x04009192 RID: 37266
			ManageFeature,
			// Token: 0x04009193 RID: 37267
			AccessFeatureListAndProps,
			// Token: 0x04009194 RID: 37268
			ManageWebFeature,
			// Token: 0x04009195 RID: 37269
			ManageSiteUserCustomAction,
			// Token: 0x04009196 RID: 37270
			ManageWebUserCustomAction,
			// Token: 0x04009197 RID: 37271
			ManageListUserCustomAction,
			// Token: 0x04009198 RID: 37272
			ReadUserCustomActions,
			// Token: 0x04009199 RID: 37273
			UpdateWebUserResources,
			// Token: 0x0400919A RID: 37274
			UpdateListUserResources,
			// Token: 0x0400919B RID: 37275
			OpenObject,
			// Token: 0x0400919C RID: 37276
			ExportWebUserResources,
			// Token: 0x0400919D RID: 37277
			ReadOnlyNoPermissionCheck,
			// Token: 0x0400919E RID: 37278
			ReadOnlyOpenPermissionCheck,
			// Token: 0x0400919F RID: 37279
			UpgradeSite,
			// Token: 0x040091A0 RID: 37280
			GetUserRegionalSettings,
			// Token: 0x040091A1 RID: 37281
			UpdateSiteProperties,
			// Token: 0x040091A2 RID: 37282
			Max
		}

		// Token: 0x02001633 RID: 5683
		private sealed class SPImpersonationContext : IDisposable
		{
			// Token: 0x0600E79E RID: 59294 RVA: 0x005AD246 File Offset: 0x005AB446
			internal SPImpersonationContext()
			{
				this._threadId = Thread.CurrentThread.ManagedThreadId;
				this.SaveCurrentIdentity();
			}

			// Token: 0x0600E79F RID: 59295 RVA: 0x005AD270 File Offset: 0x005AB470
			public void Dispose()
			{
				lock (this._syncObject)
				{
					if (this._disposed)
					{
						throw new ObjectDisposedException("SPImpersonationContext");
					}
					this._disposed = true;
					if (Thread.CurrentThread.ManagedThreadId != this._threadId)
					{
						throw new InvalidOperationException("Impersonation context must be disposed on the managed thread where it was created.");
					}
					this.RestoreCurrentIdentity();
				}
			}

			// Token: 0x0600E7A0 RID: 59296 RVA: 0x005AD2E8 File Offset: 0x005AB4E8
			private void SaveCurrentIdentity()
			{
				this._threadPrincipal = Thread.CurrentPrincipal;
				this._appPrincipal = SPSecurity.ApplicationPrincipal;
				this._appToken = SPSecurity.CurrentAppPrincipalToken;
				this._userToken = SPSecurity.s_UserToken;
			}

			// Token: 0x0600E7A1 RID: 59297 RVA: 0x005AD316 File Offset: 0x005AB516
			private void RestoreCurrentIdentity()
			{
				Thread.CurrentPrincipal = this._threadPrincipal;
				SPSecurity.ApplicationPrincipal = this._appPrincipal;
				SPSecurity.SetCurrentAppPrincipalToken(this._appToken);
				SPSecurity.s_UserToken = this._userToken;
			}

			// Token: 0x040091A3 RID: 37283
			private IPrincipal _threadPrincipal;

			// Token: 0x040091A4 RID: 37284
			private SPApplicationPrincipalIdentity _appPrincipal;

			// Token: 0x040091A5 RID: 37285
			private SPAppPrincipalToken _appToken;

			// Token: 0x040091A6 RID: 37286
			private SPUserToken _userToken;

			// Token: 0x040091A7 RID: 37287
			private int _threadId;

			// Token: 0x040091A8 RID: 37288
			private bool _disposed;

			// Token: 0x040091A9 RID: 37289
			private readonly object _syncObject = new object();
		}

		// Token: 0x02001634 RID: 5684
		internal class IdentityLoggingInfo
		{
			// Token: 0x170046BA RID: 18106
			// (get) Token: 0x0600E7A2 RID: 59298 RVA: 0x005AD344 File Offset: 0x005AB544
			// (set) Token: 0x0600E7A3 RID: 59299 RVA: 0x005AD34C File Offset: 0x005AB54C
			public string Name { get; private set; }

			// Token: 0x170046BB RID: 18107
			// (get) Token: 0x0600E7A4 RID: 59300 RVA: 0x005AD355 File Offset: 0x005AB555
			// (set) Token: 0x0600E7A5 RID: 59301 RVA: 0x005AD35D File Offset: 0x005AB55D
			public string UserKey { get; private set; }

			// Token: 0x0600E7A6 RID: 59302 RVA: 0x005AD366 File Offset: 0x005AB566
			public IdentityLoggingInfo(string name, string userKey)
			{
				if (name != null && userKey != null)
				{
					SPUtility.ModifyTOAAUserInfoForLogging(ref name, ref userKey);
				}
				this.Name = name;
				this.UserKey = userKey;
			}

			// Token: 0x040091AA RID: 37290
			public static readonly SPSecurity.IdentityLoggingInfo AnonymousLoggingInfo = new SPSecurity.IdentityLoggingInfo("anonymous", "anonymous");
		}

		// Token: 0x02001635 RID: 5685
		private sealed class SPAppPrincipalAdditionalPermissionsScope : IDisposable
		{
			// Token: 0x0600E7A8 RID: 59304 RVA: 0x005AD3A4 File Offset: 0x005AB5A4
			public SPAppPrincipalAdditionalPermissionsScope(string additionalAppPrincipalPerms)
			{
				if (string.IsNullOrEmpty(additionalAppPrincipalPerms))
				{
					ULS.SendTraceTag(18374734U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "AdditionalAppPrincipalPerms is null or empty, not granting any additional app principal perms in the scope.");
					return;
				}
				SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
				SPAppPrincipalToken currentAppPrincipalToken = SPSecurity.CurrentAppPrincipalToken;
				if (currentAppPrincipalToken == null || string.IsNullOrEmpty(currentAppPrincipalToken.Name) || string.IsNullOrEmpty(currentAppPrincipalToken.AppPrincipalPerms) || spappRequestContext == null)
				{
					ULS.SendTraceTag(18374735U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "CurrentAppPrincipalToken and/or current AppRequestContext is null or not set correctly, not granting any additional app principal perms in the scope.");
					return;
				}
				SPAppPrincipalToken spappPrincipalToken = SPAppPrincipalToken.FromAppPrincipalName(currentAppPrincipalToken.Name, currentAppPrincipalToken.AppPrincipalPerms + " " + additionalAppPrincipalPerms);
				this.m_appPrincipalTokenScope = new SPSecurity.SPAppPrincipalTokenScope(spappPrincipalToken, false);
				this.m_previousTenantPermissionsInited = spappRequestContext.TenantPermissionsInited;
				this.m_previousAppPrincipalPermission = spappRequestContext.AppPrincipalPermission;
				SPAppRequestContext spappRequestContext2 = spappRequestContext;
				spappRequestContext2.AppPrincipalPermission = spappRequestContext2.AppPrincipalPermission + " " + additionalAppPrincipalPerms;
				spappRequestContext.TenantPermissionsInited = false;
			}

			// Token: 0x0600E7A9 RID: 59305 RVA: 0x005AD47C File Offset: 0x005AB67C
			public void Dispose()
			{
				if (!this.m_disposed)
				{
					if (this.m_appPrincipalTokenScope != null)
					{
						this.m_appPrincipalTokenScope.Dispose();
					}
					SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
					if (spappRequestContext != null)
					{
						spappRequestContext.TenantPermissionsInited = this.m_previousTenantPermissionsInited;
						spappRequestContext.AppPrincipalPermission = this.m_previousAppPrincipalPermission;
					}
					else
					{
						ULS.SendTraceTag(18374736U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The previous AppRequestContext is null.");
					}
					this.m_disposed = true;
				}
			}

			// Token: 0x040091AD RID: 37293
			private SPSecurity.SPAppPrincipalTokenScope m_appPrincipalTokenScope;

			// Token: 0x040091AE RID: 37294
			private bool m_previousTenantPermissionsInited;

			// Token: 0x040091AF RID: 37295
			private string m_previousAppPrincipalPermission;

			// Token: 0x040091B0 RID: 37296
			private bool m_disposed;
		}

		// Token: 0x02001636 RID: 5686
		private sealed class SPAppPrincipalSuppressionScope : IDisposable
		{
			// Token: 0x0600E7AA RID: 59306 RVA: 0x005AD4E4 File Offset: 0x005AB6E4
			public SPAppPrincipalSuppressionScope()
			{
				this.m_previousAppRequestContext = SPAppRequestContext.PeekCurrent();
				this.m_principalTokenScope = new SPSecurity.SPAppPrincipalTokenScope(null, true);
				SPAppRequestContext.SetCurrent(null);
			}

			// Token: 0x0600E7AB RID: 59307 RVA: 0x005AD50C File Offset: 0x005AB70C
			public void Dispose()
			{
				if (!this.m_disposed)
				{
					if (SPAppRequestContext.PeekCurrent() != null)
					{
						ULS.SendTraceTag(2359307U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The current app principal token is not null.");
						throw new InvalidOperationException();
					}
					SPAppRequestContext.SetCurrent(this.m_previousAppRequestContext);
					this.m_principalTokenScope.Dispose();
					this.m_disposed = true;
				}
			}

			// Token: 0x040091B1 RID: 37297
			private SPSecurity.SPAppPrincipalTokenScope m_principalTokenScope;

			// Token: 0x040091B2 RID: 37298
			private SPAppRequestContext m_previousAppRequestContext;

			// Token: 0x040091B3 RID: 37299
			private bool m_disposed;
		}

		// Token: 0x02001637 RID: 5687
		private class SPAppPrincipalTokenScope : IDisposable
		{
			// Token: 0x0600E7AC RID: 59308 RVA: 0x005AD564 File Offset: 0x005AB764
			public SPAppPrincipalTokenScope(SPAppPrincipalToken token, bool suppress)
			{
				if (suppress && token != null)
				{
					ULS.SendTraceTag(1392907U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The app principal token is suppressed, but the app principal token is not null.");
					throw SPUtility.GetStandardArgumentException("token");
				}
				this.m_previousToken = SPSecurity.CurrentAppPrincipalToken;
				this.m_previousSuppressed = SPSecurity.CurrentAppPrincipalTokenSuppressed;
				if (this.m_previousSuppressed && this.m_previousToken != null)
				{
					ULS.SendTraceTag(1392908U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The current app principal token is suppressed, but the current app principal token is not null.");
					throw new InvalidOperationException();
				}
				this.m_token = token;
				SPSecurity.SetCurrentAppPrincipalToken(token);
				SPSecurity.CurrentAppPrincipalTokenSuppressed = suppress;
			}

			// Token: 0x0600E7AD RID: 59309 RVA: 0x005AD5F4 File Offset: 0x005AB7F4
			public void Dispose()
			{
				if (!this.m_disposed)
				{
					if (this.m_token != SPSecurity.CurrentAppPrincipalToken)
					{
						ULS.SendTraceTag(2359308U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The current app principal token is not same as the one stored.");
						throw new InvalidOperationException();
					}
					SPSecurity.SetCurrentAppPrincipalToken(this.m_previousToken);
					SPSecurity.CurrentAppPrincipalTokenSuppressed = this.m_previousSuppressed;
					this.m_disposed = true;
				}
			}

			// Token: 0x040091B4 RID: 37300
			private SPAppPrincipalToken m_previousToken;

			// Token: 0x040091B5 RID: 37301
			private SPAppPrincipalToken m_token;

			// Token: 0x040091B6 RID: 37302
			private bool m_previousSuppressed;

			// Token: 0x040091B7 RID: 37303
			private bool m_disposed;
		}

		// Token: 0x02001638 RID: 5688
		internal class SPAppAllowRunAsSystemAccountScope : IDisposable
		{
			// Token: 0x170046BC RID: 18108
			// (get) Token: 0x0600E7AE RID: 59310 RVA: 0x005AD64F File Offset: 0x005AB84F
			// (set) Token: 0x0600E7AF RID: 59311 RVA: 0x005AD656 File Offset: 0x005AB856
			internal static bool AllowRunAsSystemAccount
			{
				get
				{
					return SPSecurity.SPAppAllowRunAsSystemAccountScope.allowRunAsSystemAccount;
				}
				private set
				{
					SPSecurity.SPAppAllowRunAsSystemAccountScope.allowRunAsSystemAccount = value;
				}
			}

			// Token: 0x0600E7B0 RID: 59312 RVA: 0x005AD660 File Offset: 0x005AB860
			public SPAppAllowRunAsSystemAccountScope()
			{
				this.m_previousAllowRunAsSystemAccount = SPSecurity.SPAppAllowRunAsSystemAccountScope.AllowRunAsSystemAccount;
				SPSecurity.SPAppAllowRunAsSystemAccountScope.AllowRunAsSystemAccount = true;
				ULS.SendTraceTag(4063263U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Entering Allow Run as System Account scope for apps. Previous value was {0}", new object[] { this.m_previousAllowRunAsSystemAccount });
			}

			// Token: 0x0600E7B1 RID: 59313 RVA: 0x005AD6B0 File Offset: 0x005AB8B0
			public void Dispose()
			{
				if (!this.m_disposed)
				{
					SPSecurity.SPAppAllowRunAsSystemAccountScope.AllowRunAsSystemAccount = this.m_previousAllowRunAsSystemAccount;
					this.m_disposed = true;
				}
			}

			// Token: 0x040091B8 RID: 37304
			private bool m_previousAllowRunAsSystemAccount;

			// Token: 0x040091B9 RID: 37305
			[ThreadStatic]
			private static bool allowRunAsSystemAccount;

			// Token: 0x040091BA RID: 37306
			private bool m_disposed;
		}
	}
}
