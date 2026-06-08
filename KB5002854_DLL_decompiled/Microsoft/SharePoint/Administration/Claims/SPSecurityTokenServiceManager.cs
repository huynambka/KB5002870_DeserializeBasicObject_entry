using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.IdentityModel.Claims;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityServices;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("91C05B05-AE02-42af-8F56-9F3A90C1442B")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSecurityTokenServiceManager : SPPersistedObject, IBackupRestore
{
	internal const string ObjectName = "SecurityTokenServiceManager";

	internal const string TrustedTokenMissingIdentityClaimFault = "TrustedMissingIdentityClaim";

	internal const string UsernamePasswordValidationFault = "FailedToValidateUserNamePassword";

	private const int DefaultServiceTokenCacheStrongReferenceCapacity = 250;

	private const int DefaultLogonTokenCacheStrongReferenceCapacity = 250;

	private const int DefaultServiceTokenCacheWeakReferenceCapacity = 100000;

	private const int DefaultLogonTokenCacheWeakReferenceCapacity = 100000;

	private const string s_IUserAccountSecurityIdentifierString = "S-1-5-17";

	private static readonly Guid AuthZenJSTokenCreateRPKillSwitch = new Guid("C00363A9-B742-42A6-AAF9-E7C6B24A1772");

	private static readonly Guid AuthZenMediaFlowServiceKillSwitch = new Guid("5e9beb9d-5255-4e8a-8534-f0ece186e6d6");

	[Persisted]
	private SPLocalLoginProvider m_LocalLoginProvider;

	[Persisted]
	private bool m_UseSessionCookies;

	[Persisted]
	private TimeSpan m_CookieLifetime = TimeSpan.FromDays(5.0);

	[Persisted]
	private TimeSpan m_CookieLifetimeRefreshWindow = TimeSpan.FromDays(4.0);

	[Persisted]
	private TimeSpan m_WindowsTokenLifetime = TimeSpan.FromHours(10.0);

	[Persisted]
	private TimeSpan m_TrustedTokenLifetime = TimeSpan.FromHours(10.0);

	[Persisted]
	private TimeSpan m_FormsTokenLifetime = TimeSpan.FromHours(10.0);

	[Persisted]
	private TimeSpan m_ImplicitFlowTokenLifetime = TimeSpan.FromDays(30.0);

	[Persisted]
	private int m_MaxLogonTokenCacheItems = 250;

	[Persisted]
	private int m_LogonTokenCacheWeakReferenceCapacity = 100000;

	[Persisted]
	private TimeSpan m_LogonTokenCacheExpirationWindow = TimeSpan.FromMinutes(10.0);

	[Persisted]
	private TimeSpan m_ServiceTokenLifetime = TimeSpan.FromHours(10.0);

	[Persisted]
	private TimeSpan m_ServiceTokenCacheExpirationWindow = TimeSpan.FromMinutes(10.0);

	[Persisted]
	private int m_ServiceTokenCacheStrongReferenceCapacity = 250;

	[Persisted]
	private int m_ServiceTokenCacheWeakReferenceCapacity = 100000;

	[Persisted]
	private TimeSpan m_ApplicationTokenLifetime = TimeSpan.FromHours(36.0);

	[Persisted]
	private TimeSpan m_ApplicationTokenCacheExpirationWindow = TimeSpan.FromMinutes(10.0);

	[Persisted]
	private int m_MinApplicationTokenCacheItems = 250;

	[Persisted]
	private int m_MaxApplicationTokenCacheItems = 100000;

	[Persisted]
	private TimeSpan m_AuthenticatorTokenLifetime = TimeSpan.FromHours(36.0);

	[Persisted]
	private TimeSpan m_AuthenticationRealmCacheLifeTime = new TimeSpan(365, 0, 0, 0);

	[Persisted]
	private int m_MinAuthenticationRealmCacheItems = 500;

	[Persisted]
	private int m_MaxAuthenticationRealmCacheItems = 1000000;

	[Persisted]
	private TimeSpan m_LoopbackTokenLifetime = TimeSpan.FromHours(10.0);

	[Persisted]
	private TimeSpan m_AppPlusUserWopiTokenLifetime = TimeSpan.FromHours(10.0);

	[Persisted]
	private TimeSpan m_ProofTokenLifetime = TimeSpan.FromHours(168.0);

	[Persisted]
	private TimeSpan m_IdentityTokenLifetime = TimeSpan.FromMinutes(20.0);

	[Persisted]
	private TimeSpan m_ImpersonationTokenLifetime = TimeSpan.FromMinutes(1.0);

	[Persisted]
	private TimeSpan m_PreAuthWopiTokenLifetime = TimeSpan.FromMinutes(5.0);

	[Persisted]
	private bool m_AllowOAuthOverHttp;

	[Persisted]
	private bool m_BypassIdentityProviderForAppWebs = true;

	[Persisted]
	private string m_CookieValueHandlerAssemblyName;

	[Persisted]
	private string m_CookieValueHandlerTypeName;

	private Type m_DefaultCookieHanderType;

	private Type m_CookieHanderType;

	private SPTrustedLoginProviderCollection m_TrustedLoginProviders;

	private SPTrustedAccessProviderCollection m_TrustedAccessProviders;

	private SPTrustedSecurityTokenServiceCollection m_TrustedSecurityTokenServices;

	[Persisted]
	private Guid m_DefaultTrustedSecurityTokenIssuerId;

	[Persisted]
	private bool m_IsAuthenticationPipelineClaimMappingRulesInitialized;

	private SPAuthenticationPipelineClaimMappingCollection m_AuthenticationPipelineClaimMappingRules;

	private static readonly object s_AnonymousUsernameLockOject = new object();

	private static string s_AnonymousUsername;

	private static SecurityIdentifier s_AnonymousSecurityIdentifier;

	[Persisted]
	private bool m_AllowMetadataOverHttp;

	[Persisted]
	private string m_NameIdentifier;

	[Persisted]
	private SPMonitoredScopeThreshold m_MonitoredScopeThresholds;

	[Persisted]
	private bool m_SuppressModernAuthForOfficeClients = true;

	[Persisted]
	private TimeSpan m_SessionCookieLifetime = TimeSpan.FromMinutes(1440.0);

	[Persisted]
	private TimeSpan m_SessionCookieLifetimeRefreshWindow = TimeSpan.FromMinutes(1152.0);

	[Persisted]
	private bool m_WindowsModeIgnoreCache;

	[Persisted]
	private bool m_PidEnabled = true;

	[Persisted]
	private bool m_HybridStsSelectionEnabled = true;

	[Persisted]
	private bool m_DisableCacheOptimizationForIncomingOAuthRequest;

	private string DefaultCookieValueHandlerAssemblyName => string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.IdentityModel, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2] { "16.0.0.0", "71e9bce111e9429c" });

	private string DefaultCookieValueHandlerTypeName => string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.IdentityModel.SPSessionSecurityTokenCookieValue");

	private Type DefaultCookieValueHandlerType
	{
		get
		{
			if (null == m_DefaultCookieHanderType)
			{
				m_DefaultCookieHanderType = GetType(DefaultCookieValueHandlerAssemblyName, DefaultCookieValueHandlerTypeName);
				if (null == m_DefaultCookieHanderType)
				{
					throw new InvalidOperationException();
				}
			}
			return m_DefaultCookieHanderType;
		}
	}

	internal static string AnonymousUserName
	{
		get
		{
			if (s_AnonymousUsername != null)
			{
				return s_AnonymousUsername;
			}
			lock (s_AnonymousUsernameLockOject)
			{
				if (s_AnonymousUsername == null)
				{
					string anonymousUserName = null;
					string appPoolIdentity = null;
					int iisInstance = SPIisWebSite.CurrentInstanceId;
					if (iisInstance != -1)
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent())
							{
								appPoolIdentity = windowsIdentity.Name;
							}
							using SPIisWebSite sPIisWebSite = new SPIisWebSite(iisInstance);
							if (sPIisWebSite.Exists)
							{
								anonymousUserName = sPIisWebSite.AnonymousUserName;
							}
						});
					}
					if (anonymousUserName == null || anonymousUserName.Equals("IUSR"))
					{
						s_AnonymousUsername = "NT Authority\\IUSR";
					}
					else if (string.IsNullOrEmpty(anonymousUserName))
					{
						s_AnonymousUsername = appPoolIdentity;
					}
				}
			}
			return s_AnonymousUsername;
		}
	}

	internal static SecurityIdentifier AnonymousSecurityIdentifier
	{
		get
		{
			if (s_AnonymousSecurityIdentifier != null)
			{
				return s_AnonymousSecurityIdentifier;
			}
			lock (s_AnonymousUsernameLockOject)
			{
				if (s_AnonymousSecurityIdentifier == null)
				{
					string anonymousUserName = null;
					SecurityIdentifier appPoolIdentity = null;
					int iisInstance = SPIisWebSite.CurrentInstanceId;
					if (iisInstance != -1)
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent())
							{
								appPoolIdentity = windowsIdentity.User;
							}
							using SPIisWebSite sPIisWebSite = new SPIisWebSite(iisInstance);
							if (sPIisWebSite.Exists)
							{
								anonymousUserName = sPIisWebSite.AnonymousUserName;
							}
						});
					}
					if (AnonymousUserName == null || AnonymousUserName.Equals("IUSR"))
					{
						s_AnonymousSecurityIdentifier = new SecurityIdentifier("S-1-5-17");
					}
					else if (string.IsNullOrEmpty(AnonymousUserName))
					{
						s_AnonymousSecurityIdentifier = appPoolIdentity;
					}
					else
					{
						try
						{
							NTAccount nTAccount = new NTAccount(anonymousUserName);
							s_AnonymousSecurityIdentifier = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
						}
						catch (Exception ex)
						{
							s_AnonymousSecurityIdentifier = new SecurityIdentifier("S-1-5-17");
							ULS.SendTraceTag(17085912u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Couldn't translate username '{0}' to a security identifier. Exception: {1}", anonymousUserName, ex.ToString());
						}
					}
				}
			}
			return s_AnonymousSecurityIdentifier;
		}
	}

	public string SecurityTokenServicePublicUrlSuffix => "/_vti_bin/spsecuritytokenserviceactive.svc";

	public string SecurityTokenServiceMetadataPublicUrlSuffix => "/_vti_bin/spsecuritytokenserviceactive.svc/mex";

	public SPLocalLoginProvider LocalLoginProvider
	{
		get
		{
			if (null == m_LocalLoginProvider)
			{
				m_LocalLoginProvider = new SPLocalLoginProvider();
			}
			return m_LocalLoginProvider;
		}
	}

	internal SPLocalLoginProvider LocalLoginProviderOrThrow
	{
		get
		{
			SPLocalLoginProvider localLoginProvider = LocalLoginProvider;
			if (null == localLoginProvider)
			{
				throw new InvalidOperationException();
			}
			return localLoginProvider;
		}
	}

	public IEnumerable<string> TrustedLoginProviderNames
	{
		get
		{
			foreach (SPTrustedLoginProvider provider in TrustedLoginProviders)
			{
				yield return provider.Name;
			}
		}
	}

	public SPTrustedLoginProviderCollection TrustedLoginProviders
	{
		get
		{
			if (m_TrustedLoginProviders == null)
			{
				m_TrustedLoginProviders = new SPTrustedLoginProviderCollection(this);
			}
			return m_TrustedLoginProviders;
		}
	}

	public SPTrustedAccessProviderCollection TrustedAccessProviders
	{
		get
		{
			if (m_TrustedAccessProviders == null)
			{
				m_TrustedAccessProviders = new SPTrustedAccessProviderCollection(this);
			}
			return m_TrustedAccessProviders;
		}
	}

	public SPTrustedSecurityTokenServiceCollection TrustedSecurityTokenServices
	{
		get
		{
			if (m_TrustedSecurityTokenServices == null)
			{
				m_TrustedSecurityTokenServices = new SPTrustedSecurityTokenServiceCollection(this);
			}
			return m_TrustedSecurityTokenServices;
		}
	}

	public SPTrustedSecurityTokenService DefaultTrustedSecurityTokenIssuer
	{
		get
		{
			SPTrustedSecurityTokenService result = null;
			if (Guid.Empty != m_DefaultTrustedSecurityTokenIssuerId)
			{
				result = TrustedSecurityTokenServices[m_DefaultTrustedSecurityTokenIssuerId];
			}
			return result;
		}
		set
		{
			if (null != value)
			{
				m_DefaultTrustedSecurityTokenIssuerId = value.Id;
			}
			else
			{
				m_DefaultTrustedSecurityTokenIssuerId = Guid.Empty;
			}
		}
	}

	public SPAuthenticationPipelineClaimMappingCollection AuthenticationPipelineClaimMappingRules
	{
		get
		{
			if (m_AuthenticationPipelineClaimMappingRules == null)
			{
				m_AuthenticationPipelineClaimMappingRules = new SPAuthenticationPipelineClaimMappingCollection(this);
			}
			return m_AuthenticationPipelineClaimMappingRules;
		}
	}

	public bool AllowMetadataOverHttp
	{
		get
		{
			return m_AllowMetadataOverHttp;
		}
		set
		{
			m_AllowMetadataOverHttp = value;
		}
	}

	public bool UseSessionCookies
	{
		get
		{
			return m_UseSessionCookies;
		}
		set
		{
			m_UseSessionCookies = value;
		}
	}

	public TimeSpan WindowsTokenLifetime
	{
		get
		{
			return m_WindowsTokenLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_WindowsTokenLifetime = value;
		}
	}

	public TimeSpan FormsTokenLifetime
	{
		get
		{
			return m_FormsTokenLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_FormsTokenLifetime = value;
		}
	}

	internal TimeSpan TrustedTokenLifetime
	{
		get
		{
			return m_TrustedTokenLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_TrustedTokenLifetime = value;
		}
	}

	public TimeSpan CookieLifetime
	{
		get
		{
			return m_CookieLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_CookieLifetime = value;
		}
	}

	public TimeSpan SessionCookieLifetime
	{
		get
		{
			return m_SessionCookieLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_SessionCookieLifetime = value;
		}
	}

	public TimeSpan SessionCookieLifetimeRefreshWindow
	{
		get
		{
			return m_SessionCookieLifetimeRefreshWindow;
		}
		set
		{
			TestTokenTimeSpan(value);
			if (value >= SessionCookieLifetime)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_SessionCookieLifetimeRefreshWindow = value;
		}
	}

	public TimeSpan CookieLifetimeRefreshWindow
	{
		get
		{
			return m_CookieLifetimeRefreshWindow;
		}
		set
		{
			TestTokenTimeSpan(value);
			if (value < WindowsTokenLifetime)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (value < FormsTokenLifetime)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (value >= CookieLifetime)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_CookieLifetimeRefreshWindow = value;
		}
	}

	public TimeSpan ServiceTokenLifetime
	{
		get
		{
			return m_ServiceTokenLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_ServiceTokenLifetime = value;
		}
	}

	public int MaxLogonTokenCacheItems
	{
		get
		{
			return m_MaxLogonTokenCacheItems;
		}
		set
		{
			m_MaxLogonTokenCacheItems = value;
		}
	}

	public int MaxLogonTokenOptimisticCacheItems
	{
		get
		{
			return m_LogonTokenCacheWeakReferenceCapacity;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_LogonTokenCacheWeakReferenceCapacity = value;
		}
	}

	public TimeSpan LogonTokenCacheExpirationWindow
	{
		get
		{
			return m_LogonTokenCacheExpirationWindow;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_LogonTokenCacheExpirationWindow = value;
		}
	}

	public int MaxServiceTokenCacheItems
	{
		get
		{
			return m_ServiceTokenCacheStrongReferenceCapacity;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_ServiceTokenCacheStrongReferenceCapacity = value;
		}
	}

	public int MaxServiceTokenOptimisticCacheItems
	{
		get
		{
			return m_ServiceTokenCacheWeakReferenceCapacity;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_ServiceTokenCacheWeakReferenceCapacity = value;
		}
	}

	public TimeSpan ServiceTokenCacheExpirationWindow
	{
		get
		{
			return m_ServiceTokenCacheExpirationWindow;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_ServiceTokenCacheExpirationWindow = value;
		}
	}

	public TimeSpan ApplicationTokenLifetime
	{
		get
		{
			return m_ApplicationTokenLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_ApplicationTokenLifetime = value;
		}
	}

	public TimeSpan AuthenticatorTokenLifetime
	{
		get
		{
			return m_AuthenticatorTokenLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_AuthenticatorTokenLifetime = value;
		}
	}

	public int MinApplicationTokenCacheItems
	{
		get
		{
			return m_MinApplicationTokenCacheItems;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_MinApplicationTokenCacheItems = value;
		}
	}

	public int MaxApplicationTokenCacheItems
	{
		get
		{
			return m_MaxApplicationTokenCacheItems;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_MaxApplicationTokenCacheItems = value;
		}
	}

	public TimeSpan ApplicationTokenCacheExpirationWindow
	{
		get
		{
			return m_ApplicationTokenCacheExpirationWindow;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_ApplicationTokenCacheExpirationWindow = value;
		}
	}

	public TimeSpan ImplicitFlowTokenLifetime
	{
		get
		{
			return m_ImplicitFlowTokenLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_ImplicitFlowTokenLifetime = value;
		}
	}

	public TimeSpan LoopbackTokenLifetime
	{
		get
		{
			return m_LoopbackTokenLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_LoopbackTokenLifetime = value;
		}
	}

	public TimeSpan ProofTokenLifetime
	{
		get
		{
			return m_ProofTokenLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_ProofTokenLifetime = value;
		}
	}

	public TimeSpan IdentityTokenLifetime
	{
		get
		{
			return m_IdentityTokenLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_IdentityTokenLifetime = value;
		}
	}

	public bool SuppressModernAuthForOfficeClients
	{
		get
		{
			return m_SuppressModernAuthForOfficeClients;
		}
		set
		{
			m_SuppressModernAuthForOfficeClients = value;
		}
	}

	internal TimeSpan AuthenticationRealmCacheLifetime
	{
		get
		{
			return m_AuthenticationRealmCacheLifeTime;
		}
		set
		{
			if (value < TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_AuthenticationRealmCacheLifeTime = value;
		}
	}

	internal int MinAuthenticationRealmCacheItems
	{
		get
		{
			return m_MinAuthenticationRealmCacheItems;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_MinAuthenticationRealmCacheItems = value;
		}
	}

	internal int MaxAuthenticationRealmCacheItems
	{
		get
		{
			return m_MaxAuthenticationRealmCacheItems;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_MaxAuthenticationRealmCacheItems = value;
		}
	}

	internal SPMonitoredScopeThreshold MonitoredScopeThresholds
	{
		get
		{
			if (null == m_MonitoredScopeThresholds)
			{
				m_MonitoredScopeThresholds = new SPMonitoredScopeThreshold(this);
			}
			return m_MonitoredScopeThresholds;
		}
	}

	internal TimeSpan ImpersonationTokenLifetime
	{
		get
		{
			return m_ImpersonationTokenLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_ImpersonationTokenLifetime = value;
		}
	}

	internal TimeSpan PreAuthWopiTokenLifetime
	{
		get
		{
			return m_PreAuthWopiTokenLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_PreAuthWopiTokenLifetime = value;
		}
	}

	internal TimeSpan AppPlusUserWopiTokenLifetime
	{
		get
		{
			return m_AppPlusUserWopiTokenLifetime;
		}
		set
		{
			TestTokenTimeSpan(value);
			m_AppPlusUserWopiTokenLifetime = value;
		}
	}

	public bool AllowOAuthOverHttp
	{
		get
		{
			return m_AllowOAuthOverHttp;
		}
		set
		{
			m_AllowOAuthOverHttp = value;
		}
	}

	public bool BypassIdentityProviderForAppWebs
	{
		get
		{
			return m_BypassIdentityProviderForAppWebs;
		}
		set
		{
			m_BypassIdentityProviderForAppWebs = value;
		}
	}

	[Obsolete("Do not use this API.")]
	public Type CookieValueHandlerType
	{
		get
		{
			if (null == m_CookieHanderType)
			{
				m_CookieHanderType = GetType(m_CookieValueHandlerAssemblyName, m_CookieValueHandlerTypeName);
				if (null == m_CookieHanderType)
				{
					ULS.SendTraceTag(4849998u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceManager!CookieValueHandlerType: InvalidOperationException while getting CookieHanderType");
					throw new InvalidOperationException();
				}
			}
			return m_CookieHanderType;
		}
		set
		{
			if (null == value)
			{
				throw new ArgumentNullException("value");
			}
			if (!value.IsSubclassOf(DefaultCookieValueHandlerType))
			{
				throw new ArgumentException(null, "value");
			}
			if (null == value.GetConstructor(new Type[0]))
			{
				throw new MissingMethodException();
			}
			m_CookieHanderType = value;
			m_CookieValueHandlerAssemblyName = m_CookieHanderType.Assembly.FullName;
			m_CookieValueHandlerTypeName = m_CookieHanderType.FullName;
		}
	}

	public string NameIdentifier
	{
		get
		{
			if (string.IsNullOrEmpty(m_NameIdentifier))
			{
				if (LocalOrThrow.PidEnabled)
				{
					m_NameIdentifier = "00000003-0000-0ff1-ce00-000000000000@" + SPFarm.LocalOrThrow.Id.ToString();
				}
				else
				{
					m_NameIdentifier = "microsoft.sharepoint@" + SPFarm.LocalOrThrow.Id.ToString();
				}
			}
			return m_NameIdentifier;
		}
		set
		{
			m_NameIdentifier = SPUtility.ConvertToLowercasePrintableASCII(CultureInfo.CurrentUICulture, value);
		}
	}

	private static bool IsOnlineDeployment => 0 == string.CompareOrdinal(LocalOrThrow.NameIdentifier, "00000003-0000-0ff1-ce00-000000000000@90140122-8516-11e1-8eff-49304924019b");

	public bool PidEnabled
	{
		get
		{
			return m_PidEnabled;
		}
		set
		{
			m_PidEnabled = value;
		}
	}

	public bool HybridStsSelectionEnabled
	{
		get
		{
			return m_HybridStsSelectionEnabled;
		}
		set
		{
			m_HybridStsSelectionEnabled = value;
		}
	}

	internal bool DisableCacheOptimizationForIncomingOAuthRequest
	{
		get
		{
			return m_DisableCacheOptimizationForIncomingOAuthRequest;
		}
		set
		{
			m_DisableCacheOptimizationForIncomingOAuthRequest = value;
		}
	}

	public bool WindowsModeIgnoreCache
	{
		get
		{
			return m_WindowsModeIgnoreCache;
		}
		set
		{
			m_WindowsModeIgnoreCache = value;
		}
	}

	bool IBackupRestore.CanRenameOnRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	bool IBackupRestore.CanSelectForBackup
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	bool IBackupRestore.CanSelectForRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return 0uL;
		}
	}

	Guid IBackupRestore.Id
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return base.Id;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			base.Id = value;
		}
	}

	string IBackupRestore.Name
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return Name;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			Name = value;
		}
	}

	public static SPSecurityTokenServiceManager Local
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject"));
			}
			SPSecurityTokenService local2 = SPSecurityTokenService.Local;
			if (null == local2)
			{
				throw new InvalidOperationException(SPResource.GetString("NoSecurityTokenServiceObject"));
			}
			SPSecurityTokenServiceManager sPSecurityTokenServiceManager = local.GetObject("SecurityTokenServiceManager", local2.Id, typeof(SPSecurityTokenServiceManager)) as SPSecurityTokenServiceManager;
			if (null == sPSecurityTokenServiceManager)
			{
				throw new InvalidOperationException(SPResource.GetString("NoSecurityTokenServiceManagerObject"));
			}
			return sPSecurityTokenServiceManager;
		}
	}

	internal static SPSecurityTokenServiceManager LocalOrThrow => Local;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPSecurityTokenServiceManager()
	{
		InitializeCookieValueHandlerData();
	}

	internal SPSecurityTokenServiceManager(SPPersistedObject parent)
		: base("SecurityTokenServiceManager", parent)
	{
		InitializeCookieValueHandlerData();
	}

	private void InitializeCookieValueHandlerData()
	{
		m_CookieValueHandlerAssemblyName = DefaultCookieValueHandlerAssemblyName;
		m_CookieValueHandlerTypeName = DefaultCookieValueHandlerTypeName;
	}

	private Type GetType(string assemblyName, string typeName)
	{
		if (assemblyName == null)
		{
			throw new ArgumentNullException("assemblyName");
		}
		if (string.IsNullOrEmpty(assemblyName))
		{
			throw new ArgumentException(null, "assemblyName");
		}
		if (typeName == null)
		{
			throw new ArgumentNullException("typeName");
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentException(null, "typeName");
		}
		Type type = null;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		AssemblyName assemblyName2 = new AssemblyName(assemblyName);
		if (string.Equals(executingAssembly.FullName, assemblyName2.FullName, StringComparison.Ordinal))
		{
			return executingAssembly.GetType(typeName, throwOnError: true, ignoreCase: true);
		}
		try
		{
			Assembly assembly = Assembly.Load(assemblyName);
			return assembly.GetType(typeName, throwOnError: true, ignoreCase: true);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(914583u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error loading the assembly '{0}' with type '{1}': File not found.", assemblyName, typeName);
			return null;
		}
		catch (FileLoadException)
		{
			ULS.SendTraceTag(914584u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error loading assembly '{0}' with type '{1}': File load exception.", assemblyName, typeName);
			return null;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(4849997u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Exception while loading assembly '{0}' with type '{1}'", assemblyName, typeName);
			return null;
		}
	}

	private void TestTokenTimeSpan(TimeSpan value)
	{
		if (value <= TimeSpan.Zero)
		{
			throw new ArgumentException(null, "value");
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("SecurityTokenServiceManagerTypeName"));
		sPBackupRestoreObject.Information.SetParameter("SPDescription", string.Empty);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation args)
	{
		args.CurrentProgress = 50;
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			throw new InvalidOperationException(SPResource.GetString("NoFarmObject"));
		}
		SPSecurityTokenServiceManager sPSecurityTokenServiceManager = args.Self.IBackupRestore as SPSecurityTokenServiceManager;
		SPSecurityTokenServiceManager local2 = Local;
		bool result = true;
		if (local2 == null)
		{
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ClaimsBRSecurityTokenServiceManagerNotFound"));
			args.ChangePersistedObjectParentId(local.Id);
			sPSecurityTokenServiceManager.Update();
		}
		else
		{
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ClaimsBRSecurityTokenServiceManagerFoundAndOverwritten"));
			args.MergeSPPersistedObjectState(local2);
			local2.Update();
		}
		args.CurrentProgress = 100;
		return result;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	internal void SetSigningAndQueuedCertificateReference(string signingCertificateThumbprint, string signingCertificateStoreName, string queuedCertificateThumbprint, string queuedCertificateStoreName, bool skipProvisionInstances)
	{
		SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
		localOrThrow.SetSigningAndQueuedCertificateReference(signingCertificateThumbprint, signingCertificateStoreName, queuedCertificateThumbprint, queuedCertificateStoreName, skipProvisionInstances);
	}

	internal void SetSigningCertificateReference(string storeName, string thumbprint)
	{
		SetSigningCertificateReference(storeName, thumbprint, skipProvisionInstances: false);
	}

	internal void SetSigningCertificateReference(string storeName, string thumbprint, bool skipProvisionInstances)
	{
		SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
		localOrThrow.SetSigningCertificateReference(storeName, thumbprint, skipProvisionInstances);
	}

	internal void ImportSigningCertificate(X509Certificate2 certificate)
	{
		SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
		localOrThrow.ImportSigningCertificate(certificate);
	}

	internal void QueueSigningCertificateReference(string storeName, string thumbprint)
	{
		QueueSigningCertificateReference(storeName, thumbprint, skipProvisionInstances: false);
	}

	internal void QueueSigningCertificateReference(string storeName, string thumbprint, bool skipProvisionInstances)
	{
		SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
		localOrThrow.QueueSigningCertificateReference(storeName, thumbprint, skipProvisionInstances);
	}

	internal void QueueSigningCertificate(X509Certificate2 certificate)
	{
		SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
		localOrThrow.QueueSigningCertificate(certificate);
	}

	internal void RevokeSigningCertificateReference(string storeName, string thumbprint)
	{
		RevokeSigningCertificateReference(storeName, thumbprint, skipProvisionInstances: false);
	}

	internal void RevokeSigningCertificateReference(string storeName, string thumbprint, bool skipProvisionInstances)
	{
		SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
		localOrThrow.RevokeSigningCertificateReference(storeName, thumbprint, skipProvisionInstances);
	}

	internal void RevokeSigningCertificate(X509Certificate2 certificate)
	{
		RevokeSigningCertificate(certificate, skipProvisionInstances: false);
	}

	internal void RevokeSigningCertificate(X509Certificate2 certificate, bool skipProvisionInstances)
	{
		SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
		localOrThrow.RevokeSigningCertificate(certificate, skipProvisionInstances);
	}

	internal static string RemoveLiveDotComSuffixFromNameIdentifier(string nameIdentifier)
	{
		string result = nameIdentifier;
		if (SPGlobal.IsSPO && nameIdentifier != null && nameIdentifier.EndsWith("@live.com", StringComparison.OrdinalIgnoreCase))
		{
			result = nameIdentifier.Substring(0, nameIdentifier.Length - "@live.com".Length);
		}
		return result;
	}

	internal static string AddLiveDotComSuffixToNameIdentifier(string nameIdentifier)
	{
		string result = nameIdentifier;
		if (SPGlobal.IsSPO && nameIdentifier != null && !nameIdentifier.Contains("@") && !SPGuestSharingHelper.IsAnonymousGuestUsername(nameIdentifier))
		{
			result = nameIdentifier + "@live.com";
		}
		return result;
	}

	protected override void OnPreCreate()
	{
		base.OnPreCreate();
		SPFarm farm = base.Farm;
		if (farm != null && farm.InitializationSettings.IsEnabled)
		{
			string value = farm.InitializationSettings.GetValue<string>("FarmNameIdentifier");
			if (!string.IsNullOrEmpty(value))
			{
				NameIdentifier = value;
			}
		}
		ConfigureSecurityTokenCookieValueType();
	}

	protected override void OnPostCreate()
	{
		base.OnPostCreate();
		ConfigureOrgIdNameIdIssuerMappingRule();
	}

	private void ConfigureSecurityTokenCookieValueType()
	{
		if (base.Farm.InitializationSettings.GetValue<bool>("ConfigureSecurityTokenCookieHandler"))
		{
			string value = base.Farm.InitializationSettings.GetValue<string>("ConfigureSecurityTokenCookieHandlerAssembly");
			string value2 = base.Farm.InitializationSettings.GetValue<string>("ConfigureSecurityTokenCookieHandlerType");
			m_CookieValueHandlerAssemblyName = value;
			m_CookieValueHandlerTypeName = value2;
			ULS.SendTraceTag(4849999u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!ConfigureSecurityTokenCookieValueType: m_CookieValueHandlerAssemblyName {0}", m_CookieValueHandlerAssemblyName);
			ULS.SendTraceTag(4850000u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!ConfigureSecurityTokenCookieValueType: m_CookieValueHandlerTypeName {0}", m_CookieValueHandlerTypeName);
		}
	}

	private void ConfigureOrgIdNameIdIssuerMappingRule()
	{
		try
		{
			string text = "membership";
			string text2 = "OrgId Rule";
			string text3 = "urn:federation:microsoftonline";
			bool value = base.Farm.InitializationSettings.GetValue<bool>("ConfigureOrgIdNameIdIssuerMappingRule");
			SPAuthenticationPipelineClaimMapping sPAuthenticationPipelineClaimMapping = null;
			if (value)
			{
				SPAuthenticationPipelineClaimMapping[] identityProviderNameMappingRules = AuthenticationPipelineClaimMappingRules.GetIdentityProviderNameMappingRules();
				SPAuthenticationPipelineClaimMapping[] array = identityProviderNameMappingRules;
				foreach (SPAuthenticationPipelineClaimMapping sPAuthenticationPipelineClaimMapping2 in array)
				{
					if (sPAuthenticationPipelineClaimMapping2.Name == text2)
					{
						sPAuthenticationPipelineClaimMapping = sPAuthenticationPipelineClaimMapping2;
						ULS.SendTraceTag(5293218u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!configureOrgIdNameIdIssuerMappingRule: Found Mapping Name {0}", sPAuthenticationPipelineClaimMapping2.Name);
						break;
					}
				}
				if (sPAuthenticationPipelineClaimMapping == null)
				{
					ULS.SendTraceTag(5293219u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceManager!configureOrgIdNameIdIssuerMappingRule: Adding IdentityProviderNameMappingRule {0} rpsMembershipProviderName {1} orgIdTargetIdentityProviderName {2}", text2, text, text3);
					AuthenticationPipelineClaimMappingRules.AddIdentityProviderNameMappingRule(text2, SPIdentityProviderTypes.Forms, text, text3);
				}
			}
			else
			{
				ULS.SendTraceTag(5293248u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceManager!configureOrgIdNameIdIssuerMappingRule: configureOrgIdNameIdIssuerMappingRule is set to false");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5293249u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Exception  ConfigureOrgIdNameIdIssuerMappingRule{0}", ex.Message);
		}
	}

	public override void Update()
	{
		base.Update();
		if (!m_IsAuthenticationPipelineClaimMappingRulesInitialized)
		{
			ULS.SendTraceTag(1951754u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceManager!AuthenticationPipelineClaimMappingRules: Creating default Windows NameId Issuer Claim Mapping Rule");
			AuthenticationPipelineClaimMappingRules.Initialize();
			m_IsAuthenticationPipelineClaimMappingRulesInitialized = true;
			base.Update();
			ULS.SendTraceTag(1951755u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceManager!AuthenticationPipelineClaimMappingRules: Created default Windows NameId Issuer Claim Mapping Rule");
		}
	}

	internal static Claim CreateSharePointIdentityClaim(Claim claim)
	{
		return CreateSharePointIdentityClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
	}

	internal static Claim CreateSharePointIdentityClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		return new Claim(SPClaimTypes.UserIdentifier, SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(claimType, claimValue, claimValueType, claimOriginalIssuer), SPClaimValueTypes.String, "SharePoint", SPOriginalIssuers.Format(SPOriginalIssuerType.SecurityTokenService));
	}

	private static bool IncludeEveryoneClaim(SPOriginalIssuerType userType)
	{
		return true;
	}

	private static bool IncludeAllUserClaim(SPOriginalIssuerType userType)
	{
		return true;
	}

	internal static List<Claim> EnsureSharePointLogonRequestClaims(Claim logonIdentityClaim, out SPClaim sharePointIdentityClaim)
	{
		return EnsureSharePointLogonRequestClaims(logonIdentityClaim, null, out sharePointIdentityClaim);
	}

	internal static List<Claim> EnsureSharePointLogonRequestClaims(Claim logonIdentityClaim, IClaimsIdentity inputIdentity, out SPClaim sharePointIdentityClaim)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected O, but got Unknown
		List<Claim> list = new List<Claim>();
		list.Add(new Claim(ClaimTypes.NameIdentifier, logonIdentityClaim.Value.ToLowerInvariant(), logonIdentityClaim.ValueType, "SharePoint", logonIdentityClaim.OriginalIssuer));
		Claim val = CreateSharePointIdentityClaim(logonIdentityClaim);
		list.Add(val);
		sharePointIdentityClaim = new SPClaim(val.ClaimType, val.Value, val.ValueType, val.OriginalIssuer);
		list.Add(new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", sharePointIdentityClaim.Value, SPClaimValueTypes.String, "SharePoint", SPOriginalIssuers.Format(SPOriginalIssuerType.SecurityTokenService)));
		SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(logonIdentityClaim.OriginalIssuer);
		SPClaim sPClaim = null;
		sPClaim = issuerType switch
		{
			SPOriginalIssuerType.Forms => SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Forms, SPOriginalIssuers.GetIssuerIdentifier(logonIdentityClaim.OriginalIssuer)), 
			SPOriginalIssuerType.TrustedProvider => SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, SPOriginalIssuers.GetIssuerIdentifier(logonIdentityClaim.OriginalIssuer)), 
			SPOriginalIssuerType.Windows => SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null), 
			_ => throw new ArgumentException(null, "logonIdentityClaim.OriginalIssuer"), 
		};
		Claim val2 = new Claim(sPClaim.ClaimType, sPClaim.Value, sPClaim.ValueType, "SharePoint", sPClaim.OriginalIssuer);
		if (IncludeAllUserClaim(issuerType))
		{
			list.Add(val2);
		}
		else
		{
			ULS.SendTraceTag(22947461u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Skpped adding all user claim.");
		}
		Claim val3 = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToExternal(val2);
		if (val3 != null)
		{
			list.Add(val3);
		}
		else
		{
			list.Add(SPAuthenticationPipelineClaimMappingCollection.CreateExternalIdentityProviderClaim(val2));
		}
		bool authenticated = true;
		if (issuerType == SPOriginalIssuerType.Windows)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAnonymousUsesSid))
			{
				string value = string.Empty;
				Claim val4 = null;
				if (inputIdentity == null)
				{
					ULS.SendTraceTag(17085913u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceManager!EnsureSharePointLogonRequestClaims: No InputIdentity passed.");
				}
				else if ((val4 = inputIdentity.Claims.GetSingleClaim(SPClaimTypes.PrimarySid)) == null)
				{
					ULS.SendTraceTag(17085914u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceManager!EnsureSharePointLogonRequestClaims: InputIdentity doesn't conatin a PrimarySid claim.");
				}
				else
				{
					ULS.SendTraceTag(17085915u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!EnsureSharePointLogonRequestClaims: Found primary sid claim. Value: '{0}'.", val4.Value);
					value = val4.Value;
				}
				if (logonIdentityClaim.Value.Equals("NT Authority\\IUSR", StringComparison.OrdinalIgnoreCase) || AnonymousSecurityIdentifier.ToString().Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(17085916u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "User is anonymous so not adding the authenticated user claim.");
					authenticated = false;
				}
				else
				{
					ULS.SendTraceTag(17085917u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Adding the authenticated user claim.");
				}
			}
			else if (logonIdentityClaim.Value.Equals("NT Authority\\IUSR", StringComparison.OrdinalIgnoreCase) || logonIdentityClaim.Value.Equals(AnonymousUserName, StringComparison.OrdinalIgnoreCase))
			{
				authenticated = false;
			}
		}
		else if (SPGuestSharingHelper.IsAnonymousGuestUsername(logonIdentityClaim.Value))
		{
			ULS.SendTraceTag(20329736u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceManager!EnsureSharePointLogonRequestClaims: Do not add IsAuthenticated claim to anonymous guest user.");
			authenticated = false;
		}
		if (IncludeEveryoneClaim(issuerType))
		{
			SPClaim sPClaim2 = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(authenticated);
			list.Add(new Claim(sPClaim2.ClaimType, sPClaim2.Value, sPClaim2.ValueType, "SharePoint", sPClaim2.OriginalIssuer));
		}
		else
		{
			ULS.SendTraceTag(22947462u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Skpped adding everyone claim.");
		}
		return list;
	}

	internal static void ConfigureTokenHandlerCollection(SPSecurityTokenServiceManager manager, SecurityTokenHandlerCollectionManager collectionManager, string key, out SecurityTokenHandlerCollection tokenHandlerCollection)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		bool flag = key == "OnBehalfOf";
		bool flag2 = key == "ActAs";
		SecurityTokenHandlerCollection val;
		if (collectionManager.ContainsKey(key))
		{
			val = collectionManager[key];
		}
		else
		{
			collectionManager[key] = SecurityTokenHandlerCollection.CreateDefaultSecurityTokenHandlerCollection();
			val = collectionManager[key];
		}
		SecurityTokenResolver securityTokenResolver = null;
		val.Configuration.AudienceRestriction.AudienceMode = AudienceUriMode.Never;
		val.Configuration.AudienceRestriction.AllowedAudienceUris.Clear();
		List<SecurityToken> list = new List<SecurityToken>();
		list.Add(new X509SecurityToken(manager.LocalLoginProvider.SigningCertificate));
		if (flag)
		{
			foreach (SPTrustedLoginProvider trustedLoginProvider in manager.TrustedLoginProviders)
			{
				list.Add(new X509SecurityToken(trustedLoginProvider.SigningCertificate));
			}
		}
		securityTokenResolver = SecurityTokenResolver.CreateDefaultSecurityTokenResolver(list.AsReadOnly(), canMatchLocalId: false);
		val.Configuration.IssuerTokenResolver = (SecurityTokenResolver)new IssuerTokenResolver(securityTokenResolver);
		val.Configuration.CertificateValidator = SPCertificateValidator.Default;
		val.AddOrReplace((SecurityTokenHandler)(object)new SPSaml11BaseTokenHandler());
		if (flag)
		{
			val.Configuration.IssuerNameRegistry = SPIssuerNameRegistry.LoginIssuerNameRegistry;
		}
		else if (flag2)
		{
			val.Configuration.IssuerNameRegistry = SPIssuerNameRegistry.ServiceIssuerNameRegistry;
		}
		else
		{
			val.Configuration.IssuerNameRegistry = SPIssuerNameRegistry.LocalIssuerNameRegistry;
		}
		tokenHandlerCollection = val;
	}

	public SPLoginProviderBase GetLoginProviderByName(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentNullException("name");
		}
		if (LocalLoginProviderOrThrow.Name.Equals(name, StringComparison.OrdinalIgnoreCase) || SPApplicationPrincipalName.SharePointApplicationName.Equals(name, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1091087u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManagerExtensions!GetProviderByName: Returning Local Issuer for input {0}", name);
			return LocalLoginProviderOrThrow;
		}
		SPLoginProviderBase providerByName = TrustedLoginProviders.GetProviderByName(name);
		if (null != providerByName)
		{
			ULS.SendTraceTag(2360608u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!GetProviderByName: Returning Trusted Login Provider for input {0}", name);
			return providerByName;
		}
		ULS.SendTraceTag(2360609u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!GetProviderByName: Searching Trusted Security Token Issuers for input {0}", name);
		return TrustedSecurityTokenServices.GetProviderByName(name);
	}

	internal SPTrustedSecurityTokenService GetTrustedSecurityTokenServiceByNameId(string nameId)
	{
		if (string.IsNullOrWhiteSpace(nameId))
		{
			throw new ArgumentNullException("nameId");
		}
		if (LocalLoginProviderOrThrow.IsSelfIssuer && SPTrustedNameIdComparer.Matches(LocalLoginProviderOrThrow.NameId, nameId))
		{
			ULS.SendTraceTag(2360610u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!GetTrustedSecurityTokenServiceByNameId: Returning Local Issuer for input {0}", nameId);
			return LocalLoginProviderOrThrow;
		}
		ULS.SendTraceTag(2360611u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!GetTrustedSecurityTokenServiceByNameId: Searching trusted security token issuers for input {0}", nameId);
		return TrustedSecurityTokenServices.GetProviderByNameId(nameId);
	}
}
