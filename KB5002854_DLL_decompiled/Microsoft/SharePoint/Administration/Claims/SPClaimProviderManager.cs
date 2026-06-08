using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Web.Security;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("7DF3802B-64FF-41a7-8E3C-49EDE6000F0C")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClaimProviderManager : SPPersistedObject, IBackupRestore
{
	internal const string ObjectName = "ClaimProviderManager";

	internal static object lockObj = new object();

	private static readonly Guid s_UseEnhancedUserKeyPipeline = new Guid("88D08A9D-059A-43DC-A8D2-4C578BA7E98F");

	[Persisted]
	private List<SPClaimProviderDefinition> m_ClaimProviders;

	[Persisted]
	private string m_HierarchyProviderAssemblyName;

	[Persisted]
	private string m_HierarchyProviderTypeName;

	private List<string> m_FarmMembershipProviderNames;

	private List<string> m_FarmRoleManagerNames;

	private bool m_hierarchyProviderLoaded;

	private SPClaimHierarchyProvider m_hierarchyProvider;

	private Dictionary<string, SPClaimProvider> m_EnabledAndTrustedClaimProviderByName;

	private Dictionary<string, SPClaimProviderDefinition> m_EnabledClaimProviderByName;

	private Dictionary<string, SPClaimProvider> EnabledAndTrustedClaimProvidersByName
	{
		get
		{
			if (m_EnabledAndTrustedClaimProviderByName != null)
			{
				return m_EnabledAndTrustedClaimProviderByName;
			}
			lock (lockObj)
			{
				if (m_EnabledAndTrustedClaimProviderByName == null)
				{
					Dictionary<string, SPClaimProvider> dictionary = new Dictionary<string, SPClaimProvider>();
					foreach (SPClaimProviderDefinition claimProvider in m_ClaimProviders)
					{
						if (!claimProvider.IsEnabled)
						{
							ULS.SendTraceTag(5326100u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Claim provider is not enabled so skipping. Type '{0}'", claimProvider.TypeName);
						}
						else if (dictionary.ContainsKey(claimProvider.ClaimProvider.Name))
						{
							ULS.SendTraceTag(5326101u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Claim provider is using a name that is already in use. Type '{0}', Name: '{1}'", claimProvider.TypeName, claimProvider.ClaimProvider.Name);
						}
						else
						{
							dictionary.Add(claimProvider.ClaimProvider.Name, claimProvider.ClaimProvider);
						}
					}
					SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
					foreach (SPTrustedLoginProvider trustedLoginProvider in local.TrustedLoginProviders)
					{
						if (trustedLoginProvider.ClaimProvider == null)
						{
							ULS.SendTraceTag(5326102u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Login provider does not have claim provider. Name '{0}'", trustedLoginProvider.Name);
						}
						else if (dictionary.ContainsKey(trustedLoginProvider.ClaimProvider.Name) && !(trustedLoginProvider.ClaimProvider is SPTrustedClaimProvider) && dictionary[trustedLoginProvider.ClaimProvider.Name].GetType() == trustedLoginProvider.ClaimProvider.GetType())
						{
							ULS.SendTraceTag(5326103u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Login provider is using an existing claim provider. Name '{0}'", trustedLoginProvider.Name);
						}
						else
						{
							dictionary.Add(trustedLoginProvider.ClaimProvider.Name, trustedLoginProvider.ClaimProvider);
						}
					}
					m_EnabledAndTrustedClaimProviderByName = dictionary;
				}
			}
			return m_EnabledAndTrustedClaimProviderByName;
		}
	}

	private Dictionary<string, SPClaimProviderDefinition> EnabledClaimProvidersByName
	{
		get
		{
			if (m_EnabledClaimProviderByName != null)
			{
				return m_EnabledClaimProviderByName;
			}
			lock (lockObj)
			{
				if (m_EnabledClaimProviderByName == null)
				{
					Dictionary<string, SPClaimProviderDefinition> dictionary = new Dictionary<string, SPClaimProviderDefinition>();
					foreach (SPClaimProviderDefinition claimProvider in m_ClaimProviders)
					{
						if (claimProvider.IsEnabled)
						{
							dictionary.Add(claimProvider.ClaimProvider.Name, claimProvider);
						}
					}
					m_EnabledClaimProviderByName = dictionary;
				}
			}
			return m_EnabledClaimProviderByName;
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

	internal IEnumerable<string> EnabledClaimProviderNames
	{
		get
		{
			foreach (SPClaimProvider provider in GetEnabledClaimProviders())
			{
				yield return provider.Name;
			}
		}
	}

	internal SPClaimHierarchyProvider HierarchyProvider
	{
		get
		{
			if (!m_hierarchyProviderLoaded)
			{
				if (!string.IsNullOrEmpty(m_HierarchyProviderAssemblyName) && !string.IsNullOrEmpty(m_HierarchyProviderTypeName))
				{
					Type claimHierarchyProviderType = GetClaimHierarchyProviderType(m_HierarchyProviderAssemblyName, m_HierarchyProviderTypeName);
					m_hierarchyProvider = (SPClaimHierarchyProvider)Activator.CreateInstance(claimHierarchyProviderType);
				}
				else
				{
					m_hierarchyProvider = null;
				}
				m_hierarchyProviderLoaded = true;
			}
			return m_hierarchyProvider;
		}
	}

	internal List<string> FarmMembershipProviderNames
	{
		get
		{
			if (m_FarmMembershipProviderNames == null)
			{
				RefreshFarmMembershipAndRoleProvidersNames();
			}
			return m_FarmMembershipProviderNames;
		}
	}

	internal List<string> FarmRoleManagerNames
	{
		get
		{
			if (m_FarmRoleManagerNames == null)
			{
				RefreshFarmMembershipAndRoleProvidersNames();
			}
			return m_FarmRoleManagerNames;
		}
	}

	public IEnumerable<SPClaimProviderDefinition> ClaimProviders => m_ClaimProviders;

	public IEnumerable<SPTrustedClaimProvider> TrustedClaimProviders
	{
		get
		{
			SPSecurityTokenServiceManager manager = SPSecurityTokenServiceManager.Local;
			foreach (SPTrustedLoginProvider provider in manager.TrustedLoginProviders)
			{
				if (provider.ClaimProvider != null)
				{
					SPTrustedClaimProvider sPTrustedClaimProvider;
					SPTrustedClaimProvider item = (sPTrustedClaimProvider = provider.ClaimProvider as SPTrustedClaimProvider);
					if (sPTrustedClaimProvider != null)
					{
						yield return item;
					}
				}
			}
		}
	}

	public IEnumerable<string> TrustedClaimProviderMappableClaims
	{
		get
		{
			foreach (string claimType in BasicClaimTypes)
			{
				if (!SPTrustedClaimTypeInformation.IsClaimTypeReserved(claimType))
				{
					yield return claimType;
				}
			}
		}
	}

	public static IEnumerable<string> BasicClaimTypes => SPClaimEncodingManager.ClaimsTypeEncoding.BasicClaimTypes.Values;

	public static IEnumerable<string> BasicClaimValueTypes => SPClaimEncodingManager.ClaimsValueTypeEncoding.BasicClaimValueTypes.Values;

	public static SPClaimProviderManager Local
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
			SPClaimProviderManager sPClaimProviderManager = local.GetObject("ClaimProviderManager", local2.Id, typeof(SPClaimProviderManager)) as SPClaimProviderManager;
			if (null == sPClaimProviderManager)
			{
				throw new InvalidOperationException(SPResource.GetString("NoClaimProviderManagerObject"));
			}
			return sPClaimProviderManager;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPClaimProviderManager()
	{
	}

	internal SPClaimProviderManager(SPPersistedObject parent)
		: base("ClaimProviderManager", parent)
	{
		m_ClaimProviders = new List<SPClaimProviderDefinition>();
		SPClaimProviderDefinition claimProviderDefinition = new SPClaimProviderDefinition(SPResource.GetString("ClaimProvider_System_DisplayName"), SPResource.GetString("ClaimProvider_System_Description"), typeof(SPSystemClaimProvider).Assembly.FullName, typeof(SPSystemClaimProvider).FullName)
		{
			IsEnabled = true,
			IsUsedByDefault = true
		};
		SPClaimProviderDefinition claimProviderDefinition2 = new SPClaimProviderDefinition(SPResource.GetString("ClaimProvider_ActiveDirectory_DisplayName"), SPResource.GetString("ClaimProvider_ActiveDirectory_Description"), typeof(SPActiveDirectoryClaimProvider).Assembly.FullName, typeof(SPActiveDirectoryClaimProvider).FullName)
		{
			IsEnabled = true,
			IsUsedByDefault = false
		};
		SPClaimProviderDefinition claimProviderDefinition3 = new SPClaimProviderDefinition(SPResource.GetString("AllUserClaimProviderName"), SPResource.GetString("AllUserClaimProviderDescription"), typeof(SPAllUserClaimProvider).Assembly.FullName, typeof(SPAllUserClaimProvider).FullName)
		{
			IsEnabled = true,
			IsUsedByDefault = true
		};
		SPClaimProviderDefinition claimProviderDefinition4 = new SPClaimProviderDefinition(SPResource.GetString("ClaimProvider_FormsAuth_DisplayName"), SPResource.GetString("ClaimProvider_FormsAuth_Description"), typeof(SPFormsClaimProvider).Assembly.FullName, typeof(SPFormsClaimProvider).FullName)
		{
			IsEnabled = true,
			IsUsedByDefault = false
		};
		ULS.SendTraceTag(1651338041u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager: Provisioning System Claim Provider.");
		AddClaimProvider(claimProviderDefinition);
		ULS.SendTraceTag(1651338288u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager: Successfully Provisioned System Claim Provider.");
		ULS.SendTraceTag(1685075563u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager: Provisioning Active Directory Provider.");
		AddClaimProvider(claimProviderDefinition2);
		ULS.SendTraceTag(1668231545u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager: Successfully Provisioned Active Directory Provider.");
		ULS.SendTraceTag(1685075564u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager: Provisioning All Users Claim Provider.");
		AddClaimProvider(claimProviderDefinition3);
		ULS.SendTraceTag(1701328432u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderServiceApplication: Provisioning Forms Claim Provider.");
		AddClaimProvider(claimProviderDefinition4);
		ULS.SendTraceTag(1685075565u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager: Successfully Provisioned All Users Claim Provider.");
	}

	private bool IsClaimProviderDefault(string claimProviderName)
	{
		bool result = false;
		if (EnabledClaimProvidersByName.ContainsKey(claimProviderName))
		{
			result = EnabledClaimProvidersByName[claimProviderName].IsUsedByDefault;
		}
		return result;
	}

	private bool IsClaimProviderVisible(string claimProviderName)
	{
		bool result = false;
		if (EnabledClaimProvidersByName.ContainsKey(claimProviderName))
		{
			result = EnabledClaimProvidersByName[claimProviderName].IsVisible;
		}
		return result;
	}

	private bool IsClaimProviderTrusted(string claimProviderName)
	{
		bool result = false;
		if (EnabledAndTrustedClaimProvidersByName.ContainsKey(claimProviderName) && EnabledAndTrustedClaimProvidersByName[claimProviderName] is SPTrustedClaimProvider)
		{
			result = true;
		}
		return result;
	}

	internal static void GetWebApplicationAndZoneForContext(Uri context, out SPWebApplication webApplication, out SPUrlZone? zone)
	{
		SPAlternateUrl alternateUrl = null;
		ISPSiteLookupInfo hostHeaderSiteInfo = null;
		bool lookupRequiredContext = false;
		zone = null;
		webApplication = SPWebApplication.Lookup(SPFarm.Local, context, fallbackToHttpContext: true, out alternateUrl, out hostHeaderSiteInfo, out lookupRequiredContext);
		if (null == webApplication)
		{
			return;
		}
		if (alternateUrl != null)
		{
			zone = alternateUrl.UrlZone;
		}
		else if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenScopePeoplePickerByHNSCZone) && hostHeaderSiteInfo != null)
		{
			SPFarm local = SPFarm.Local;
			try
			{
				SPSiteMultiUrlLookupInfo multiUrlLookupInfoForHostHeaderSite = SPSiteCache.GetMultiUrlLookupInfoForHostHeaderSite(context, local);
				zone = multiUrlLookupInfoForHostHeaderSite.Zone;
				ULS.SendTraceTag(8425954u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Extracted zone from HostHeaderSiteInfo. ContextUri: '{0}', Zone: '{1}'", context, zone.ToString());
			}
			catch (InvalidOperationException)
			{
				ULS.SendTraceTag(8425955u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "HostHeaderSiteInfo is not null but we were unable to find the host header site lookup info. ContextUri: '{0}'", context);
			}
		}
	}

	internal static SPIisSettings GetSettingsForContext(Uri context)
	{
		return GetSettingsForContext(context, fallbackToHttpContext: true);
	}

	internal static SPIisSettings GetSettingsForContext(Uri context, bool fallbackToHttpContext)
	{
		SPWebApplication webApplication = null;
		SPUrlZone zone = SPUrlZone.Default;
		bool lookupRequiredContext = false;
		SPAlternateUrl alternateUrl = null;
		return GetSettingsForContext(context, fallbackToHttpContext, out webApplication, out zone, out lookupRequiredContext, out alternateUrl);
	}

	internal static SPIisSettings GetSettingsForContext(Uri context, out SPWebApplication webApplication, out SPUrlZone zone)
	{
		bool lookupRequiredContext = false;
		SPAlternateUrl alternateUrl = null;
		return GetSettingsForContext(context, fallbackToHttpContext: true, out webApplication, out zone, out lookupRequiredContext, out alternateUrl);
	}

	internal static SPIisSettings GetSettingsForContext(Uri context, bool fallbackToHttpContext, out SPWebApplication webApplication, out SPUrlZone zone)
	{
		bool lookupRequiredContext = false;
		SPAlternateUrl alternateUrl = null;
		return GetSettingsForContext(context, fallbackToHttpContext, out webApplication, out zone, out lookupRequiredContext, out alternateUrl);
	}

	private static SPIisSettings GetSettingsForContext(Uri context, bool fallbackToHttpContext, out SPWebApplication webApplication, out SPUrlZone zone, out bool lookupRequiredContext, out SPAlternateUrl alternateUrl)
	{
		SPIisSettings result = null;
		ISPSiteLookupInfo hostHeaderSiteInfo = null;
		webApplication = SPWebApplication.Lookup(SPFarm.Local, context, fallbackToHttpContext, out alternateUrl, out hostHeaderSiteInfo, out lookupRequiredContext);
		if (alternateUrl != null)
		{
			zone = alternateUrl.UrlZone;
		}
		else if (hostHeaderSiteInfo != null)
		{
			zone = SPSiteCache.LookupZoneForHostHeaderSite(context, SPFarm.Local);
		}
		else
		{
			zone = SPUrlZone.Default;
		}
		if (webApplication != null)
		{
			result = webApplication.GetIisSettingsWithFallback(zone);
		}
		return result;
	}

	internal static Uri GetWebApplicationUriForHttpContext()
	{
		Uri uri = null;
		SPWebApplication webApplication = null;
		SPUrlZone zone = SPUrlZone.Default;
		bool lookupRequiredContext = false;
		SPAlternateUrl alternateUrl = null;
		GetSettingsForContext(SPAlternateUrl.ContextUri, fallbackToHttpContext: true, out webApplication, out zone, out lookupRequiredContext, out alternateUrl);
		if (alternateUrl == null)
		{
			return SPAlternateUrl.Canonicalize(SPAlternateUrl.ContextUri);
		}
		if (lookupRequiredContext)
		{
			return webApplication.GetResponseUri(zone);
		}
		return alternateUrl.Uri;
	}

	private IEnumerable<SPClaimProvider> GetEnabledClaimProviders()
	{
		List<SPClaimProvider> list = new List<SPClaimProvider>();
		foreach (SPClaimProviderDefinition claimProvider in m_ClaimProviders)
		{
			if (claimProvider.IsEnabled)
			{
				list.Add(claimProvider.ClaimProvider);
			}
		}
		return list;
	}

	private IEnumerable<SPClaimProvider> GetEnabledClaimProviders(SPClaimProviderOperationOptions mode)
	{
		List<SPClaimProvider> list = new List<SPClaimProvider>();
		bool flag = SPClaimProviderOperationOptions.OverrideDefaultFlag == (mode & SPClaimProviderOperationOptions.OverrideDefaultFlag);
		bool flag2 = SPClaimProviderOperationOptions.WindowsRequired == (mode & SPClaimProviderOperationOptions.WindowsRequired);
		bool flag3 = SPClaimProviderOperationOptions.OverrideVisibleConfiguration == (mode & SPClaimProviderOperationOptions.OverrideVisibleConfiguration);
		foreach (SPClaimProviderDefinition value in EnabledClaimProvidersByName.Values)
		{
			if (!value.IsEnabled)
			{
				ULS.SendTraceTag(1431313u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Excluding claim provider '{0}' for operation because it isn't enabled.", value.TypeName);
			}
			else if ((flag || value.IsUsedByDefault) && (flag3 || value.IsVisible))
			{
				string text = (value.IsUsedByDefault ? "is default" : "is not default but flag was overriden");
				string text2 = (value.IsVisible ? "is visible" : "is not visible but flag was overriden");
				ULS.SendTraceTag(1431314u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Using claim provider '{0}' for operation because it {1} and it {2}.", value.ClaimProvider.Name, text, text2);
				list.Add(value.ClaimProvider);
			}
			else if (flag2 && string.Equals(SPClaimProviderNames.ActiveDirectory, value.ClaimProvider.Name, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(898133u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Using claim provider '{0}' for operation because windows compatibility is required.", value.ClaimProvider.Name);
				list.Add(value.ClaimProvider);
			}
			else
			{
				string text3 = ((!value.IsUsedByDefault) ? "not default" : string.Empty);
				string text4 = ((!value.IsVisible) ? "not visible" : string.Empty);
				string text5 = text3 + ((!string.IsNullOrEmpty(text3)) ? " and " : string.Empty) + text4;
				ULS.SendTraceTag(1431315u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Excluding claim provider '{0}' for operation because it is {1}.", value.ClaimProvider.Name, text5);
			}
		}
		return list;
	}

	private IEnumerable<SPClaimProvider> GetClaimProvidersByName(IEnumerable<string> providerNames, SPWebApplication webApplication, SPUrlZone? zone, SPClaimProviderOperationOptions mode)
	{
		bool ignoreDefault = SPClaimProviderOperationOptions.OverrideDefaultFlag == (mode & SPClaimProviderOperationOptions.OverrideDefaultFlag);
		bool ignoreContext = SPClaimProviderOperationOptions.OverrideContextRules == (mode & SPClaimProviderOperationOptions.OverrideContextRules);
		bool allZones = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
		bool windowsRequired = SPClaimProviderOperationOptions.WindowsRequired == (mode & SPClaimProviderOperationOptions.WindowsRequired);
		bool ignoreVisible = SPClaimProviderOperationOptions.OverrideVisibleConfiguration == (mode & SPClaimProviderOperationOptions.OverrideVisibleConfiguration);
		SPIisSettings zoneSettings = null;
		if (ignoreContext)
		{
			webApplication = null;
			zone = null;
		}
		if (allZones)
		{
			zone = null;
		}
		if (zone.HasValue && null != webApplication)
		{
			zoneSettings = webApplication.GetIisSettingsWithFallback(zone.Value);
		}
		foreach (string providerName in providerNames)
		{
			if (!EnabledAndTrustedClaimProvidersByName.ContainsKey(providerName))
			{
				continue;
			}
			bool include = false;
			bool isTrusted = IsClaimProviderTrusted(providerName);
			bool isDefault = IsClaimProviderDefault(providerName);
			bool isVisible = IsClaimProviderVisible(providerName);
			if (isDefault && isVisible)
			{
				include = true;
			}
			else if (ignoreDefault && isVisible && !isTrusted)
			{
				include = true;
			}
			else if (ignoreContext)
			{
				include = isTrusted;
			}
			else if (windowsRequired && string.Equals(SPClaimProviderNames.ActiveDirectory, providerName, StringComparison.OrdinalIgnoreCase))
			{
				include = true;
			}
			else if (zoneSettings != null)
			{
				include = (isTrusted || ignoreVisible || isVisible) && zoneSettings.IsClaimProviderConfigured(providerName);
			}
			else if (null != webApplication)
			{
				foreach (SPIisSettings value in webApplication.IisSettings.Values)
				{
					if ((isTrusted || ignoreVisible || isVisible) && value.IsClaimProviderConfigured(providerName))
					{
						include = true;
						break;
					}
				}
			}
			if (include)
			{
				yield return EnabledAndTrustedClaimProvidersByName[providerName];
			}
		}
	}

	private void AddClaimProviderToOutputSet(string claimProviderName, bool ignoreVisibleFlag, HashSet<SPClaimProvider> outputSet)
	{
		if (EnabledClaimProvidersByName.ContainsKey(claimProviderName))
		{
			SPClaimProviderDefinition sPClaimProviderDefinition = EnabledClaimProvidersByName[claimProviderName];
			if (ignoreVisibleFlag || sPClaimProviderDefinition.IsVisible)
			{
				outputSet.Add(sPClaimProviderDefinition.ClaimProvider);
			}
		}
		else if (EnabledAndTrustedClaimProvidersByName.ContainsKey(claimProviderName))
		{
			outputSet.Add(EnabledAndTrustedClaimProvidersByName[claimProviderName]);
		}
	}

	private void GetClaimProvidersForZone(SPIisSettings zoneSettings, bool ignoreDefault, bool ignoreVisibleFlag, HashSet<SPClaimProvider> outputSet)
	{
		SPTrustedAuthenticationProvider sPTrustedAuthenticationProvider = null;
		if (zoneSettings.ClaimsAuthenticationProviders != null)
		{
			foreach (SPAuthenticationProvider claimsAuthenticationProvider in zoneSettings.ClaimsAuthenticationProviders)
			{
				if (claimsAuthenticationProvider.ClaimProviderName == null)
				{
					if (claimsAuthenticationProvider is SPTrustedAuthenticationProvider sPTrustedAuthenticationProvider2)
					{
						outputSet.Add(sPTrustedAuthenticationProvider2.LoginProvider.ClaimProvider);
					}
				}
				else if (!ignoreDefault)
				{
					AddClaimProviderToOutputSet(claimsAuthenticationProvider.ClaimProviderName, ignoreVisibleFlag, outputSet);
				}
			}
		}
		if (ignoreDefault || zoneSettings.ClaimsProviders == null)
		{
			return;
		}
		foreach (string claimsProvider in zoneSettings.ClaimsProviders)
		{
			AddClaimProviderToOutputSet(claimsProvider, ignoreVisibleFlag, outputSet);
		}
	}

	private IEnumerable<SPClaimProvider> GetClaimProviders(SPWebApplication webApplication, SPUrlZone? zone, SPClaimProviderOperationOptions mode)
	{
		bool ignoreDefault = SPClaimProviderOperationOptions.OverrideDefaultFlag == (mode & SPClaimProviderOperationOptions.OverrideDefaultFlag);
		bool flag = SPClaimProviderOperationOptions.OverrideContextRules == (mode & SPClaimProviderOperationOptions.OverrideContextRules);
		bool flag2 = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
		bool ignoreVisibleFlag = SPClaimProviderOperationOptions.OverrideVisibleConfiguration == (mode & SPClaimProviderOperationOptions.OverrideVisibleConfiguration);
		HashSet<SPClaimProvider> hashSet = null;
		SPIisSettings sPIisSettings = null;
		if (flag)
		{
			webApplication = null;
			zone = null;
		}
		if (flag2)
		{
			zone = null;
		}
		if (zone.HasValue && null != webApplication)
		{
			sPIisSettings = webApplication.GetIisSettingsWithFallback(zone.Value);
		}
		hashSet = new HashSet<SPClaimProvider>(GetEnabledClaimProviders(mode));
		if (flag)
		{
			SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
			foreach (SPTrustedLoginProvider trustedLoginProvider in local.TrustedLoginProviders)
			{
				if (trustedLoginProvider.ClaimProvider != null)
				{
					hashSet.Add(trustedLoginProvider.ClaimProvider);
				}
			}
		}
		else if (sPIisSettings != null)
		{
			GetClaimProvidersForZone(sPIisSettings, ignoreDefault, ignoreVisibleFlag, hashSet);
		}
		else if (null != webApplication)
		{
			foreach (SPIisSettings value in webApplication.IisSettings.Values)
			{
				GetClaimProvidersForZone(value, ignoreDefault, ignoreVisibleFlag, hashSet);
			}
		}
		return hashSet;
	}

	private void RefreshFarmMembershipAndRoleProvidersNames()
	{
		SPWebService value = SPFarm.Local.Services.GetValue<SPWebService>();
		m_FarmMembershipProviderNames = new List<string>();
		m_FarmRoleManagerNames = new List<string>();
		if (!(null != value))
		{
			return;
		}
		foreach (SPWebApplication webApplication in value.WebApplications)
		{
			foreach (SPIisSettings value2 in webApplication.IisSettings.Values)
			{
				if (value2 != null && value2.UseClaimsAuthentication && value2.UseFormsClaimsAuthenticationProvider)
				{
					if (!string.IsNullOrEmpty(value2.FormsClaimsAuthenticationProvider.MembershipProvider))
					{
						m_FarmMembershipProviderNames.Add(value2.FormsClaimsAuthenticationProvider.MembershipProvider);
					}
					if (!string.IsNullOrEmpty(value2.FormsClaimsAuthenticationProvider.RoleProvider))
					{
						m_FarmRoleManagerNames.Add(value2.FormsClaimsAuthenticationProvider.RoleProvider);
					}
				}
			}
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("ClaimProviderManagerTypeName"));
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
		SPClaimProviderManager sPClaimProviderManager = args.Self.IBackupRestore as SPClaimProviderManager;
		SPClaimProviderManager local2 = Local;
		bool result = true;
		if (local2 == null)
		{
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ClaimsBRClaimsProviderManagerNotFound"));
			args.ChangePersistedObjectParentId(local.Id);
			sPClaimProviderManager.Update();
		}
		else
		{
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ClaimsBRClaimsProviderManagerFoundAndOverwritten"));
			if (sPClaimProviderManager != null)
			{
				foreach (SPClaimProviderDefinition claimProvider in sPClaimProviderManager.ClaimProviders)
				{
					if (local2.GetClaimProvider(claimProvider.ClaimProvider.Name) != null)
					{
						local2.DeleteClaimProvider(claimProvider.ClaimProvider.Name);
					}
				}
			}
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

	internal void UpdateClaimHierarchyProviderInfo(string assemblyName, string typeName)
	{
		if (assemblyName == null)
		{
			throw new ArgumentNullException("assemblyName");
		}
		if (string.IsNullOrEmpty(assemblyName))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "assemblyName");
		}
		if (typeName == null)
		{
			throw new ArgumentNullException("typeName");
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "typeName");
		}
		m_hierarchyProviderLoaded = false;
		m_HierarchyProviderAssemblyName = assemblyName;
		m_HierarchyProviderTypeName = typeName;
		if (HierarchyProvider == null)
		{
			throw new SPClaimProviderException(SPResource.GetString("ClaimHiearchyProviderExceptionErrorLoading", typeName, assemblyName));
		}
	}

	internal void ResetClaimHierarchyProvider()
	{
		m_hierarchyProviderLoaded = false;
		m_HierarchyProviderAssemblyName = string.Empty;
		m_HierarchyProviderTypeName = string.Empty;
	}

	internal static bool IsIdentityClaim(string claimType, string claimOriginalIssuer)
	{
		if (string.IsNullOrEmpty(claimType))
		{
			throw new ArgumentNullException("claimType");
		}
		if (string.IsNullOrEmpty(claimOriginalIssuer))
		{
			throw new ArgumentNullException("claimOriginalIssuer");
		}
		bool result = false;
		SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(claimOriginalIssuer);
		if (SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claimType) && (SPOriginalIssuerType.Windows == issuerType || SPOriginalIssuerType.Forms == issuerType))
		{
			result = true;
		}
		else if (SPOriginalIssuerType.TrustedProvider == issuerType)
		{
			string text = null;
			SPSecurityTokenServiceManager sPSecurityTokenServiceManager = null;
			SPLoginProviderBase sPLoginProviderBase = null;
			if ((text = SPOriginalIssuers.GetIssuerIdentifier(claimOriginalIssuer)) != null && !string.IsNullOrEmpty(text) && !(null == (sPSecurityTokenServiceManager = SPSecurityTokenServiceManager.Local)) && !(null == (sPLoginProviderBase = sPSecurityTokenServiceManager.GetLoginProviderByName(text))) && SPClaimTypes.Equals(sPLoginProviderBase.IdentityClaimTypeInformation.MappedClaimType, claimType))
			{
				result = true;
			}
		}
		return result;
	}

	internal bool IsClaimProviderNameInUse(string name, out SPClaimProvider claimProvider)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		bool flag = false;
		claimProvider = null;
		foreach (SPClaimProviderDefinition claimProvider2 in m_ClaimProviders)
		{
			if (string.Equals(claimProvider2.ClaimProvider.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
				claimProvider = claimProvider2.ClaimProvider;
				break;
			}
		}
		if (!flag)
		{
			SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
			foreach (SPTrustedLoginProvider trustedLoginProvider in local.TrustedLoginProviders)
			{
				if (trustedLoginProvider.ClaimProvider != null && string.Equals(trustedLoginProvider.ClaimProvider.Name, name, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					claimProvider = trustedLoginProvider.ClaimProvider;
					break;
				}
			}
		}
		if (!flag && name.StartsWith(SPClaimHierarchyProvider.ProviderNamePrefix, StringComparison.OrdinalIgnoreCase))
		{
			flag = true;
		}
		return flag;
	}

	internal void ForceRefreshFarmMembershipAndRoleProvidersNames()
	{
		m_FarmMembershipProviderNames = null;
		m_FarmRoleManagerNames = null;
		int num = 0;
		while (num < 2)
		{
			num++;
			try
			{
				base.Update();
				break;
			}
			catch (SPUpdatedConcurrencyException)
			{
			}
		}
	}

	internal IEnumerable<string> GetFormsAuthClaimProvidersNamesForContext(Uri context, SPClaimProviderOperationOptions mode, string roleProviderName)
	{
		bool flag = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
		SPWebApplication webApplication = null;
		SPUrlZone? zone = null;
		SPIisSettings sPIisSettings = null;
		HashSet<string> hashSet = new HashSet<string>();
		GetWebApplicationAndZoneForContext(context, out webApplication, out zone);
		if (flag)
		{
			zone = null;
		}
		if (zone.HasValue && null != webApplication)
		{
			sPIisSettings = webApplication.GetIisSettingsWithFallback(zone.Value);
		}
		if (sPIisSettings != null)
		{
			SPFormsAuthenticationProvider formsClaimsAuthenticationProvider = sPIisSettings.FormsClaimsAuthenticationProvider;
			if (formsClaimsAuthenticationProvider != null && !string.IsNullOrEmpty(formsClaimsAuthenticationProvider.ClaimProviderName) && (string.IsNullOrEmpty(roleProviderName) || string.Equals(roleProviderName, formsClaimsAuthenticationProvider.RoleProvider, StringComparison.OrdinalIgnoreCase)))
			{
				hashSet.Add(formsClaimsAuthenticationProvider.ClaimProviderName);
			}
		}
		else if (null != webApplication)
		{
			foreach (SPIisSettings value in webApplication.IisSettings.Values)
			{
				SPFormsAuthenticationProvider formsClaimsAuthenticationProvider2 = value.FormsClaimsAuthenticationProvider;
				if (formsClaimsAuthenticationProvider2 != null && !string.IsNullOrEmpty(formsClaimsAuthenticationProvider2.ClaimProviderName) && (string.IsNullOrEmpty(roleProviderName) || string.Equals(roleProviderName, formsClaimsAuthenticationProvider2.RoleProvider, StringComparison.OrdinalIgnoreCase)))
				{
					hashSet.Add(formsClaimsAuthenticationProvider2.ClaimProviderName);
				}
			}
		}
		return hashSet;
	}

	internal IEnumerable<string> GetClaimProviderNamesForContext(Uri context, SPClaimProviderOperationOptions mode)
	{
		foreach (SPClaimProvider provider in GetClaimProvidersForContext(context, mode, null))
		{
			yield return provider.Name;
		}
	}

	internal IEnumerable<string> GetClaimProviderNamesForContext(Uri context, SPClaimProviderOperationOptions mode, IEnumerable<string> providerNames)
	{
		foreach (SPClaimProvider provider in GetClaimProvidersForContext(context, mode, providerNames))
		{
			yield return provider.Name;
		}
	}

	internal IEnumerable<SPClaimProvider> GetClaimProvidersForContext(Uri context)
	{
		return GetClaimProvidersForContext(context, SPClaimProviderOperationOptions.None, null);
	}

	internal IEnumerable<SPClaimProvider> GetClaimProvidersForContext(Uri context, SPClaimProviderOperationOptions mode, IEnumerable<string> providerNames)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		IEnumerable<SPClaimProvider> enumerable = null;
		SPWebApplication webApplication = null;
		SPUrlZone? zone = null;
		GetWebApplicationAndZoneForContext(context, out webApplication, out zone);
		if (providerNames != null)
		{
			return GetClaimProvidersByName(providerNames, webApplication, zone, mode);
		}
		return GetClaimProviders(webApplication, zone, mode);
	}

	internal static SPClaim GetProviderUserKeyClaim(IClaimsIdentity claimsIdentity, SPClaim loginClaim)
	{
		if (loginClaim == null)
		{
			ULS.SendTraceTag(8978584u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Incoming claim is null.");
			throw new ArgumentNullException("loginClaim");
		}
		if (!IsIdentityClaim(loginClaim.ClaimType, loginClaim.OriginalIssuer))
		{
			ULS.SendTraceTag(5326104u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Incoming claim is not identity claim. {0}.", loginClaim.ToString());
			throw new ArgumentException(null, "loginClaim");
		}
		SPClaim sPClaim = null;
		if (!SPKillSwitch.IsActivated(s_UseEnhancedUserKeyPipeline, "6/28/2017", "Replacing flight with killswitch."))
		{
			sPClaim = SPClaimUserKeyUtility.GetUserKeyClaim(claimsIdentity, loginClaim);
		}
		else
		{
			ULS.SendTraceTag(21764101u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Old flighted code call that should not happen.");
			sPClaim = loginClaim;
			if (SPOriginalIssuers.GetIssuerType(loginClaim.OriginalIssuer) == SPOriginalIssuerType.Windows)
			{
				string text = null;
				if (claimsIdentity != null)
				{
					Claim singleClaim = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.PrimarySid);
					if (singleClaim != null)
					{
						text = singleClaim.Value;
					}
				}
				if (text == null && SPClaimTypes.Equals(SPClaimTypes.UserLogonName, loginClaim.ClaimType))
				{
					try
					{
						text = new NTAccount(loginClaim.Value).Translate(typeof(SecurityIdentifier)).Value;
					}
					catch (IdentityNotMappedException innerEx)
					{
						throw new SPException(SPResource.GetString("PolicyUserNotFound"), innerEx);
					}
				}
				sPClaim = new SPClaim(SPClaimTypes.PrimarySid, text, SPClaimValueTypes.String, loginClaim.OriginalIssuer);
			}
			else if (SPOriginalIssuers.GetIssuerType(loginClaim.OriginalIssuer) == SPOriginalIssuerType.Forms)
			{
				if (SPWebService.ContentService.MembershipUserKeyType == SPMembershipUserKeyType.ProviderUserKey)
				{
					sPClaim = GetProviderUserKeyClaimForForms(claimsIdentity, loginClaim, sPClaim);
				}
			}
			else if (SPOriginalIssuers.GetIssuerType(loginClaim.OriginalIssuer) == SPOriginalIssuerType.TrustedProvider)
			{
				sPClaim = GetProviderUserKeyClaimForTrustedUser(claimsIdentity, loginClaim);
				if (sPClaim == null)
				{
					sPClaim = loginClaim;
				}
			}
		}
		return sPClaim;
	}

	internal static SPTrustedLoginProvider GetValidTrustedLoginProvider(string trustedLoginProviderName)
	{
		if (trustedLoginProviderName == null)
		{
			throw new ArgumentNullException("trustedLoginProviderName");
		}
		SPTrustedLoginProvider sPTrustedLoginProvider = null;
		if (null == (sPTrustedLoginProvider = SPSecurityTokenServiceManager.Local.TrustedLoginProviders[trustedLoginProviderName]))
		{
			ULS.SendTraceTag(5326105u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Trusted provider is missing. Provider: '{0}'", trustedLoginProviderName);
			sPTrustedLoginProvider = null;
		}
		else if (sPTrustedLoginProvider.ClaimProvider == null)
		{
			ULS.SendTraceTag(5326106u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not get claim provider for trusted provider. Provider: '{0}'", trustedLoginProviderName);
			sPTrustedLoginProvider = null;
		}
		else if (sPTrustedLoginProvider.IdentityClaimTypeInformation == null)
		{
			ULS.SendTraceTag(5326107u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Trusted provider does not have identity claim information. Provider: '{0}'", trustedLoginProviderName);
			sPTrustedLoginProvider = null;
		}
		else
		{
			ULS.SendTraceTag(5326108u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Found valid trusted provider. Provider: '{0}'", trustedLoginProviderName);
		}
		return sPTrustedLoginProvider;
	}

	private static SPClaim GetProviderUserKeyClaimForForms(IClaimsIdentity claimsIdentity, SPClaim loginClaim, SPClaim result)
	{
		Claim val = null;
		if (claimsIdentity != null && (val = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.ProviderUserKey, loginClaim.OriginalIssuer)) != null)
		{
			result = val.CreateSPClaim();
		}
		else
		{
			string issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(loginClaim.OriginalIssuer);
			MembershipProvider membershipProvider = Membership.Providers[issuerIdentifier];
			if (membershipProvider != null)
			{
				using (CreateClaimOperationContextScopeOrDefault())
				{
					MembershipUser user = membershipProvider.GetUser(loginClaim.Value, userIsOnline: false);
					if (user != null)
					{
						result = new SPClaim(SPClaimTypes.ProviderUserKey, user.ProviderUserKey.ToString(), SPClaimValueTypes.String, loginClaim.OriginalIssuer);
					}
					else
					{
						ULS.SendTraceTag(1764781421u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Error loading the ProviderUserKey for user '{0}', falling back to reusing username.", loginClaim.Value);
					}
				}
			}
			else
			{
				SPUserUtility.ReportMissingProvider(issuerIdentifier, isRole: false);
			}
		}
		return result;
	}

	private static SPClaimsOperationContextScope CreateClaimOperationContextScopeOrDefault()
	{
		SPClaimsOperationContextScope result = null;
		try
		{
			SPSite sPSite = null;
			if (SPClaimsOperationContext.Current != null)
			{
				ULS.SendTraceTag(4486051u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since there is one on the thread already. Uri: '{0}'", SPClaimsOperationContext.Current.Uri);
			}
			else if (!SPContext.IsCurrentContextInitialized || SPContext.Current == null || (sPSite = SPContext.Current.Site) == null)
			{
				ULS.SendTraceTag(4486080u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since SPContext.Current.Site is null");
			}
			else
			{
				ULS.SendTraceTag(4486081u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Creating SPClaimsOperationContext using Site '{0}' since SPContext.Current.Site is not null", sPSite.PrimaryUri);
				result = new SPClaimsOperationContextScope(SPClaimsOperationContext.Create(sPSite));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4486082u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't create claims operation from claims identity. Exception: {0}", ex);
		}
		return result;
	}

	private static SPClaim GetProviderUserKeyClaimForTrustedUser(IClaimsIdentity claimsIdentity, SPClaim userIdentityClaim)
	{
		if (userIdentityClaim == null)
		{
			throw new ArgumentNullException("userIdentityClaim");
		}
		SPClaim sPClaim = null;
		string text = null;
		SPTrustedLoginProvider sPTrustedLoginProvider = null;
		Claim val = null;
		string text2 = null;
		string text3 = null;
		if (SPOriginalIssuerType.TrustedProvider != SPOriginalIssuers.GetIssuerType(userIdentityClaim.OriginalIssuer))
		{
			ULS.SendTraceTag(5326109u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "User is not a trusted user. User: '{0}'", userIdentityClaim.Value);
		}
		else if ((text = SPOriginalIssuers.GetIssuerIdentifier(userIdentityClaim.OriginalIssuer)) == null || string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(5326110u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Missing the trusted provider name for user. User: '{0}'.", userIdentityClaim.Value);
		}
		else if (!(null == (sPTrustedLoginProvider = GetValidTrustedLoginProvider(text))))
		{
			if (!sPTrustedLoginProvider.ClaimProvider.SupportsUserKey)
			{
				ULS.SendTraceTag(5326111u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Claim provider does not support user keys. Claim Provider: '{0}'", sPTrustedLoginProvider.ClaimProvider.Name);
			}
			else if ((text2 = sPTrustedLoginProvider.ClaimProvider.GetClaimTypeForUserKey()) == null || string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(5326112u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Claim provider is not reporting a claim type of user keys. Claim Provider: '{0}'", sPTrustedLoginProvider.ClaimProvider.Name);
			}
			else if ((text3 = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, sPTrustedLoginProvider.Name)) == null)
			{
				ULS.SendTraceTag(5326113u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Could not build original issue for claim provider with name '{0}'.", sPTrustedLoginProvider.ClaimProvider.Name);
			}
			else if (claimsIdentity != null && (val = claimsIdentity.Claims.GetSingleClaim(text2, text3)) != null && !string.IsNullOrEmpty(val.Value))
			{
				ULS.SendTraceTag(5326114u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Getting user key for trusted user '{0}' from claims identity.", userIdentityClaim.Value);
				sPClaim = val.CreateSPClaim();
				ULS.SendTraceTag(5326115u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Got user key '{0}' for trusted user '{1}' from claims identity.", sPClaim.Value, userIdentityClaim.Value);
			}
			else if ((sPClaim = sPTrustedLoginProvider.ClaimProvider.UserKeyForEntity(userIdentityClaim)) == null)
			{
				ULS.SendTraceTag(5326144u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Error loading the ProviderUserKey for user '{0}', falling back to reusing username.", userIdentityClaim.Value);
			}
			else
			{
				ULS.SendTraceTag(5326145u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Got user key '{0}' for trusted user '{1}' from custom claim provider '{2}'.", sPClaim.Value, userIdentityClaim.Value, sPTrustedLoginProvider.ClaimProviderName);
			}
		}
		return sPClaim;
	}

	internal static SPClaim GetProviderUserKeyClaim(SPClaim identityToGetKeyFor)
	{
		if (identityToGetKeyFor == null)
		{
			throw new ArgumentNullException("identityToGetKeyFor");
		}
		if (!IsIdentityClaim(identityToGetKeyFor.ClaimType, identityToGetKeyFor.OriginalIssuer))
		{
			throw new ArgumentException(null, "identityToGetKeyFor");
		}
		IClaimsIdentity val = null;
		Claim val2 = null;
		if ((HttpContext.Current == null || HttpContext.Current.User == null || (val = (IClaimsIdentity)/*isinst with value type is only supported in some contexts*/) == null || (val2 = val.Claims.GetSingleClaim(identityToGetKeyFor.ClaimType, identityToGetKeyFor.OriginalIssuer)) == null || !string.Equals(val2.Value, identityToGetKeyFor.Value, StringComparison.OrdinalIgnoreCase)) && (Thread.CurrentPrincipal == null || (val = (IClaimsIdentity)/*isinst with value type is only supported in some contexts*/) == null || (val2 = val.Claims.GetSingleClaim(identityToGetKeyFor.ClaimType, identityToGetKeyFor.OriginalIssuer)) == null || !string.Equals(val2.Value, identityToGetKeyFor.Value, StringComparison.OrdinalIgnoreCase)))
		{
			val = null;
		}
		return GetProviderUserKeyClaim(val, identityToGetKeyFor);
	}

	internal static string GetProviderUserKey(IClaimsIdentity claimsIdentity, string encodedIdentityClaimSuffix)
	{
		if (string.IsNullOrEmpty(encodedIdentityClaimSuffix))
		{
			throw new ArgumentNullException("encodedIdentityClaimSuffix");
		}
		SPClaim loginClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(encodedIdentityClaimSuffix);
		SPClaim providerUserKeyClaim = GetProviderUserKeyClaim(claimsIdentity, loginClaim);
		return SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(providerUserKeyClaim.ClaimType, providerUserKeyClaim.Value, providerUserKeyClaim.ValueType, providerUserKeyClaim.OriginalIssuer);
	}

	internal static string GetProviderUserKey(string encodedIdentityClaimSuffix)
	{
		if (string.IsNullOrEmpty(encodedIdentityClaimSuffix))
		{
			throw new ArgumentNullException("encodedIdentityClaimSuffix");
		}
		IClaimsIdentity val = null;
		if ((HttpContext.Current == null || HttpContext.Current.User == null || (val = (IClaimsIdentity)/*isinst with value type is only supported in some contexts*/) == null || ((IIdentity)val).Name == null || !string.Equals(encodedIdentityClaimSuffix, ((IIdentity)val).Name, StringComparison.OrdinalIgnoreCase)) && (Thread.CurrentPrincipal == null || (val = (IClaimsIdentity)/*isinst with value type is only supported in some contexts*/) == null || ((IIdentity)val).Name == null || !string.Equals(encodedIdentityClaimSuffix, ((IIdentity)val).Name, StringComparison.OrdinalIgnoreCase)))
		{
			val = null;
		}
		return GetProviderUserKey(val, encodedIdentityClaimSuffix);
	}

	public static string EncodeProviderUserKey(SPOriginalIssuerType originalIssuerType, string originalIssuerIdentifier, string providerUserKeyValue)
	{
		if (providerUserKeyValue == null)
		{
			throw new ArgumentNullException("providerUserKeyValue");
		}
		if (string.IsNullOrWhiteSpace(providerUserKeyValue))
		{
			throw new ArgumentException(null, "providerUserKeyValue");
		}
		SPClaim sPClaim = null;
		switch (originalIssuerType)
		{
		case SPOriginalIssuerType.Windows:
			sPClaim = new SPClaim(SPClaimTypes.PrimarySid, providerUserKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
			break;
		case SPOriginalIssuerType.Forms:
			sPClaim = new SPClaim(SPClaimTypes.ProviderUserKey, providerUserKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
			break;
		case SPOriginalIssuerType.TrustedProvider:
		{
			if (string.IsNullOrWhiteSpace(originalIssuerIdentifier))
			{
				break;
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenTrustedProviderEncodeUserKeyFix))
			{
				sPClaim = GetProviderUserKeyOrIdentifierClaimForTrustedProvider(originalIssuerIdentifier, providerUserKeyValue);
				break;
			}
			ULS.SendTraceTag(3526932u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "EncodeProviderUserKey: Proceeded since originalIssuerIdentifier has a value '{0}'", originalIssuerIdentifier);
			SPTrustedLoginProvider sPTrustedLoginProvider = SPSecurityTokenServiceManager.Local.TrustedLoginProviders[originalIssuerIdentifier];
			if (sPTrustedLoginProvider != null)
			{
				if (sPTrustedLoginProvider.ClaimProviderName != null)
				{
					ULS.SendTraceTag(3526933u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "EncodeProviderUserKey: Trusted provider '{0}' has a custom claim provider registered with name '{1}'. Will use it to try to encode provider user key.", originalIssuerIdentifier, sPTrustedLoginProvider.ClaimProviderName);
					SPClaimProviderDefinition claimProvider = Local.GetClaimProvider(sPTrustedLoginProvider.ClaimProviderName);
					if (claimProvider != null)
					{
						SPClaimProvider claimProvider2 = claimProvider.ClaimProvider;
						if (claimProvider2.SupportsUserKey)
						{
							sPClaim = new SPClaim(claimProvider2.GetClaimTypeForUserKey(), providerUserKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
						}
					}
				}
				else
				{
					ULS.SendTraceTag(3526934u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "EncodeProviderUserKey: No custom claim provider registered for trusted login provider '{0}', reverting to mapped identity claim", originalIssuerIdentifier);
					string mappedClaimType = sPTrustedLoginProvider.IdentityClaimTypeInformation.MappedClaimType;
					sPClaim = new SPClaim(mappedClaimType, providerUserKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
				}
			}
			else
			{
				ULS.SendTraceTag(3526935u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "EncodeProviderUserKey: Invalid trusted login provider name '{0}'", originalIssuerIdentifier);
			}
			break;
		}
		}
		if (sPClaim != null)
		{
			ULS.SendTraceTag(3526936u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "EncodeProviderUserKey: Created claim '{0}'. Returning an encoded membership value.", sPClaim);
			return SPClaimEncodingManager.ConvertClaimToMembership(sPClaim.ClaimType, sPClaim.Value, sPClaim.ValueType, sPClaim.OriginalIssuer).ToLowerInvariant();
		}
		ULS.SendTraceTag(2134106u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "EncodeProviderUserKey couldn't encode provider user key for input [originalIssuerType:'{0}'] [originalIssuerIdentifier:'{1}'] [providerUserKeyValue:'{2}']", originalIssuerType, originalIssuerIdentifier, providerUserKeyValue);
		return string.Empty;
	}

	private static SPClaim GetProviderUserKeyOrIdentifierClaimForTrustedProvider(string originalIssuerIdentifier, string providerUserKeyValue)
	{
		if (string.IsNullOrWhiteSpace(originalIssuerIdentifier))
		{
			ULS.SendTraceTag(8196495u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "GetProviderUserKeyOrIdentifierClaimForTrustedProvider: originalIssuerIdentifier is null or empty.");
			throw new ArgumentNullException("originalIssuerIdentifier");
		}
		if (string.IsNullOrWhiteSpace(providerUserKeyValue))
		{
			ULS.SendTraceTag(8196496u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "GetProviderUserKeyOrIdentifierClaimForTrustedProvider: providerUserKeyValue is null or empty.");
			throw new ArgumentNullException("providerUserKeyValue");
		}
		SPClaim sPClaim = null;
		SPClaimProvider sPClaimProvider = null;
		SPTrustedLoginProvider sPTrustedLoginProvider = SPSecurityTokenServiceManager.Local.TrustedLoginProviders[originalIssuerIdentifier];
		if (sPTrustedLoginProvider == null)
		{
			ULS.SendTraceTag(8196497u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not retrieve the SPTrustedLoginProvider with identifier '{0}'", originalIssuerIdentifier);
		}
		else if ((sPClaimProvider = sPTrustedLoginProvider.ClaimProvider) != null)
		{
			if (sPClaimProvider.SupportsUserKey)
			{
				sPClaim = new SPClaim(sPClaimProvider.GetClaimTypeForUserKey(), providerUserKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, originalIssuerIdentifier));
			}
			else if (sPTrustedLoginProvider.HasClaimTypeInformation)
			{
				ULS.SendTraceTag(8196498u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "GetProviderUserKeyOrIdentifierClaimForTrustedProvider: Custom claim provider does not support UserKey.  Attempting to encode identity claim.");
				sPClaim = EncodeTrustedProviderIdentityClaim(providerUserKeyValue, sPTrustedLoginProvider);
			}
		}
		else
		{
			ULS.SendTraceTag(8196499u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "GetProviderUserKeyOrIdentifierClaimForTrustedProvider: Trying to use the provided claim type information to encode provider user key.");
			sPClaim = EncodeTrustedProviderIdentityClaim(providerUserKeyValue, sPTrustedLoginProvider);
			if (sPClaim == null)
			{
				ULS.SendTraceTag(8196500u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "GetProviderUserKeyOrIdentifierClaimForTrustedProvider: Couldn't find a claim provider nor claim type information to encode provider user key.");
			}
		}
		return sPClaim;
	}

	private static SPClaim EncodeTrustedProviderIdentityClaim(string providerUserKeyValue, SPTrustedLoginProvider trustedLoginProvider)
	{
		if (string.IsNullOrEmpty(providerUserKeyValue))
		{
			ULS.SendTraceTag(8196501u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "EncodeTrustedProviderIdentityClaim: providerUserKeyValue is null or empty.");
			throw new ArgumentNullException("providerUserKeyValue");
		}
		if (trustedLoginProvider == null)
		{
			ULS.SendTraceTag(8196502u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "EncodeTrustedProviderIdentityClaim: trustedLoginProvider is null.");
			throw new ArgumentNullException("trustedLoginProvider");
		}
		if (trustedLoginProvider.ClaimProvider != null && trustedLoginProvider.ClaimProvider.SupportsUserKey)
		{
			ULS.SendTraceTag(8196503u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Claim provider '{0}' supports UserKey so we should not be falling back to the identifier claim.", trustedLoginProvider.ClaimProvider.DisplayName);
			throw new InvalidOperationException();
		}
		SPClaim sPClaim = null;
		string name = trustedLoginProvider.Name;
		ULS.SendTraceTag(8196504u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "EncodeTrustedProviderIdentityClaim: Cannot encode UserKey claim for trusted login provider '{0}', reverting to mapped identity claim", name);
		if (trustedLoginProvider.IdentityClaimTypeInformation == null)
		{
			ULS.SendTraceTag(8196505u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "EncodeTrustedProviderIdentityClaim: login provider does not have identity claim type information. LoginProvider: '{0}'", trustedLoginProvider.Name);
		}
		else if (string.IsNullOrEmpty(trustedLoginProvider.IdentityClaimTypeInformation.MappedClaimType))
		{
			ULS.SendTraceTag(8196506u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "EncodeTrustedProviderIdentityClaim: login provider identity claim type information does not have the mapped claim type. LoginProvider: '{0}'", trustedLoginProvider.Name);
		}
		else
		{
			string mappedClaimType = trustedLoginProvider.IdentityClaimTypeInformation.MappedClaimType;
			string text = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, name);
			ULS.SendTraceTag(8196507u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Creating the claim: claimType: '{0}', Value: '{1}', Issuer: '{2}'.", mappedClaimType, providerUserKeyValue, text);
			sPClaim = new SPClaim(mappedClaimType, providerUserKeyValue, SPClaimValueTypes.String, text);
		}
		if (sPClaim == null)
		{
			ULS.SendTraceTag(8196508u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "EncodeTrustedProviderIdentityClaim: Failed to identify and encode the identifier claim.");
		}
		return sPClaim;
	}

	public void AddClaimProvider(SPClaimProviderDefinition claimProviderDefinition)
	{
		if (claimProviderDefinition == null)
		{
			throw new ArgumentNullException("claimProviderDefinition");
		}
		if (!claimProviderDefinition.IsValid)
		{
			throw new ArgumentException(SPResource.GetString("ClaimProviderExceptionNotValidClaimProvider"));
		}
		if (claimProviderDefinition.ClaimProvider.Name.Length > 50)
		{
			throw new ArgumentException(SPResource.GetString("ClaimProviderMaxLength"));
		}
		SPClaimProvider claimProvider = null;
		if (IsClaimProviderNameInUse(claimProviderDefinition.ClaimProvider.Name, out claimProvider))
		{
			SPTrustedClaimProvider sPTrustedClaimProvider = null;
			SPTrustedClaimProviderDefinition sPTrustedClaimProviderDefinition = claimProviderDefinition as SPTrustedClaimProviderDefinition;
			if (claimProvider == null || sPTrustedClaimProviderDefinition == null || !(claimProvider is SPTrustedClaimProvider sPTrustedClaimProvider2) || !string.Equals(sPTrustedClaimProvider2.Name, sPTrustedClaimProviderDefinition.ClaimProvider.Name, StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(SPResource.GetString("ClaimProviderExceptionDuplicateName"));
			}
		}
		m_EnabledAndTrustedClaimProviderByName = null;
		m_EnabledClaimProviderByName = null;
		m_ClaimProviders.Add(claimProviderDefinition);
	}

	public void DeleteClaimProvider(SPClaimProviderDefinition claimProviderDefinition)
	{
		if (claimProviderDefinition == null)
		{
			throw new ArgumentNullException("claimProviderDefinition");
		}
		bool flag = false;
		foreach (SPClaimProviderDefinition claimProvider in m_ClaimProviders)
		{
			if (claimProviderDefinition == claimProvider)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			throw new ArgumentException(SPResource.GetString("ClaimProviderExceptionNoSuchClaimProvider"));
		}
		m_EnabledAndTrustedClaimProviderByName = null;
		m_EnabledClaimProviderByName = null;
		m_ClaimProviders.Remove(claimProviderDefinition);
	}

	public void DeleteClaimProvider(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		SPClaimProviderDefinition claimProvider = GetClaimProvider(name);
		if (claimProvider == null)
		{
			throw new ArgumentException(SPResource.GetString("ClaimProviderExceptionNoSuchClaimProvider"));
		}
		m_EnabledAndTrustedClaimProviderByName = null;
		m_EnabledClaimProviderByName = null;
		m_ClaimProviders.Remove(claimProvider);
	}

	public bool DoesClaimProviderExist(string name)
	{
		bool result = false;
		if (GetClaimProvider(name) != null)
		{
			result = true;
		}
		return result;
	}

	public SPClaimProviderDefinition GetClaimProvider(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		foreach (SPClaimProviderDefinition claimProvider in m_ClaimProviders)
		{
			if (string.Equals(claimProvider.ClaimProvider.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				return claimProvider;
			}
		}
		return null;
	}

	public void AddEncodingForClaimType(char encodingCharacter, string claimType)
	{
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (string.IsNullOrEmpty(claimType))
		{
			throw new ArgumentException(null, "claimType");
		}
		SPClaimEncodingManager.AddEncodingForClaimType(encodingCharacter, claimType);
	}

	public IEnumerable<KeyValuePair<char, string>> GetClaimTypeEncodings()
	{
		return SPClaimEncodingManager.GetClaimTypeEncodings();
	}

	public SPClaimProviderDefinition GetClaimProviderDefinitionForClaim(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		SPClaimProviderDefinition result = null;
		string text = null;
		if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.ClaimProvider, claim.OriginalIssuer))
		{
			text = SPOriginalIssuers.GetIssuerIdentifier(claim.OriginalIssuer);
		}
		else if (SPActiveDirectoryClaimProvider.IsClaimResolvable(claim))
		{
			text = SPClaimProviderNames.ActiveDirectory;
		}
		else if (SPFormsClaimProvider.IsClaimResolvable(claim))
		{
			text = SPClaimProviderNames.Forms;
		}
		else if (SPAllUserClaimProvider.IsClaimResolvable(claim))
		{
			text = SPClaimProviderNames.AllUsers;
		}
		if (!string.IsNullOrEmpty(text))
		{
			result = Local.GetClaimProvider(text);
		}
		return result;
	}

	public override void Update()
	{
		SPClaimEncodingManager local = SPClaimEncodingManager.Local;
		local.Refresh(this);
		base.Update();
	}

	public static SPClaim CreateUserClaim(string userIdentifier, SPOriginalIssuerType issuerType)
	{
		if (SPOriginalIssuers.DoesIssuerTypeNeedIdentifier(issuerType))
		{
			throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument"), "issuerType");
		}
		return CreateUserClaim(userIdentifier, issuerType, null);
	}

	public static SPClaim CreateUserClaim(string userIdentifier, SPOriginalIssuerType issuerType, string issuerIdentifier)
	{
		if (userIdentifier == null)
		{
			throw new ArgumentNullException("userIdentifier");
		}
		if (SPOriginalIssuers.DoesIssuerTypeNeedIdentifier(issuerType))
		{
			if (issuerIdentifier == null)
			{
				throw new ArgumentNullException("issuerIdentifier");
			}
			if (string.IsNullOrEmpty(issuerIdentifier))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "issuerIdentifier");
			}
		}
		SPClaim sPClaim = null;
		switch (issuerType)
		{
		case SPOriginalIssuerType.Windows:
			return new SPClaim(SPClaimTypes.UserLogonName, userIdentifier, SPClaimValueTypes.String, SPOriginalIssuers.Format(issuerType));
		case SPOriginalIssuerType.Forms:
			return new SPClaim(SPClaimTypes.UserLogonName, userIdentifier, SPClaimValueTypes.String, SPOriginalIssuers.Format(issuerType, issuerIdentifier));
		case SPOriginalIssuerType.TrustedProvider:
		{
			SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
			SPTrustedLoginProvider sPTrustedLoginProvider = local.TrustedLoginProviders[issuerIdentifier];
			if (null == sPTrustedLoginProvider)
			{
				throw new ArgumentException("issuerIdentifier");
			}
			return new SPClaim(sPTrustedLoginProvider.IdentityClaimTypeInformation.MappedClaimType, userIdentifier, SPClaimValueTypes.String, SPOriginalIssuers.Format(issuerType, issuerIdentifier));
		}
		default:
			throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument"), "issuerType");
		}
	}

	public static bool IsClaimsUser()
	{
		return Thread.CurrentPrincipal is IClaimsPrincipal;
	}

	public static bool IsClaimsUserAndMatchesIdentityClaim(SPClaim identityClaim)
	{
		if (identityClaim == null)
		{
			throw new ArgumentNullException("identityClaim");
		}
		bool result = false;
		if (!IsClaimsUser())
		{
			result = false;
		}
		else if (Thread.CurrentPrincipal.Identity == null)
		{
			ULS.SendTraceTag(898134u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No identity on principal.");
		}
		else if (string.IsNullOrEmpty(Thread.CurrentPrincipal.Identity.Name))
		{
			result = false;
			ULS.SendTraceTag(898135u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No name on identity.");
		}
		else if (!IsIdentityClaim(identityClaim.ClaimType, identityClaim.OriginalIssuer))
		{
			result = false;
		}
		else
		{
			SPClaim sPClaim = null;
			string name = Thread.CurrentPrincipal.Identity.Name;
			try
			{
				sPClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(name);
			}
			catch (Exception ex)
			{
				sPClaim = null;
				ULS.SendTraceTag(898136u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not decode '{0}': '{1}'", name, ex.ToString());
			}
			if (sPClaim == null || !sPClaim.Equals(identityClaim))
			{
				result = false;
			}
			else if (sPClaim.Equals(identityClaim))
			{
				result = true;
			}
		}
		return result;
	}

	public static bool IsEncodedClaim(string value)
	{
		return SPClaimEncodingManager.IsEncodedClaim(value);
	}

	public string EncodeClaim(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		return SPClaimEncodingManager.EncodeClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
	}

	public SPClaim DecodeClaim(string value)
	{
		return SPClaimEncodingManager.DecodeClaim(value);
	}

	public static bool IsUserIdentifierClaim(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		return IsUserIdentifierClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
	}

	public static bool IsUserIdentifierClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
	{
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (claimValue == null)
		{
			throw new ArgumentNullException("claimValue");
		}
		if (claimValueType == null)
		{
			throw new ArgumentNullException("claimValueType");
		}
		if (claimOriginalIssuer == null)
		{
			throw new ArgumentNullException("claimOriginalIssuer");
		}
		bool result = false;
		if (SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, claimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, claimValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claimOriginalIssuer))
		{
			result = true;
		}
		return result;
	}

	public static SPClaim DecodeUserIdentifierClaim(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		return DecodeUserIdentifierClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
	}

	public static SPClaim DecodeUserIdentifierClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
	{
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (claimValue == null)
		{
			throw new ArgumentNullException("claimValue");
		}
		if (claimValueType == null)
		{
			throw new ArgumentNullException("claimValueType");
		}
		if (claimOriginalIssuer == null)
		{
			throw new ArgumentNullException("claimOriginalIssuer");
		}
		if (!IsUserIdentifierClaim(claimType, claimValue, claimValueType, claimOriginalIssuer))
		{
			throw new ArgumentException(null, "claim");
		}
		return SPClaimEncodingManager.DecodeClaimFromFormsSuffix(claimValue);
	}

	public SPClaim DecodeClaimFromFormsSuffix(string value)
	{
		return SPClaimEncodingManager.DecodeClaimFromFormsSuffix(value);
	}

	public SPClaim ConvertIdentifierToClaim(string identifier, SPIdentifierTypes type)
	{
		if (identifier == null)
		{
			throw new ArgumentNullException("identifier");
		}
		SPClaim result = null;
		if (SPIdentifierTypes.WindowsSamAccountName == type)
		{
			result = SPActiveDirectoryClaimProvider.CreateUserClaim(identifier);
		}
		else if (SPIdentifierTypes.WindowsSecurityGroupName == type)
		{
			NTAccount nTAccount = new NTAccount(identifier);
			SecurityIdentifier securityIdentifier = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
			result = SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(securityIdentifier.Value);
		}
		else if (SPIdentifierTypes.WindowsSecurityGroupSid == type)
		{
			result = SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(identifier);
		}
		else if (SPIdentifierTypes.FormsUser == type)
		{
			result = SPFormsClaimProvider.CreateMembershipClaim(identifier);
		}
		else if (SPIdentifierTypes.FormsRole == type)
		{
			result = SPFormsClaimProvider.CreateRoleClaim(identifier);
		}
		else if (SPIdentifierTypes.EncodedClaim == type)
		{
			if (!SPClaimEncodingManager.IsEncodedClaim(identifier))
			{
				throw new ArgumentException(null, "identifier");
			}
			result = DecodeClaim(identifier);
		}
		return result;
	}

	public string ConvertClaimToIdentifier(string encodedClaim)
	{
		if (string.IsNullOrEmpty(encodedClaim))
		{
			throw new ArgumentNullException("encodedClaim");
		}
		SPClaimProviderConvertUserFromClaim sPClaimProviderConvertUserFromClaim = new SPClaimProviderConvertUserFromClaim();
		string text = sPClaimProviderConvertUserFromClaim.ConvertFromOldUser(encodedClaim, SPWebApplication.AuthenticationMethod.Claims, oldUserIsGroup: false);
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentException(SPResource.GetString("ConvertClaimToIdentifierArgumentNotIdentifier"), "encodedClaim");
		}
		return text;
	}

	public SPClaim ConvertSPUserToClaim(SPUser user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		SPClaim result = null;
		string sid = user.Sid;
		string loginName = user.LoginName;
		bool flag = false;
		if ((flag = user.PrincipalType == SPPrincipalType.SecurityGroup) || user.PrincipalType == SPPrincipalType.DistributionList)
		{
			if (!string.IsNullOrEmpty(sid))
			{
				result = ((!flag) ? SPActiveDirectoryClaimProvider.CreateDistributionListClaim(sid) : SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(sid));
				ULS.SendTraceTag(1053058u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPUser is {0} with SID '{1}'.", flag ? "security group" : "distribution list", sid);
			}
			else
			{
				if (string.IsNullOrEmpty(loginName) || !SPClaimEncodingManager.IsEncodedClaim(loginName))
				{
					ULS.SendTraceTag(1053060u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPUser is marked as a {0} but does not contain a SID or an encoded claim.", flag ? "security group" : "distribution list");
					throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "user");
				}
				result = DecodeClaim(loginName);
				ULS.SendTraceTag(1053059u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPUser is {0} with claim value '{1}'.", flag ? "security group" : "distribution list", loginName);
			}
		}
		else if (user.PrincipalType == SPPrincipalType.User)
		{
			if (string.IsNullOrEmpty(loginName))
			{
				ULS.SendTraceTag(1053061u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPUser is user but does not have login name.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "user");
			}
			result = ((!SPClaimEncodingManager.IsEncodedClaim(loginName)) ? SPActiveDirectoryClaimProvider.CreateUserClaim(loginName) : DecodeClaim(loginName));
			ULS.SendTraceTag(1053062u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPUser is a user with login name '{0}'.", loginName);
		}
		return result;
	}

	public string GetUserIdentifierEncodedClaim(IIdentity identity)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		string text = null;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val == null)
		{
			throw new ArgumentException(null, "identity");
		}
		return SPUtility.FormatAccountName("i", identity.Name);
	}

	public string GetUserIdentifierEncodedClaim(string identityName)
	{
		if (string.IsNullOrEmpty(identityName))
		{
			throw new ArgumentNullException("identityName");
		}
		SPClaimEncodingManager.DecodeClaimFromFormsSuffix(identityName);
		return SPUtility.FormatAccountName("i", identityName);
	}

	internal static Type GetClaimHierarchyProviderType(string assemblyName, string typeName)
	{
		if (assemblyName == null)
		{
			throw new ArgumentNullException("assemblyName");
		}
		if (typeName == null)
		{
			throw new ArgumentNullException("typeName");
		}
		Type type = null;
		try
		{
			Assembly assembly = SPAssemblyLoader.Load(assemblyName);
			type = assembly.GetType(typeName, throwOnError: true, ignoreCase: true);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(1701148471u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Error loading the claim hierarchy provider assembly {0} with type {1}.", assemblyName, typeName);
		}
		if (type != null && !type.IsSubclassOf(typeof(SPClaimHierarchyProvider)))
		{
			ULS.SendTraceTag(1701148472u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Error: {0} is not of type SPClaimHierarchyProvider", typeName);
			type = null;
		}
		return type;
	}
}
