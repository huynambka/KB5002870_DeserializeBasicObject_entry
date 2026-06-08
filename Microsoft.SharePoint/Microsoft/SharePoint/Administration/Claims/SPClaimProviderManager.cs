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

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B39 RID: 6969
	[Guid("7DF3802B-64FF-41a7-8E3C-49EDE6000F0C")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPClaimProviderManager : SPPersistedObject, IBackupRestore
	{
		// Token: 0x06011507 RID: 70919 RVA: 0x006BBA19 File Offset: 0x006B9C19
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPClaimProviderManager()
		{
		}

		// Token: 0x06011508 RID: 70920 RVA: 0x006BBA24 File Offset: 0x006B9C24
		internal SPClaimProviderManager(SPPersistedObject parent)
			: base("ClaimProviderManager", parent)
		{
			this.m_ClaimProviders = new List<SPClaimProviderDefinition>();
			SPClaimProviderDefinition spclaimProviderDefinition = new SPClaimProviderDefinition(SPResource.GetString("ClaimProvider_System_DisplayName", new object[0]), SPResource.GetString("ClaimProvider_System_Description", new object[0]), typeof(SPSystemClaimProvider).Assembly.FullName, typeof(SPSystemClaimProvider).FullName);
			spclaimProviderDefinition.IsEnabled = true;
			spclaimProviderDefinition.IsUsedByDefault = true;
			SPClaimProviderDefinition spclaimProviderDefinition2 = new SPClaimProviderDefinition(SPResource.GetString("ClaimProvider_ActiveDirectory_DisplayName", new object[0]), SPResource.GetString("ClaimProvider_ActiveDirectory_Description", new object[0]), typeof(SPActiveDirectoryClaimProvider).Assembly.FullName, typeof(SPActiveDirectoryClaimProvider).FullName);
			spclaimProviderDefinition2.IsEnabled = true;
			spclaimProviderDefinition2.IsUsedByDefault = false;
			SPClaimProviderDefinition spclaimProviderDefinition3 = new SPClaimProviderDefinition(SPResource.GetString("AllUserClaimProviderName", new object[0]), SPResource.GetString("AllUserClaimProviderDescription", new object[0]), typeof(SPAllUserClaimProvider).Assembly.FullName, typeof(SPAllUserClaimProvider).FullName);
			spclaimProviderDefinition3.IsEnabled = true;
			spclaimProviderDefinition3.IsUsedByDefault = true;
			SPClaimProviderDefinition spclaimProviderDefinition4 = new SPClaimProviderDefinition(SPResource.GetString("ClaimProvider_FormsAuth_DisplayName", new object[0]), SPResource.GetString("ClaimProvider_FormsAuth_Description", new object[0]), typeof(SPFormsClaimProvider).Assembly.FullName, typeof(SPFormsClaimProvider).FullName);
			spclaimProviderDefinition4.IsEnabled = true;
			spclaimProviderDefinition4.IsUsedByDefault = false;
			ULS.SendTraceTag(1651338041U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager: Provisioning System Claim Provider.");
			this.AddClaimProvider(spclaimProviderDefinition);
			ULS.SendTraceTag(1651338288U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager: Successfully Provisioned System Claim Provider.");
			ULS.SendTraceTag(1685075563U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager: Provisioning Active Directory Provider.");
			this.AddClaimProvider(spclaimProviderDefinition2);
			ULS.SendTraceTag(1668231545U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager: Successfully Provisioned Active Directory Provider.");
			ULS.SendTraceTag(1685075564U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager: Provisioning All Users Claim Provider.");
			this.AddClaimProvider(spclaimProviderDefinition3);
			ULS.SendTraceTag(1701328432U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderServiceApplication: Provisioning Forms Claim Provider.");
			this.AddClaimProvider(spclaimProviderDefinition4);
			ULS.SendTraceTag(1685075565U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager: Successfully Provisioned All Users Claim Provider.");
		}

		// Token: 0x17005494 RID: 21652
		// (get) Token: 0x06011509 RID: 70921 RVA: 0x006BBC5C File Offset: 0x006B9E5C
		private Dictionary<string, SPClaimProvider> EnabledAndTrustedClaimProvidersByName
		{
			get
			{
				if (this.m_EnabledAndTrustedClaimProviderByName != null)
				{
					return this.m_EnabledAndTrustedClaimProviderByName;
				}
				lock (SPClaimProviderManager.lockObj)
				{
					if (this.m_EnabledAndTrustedClaimProviderByName == null)
					{
						Dictionary<string, SPClaimProvider> dictionary = new Dictionary<string, SPClaimProvider>();
						foreach (SPClaimProviderDefinition spclaimProviderDefinition in this.m_ClaimProviders)
						{
							if (!spclaimProviderDefinition.IsEnabled)
							{
								ULS.SendTraceTag(5326100U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Claim provider is not enabled so skipping. Type '{0}'", new object[] { spclaimProviderDefinition.TypeName });
							}
							else if (dictionary.ContainsKey(spclaimProviderDefinition.ClaimProvider.Name))
							{
								ULS.SendTraceTag(5326101U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Claim provider is using a name that is already in use. Type '{0}', Name: '{1}'", new object[]
								{
									spclaimProviderDefinition.TypeName,
									spclaimProviderDefinition.ClaimProvider.Name
								});
							}
							else
							{
								dictionary.Add(spclaimProviderDefinition.ClaimProvider.Name, spclaimProviderDefinition.ClaimProvider);
							}
						}
						SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
						foreach (SPTrustedLoginProvider sptrustedLoginProvider in local.TrustedLoginProviders)
						{
							if (sptrustedLoginProvider.ClaimProvider == null)
							{
								ULS.SendTraceTag(5326102U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Login provider does not have claim provider. Name '{0}'", new object[] { sptrustedLoginProvider.Name });
							}
							else if (dictionary.ContainsKey(sptrustedLoginProvider.ClaimProvider.Name) && !(sptrustedLoginProvider.ClaimProvider is SPTrustedClaimProvider) && dictionary[sptrustedLoginProvider.ClaimProvider.Name].GetType() == sptrustedLoginProvider.ClaimProvider.GetType())
							{
								ULS.SendTraceTag(5326103U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Login provider is using an existing claim provider. Name '{0}'", new object[] { sptrustedLoginProvider.Name });
							}
							else
							{
								dictionary.Add(sptrustedLoginProvider.ClaimProvider.Name, sptrustedLoginProvider.ClaimProvider);
							}
						}
						this.m_EnabledAndTrustedClaimProviderByName = dictionary;
					}
				}
				return this.m_EnabledAndTrustedClaimProviderByName;
			}
		}

		// Token: 0x17005495 RID: 21653
		// (get) Token: 0x0601150A RID: 70922 RVA: 0x006BBED4 File Offset: 0x006BA0D4
		private Dictionary<string, SPClaimProviderDefinition> EnabledClaimProvidersByName
		{
			get
			{
				if (this.m_EnabledClaimProviderByName != null)
				{
					return this.m_EnabledClaimProviderByName;
				}
				lock (SPClaimProviderManager.lockObj)
				{
					if (this.m_EnabledClaimProviderByName == null)
					{
						Dictionary<string, SPClaimProviderDefinition> dictionary = new Dictionary<string, SPClaimProviderDefinition>();
						foreach (SPClaimProviderDefinition spclaimProviderDefinition in this.m_ClaimProviders)
						{
							if (spclaimProviderDefinition.IsEnabled)
							{
								dictionary.Add(spclaimProviderDefinition.ClaimProvider.Name, spclaimProviderDefinition);
							}
						}
						this.m_EnabledClaimProviderByName = dictionary;
					}
				}
				return this.m_EnabledClaimProviderByName;
			}
		}

		// Token: 0x0601150B RID: 70923 RVA: 0x006BBF90 File Offset: 0x006BA190
		private bool IsClaimProviderDefault(string claimProviderName)
		{
			bool flag = false;
			if (this.EnabledClaimProvidersByName.ContainsKey(claimProviderName))
			{
				flag = this.EnabledClaimProvidersByName[claimProviderName].IsUsedByDefault;
			}
			return flag;
		}

		// Token: 0x0601150C RID: 70924 RVA: 0x006BBFC0 File Offset: 0x006BA1C0
		private bool IsClaimProviderVisible(string claimProviderName)
		{
			bool flag = false;
			if (this.EnabledClaimProvidersByName.ContainsKey(claimProviderName))
			{
				flag = this.EnabledClaimProvidersByName[claimProviderName].IsVisible;
			}
			return flag;
		}

		// Token: 0x0601150D RID: 70925 RVA: 0x006BBFF0 File Offset: 0x006BA1F0
		private bool IsClaimProviderTrusted(string claimProviderName)
		{
			bool flag = false;
			if (this.EnabledAndTrustedClaimProvidersByName.ContainsKey(claimProviderName))
			{
				SPTrustedClaimProvider sptrustedClaimProvider = this.EnabledAndTrustedClaimProvidersByName[claimProviderName] as SPTrustedClaimProvider;
				if (sptrustedClaimProvider != null)
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0601150E RID: 70926 RVA: 0x006BC028 File Offset: 0x006BA228
		internal static void GetWebApplicationAndZoneForContext(Uri context, out SPWebApplication webApplication, out SPUrlZone? zone)
		{
			SPAlternateUrl spalternateUrl = null;
			ISPSiteLookupInfo ispsiteLookupInfo = null;
			bool flag = false;
			zone = null;
			webApplication = SPWebApplication.Lookup(SPFarm.Local, context, true, out spalternateUrl, out ispsiteLookupInfo, out flag);
			if (null == webApplication)
			{
				return;
			}
			if (spalternateUrl != null)
			{
				zone = new SPUrlZone?(spalternateUrl.UrlZone);
				return;
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenScopePeoplePickerByHNSCZone) && ispsiteLookupInfo != null)
			{
				SPFarm local = SPFarm.Local;
				try
				{
					SPSiteMultiUrlLookupInfo multiUrlLookupInfoForHostHeaderSite = SPSiteCache.GetMultiUrlLookupInfoForHostHeaderSite(context, local);
					zone = new SPUrlZone?(multiUrlLookupInfoForHostHeaderSite.Zone);
					ULS.SendTraceTag(8425954U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Extracted zone from HostHeaderSiteInfo. ContextUri: '{0}', Zone: '{1}'", new object[]
					{
						context,
						zone.ToString()
					});
				}
				catch (InvalidOperationException)
				{
					ULS.SendTraceTag(8425955U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "HostHeaderSiteInfo is not null but we were unable to find the host header site lookup info. ContextUri: '{0}'", new object[] { context });
				}
			}
		}

		// Token: 0x0601150F RID: 70927 RVA: 0x006BC11C File Offset: 0x006BA31C
		internal static SPIisSettings GetSettingsForContext(Uri context)
		{
			return SPClaimProviderManager.GetSettingsForContext(context, true);
		}

		// Token: 0x06011510 RID: 70928 RVA: 0x006BC128 File Offset: 0x006BA328
		internal static SPIisSettings GetSettingsForContext(Uri context, bool fallbackToHttpContext)
		{
			SPWebApplication spwebApplication = null;
			SPUrlZone spurlZone = SPUrlZone.Default;
			bool flag = false;
			SPAlternateUrl spalternateUrl = null;
			return SPClaimProviderManager.GetSettingsForContext(context, fallbackToHttpContext, out spwebApplication, out spurlZone, out flag, out spalternateUrl);
		}

		// Token: 0x06011511 RID: 70929 RVA: 0x006BC14C File Offset: 0x006BA34C
		internal static SPIisSettings GetSettingsForContext(Uri context, out SPWebApplication webApplication, out SPUrlZone zone)
		{
			bool flag = false;
			SPAlternateUrl spalternateUrl = null;
			return SPClaimProviderManager.GetSettingsForContext(context, true, out webApplication, out zone, out flag, out spalternateUrl);
		}

		// Token: 0x06011512 RID: 70930 RVA: 0x006BC16C File Offset: 0x006BA36C
		internal static SPIisSettings GetSettingsForContext(Uri context, bool fallbackToHttpContext, out SPWebApplication webApplication, out SPUrlZone zone)
		{
			bool flag = false;
			SPAlternateUrl spalternateUrl = null;
			return SPClaimProviderManager.GetSettingsForContext(context, fallbackToHttpContext, out webApplication, out zone, out flag, out spalternateUrl);
		}

		// Token: 0x06011513 RID: 70931 RVA: 0x006BC18C File Offset: 0x006BA38C
		private static SPIisSettings GetSettingsForContext(Uri context, bool fallbackToHttpContext, out SPWebApplication webApplication, out SPUrlZone zone, out bool lookupRequiredContext, out SPAlternateUrl alternateUrl)
		{
			SPIisSettings spiisSettings = null;
			ISPSiteLookupInfo ispsiteLookupInfo = null;
			webApplication = SPWebApplication.Lookup(SPFarm.Local, context, fallbackToHttpContext, out alternateUrl, out ispsiteLookupInfo, out lookupRequiredContext);
			if (alternateUrl != null)
			{
				zone = alternateUrl.UrlZone;
			}
			else if (ispsiteLookupInfo != null)
			{
				zone = SPSiteCache.LookupZoneForHostHeaderSite(context, SPFarm.Local);
			}
			else
			{
				zone = SPUrlZone.Default;
			}
			if (webApplication != null)
			{
				spiisSettings = webApplication.GetIisSettingsWithFallback(zone);
			}
			return spiisSettings;
		}

		// Token: 0x06011514 RID: 70932 RVA: 0x006BC1EC File Offset: 0x006BA3EC
		internal static Uri GetWebApplicationUriForHttpContext()
		{
			SPWebApplication spwebApplication = null;
			SPUrlZone spurlZone = SPUrlZone.Default;
			bool flag = false;
			SPAlternateUrl spalternateUrl = null;
			SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri, true, out spwebApplication, out spurlZone, out flag, out spalternateUrl);
			Uri uri;
			if (spalternateUrl == null)
			{
				uri = SPAlternateUrl.Canonicalize(SPAlternateUrl.ContextUri);
			}
			else if (flag)
			{
				uri = spwebApplication.GetResponseUri(spurlZone);
			}
			else
			{
				uri = spalternateUrl.Uri;
			}
			return uri;
		}

		// Token: 0x06011515 RID: 70933 RVA: 0x006BC240 File Offset: 0x006BA440
		private IEnumerable<SPClaimProvider> GetEnabledClaimProviders()
		{
			List<SPClaimProvider> list = new List<SPClaimProvider>();
			foreach (SPClaimProviderDefinition spclaimProviderDefinition in this.m_ClaimProviders)
			{
				if (spclaimProviderDefinition.IsEnabled)
				{
					list.Add(spclaimProviderDefinition.ClaimProvider);
				}
			}
			return list;
		}

		// Token: 0x06011516 RID: 70934 RVA: 0x006BC2A8 File Offset: 0x006BA4A8
		private IEnumerable<SPClaimProvider> GetEnabledClaimProviders(SPClaimProviderOperationOptions mode)
		{
			List<SPClaimProvider> list = new List<SPClaimProvider>();
			bool flag = SPClaimProviderOperationOptions.OverrideDefaultFlag == (mode & SPClaimProviderOperationOptions.OverrideDefaultFlag);
			bool flag2 = SPClaimProviderOperationOptions.WindowsRequired == (mode & SPClaimProviderOperationOptions.WindowsRequired);
			bool flag3 = SPClaimProviderOperationOptions.OverrideVisibleConfiguration == (mode & SPClaimProviderOperationOptions.OverrideVisibleConfiguration);
			foreach (SPClaimProviderDefinition spclaimProviderDefinition in this.EnabledClaimProvidersByName.Values)
			{
				if (!spclaimProviderDefinition.IsEnabled)
				{
					ULS.SendTraceTag(1431313U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Excluding claim provider '{0}' for operation because it isn't enabled.", new object[] { spclaimProviderDefinition.TypeName });
				}
				else if ((flag || spclaimProviderDefinition.IsUsedByDefault) && (flag3 || spclaimProviderDefinition.IsVisible))
				{
					string text = (spclaimProviderDefinition.IsUsedByDefault ? "is default" : "is not default but flag was overriden");
					string text2 = (spclaimProviderDefinition.IsVisible ? "is visible" : "is not visible but flag was overriden");
					ULS.SendTraceTag(1431314U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Using claim provider '{0}' for operation because it {1} and it {2}.", new object[]
					{
						spclaimProviderDefinition.ClaimProvider.Name,
						text,
						text2
					});
					list.Add(spclaimProviderDefinition.ClaimProvider);
				}
				else if (flag2 && string.Equals(SPClaimProviderNames.ActiveDirectory, spclaimProviderDefinition.ClaimProvider.Name, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(898133U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Using claim provider '{0}' for operation because windows compatibility is required.", new object[] { spclaimProviderDefinition.ClaimProvider.Name });
					list.Add(spclaimProviderDefinition.ClaimProvider);
				}
				else
				{
					string text3 = ((!spclaimProviderDefinition.IsUsedByDefault) ? "not default" : string.Empty);
					string text4 = ((!spclaimProviderDefinition.IsVisible) ? "not visible" : string.Empty);
					string text5 = text3 + ((!string.IsNullOrEmpty(text3)) ? " and " : string.Empty) + text4;
					ULS.SendTraceTag(1431315U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Excluding claim provider '{0}' for operation because it is {1}.", new object[]
					{
						spclaimProviderDefinition.ClaimProvider.Name,
						text5
					});
				}
			}
			return list;
		}

		// Token: 0x06011517 RID: 70935 RVA: 0x006BC950 File Offset: 0x006BAB50
		private IEnumerable<SPClaimProvider> GetClaimProvidersByName(IEnumerable<string> providerNames, SPWebApplication webApplication, SPUrlZone? zone, SPClaimProviderOperationOptions mode)
		{
			bool ignoreDefault = SPClaimProviderOperationOptions.OverrideDefaultFlag == (mode & SPClaimProviderOperationOptions.OverrideDefaultFlag);
			bool ignoreContext = SPClaimProviderOperationOptions.OverrideContextRules == (mode & SPClaimProviderOperationOptions.OverrideContextRules);
			bool allZones = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
			bool windowsRequired = SPClaimProviderOperationOptions.WindowsRequired == (mode & SPClaimProviderOperationOptions.WindowsRequired);
			bool ignoreVisible = SPClaimProviderOperationOptions.OverrideVisibleConfiguration == (mode & SPClaimProviderOperationOptions.OverrideVisibleConfiguration);
			bool isTrusted = false;
			bool isDefault = false;
			bool isVisible = false;
			bool include = false;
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
			if (zone != null && null != webApplication)
			{
				zoneSettings = webApplication.GetIisSettingsWithFallback(zone.Value);
			}
			foreach (string providerName in providerNames)
			{
				if (this.EnabledAndTrustedClaimProvidersByName.ContainsKey(providerName))
				{
					include = false;
					isTrusted = this.IsClaimProviderTrusted(providerName);
					isDefault = this.IsClaimProviderDefault(providerName);
					isVisible = this.IsClaimProviderVisible(providerName);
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
						foreach (SPIisSettings spiisSettings in webApplication.IisSettings.Values)
						{
							if ((isTrusted || ignoreVisible || isVisible) && spiisSettings.IsClaimProviderConfigured(providerName))
							{
								include = true;
								break;
							}
						}
					}
					if (include)
					{
						yield return this.EnabledAndTrustedClaimProvidersByName[providerName];
					}
				}
			}
			yield break;
		}

		// Token: 0x06011518 RID: 70936 RVA: 0x006BC98C File Offset: 0x006BAB8C
		private void AddClaimProviderToOutputSet(string claimProviderName, bool ignoreVisibleFlag, HashSet<SPClaimProvider> outputSet)
		{
			if (this.EnabledClaimProvidersByName.ContainsKey(claimProviderName))
			{
				SPClaimProviderDefinition spclaimProviderDefinition = this.EnabledClaimProvidersByName[claimProviderName];
				if (ignoreVisibleFlag || spclaimProviderDefinition.IsVisible)
				{
					outputSet.Add(spclaimProviderDefinition.ClaimProvider);
					return;
				}
			}
			else if (this.EnabledAndTrustedClaimProvidersByName.ContainsKey(claimProviderName))
			{
				outputSet.Add(this.EnabledAndTrustedClaimProvidersByName[claimProviderName]);
			}
		}

		// Token: 0x06011519 RID: 70937 RVA: 0x006BC9F0 File Offset: 0x006BABF0
		private void GetClaimProvidersForZone(SPIisSettings zoneSettings, bool ignoreDefault, bool ignoreVisibleFlag, HashSet<SPClaimProvider> outputSet)
		{
			if (zoneSettings.ClaimsAuthenticationProviders != null)
			{
				foreach (SPAuthenticationProvider spauthenticationProvider in zoneSettings.ClaimsAuthenticationProviders)
				{
					if (spauthenticationProvider.ClaimProviderName == null)
					{
						SPTrustedAuthenticationProvider sptrustedAuthenticationProvider = spauthenticationProvider as SPTrustedAuthenticationProvider;
						if (sptrustedAuthenticationProvider != null)
						{
							outputSet.Add(sptrustedAuthenticationProvider.LoginProvider.ClaimProvider);
						}
					}
					else if (!ignoreDefault)
					{
						this.AddClaimProviderToOutputSet(spauthenticationProvider.ClaimProviderName, ignoreVisibleFlag, outputSet);
					}
				}
			}
			if (!ignoreDefault && zoneSettings.ClaimsProviders != null)
			{
				foreach (string text in zoneSettings.ClaimsProviders)
				{
					this.AddClaimProviderToOutputSet(text, ignoreVisibleFlag, outputSet);
				}
			}
		}

		// Token: 0x0601151A RID: 70938 RVA: 0x006BCAC8 File Offset: 0x006BACC8
		private IEnumerable<SPClaimProvider> GetClaimProviders(SPWebApplication webApplication, SPUrlZone? zone, SPClaimProviderOperationOptions mode)
		{
			bool flag = SPClaimProviderOperationOptions.OverrideDefaultFlag == (mode & SPClaimProviderOperationOptions.OverrideDefaultFlag);
			bool flag2 = SPClaimProviderOperationOptions.OverrideContextRules == (mode & SPClaimProviderOperationOptions.OverrideContextRules);
			bool flag3 = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
			bool flag4 = SPClaimProviderOperationOptions.OverrideVisibleConfiguration == (mode & SPClaimProviderOperationOptions.OverrideVisibleConfiguration);
			HashSet<SPClaimProvider> hashSet = null;
			SPIisSettings spiisSettings = null;
			if (flag2)
			{
				webApplication = null;
				zone = null;
			}
			if (flag3)
			{
				zone = null;
			}
			if (zone != null && null != webApplication)
			{
				spiisSettings = webApplication.GetIisSettingsWithFallback(zone.Value);
			}
			hashSet = new HashSet<SPClaimProvider>(this.GetEnabledClaimProviders(mode));
			if (flag2)
			{
				SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
				using (IEnumerator<SPTrustedLoginProvider> enumerator = local.TrustedLoginProviders.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPTrustedLoginProvider sptrustedLoginProvider = enumerator.Current;
						if (sptrustedLoginProvider.ClaimProvider != null)
						{
							hashSet.Add(sptrustedLoginProvider.ClaimProvider);
						}
					}
					return hashSet;
				}
			}
			if (spiisSettings != null)
			{
				this.GetClaimProvidersForZone(spiisSettings, flag, flag4, hashSet);
			}
			else if (null != webApplication)
			{
				foreach (SPIisSettings spiisSettings2 in webApplication.IisSettings.Values)
				{
					this.GetClaimProvidersForZone(spiisSettings2, flag, flag4, hashSet);
				}
			}
			return hashSet;
		}

		// Token: 0x0601151B RID: 70939 RVA: 0x006BCC10 File Offset: 0x006BAE10
		private void RefreshFarmMembershipAndRoleProvidersNames()
		{
			SPWebService value = SPFarm.Local.Services.GetValue<SPWebService>();
			this.m_FarmMembershipProviderNames = new List<string>();
			this.m_FarmRoleManagerNames = new List<string>();
			if (null != value)
			{
				foreach (SPWebApplication spwebApplication in value.WebApplications)
				{
					foreach (SPIisSettings spiisSettings in spwebApplication.IisSettings.Values)
					{
						if (spiisSettings != null && spiisSettings.UseClaimsAuthentication && spiisSettings.UseFormsClaimsAuthenticationProvider)
						{
							if (!string.IsNullOrEmpty(spiisSettings.FormsClaimsAuthenticationProvider.MembershipProvider))
							{
								this.m_FarmMembershipProviderNames.Add(spiisSettings.FormsClaimsAuthenticationProvider.MembershipProvider);
							}
							if (!string.IsNullOrEmpty(spiisSettings.FormsClaimsAuthenticationProvider.RoleProvider))
							{
								this.m_FarmRoleManagerNames.Add(spiisSettings.FormsClaimsAuthenticationProvider.RoleProvider);
							}
						}
					}
				}
			}
		}

		// Token: 0x0601151C RID: 70940 RVA: 0x006BCD34 File Offset: 0x006BAF34
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
		{
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("ClaimProviderManagerTypeName", new object[0]));
			spbackupRestoreObject.Information.SetParameter("SPDescription", string.Empty);
		}

		// Token: 0x17005496 RID: 21654
		// (get) Token: 0x0601151D RID: 70941 RVA: 0x006BCD7E File Offset: 0x006BAF7E
		bool IBackupRestore.CanRenameOnRestore
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x17005497 RID: 21655
		// (get) Token: 0x0601151E RID: 70942 RVA: 0x006BCD81 File Offset: 0x006BAF81
		// (set) Token: 0x0601151F RID: 70943 RVA: 0x006BCD84 File Offset: 0x006BAF84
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

		// Token: 0x17005498 RID: 21656
		// (get) Token: 0x06011520 RID: 70944 RVA: 0x006BCD86 File Offset: 0x006BAF86
		// (set) Token: 0x06011521 RID: 70945 RVA: 0x006BCD89 File Offset: 0x006BAF89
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

		// Token: 0x17005499 RID: 21657
		// (get) Token: 0x06011522 RID: 70946 RVA: 0x006BCD8B File Offset: 0x006BAF8B
		ulong IBackupRestore.DiskSizeRequired
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return 0UL;
			}
		}

		// Token: 0x1700549A RID: 21658
		// (get) Token: 0x06011523 RID: 70947 RVA: 0x006BCD8F File Offset: 0x006BAF8F
		// (set) Token: 0x06011524 RID: 70948 RVA: 0x006BCD97 File Offset: 0x006BAF97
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

		// Token: 0x1700549B RID: 21659
		// (get) Token: 0x06011525 RID: 70949 RVA: 0x006BCDA0 File Offset: 0x006BAFA0
		// (set) Token: 0x06011526 RID: 70950 RVA: 0x006BCDA8 File Offset: 0x006BAFA8
		string IBackupRestore.Name
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return this.Name;
			}
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			set
			{
				this.Name = value;
			}
		}

		// Token: 0x06011527 RID: 70951 RVA: 0x006BCDB1 File Offset: 0x006BAFB1
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06011528 RID: 70952 RVA: 0x006BCDB4 File Offset: 0x006BAFB4
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06011529 RID: 70953 RVA: 0x006BCDB7 File Offset: 0x006BAFB7
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x0601152A RID: 70954 RVA: 0x006BCDBA File Offset: 0x006BAFBA
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x0601152B RID: 70955 RVA: 0x006BCDBD File Offset: 0x006BAFBD
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x0601152C RID: 70956 RVA: 0x006BCDC0 File Offset: 0x006BAFC0
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnRestore(object sender, SPRestoreInformation args)
		{
			args.CurrentProgress = 50;
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			SPClaimProviderManager spclaimProviderManager = args.Self.IBackupRestore as SPClaimProviderManager;
			SPClaimProviderManager local2 = SPClaimProviderManager.Local;
			bool flag = true;
			if (local2 == null)
			{
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ClaimsBRClaimsProviderManagerNotFound", new object[0]));
				args.ChangePersistedObjectParentId(local.Id);
				spclaimProviderManager.Update();
			}
			else
			{
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ClaimsBRClaimsProviderManagerFoundAndOverwritten", new object[0]));
				if (spclaimProviderManager != null)
				{
					foreach (SPClaimProviderDefinition spclaimProviderDefinition in spclaimProviderManager.ClaimProviders)
					{
						if (local2.GetClaimProvider(spclaimProviderDefinition.ClaimProvider.Name) != null)
						{
							local2.DeleteClaimProvider(spclaimProviderDefinition.ClaimProvider.Name);
						}
					}
				}
				args.MergeSPPersistedObjectState(local2);
				local2.Update();
			}
			args.CurrentProgress = 100;
			return flag;
		}

		// Token: 0x0601152D RID: 70957 RVA: 0x006BCEE8 File Offset: 0x006BB0E8
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x1700549C RID: 21660
		// (get) Token: 0x0601152E RID: 70958 RVA: 0x006BD07C File Offset: 0x006BB27C
		internal IEnumerable<string> EnabledClaimProviderNames
		{
			get
			{
				foreach (SPClaimProvider provider in this.GetEnabledClaimProviders())
				{
					yield return provider.Name;
				}
				yield break;
			}
		}

		// Token: 0x0601152F RID: 70959 RVA: 0x006BD09C File Offset: 0x006BB29C
		internal void UpdateClaimHierarchyProviderInfo(string assemblyName, string typeName)
		{
			if (assemblyName == null)
			{
				throw new ArgumentNullException("assemblyName");
			}
			if (string.IsNullOrEmpty(assemblyName))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "assemblyName");
			}
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "typeName");
			}
			this.m_hierarchyProviderLoaded = false;
			this.m_HierarchyProviderAssemblyName = assemblyName;
			this.m_HierarchyProviderTypeName = typeName;
			if (this.HierarchyProvider == null)
			{
				throw new SPClaimProviderException(SPResource.GetString("ClaimHiearchyProviderExceptionErrorLoading", new object[] { typeName, assemblyName }));
			}
		}

		// Token: 0x06011530 RID: 70960 RVA: 0x006BD148 File Offset: 0x006BB348
		internal void ResetClaimHierarchyProvider()
		{
			this.m_hierarchyProviderLoaded = false;
			this.m_HierarchyProviderAssemblyName = string.Empty;
			this.m_HierarchyProviderTypeName = string.Empty;
		}

		// Token: 0x1700549D RID: 21661
		// (get) Token: 0x06011531 RID: 70961 RVA: 0x006BD168 File Offset: 0x006BB368
		internal SPClaimHierarchyProvider HierarchyProvider
		{
			get
			{
				if (!this.m_hierarchyProviderLoaded)
				{
					if (!string.IsNullOrEmpty(this.m_HierarchyProviderAssemblyName) && !string.IsNullOrEmpty(this.m_HierarchyProviderTypeName))
					{
						Type claimHierarchyProviderType = SPClaimProviderManager.GetClaimHierarchyProviderType(this.m_HierarchyProviderAssemblyName, this.m_HierarchyProviderTypeName);
						this.m_hierarchyProvider = (SPClaimHierarchyProvider)Activator.CreateInstance(claimHierarchyProviderType);
					}
					else
					{
						this.m_hierarchyProvider = null;
					}
					this.m_hierarchyProviderLoaded = true;
				}
				return this.m_hierarchyProvider;
			}
		}

		// Token: 0x06011532 RID: 70962 RVA: 0x006BD1D0 File Offset: 0x006BB3D0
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
			bool flag = false;
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(claimOriginalIssuer);
			string issuerIdentifier;
			SPSecurityTokenServiceManager local;
			SPLoginProviderBase loginProviderByName;
			if (SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claimType) && (SPOriginalIssuerType.Windows == issuerType || SPOriginalIssuerType.Forms == issuerType))
			{
				flag = true;
			}
			else if (SPOriginalIssuerType.TrustedProvider == issuerType && (issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(claimOriginalIssuer)) != null && !string.IsNullOrEmpty(issuerIdentifier) && !(null == (local = SPSecurityTokenServiceManager.Local)) && !(null == (loginProviderByName = local.GetLoginProviderByName(issuerIdentifier))) && SPClaimTypes.Equals(loginProviderByName.IdentityClaimTypeInformation.MappedClaimType, claimType))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06011533 RID: 70963 RVA: 0x006BD280 File Offset: 0x006BB480
		internal bool IsClaimProviderNameInUse(string name, out SPClaimProvider claimProvider)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			bool flag = false;
			claimProvider = null;
			foreach (SPClaimProviderDefinition spclaimProviderDefinition in this.m_ClaimProviders)
			{
				if (string.Equals(spclaimProviderDefinition.ClaimProvider.Name, name, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					claimProvider = spclaimProviderDefinition.ClaimProvider;
					break;
				}
			}
			if (!flag)
			{
				SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
				foreach (SPTrustedLoginProvider sptrustedLoginProvider in local.TrustedLoginProviders)
				{
					if (sptrustedLoginProvider.ClaimProvider != null && string.Equals(sptrustedLoginProvider.ClaimProvider.Name, name, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						claimProvider = sptrustedLoginProvider.ClaimProvider;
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

		// Token: 0x06011534 RID: 70964 RVA: 0x006BD380 File Offset: 0x006BB580
		internal void ForceRefreshFarmMembershipAndRoleProvidersNames()
		{
			this.m_FarmMembershipProviderNames = null;
			this.m_FarmRoleManagerNames = null;
			int i = 0;
			while (i < 2)
			{
				i++;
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

		// Token: 0x1700549E RID: 21662
		// (get) Token: 0x06011535 RID: 70965 RVA: 0x006BD3C4 File Offset: 0x006BB5C4
		internal List<string> FarmMembershipProviderNames
		{
			get
			{
				if (this.m_FarmMembershipProviderNames == null)
				{
					this.RefreshFarmMembershipAndRoleProvidersNames();
				}
				return this.m_FarmMembershipProviderNames;
			}
		}

		// Token: 0x1700549F RID: 21663
		// (get) Token: 0x06011536 RID: 70966 RVA: 0x006BD3DA File Offset: 0x006BB5DA
		internal List<string> FarmRoleManagerNames
		{
			get
			{
				if (this.m_FarmRoleManagerNames == null)
				{
					this.RefreshFarmMembershipAndRoleProvidersNames();
				}
				return this.m_FarmRoleManagerNames;
			}
		}

		// Token: 0x06011537 RID: 70967 RVA: 0x006BD3F0 File Offset: 0x006BB5F0
		internal IEnumerable<string> GetFormsAuthClaimProvidersNamesForContext(Uri context, SPClaimProviderOperationOptions mode, string roleProviderName)
		{
			bool flag = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
			SPWebApplication spwebApplication = null;
			SPUrlZone? spurlZone = null;
			SPIisSettings spiisSettings = null;
			HashSet<string> hashSet = new HashSet<string>();
			SPClaimProviderManager.GetWebApplicationAndZoneForContext(context, out spwebApplication, out spurlZone);
			if (flag)
			{
				spurlZone = null;
			}
			if (spurlZone != null && null != spwebApplication)
			{
				spiisSettings = spwebApplication.GetIisSettingsWithFallback(spurlZone.Value);
			}
			if (spiisSettings != null)
			{
				SPFormsAuthenticationProvider formsClaimsAuthenticationProvider = spiisSettings.FormsClaimsAuthenticationProvider;
				if (formsClaimsAuthenticationProvider != null && !string.IsNullOrEmpty(formsClaimsAuthenticationProvider.ClaimProviderName) && (string.IsNullOrEmpty(roleProviderName) || string.Equals(roleProviderName, formsClaimsAuthenticationProvider.RoleProvider, StringComparison.OrdinalIgnoreCase)))
				{
					hashSet.Add(formsClaimsAuthenticationProvider.ClaimProviderName);
				}
			}
			else if (null != spwebApplication)
			{
				foreach (SPIisSettings spiisSettings2 in spwebApplication.IisSettings.Values)
				{
					SPFormsAuthenticationProvider formsClaimsAuthenticationProvider2 = spiisSettings2.FormsClaimsAuthenticationProvider;
					if (formsClaimsAuthenticationProvider2 != null && !string.IsNullOrEmpty(formsClaimsAuthenticationProvider2.ClaimProviderName) && (string.IsNullOrEmpty(roleProviderName) || string.Equals(roleProviderName, formsClaimsAuthenticationProvider2.RoleProvider, StringComparison.OrdinalIgnoreCase)))
					{
						hashSet.Add(formsClaimsAuthenticationProvider2.ClaimProviderName);
					}
				}
			}
			return hashSet;
		}

		// Token: 0x06011538 RID: 70968 RVA: 0x006BD6E8 File Offset: 0x006BB8E8
		internal IEnumerable<string> GetClaimProviderNamesForContext(Uri context, SPClaimProviderOperationOptions mode)
		{
			foreach (SPClaimProvider provider in this.GetClaimProvidersForContext(context, mode, null))
			{
				yield return provider.Name;
			}
			yield break;
		}

		// Token: 0x06011539 RID: 70969 RVA: 0x006BD8D8 File Offset: 0x006BBAD8
		internal IEnumerable<string> GetClaimProviderNamesForContext(Uri context, SPClaimProviderOperationOptions mode, IEnumerable<string> providerNames)
		{
			foreach (SPClaimProvider provider in this.GetClaimProvidersForContext(context, mode, providerNames))
			{
				yield return provider.Name;
			}
			yield break;
		}

		// Token: 0x0601153A RID: 70970 RVA: 0x006BD90A File Offset: 0x006BBB0A
		internal IEnumerable<SPClaimProvider> GetClaimProvidersForContext(Uri context)
		{
			return this.GetClaimProvidersForContext(context, SPClaimProviderOperationOptions.None, null);
		}

		// Token: 0x0601153B RID: 70971 RVA: 0x006BD918 File Offset: 0x006BBB18
		internal IEnumerable<SPClaimProvider> GetClaimProvidersForContext(Uri context, SPClaimProviderOperationOptions mode, IEnumerable<string> providerNames)
		{
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			SPWebApplication spwebApplication = null;
			SPUrlZone? spurlZone = null;
			SPClaimProviderManager.GetWebApplicationAndZoneForContext(context, out spwebApplication, out spurlZone);
			IEnumerable<SPClaimProvider> enumerable;
			if (providerNames != null)
			{
				enumerable = this.GetClaimProvidersByName(providerNames, spwebApplication, spurlZone, mode);
			}
			else
			{
				enumerable = this.GetClaimProviders(spwebApplication, spurlZone, mode);
			}
			return enumerable;
		}

		// Token: 0x0601153C RID: 70972 RVA: 0x006BD96C File Offset: 0x006BBB6C
		internal static SPClaim GetProviderUserKeyClaim(IClaimsIdentity claimsIdentity, SPClaim loginClaim)
		{
			if (loginClaim == null)
			{
				ULS.SendTraceTag(8978584U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Incoming claim is null.");
				throw new ArgumentNullException("loginClaim");
			}
			if (!SPClaimProviderManager.IsIdentityClaim(loginClaim.ClaimType, loginClaim.OriginalIssuer))
			{
				ULS.SendTraceTag(5326104U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Incoming claim is not identity claim. {0}.", new object[] { loginClaim.ToString() });
				throw new ArgumentException(null, "loginClaim");
			}
			SPClaim spclaim;
			if (!SPKillSwitch.IsActivated(SPClaimProviderManager.s_UseEnhancedUserKeyPipeline, "6/28/2017", "Replacing flight with killswitch."))
			{
				spclaim = SPClaimUserKeyUtility.GetUserKeyClaim(claimsIdentity, loginClaim);
			}
			else
			{
				ULS.SendTraceTag(21764101U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Old flighted code call that should not happen.");
				spclaim = loginClaim;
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
						catch (IdentityNotMappedException ex)
						{
							throw new SPException(SPResource.GetString("PolicyUserNotFound", new object[0]), ex);
						}
					}
					spclaim = new SPClaim(SPClaimTypes.PrimarySid, text, SPClaimValueTypes.String, loginClaim.OriginalIssuer);
				}
				else if (SPOriginalIssuers.GetIssuerType(loginClaim.OriginalIssuer) == SPOriginalIssuerType.Forms)
				{
					if (SPWebService.ContentService.MembershipUserKeyType == SPMembershipUserKeyType.ProviderUserKey)
					{
						spclaim = SPClaimProviderManager.GetProviderUserKeyClaimForForms(claimsIdentity, loginClaim, spclaim);
					}
				}
				else if (SPOriginalIssuers.GetIssuerType(loginClaim.OriginalIssuer) == SPOriginalIssuerType.TrustedProvider)
				{
					spclaim = SPClaimProviderManager.GetProviderUserKeyClaimForTrustedUser(claimsIdentity, loginClaim);
					if (spclaim == null)
					{
						spclaim = loginClaim;
					}
				}
			}
			return spclaim;
		}

		// Token: 0x0601153D RID: 70973 RVA: 0x006BDB14 File Offset: 0x006BBD14
		internal static SPTrustedLoginProvider GetValidTrustedLoginProvider(string trustedLoginProviderName)
		{
			if (trustedLoginProviderName == null)
			{
				throw new ArgumentNullException("trustedLoginProviderName");
			}
			SPTrustedLoginProvider sptrustedLoginProvider;
			if (null == (sptrustedLoginProvider = SPSecurityTokenServiceManager.Local.TrustedLoginProviders[trustedLoginProviderName]))
			{
				ULS.SendTraceTag(5326105U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Trusted provider is missing. Provider: '{0}'", new object[] { trustedLoginProviderName });
				sptrustedLoginProvider = null;
			}
			else if (sptrustedLoginProvider.ClaimProvider == null)
			{
				ULS.SendTraceTag(5326106U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not get claim provider for trusted provider. Provider: '{0}'", new object[] { trustedLoginProviderName });
				sptrustedLoginProvider = null;
			}
			else if (sptrustedLoginProvider.IdentityClaimTypeInformation == null)
			{
				ULS.SendTraceTag(5326107U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Trusted provider does not have identity claim information. Provider: '{0}'", new object[] { trustedLoginProviderName });
				sptrustedLoginProvider = null;
			}
			else
			{
				ULS.SendTraceTag(5326108U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Found valid trusted provider. Provider: '{0}'", new object[] { trustedLoginProviderName });
			}
			return sptrustedLoginProvider;
		}

		// Token: 0x0601153E RID: 70974 RVA: 0x006BDBF8 File Offset: 0x006BBDF8
		private static SPClaim GetProviderUserKeyClaimForForms(IClaimsIdentity claimsIdentity, SPClaim loginClaim, SPClaim result)
		{
			Claim singleClaim;
			if (claimsIdentity != null && (singleClaim = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.ProviderUserKey, loginClaim.OriginalIssuer)) != null)
			{
				result = singleClaim.CreateSPClaim();
			}
			else
			{
				string issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(loginClaim.OriginalIssuer);
				MembershipProvider membershipProvider = Membership.Providers[issuerIdentifier];
				if (membershipProvider != null)
				{
					using (SPClaimProviderManager.CreateClaimOperationContextScopeOrDefault())
					{
						MembershipUser user = membershipProvider.GetUser(loginClaim.Value, false);
						if (user != null)
						{
							result = new SPClaim(SPClaimTypes.ProviderUserKey, user.ProviderUserKey.ToString(), SPClaimValueTypes.String, loginClaim.OriginalIssuer);
						}
						else
						{
							ULS.SendTraceTag(1764781421U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Error loading the ProviderUserKey for user '{0}', falling back to reusing username.", new object[] { loginClaim.Value });
						}
						return result;
					}
				}
				SPUserUtility.ReportMissingProvider(issuerIdentifier, false);
			}
			return result;
		}

		// Token: 0x0601153F RID: 70975 RVA: 0x006BDCD8 File Offset: 0x006BBED8
		private static SPClaimsOperationContextScope CreateClaimOperationContextScopeOrDefault()
		{
			SPClaimsOperationContextScope spclaimsOperationContextScope = null;
			try
			{
				SPSite site;
				if (SPClaimsOperationContext.Current != null)
				{
					ULS.SendTraceTag(4486051U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since there is one on the thread already. Uri: '{0}'", new object[] { SPClaimsOperationContext.Current.Uri });
				}
				else if (!SPContext.IsCurrentContextInitialized || SPContext.Current == null || (site = SPContext.Current.Site) == null)
				{
					ULS.SendTraceTag(4486080U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since SPContext.Current.Site is null");
				}
				else
				{
					ULS.SendTraceTag(4486081U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Creating SPClaimsOperationContext using Site '{0}' since SPContext.Current.Site is not null", new object[] { site.PrimaryUri });
					spclaimsOperationContextScope = new SPClaimsOperationContextScope(SPClaimsOperationContext.Create(site));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4486082U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't create claims operation from claims identity. Exception: {0}", new object[] { ex });
			}
			return spclaimsOperationContextScope;
		}

		// Token: 0x06011540 RID: 70976 RVA: 0x006BDDC4 File Offset: 0x006BBFC4
		private static SPClaim GetProviderUserKeyClaimForTrustedUser(IClaimsIdentity claimsIdentity, SPClaim userIdentityClaim)
		{
			if (userIdentityClaim == null)
			{
				throw new ArgumentNullException("userIdentityClaim");
			}
			SPClaim spclaim = null;
			string issuerIdentifier;
			SPTrustedLoginProvider validTrustedLoginProvider;
			if (SPOriginalIssuerType.TrustedProvider != SPOriginalIssuers.GetIssuerType(userIdentityClaim.OriginalIssuer))
			{
				ULS.SendTraceTag(5326109U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "User is not a trusted user. User: '{0}'", new object[] { userIdentityClaim.Value });
			}
			else if ((issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(userIdentityClaim.OriginalIssuer)) == null || string.IsNullOrEmpty(issuerIdentifier))
			{
				ULS.SendTraceTag(5326110U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Missing the trusted provider name for user. User: '{0}'.", new object[] { userIdentityClaim.Value });
			}
			else if (!(null == (validTrustedLoginProvider = SPClaimProviderManager.GetValidTrustedLoginProvider(issuerIdentifier))))
			{
				string claimTypeForUserKey;
				string text;
				Claim singleClaim;
				if (!validTrustedLoginProvider.ClaimProvider.SupportsUserKey)
				{
					ULS.SendTraceTag(5326111U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Claim provider does not support user keys. Claim Provider: '{0}'", new object[] { validTrustedLoginProvider.ClaimProvider.Name });
				}
				else if ((claimTypeForUserKey = validTrustedLoginProvider.ClaimProvider.GetClaimTypeForUserKey()) == null || string.IsNullOrEmpty(claimTypeForUserKey))
				{
					ULS.SendTraceTag(5326112U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Claim provider is not reporting a claim type of user keys. Claim Provider: '{0}'", new object[] { validTrustedLoginProvider.ClaimProvider.Name });
				}
				else if ((text = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, validTrustedLoginProvider.Name)) == null)
				{
					ULS.SendTraceTag(5326113U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Could not build original issue for claim provider with name '{0}'.", new object[] { validTrustedLoginProvider.ClaimProvider.Name });
				}
				else if (claimsIdentity != null && (singleClaim = claimsIdentity.Claims.GetSingleClaim(claimTypeForUserKey, text)) != null && !string.IsNullOrEmpty(singleClaim.Value))
				{
					ULS.SendTraceTag(5326114U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Getting user key for trusted user '{0}' from claims identity.", new object[] { userIdentityClaim.Value });
					spclaim = singleClaim.CreateSPClaim();
					ULS.SendTraceTag(5326115U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Got user key '{0}' for trusted user '{1}' from claims identity.", new object[] { spclaim.Value, userIdentityClaim.Value });
				}
				else if ((spclaim = validTrustedLoginProvider.ClaimProvider.UserKeyForEntity(userIdentityClaim)) == null)
				{
					ULS.SendTraceTag(5326144U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Error loading the ProviderUserKey for user '{0}', falling back to reusing username.", new object[] { userIdentityClaim.Value });
				}
				else
				{
					ULS.SendTraceTag(5326145U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Got user key '{0}' for trusted user '{1}' from custom claim provider '{2}'.", new object[] { spclaim.Value, userIdentityClaim.Value, validTrustedLoginProvider.ClaimProviderName });
				}
			}
			return spclaim;
		}

		// Token: 0x06011541 RID: 70977 RVA: 0x006BE060 File Offset: 0x006BC260
		internal static SPClaim GetProviderUserKeyClaim(SPClaim identityToGetKeyFor)
		{
			if (identityToGetKeyFor == null)
			{
				throw new ArgumentNullException("identityToGetKeyFor");
			}
			if (!SPClaimProviderManager.IsIdentityClaim(identityToGetKeyFor.ClaimType, identityToGetKeyFor.OriginalIssuer))
			{
				throw new ArgumentException(null, "identityToGetKeyFor");
			}
			IClaimsIdentity claimsIdentity;
			Claim claim;
			if ((HttpContext.Current == null || HttpContext.Current.User == null || (claimsIdentity = HttpContext.Current.User.Identity as IClaimsIdentity) == null || (claim = claimsIdentity.Claims.GetSingleClaim(identityToGetKeyFor.ClaimType, identityToGetKeyFor.OriginalIssuer)) == null || !string.Equals(claim.Value, identityToGetKeyFor.Value, StringComparison.OrdinalIgnoreCase)) && (Thread.CurrentPrincipal == null || (claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity) == null || (claim = claimsIdentity.Claims.GetSingleClaim(identityToGetKeyFor.ClaimType, identityToGetKeyFor.OriginalIssuer)) == null || !string.Equals(claim.Value, identityToGetKeyFor.Value, StringComparison.OrdinalIgnoreCase)))
			{
				claimsIdentity = null;
			}
			return SPClaimProviderManager.GetProviderUserKeyClaim(claimsIdentity, identityToGetKeyFor);
		}

		// Token: 0x06011542 RID: 70978 RVA: 0x006BE14C File Offset: 0x006BC34C
		internal static string GetProviderUserKey(IClaimsIdentity claimsIdentity, string encodedIdentityClaimSuffix)
		{
			if (string.IsNullOrEmpty(encodedIdentityClaimSuffix))
			{
				throw new ArgumentNullException("encodedIdentityClaimSuffix");
			}
			SPClaim spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(encodedIdentityClaimSuffix);
			SPClaim providerUserKeyClaim = SPClaimProviderManager.GetProviderUserKeyClaim(claimsIdentity, spclaim);
			return SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(providerUserKeyClaim.ClaimType, providerUserKeyClaim.Value, providerUserKeyClaim.ValueType, providerUserKeyClaim.OriginalIssuer);
		}

		// Token: 0x06011543 RID: 70979 RVA: 0x006BE19C File Offset: 0x006BC39C
		internal static string GetProviderUserKey(string encodedIdentityClaimSuffix)
		{
			if (string.IsNullOrEmpty(encodedIdentityClaimSuffix))
			{
				throw new ArgumentNullException("encodedIdentityClaimSuffix");
			}
			IClaimsIdentity claimsIdentity;
			if ((HttpContext.Current == null || HttpContext.Current.User == null || (claimsIdentity = HttpContext.Current.User.Identity as IClaimsIdentity) == null || claimsIdentity.Name == null || !string.Equals(encodedIdentityClaimSuffix, claimsIdentity.Name, StringComparison.OrdinalIgnoreCase)) && (Thread.CurrentPrincipal == null || (claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity) == null || claimsIdentity.Name == null || !string.Equals(encodedIdentityClaimSuffix, claimsIdentity.Name, StringComparison.OrdinalIgnoreCase)))
			{
				claimsIdentity = null;
			}
			return SPClaimProviderManager.GetProviderUserKey(claimsIdentity, encodedIdentityClaimSuffix);
		}

		// Token: 0x06011544 RID: 70980 RVA: 0x006BE23C File Offset: 0x006BC43C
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
			SPClaim spclaim = null;
			if (originalIssuerType != SPOriginalIssuerType.Forms)
			{
				if (originalIssuerType != SPOriginalIssuerType.TrustedProvider)
				{
					if (originalIssuerType == SPOriginalIssuerType.Windows)
					{
						spclaim = new SPClaim(SPClaimTypes.PrimarySid, providerUserKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
					}
				}
				else if (!string.IsNullOrWhiteSpace(originalIssuerIdentifier))
				{
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenTrustedProviderEncodeUserKeyFix))
					{
						spclaim = SPClaimProviderManager.GetProviderUserKeyOrIdentifierClaimForTrustedProvider(originalIssuerIdentifier, providerUserKeyValue);
					}
					else
					{
						ULS.SendTraceTag(3526932U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "EncodeProviderUserKey: Proceeded since originalIssuerIdentifier has a value '{0}'", new object[] { originalIssuerIdentifier });
						SPTrustedLoginProvider sptrustedLoginProvider = SPSecurityTokenServiceManager.Local.TrustedLoginProviders[originalIssuerIdentifier];
						if (sptrustedLoginProvider != null)
						{
							if (sptrustedLoginProvider.ClaimProviderName != null)
							{
								ULS.SendTraceTag(3526933U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "EncodeProviderUserKey: Trusted provider '{0}' has a custom claim provider registered with name '{1}'. Will use it to try to encode provider user key.", new object[] { originalIssuerIdentifier, sptrustedLoginProvider.ClaimProviderName });
								SPClaimProviderDefinition claimProvider = SPClaimProviderManager.Local.GetClaimProvider(sptrustedLoginProvider.ClaimProviderName);
								if (claimProvider != null)
								{
									SPClaimProvider claimProvider2 = claimProvider.ClaimProvider;
									if (claimProvider2.SupportsUserKey)
									{
										spclaim = new SPClaim(claimProvider2.GetClaimTypeForUserKey(), providerUserKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
									}
								}
							}
							else
							{
								ULS.SendTraceTag(3526934U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "EncodeProviderUserKey: No custom claim provider registered for trusted login provider '{0}', reverting to mapped identity claim", new object[] { originalIssuerIdentifier });
								string mappedClaimType = sptrustedLoginProvider.IdentityClaimTypeInformation.MappedClaimType;
								spclaim = new SPClaim(mappedClaimType, providerUserKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
							}
						}
						else
						{
							ULS.SendTraceTag(3526935U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "EncodeProviderUserKey: Invalid trusted login provider name '{0}'", new object[] { originalIssuerIdentifier });
						}
					}
				}
			}
			else
			{
				spclaim = new SPClaim(SPClaimTypes.ProviderUserKey, providerUserKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
			}
			if (spclaim != null)
			{
				ULS.SendTraceTag(3526936U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "EncodeProviderUserKey: Created claim '{0}'. Returning an encoded membership value.", new object[] { spclaim });
				return SPClaimEncodingManager.ConvertClaimToMembership(spclaim.ClaimType, spclaim.Value, spclaim.ValueType, spclaim.OriginalIssuer).ToLowerInvariant();
			}
			ULS.SendTraceTag(2134106U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "EncodeProviderUserKey couldn't encode provider user key for input [originalIssuerType:'{0}'] [originalIssuerIdentifier:'{1}'] [providerUserKeyValue:'{2}']", new object[] { originalIssuerType, originalIssuerIdentifier, providerUserKeyValue });
			return string.Empty;
		}

		// Token: 0x06011545 RID: 70981 RVA: 0x006BE494 File Offset: 0x006BC694
		private static SPClaim GetProviderUserKeyOrIdentifierClaimForTrustedProvider(string originalIssuerIdentifier, string providerUserKeyValue)
		{
			if (string.IsNullOrWhiteSpace(originalIssuerIdentifier))
			{
				ULS.SendTraceTag(8196495U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "GetProviderUserKeyOrIdentifierClaimForTrustedProvider: originalIssuerIdentifier is null or empty.");
				throw new ArgumentNullException("originalIssuerIdentifier");
			}
			if (string.IsNullOrWhiteSpace(providerUserKeyValue))
			{
				ULS.SendTraceTag(8196496U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "GetProviderUserKeyOrIdentifierClaimForTrustedProvider: providerUserKeyValue is null or empty.");
				throw new ArgumentNullException("providerUserKeyValue");
			}
			SPClaim spclaim = null;
			SPTrustedLoginProvider sptrustedLoginProvider = SPSecurityTokenServiceManager.Local.TrustedLoginProviders[originalIssuerIdentifier];
			SPClaimProvider claimProvider;
			if (sptrustedLoginProvider == null)
			{
				ULS.SendTraceTag(8196497U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not retrieve the SPTrustedLoginProvider with identifier '{0}'", new object[] { originalIssuerIdentifier });
			}
			else if ((claimProvider = sptrustedLoginProvider.ClaimProvider) != null)
			{
				if (claimProvider.SupportsUserKey)
				{
					spclaim = new SPClaim(claimProvider.GetClaimTypeForUserKey(), providerUserKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, originalIssuerIdentifier));
				}
				else if (sptrustedLoginProvider.HasClaimTypeInformation)
				{
					ULS.SendTraceTag(8196498U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "GetProviderUserKeyOrIdentifierClaimForTrustedProvider: Custom claim provider does not support UserKey.  Attempting to encode identity claim.");
					spclaim = SPClaimProviderManager.EncodeTrustedProviderIdentityClaim(providerUserKeyValue, sptrustedLoginProvider);
				}
			}
			else
			{
				ULS.SendTraceTag(8196499U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "GetProviderUserKeyOrIdentifierClaimForTrustedProvider: Trying to use the provided claim type information to encode provider user key.");
				spclaim = SPClaimProviderManager.EncodeTrustedProviderIdentityClaim(providerUserKeyValue, sptrustedLoginProvider);
				if (spclaim == null)
				{
					ULS.SendTraceTag(8196500U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "GetProviderUserKeyOrIdentifierClaimForTrustedProvider: Couldn't find a claim provider nor claim type information to encode provider user key.");
				}
			}
			return spclaim;
		}

		// Token: 0x06011546 RID: 70982 RVA: 0x006BE5C8 File Offset: 0x006BC7C8
		private static SPClaim EncodeTrustedProviderIdentityClaim(string providerUserKeyValue, SPTrustedLoginProvider trustedLoginProvider)
		{
			if (string.IsNullOrEmpty(providerUserKeyValue))
			{
				ULS.SendTraceTag(8196501U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "EncodeTrustedProviderIdentityClaim: providerUserKeyValue is null or empty.");
				throw new ArgumentNullException("providerUserKeyValue");
			}
			if (trustedLoginProvider == null)
			{
				ULS.SendTraceTag(8196502U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "EncodeTrustedProviderIdentityClaim: trustedLoginProvider is null.");
				throw new ArgumentNullException("trustedLoginProvider");
			}
			if (trustedLoginProvider.ClaimProvider != null && trustedLoginProvider.ClaimProvider.SupportsUserKey)
			{
				ULS.SendTraceTag(8196503U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Claim provider '{0}' supports UserKey so we should not be falling back to the identifier claim.", new object[] { trustedLoginProvider.ClaimProvider.DisplayName });
				throw new InvalidOperationException();
			}
			SPClaim spclaim = null;
			string name = trustedLoginProvider.Name;
			ULS.SendTraceTag(8196504U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "EncodeTrustedProviderIdentityClaim: Cannot encode UserKey claim for trusted login provider '{0}', reverting to mapped identity claim", new object[] { name });
			if (trustedLoginProvider.IdentityClaimTypeInformation == null)
			{
				ULS.SendTraceTag(8196505U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "EncodeTrustedProviderIdentityClaim: login provider does not have identity claim type information. LoginProvider: '{0}'", new object[] { trustedLoginProvider.Name });
			}
			else if (string.IsNullOrEmpty(trustedLoginProvider.IdentityClaimTypeInformation.MappedClaimType))
			{
				ULS.SendTraceTag(8196506U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "EncodeTrustedProviderIdentityClaim: login provider identity claim type information does not have the mapped claim type. LoginProvider: '{0}'", new object[] { trustedLoginProvider.Name });
			}
			else
			{
				string mappedClaimType = trustedLoginProvider.IdentityClaimTypeInformation.MappedClaimType;
				string text = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, name);
				ULS.SendTraceTag(8196507U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Creating the claim: claimType: '{0}', Value: '{1}', Issuer: '{2}'.", new object[] { mappedClaimType, providerUserKeyValue, text });
				spclaim = new SPClaim(mappedClaimType, providerUserKeyValue, SPClaimValueTypes.String, text);
			}
			if (spclaim == null)
			{
				ULS.SendTraceTag(8196508U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "EncodeTrustedProviderIdentityClaim: Failed to identify and encode the identifier claim.");
			}
			return spclaim;
		}

		// Token: 0x170054A0 RID: 21664
		// (get) Token: 0x06011547 RID: 70983 RVA: 0x006BE781 File Offset: 0x006BC981
		public IEnumerable<SPClaimProviderDefinition> ClaimProviders
		{
			get
			{
				return this.m_ClaimProviders;
			}
		}

		// Token: 0x170054A1 RID: 21665
		// (get) Token: 0x06011548 RID: 70984 RVA: 0x006BE954 File Offset: 0x006BCB54
		public IEnumerable<SPTrustedClaimProvider> TrustedClaimProviders
		{
			get
			{
				SPSecurityTokenServiceManager manager = SPSecurityTokenServiceManager.Local;
				SPTrustedClaimProvider item = null;
				foreach (SPTrustedLoginProvider provider in manager.TrustedLoginProviders)
				{
					if (provider.ClaimProvider != null && (item = provider.ClaimProvider as SPTrustedClaimProvider) != null)
					{
						yield return item;
					}
				}
				yield break;
			}
		}

		// Token: 0x170054A2 RID: 21666
		// (get) Token: 0x06011549 RID: 70985 RVA: 0x006BEB04 File Offset: 0x006BCD04
		public IEnumerable<string> TrustedClaimProviderMappableClaims
		{
			get
			{
				foreach (string claimType in SPClaimProviderManager.BasicClaimTypes)
				{
					if (!SPTrustedClaimTypeInformation.IsClaimTypeReserved(claimType))
					{
						yield return claimType;
					}
				}
				yield break;
			}
		}

		// Token: 0x0601154A RID: 70986 RVA: 0x006BEB24 File Offset: 0x006BCD24
		public void AddClaimProvider(SPClaimProviderDefinition claimProviderDefinition)
		{
			if (claimProviderDefinition == null)
			{
				throw new ArgumentNullException("claimProviderDefinition");
			}
			if (!claimProviderDefinition.IsValid)
			{
				throw new ArgumentException(SPResource.GetString("ClaimProviderExceptionNotValidClaimProvider", new object[0]));
			}
			if (claimProviderDefinition.ClaimProvider.Name.Length > 50)
			{
				throw new ArgumentException(SPResource.GetString("ClaimProviderMaxLength", new object[0]));
			}
			SPClaimProvider spclaimProvider = null;
			if (this.IsClaimProviderNameInUse(claimProviderDefinition.ClaimProvider.Name, out spclaimProvider))
			{
				SPTrustedClaimProviderDefinition sptrustedClaimProviderDefinition = claimProviderDefinition as SPTrustedClaimProviderDefinition;
				SPTrustedClaimProvider sptrustedClaimProvider;
				if (spclaimProvider == null || sptrustedClaimProviderDefinition == null || (sptrustedClaimProvider = spclaimProvider as SPTrustedClaimProvider) == null || !string.Equals(sptrustedClaimProvider.Name, sptrustedClaimProviderDefinition.ClaimProvider.Name, StringComparison.OrdinalIgnoreCase))
				{
					throw new ArgumentException(SPResource.GetString("ClaimProviderExceptionDuplicateName", new object[0]));
				}
			}
			this.m_EnabledAndTrustedClaimProviderByName = null;
			this.m_EnabledClaimProviderByName = null;
			this.m_ClaimProviders.Add(claimProviderDefinition);
		}

		// Token: 0x0601154B RID: 70987 RVA: 0x006BEC00 File Offset: 0x006BCE00
		public void DeleteClaimProvider(SPClaimProviderDefinition claimProviderDefinition)
		{
			if (claimProviderDefinition == null)
			{
				throw new ArgumentNullException("claimProviderDefinition");
			}
			bool flag = false;
			foreach (SPClaimProviderDefinition spclaimProviderDefinition in this.m_ClaimProviders)
			{
				if (claimProviderDefinition == spclaimProviderDefinition)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				throw new ArgumentException(SPResource.GetString("ClaimProviderExceptionNoSuchClaimProvider", new object[0]));
			}
			this.m_EnabledAndTrustedClaimProviderByName = null;
			this.m_EnabledClaimProviderByName = null;
			this.m_ClaimProviders.Remove(claimProviderDefinition);
		}

		// Token: 0x0601154C RID: 70988 RVA: 0x006BEC98 File Offset: 0x006BCE98
		public void DeleteClaimProvider(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			SPClaimProviderDefinition claimProvider = this.GetClaimProvider(name);
			if (claimProvider == null)
			{
				throw new ArgumentException(SPResource.GetString("ClaimProviderExceptionNoSuchClaimProvider", new object[0]));
			}
			this.m_EnabledAndTrustedClaimProviderByName = null;
			this.m_EnabledClaimProviderByName = null;
			this.m_ClaimProviders.Remove(claimProvider);
		}

		// Token: 0x0601154D RID: 70989 RVA: 0x006BECF0 File Offset: 0x006BCEF0
		public bool DoesClaimProviderExist(string name)
		{
			bool flag = false;
			if (this.GetClaimProvider(name) != null)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601154E RID: 70990 RVA: 0x006BED0C File Offset: 0x006BCF0C
		public SPClaimProviderDefinition GetClaimProvider(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			foreach (SPClaimProviderDefinition spclaimProviderDefinition in this.m_ClaimProviders)
			{
				if (string.Equals(spclaimProviderDefinition.ClaimProvider.Name, name, StringComparison.OrdinalIgnoreCase))
				{
					return spclaimProviderDefinition;
				}
			}
			return null;
		}

		// Token: 0x0601154F RID: 70991 RVA: 0x006BED84 File Offset: 0x006BCF84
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

		// Token: 0x06011550 RID: 70992 RVA: 0x006BEDAF File Offset: 0x006BCFAF
		public IEnumerable<KeyValuePair<char, string>> GetClaimTypeEncodings()
		{
			return SPClaimEncodingManager.GetClaimTypeEncodings();
		}

		// Token: 0x06011551 RID: 70993 RVA: 0x006BEDB8 File Offset: 0x006BCFB8
		public SPClaimProviderDefinition GetClaimProviderDefinitionForClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			SPClaimProviderDefinition spclaimProviderDefinition = null;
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
				spclaimProviderDefinition = SPClaimProviderManager.Local.GetClaimProvider(text);
			}
			return spclaimProviderDefinition;
		}

		// Token: 0x06011552 RID: 70994 RVA: 0x006BEE38 File Offset: 0x006BD038
		public override void Update()
		{
			SPClaimEncodingManager local = SPClaimEncodingManager.Local;
			local.Refresh(this);
			base.Update();
		}

		// Token: 0x170054A3 RID: 21667
		// (get) Token: 0x06011553 RID: 70995 RVA: 0x006BEE58 File Offset: 0x006BD058
		public static IEnumerable<string> BasicClaimTypes
		{
			get
			{
				return SPClaimEncodingManager.ClaimsTypeEncoding.BasicClaimTypes.Values;
			}
		}

		// Token: 0x170054A4 RID: 21668
		// (get) Token: 0x06011554 RID: 70996 RVA: 0x006BEE64 File Offset: 0x006BD064
		public static IEnumerable<string> BasicClaimValueTypes
		{
			get
			{
				return SPClaimEncodingManager.ClaimsValueTypeEncoding.BasicClaimValueTypes.Values;
			}
		}

		// Token: 0x06011555 RID: 70997 RVA: 0x006BEE70 File Offset: 0x006BD070
		public static SPClaim CreateUserClaim(string userIdentifier, SPOriginalIssuerType issuerType)
		{
			if (SPOriginalIssuers.DoesIssuerTypeNeedIdentifier(issuerType))
			{
				throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument", new object[0]), "issuerType");
			}
			return SPClaimProviderManager.CreateUserClaim(userIdentifier, issuerType, null);
		}

		// Token: 0x06011556 RID: 70998 RVA: 0x006BEEA0 File Offset: 0x006BD0A0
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
					throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "issuerIdentifier");
				}
			}
			SPClaim spclaim;
			if (issuerType != SPOriginalIssuerType.Forms)
			{
				if (issuerType != SPOriginalIssuerType.TrustedProvider)
				{
					if (issuerType != SPOriginalIssuerType.Windows)
					{
						throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument", new object[0]), "issuerType");
					}
					spclaim = new SPClaim(SPClaimTypes.UserLogonName, userIdentifier, SPClaimValueTypes.String, SPOriginalIssuers.Format(issuerType));
				}
				else
				{
					SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
					SPTrustedLoginProvider sptrustedLoginProvider = local.TrustedLoginProviders[issuerIdentifier];
					if (null == sptrustedLoginProvider)
					{
						throw new ArgumentException("issuerIdentifier");
					}
					spclaim = new SPClaim(sptrustedLoginProvider.IdentityClaimTypeInformation.MappedClaimType, userIdentifier, SPClaimValueTypes.String, SPOriginalIssuers.Format(issuerType, issuerIdentifier));
				}
			}
			else
			{
				spclaim = new SPClaim(SPClaimTypes.UserLogonName, userIdentifier, SPClaimValueTypes.String, SPOriginalIssuers.Format(issuerType, issuerIdentifier));
			}
			return spclaim;
		}

		// Token: 0x170054A5 RID: 21669
		// (get) Token: 0x06011557 RID: 70999 RVA: 0x006BEFA0 File Offset: 0x006BD1A0
		public static SPClaimProviderManager Local
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
				}
				SPSecurityTokenService local2 = SPSecurityTokenService.Local;
				if (null == local2)
				{
					throw new InvalidOperationException(SPResource.GetString("NoSecurityTokenServiceObject", new object[0]));
				}
				SPClaimProviderManager spclaimProviderManager = local.GetObject("ClaimProviderManager", local2.Id, typeof(SPClaimProviderManager)) as SPClaimProviderManager;
				if (null == spclaimProviderManager)
				{
					throw new InvalidOperationException(SPResource.GetString("NoClaimProviderManagerObject", new object[0]));
				}
				return spclaimProviderManager;
			}
		}

		// Token: 0x06011558 RID: 71000 RVA: 0x006BF038 File Offset: 0x006BD238
		public static bool IsClaimsUser()
		{
			return Thread.CurrentPrincipal is IClaimsPrincipal;
		}

		// Token: 0x06011559 RID: 71001 RVA: 0x006BF048 File Offset: 0x006BD248
		public static bool IsClaimsUserAndMatchesIdentityClaim(SPClaim identityClaim)
		{
			if (identityClaim == null)
			{
				throw new ArgumentNullException("identityClaim");
			}
			bool flag = false;
			if (!SPClaimProviderManager.IsClaimsUser())
			{
				flag = false;
			}
			else if (Thread.CurrentPrincipal.Identity == null)
			{
				ULS.SendTraceTag(898134U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No identity on principal.");
			}
			else if (string.IsNullOrEmpty(Thread.CurrentPrincipal.Identity.Name))
			{
				flag = false;
				ULS.SendTraceTag(898135U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No name on identity.");
			}
			else if (!SPClaimProviderManager.IsIdentityClaim(identityClaim.ClaimType, identityClaim.OriginalIssuer))
			{
				flag = false;
			}
			else
			{
				SPClaim spclaim = null;
				string name = Thread.CurrentPrincipal.Identity.Name;
				try
				{
					spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(name);
				}
				catch (Exception ex)
				{
					spclaim = null;
					ULS.SendTraceTag(898136U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not decode '{0}': '{1}'", new object[]
					{
						name,
						ex.ToString()
					});
				}
				if (spclaim == null || !spclaim.Equals(identityClaim))
				{
					flag = false;
				}
				else if (spclaim.Equals(identityClaim))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0601155A RID: 71002 RVA: 0x006BF160 File Offset: 0x006BD360
		public static bool IsEncodedClaim(string value)
		{
			return SPClaimEncodingManager.IsEncodedClaim(value);
		}

		// Token: 0x0601155B RID: 71003 RVA: 0x006BF168 File Offset: 0x006BD368
		public string EncodeClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return SPClaimEncodingManager.EncodeClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x0601155C RID: 71004 RVA: 0x006BF195 File Offset: 0x006BD395
		public SPClaim DecodeClaim(string value)
		{
			return SPClaimEncodingManager.DecodeClaim(value);
		}

		// Token: 0x0601155D RID: 71005 RVA: 0x006BF19D File Offset: 0x006BD39D
		public static bool IsUserIdentifierClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return SPClaimProviderManager.IsUserIdentifierClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x0601155E RID: 71006 RVA: 0x006BF1CC File Offset: 0x006BD3CC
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
			bool flag = false;
			if (SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, claimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, claimValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claimOriginalIssuer))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601155F RID: 71007 RVA: 0x006BF23C File Offset: 0x006BD43C
		public static SPClaim DecodeUserIdentifierClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return SPClaimProviderManager.DecodeUserIdentifierClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x06011560 RID: 71008 RVA: 0x006BF278 File Offset: 0x006BD478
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
			if (!SPClaimProviderManager.IsUserIdentifierClaim(claimType, claimValue, claimValueType, claimOriginalIssuer))
			{
				throw new ArgumentException(null, "claim");
			}
			return SPClaimEncodingManager.DecodeClaimFromFormsSuffix(claimValue);
		}

		// Token: 0x06011561 RID: 71009 RVA: 0x006BF2DC File Offset: 0x006BD4DC
		public SPClaim DecodeClaimFromFormsSuffix(string value)
		{
			return SPClaimEncodingManager.DecodeClaimFromFormsSuffix(value);
		}

		// Token: 0x06011562 RID: 71010 RVA: 0x006BF2E4 File Offset: 0x006BD4E4
		public SPClaim ConvertIdentifierToClaim(string identifier, SPIdentifierTypes type)
		{
			if (identifier == null)
			{
				throw new ArgumentNullException("identifier");
			}
			SPClaim spclaim = null;
			if (SPIdentifierTypes.WindowsSamAccountName == type)
			{
				spclaim = SPActiveDirectoryClaimProvider.CreateUserClaim(identifier);
			}
			else if (SPIdentifierTypes.WindowsSecurityGroupName == type)
			{
				NTAccount ntaccount = new NTAccount(identifier);
				SecurityIdentifier securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
				spclaim = SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(securityIdentifier.Value);
			}
			else if (SPIdentifierTypes.WindowsSecurityGroupSid == type)
			{
				spclaim = SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(identifier);
			}
			else if (SPIdentifierTypes.FormsUser == type)
			{
				spclaim = SPFormsClaimProvider.CreateMembershipClaim(identifier);
			}
			else if (SPIdentifierTypes.FormsRole == type)
			{
				spclaim = SPFormsClaimProvider.CreateRoleClaim(identifier);
			}
			else if (SPIdentifierTypes.EncodedClaim == type)
			{
				if (!SPClaimEncodingManager.IsEncodedClaim(identifier))
				{
					throw new ArgumentException(null, "identifier");
				}
				spclaim = this.DecodeClaim(identifier);
			}
			return spclaim;
		}

		// Token: 0x06011563 RID: 71011 RVA: 0x006BF388 File Offset: 0x006BD588
		public string ConvertClaimToIdentifier(string encodedClaim)
		{
			if (string.IsNullOrEmpty(encodedClaim))
			{
				throw new ArgumentNullException("encodedClaim");
			}
			SPClaimProviderConvertUserFromClaim spclaimProviderConvertUserFromClaim = new SPClaimProviderConvertUserFromClaim();
			string text = spclaimProviderConvertUserFromClaim.ConvertFromOldUser(encodedClaim, SPWebApplication.AuthenticationMethod.Claims, false);
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentException(SPResource.GetString("ConvertClaimToIdentifierArgumentNotIdentifier", new object[0]), "encodedClaim");
			}
			return text;
		}

		// Token: 0x06011564 RID: 71012 RVA: 0x006BF3DC File Offset: 0x006BD5DC
		public SPClaim ConvertSPUserToClaim(SPUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			SPClaim spclaim = null;
			string sid = user.Sid;
			string loginName = user.LoginName;
			bool flag;
			if ((flag = user.PrincipalType == SPPrincipalType.SecurityGroup) || user.PrincipalType == SPPrincipalType.DistributionList)
			{
				if (!string.IsNullOrEmpty(sid))
				{
					if (flag)
					{
						spclaim = SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(sid);
					}
					else
					{
						spclaim = SPActiveDirectoryClaimProvider.CreateDistributionListClaim(sid);
					}
					ULS.SendTraceTag(1053058U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPUser is {0} with SID '{1}'.", new object[]
					{
						flag ? "security group" : "distribution list",
						sid
					});
				}
				else
				{
					if (string.IsNullOrEmpty(loginName) || !SPClaimEncodingManager.IsEncodedClaim(loginName))
					{
						ULS.SendTraceTag(1053060U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPUser is marked as a {0} but does not contain a SID or an encoded claim.", new object[] { flag ? "security group" : "distribution list" });
						throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "user");
					}
					spclaim = this.DecodeClaim(loginName);
					ULS.SendTraceTag(1053059U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPUser is {0} with claim value '{1}'.", new object[]
					{
						flag ? "security group" : "distribution list",
						loginName
					});
				}
			}
			else if (user.PrincipalType == SPPrincipalType.User)
			{
				if (string.IsNullOrEmpty(loginName))
				{
					ULS.SendTraceTag(1053061U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPUser is user but does not have login name.");
					throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "user");
				}
				if (SPClaimEncodingManager.IsEncodedClaim(loginName))
				{
					spclaim = this.DecodeClaim(loginName);
				}
				else
				{
					spclaim = SPActiveDirectoryClaimProvider.CreateUserClaim(loginName);
				}
				ULS.SendTraceTag(1053062U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPUser is a user with login name '{0}'.", new object[] { loginName });
			}
			return spclaim;
		}

		// Token: 0x06011565 RID: 71013 RVA: 0x006BF5A0 File Offset: 0x006BD7A0
		public string GetUserIdentifierEncodedClaim(IIdentity identity)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			if (!(identity is IClaimsIdentity))
			{
				throw new ArgumentException(null, "identity");
			}
			return SPUtility.FormatAccountName("i", identity.Name);
		}

		// Token: 0x06011566 RID: 71014 RVA: 0x006BF5E8 File Offset: 0x006BD7E8
		public string GetUserIdentifierEncodedClaim(string identityName)
		{
			if (string.IsNullOrEmpty(identityName))
			{
				throw new ArgumentNullException("identityName");
			}
			SPClaimEncodingManager.DecodeClaimFromFormsSuffix(identityName);
			return SPUtility.FormatAccountName("i", identityName);
		}

		// Token: 0x06011567 RID: 71015 RVA: 0x006BF61C File Offset: 0x006BD81C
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
				type = assembly.GetType(typeName, true, true);
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(1701148471U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Error loading the claim hierarchy provider assembly {0} with type {1}.", new object[] { assemblyName, typeName });
			}
			if (type != null && !type.IsSubclassOf(typeof(SPClaimHierarchyProvider)))
			{
				ULS.SendTraceTag(1701148472U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Error: {0} is not of type SPClaimHierarchyProvider", new object[] { typeName });
				type = null;
			}
			return type;
		}

		// Token: 0x0400B72D RID: 46893
		internal const string ObjectName = "ClaimProviderManager";

		// Token: 0x0400B72E RID: 46894
		internal static object lockObj = new object();

		// Token: 0x0400B72F RID: 46895
		private static readonly Guid s_UseEnhancedUserKeyPipeline = new Guid("88D08A9D-059A-43DC-A8D2-4C578BA7E98F");

		// Token: 0x0400B730 RID: 46896
		[Persisted]
		private List<SPClaimProviderDefinition> m_ClaimProviders;

		// Token: 0x0400B731 RID: 46897
		[Persisted]
		private string m_HierarchyProviderAssemblyName;

		// Token: 0x0400B732 RID: 46898
		[Persisted]
		private string m_HierarchyProviderTypeName;

		// Token: 0x0400B733 RID: 46899
		private List<string> m_FarmMembershipProviderNames;

		// Token: 0x0400B734 RID: 46900
		private List<string> m_FarmRoleManagerNames;

		// Token: 0x0400B735 RID: 46901
		private bool m_hierarchyProviderLoaded;

		// Token: 0x0400B736 RID: 46902
		private SPClaimHierarchyProvider m_hierarchyProvider;

		// Token: 0x0400B737 RID: 46903
		private Dictionary<string, SPClaimProvider> m_EnabledAndTrustedClaimProviderByName;

		// Token: 0x0400B738 RID: 46904
		private Dictionary<string, SPClaimProviderDefinition> m_EnabledClaimProviderByName;
	}
}
