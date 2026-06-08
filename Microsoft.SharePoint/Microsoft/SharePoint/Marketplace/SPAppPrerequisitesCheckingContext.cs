using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace
{
	// Token: 0x02001CF9 RID: 7417
	internal class SPAppPrerequisitesCheckingContext
	{
		// Token: 0x06012552 RID: 75090 RVA: 0x007098DC File Offset: 0x00707ADC
		internal SPAppPrerequisitesCheckingContext(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.web = web;
			this.KnownCapabilityCheckerResults = new Dictionary<string, List<SPCapability>>();
		}

		// Token: 0x17005912 RID: 22802
		// (get) Token: 0x06012553 RID: 75091 RVA: 0x00709904 File Offset: 0x00707B04
		internal Dictionary<string, List<SPCapability>> EnabledFeatureDictionary
		{
			get
			{
				this.EnsureAllCapabilities();
				return this.enabledFeatureDictionary;
			}
		}

		// Token: 0x17005913 RID: 22803
		// (get) Token: 0x06012554 RID: 75092 RVA: 0x00709912 File Offset: 0x00707B12
		internal Dictionary<string, List<SPCapability>> DisabledFeatureDictionary
		{
			get
			{
				this.EnsureAllCapabilities();
				return this.disabledFeatureDictionary;
			}
		}

		// Token: 0x17005914 RID: 22804
		// (get) Token: 0x06012555 RID: 75093 RVA: 0x00709920 File Offset: 0x00707B20
		internal Dictionary<string, List<SPCapability>> UnavailableFeatureDictionary
		{
			get
			{
				this.EnsureAllCapabilities();
				return this.unavailableFeatureDictionary;
			}
		}

		// Token: 0x17005915 RID: 22805
		// (get) Token: 0x06012556 RID: 75094 RVA: 0x0070992E File Offset: 0x00707B2E
		internal Dictionary<string, SPCapability> DeploymentCapabilities
		{
			get
			{
				if (this.deploymentCapabilities == null)
				{
					this.EnsureDeploymentCapabilities();
				}
				return this.deploymentCapabilities;
			}
		}

		// Token: 0x17005916 RID: 22806
		// (get) Token: 0x06012557 RID: 75095 RVA: 0x00709944 File Offset: 0x00707B44
		// (set) Token: 0x06012558 RID: 75096 RVA: 0x0070994C File Offset: 0x00707B4C
		internal Dictionary<string, List<SPCapability>> KnownCapabilityCheckerResults { get; private set; }

		// Token: 0x17005917 RID: 22807
		// (get) Token: 0x06012559 RID: 75097 RVA: 0x00709958 File Offset: 0x00707B58
		private HashSet<SPFeatureDefinition> FeaturePack
		{
			get
			{
				if (!this.featurePackDefinitionsInitialized)
				{
					SPSiteSubscription siteSubscription = this.web.Site.SiteSubscription;
					if (siteSubscription != null)
					{
						try
						{
							SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
							this.featurePackDefinitions = settings.GetFeaturePackFeatureDefinitions();
						}
						catch (SPException)
						{
							this.featurePackDefinitions = new HashSet<SPFeatureDefinition>();
						}
					}
					this.featurePackDefinitionsInitialized = true;
				}
				return this.featurePackDefinitions;
			}
		}

		// Token: 0x17005918 RID: 22808
		// (get) Token: 0x0601255A RID: 75098 RVA: 0x007099C4 File Offset: 0x00707BC4
		internal SPWeb Web
		{
			get
			{
				return this.web;
			}
		}

		// Token: 0x17005919 RID: 22809
		// (get) Token: 0x0601255B RID: 75099 RVA: 0x007099CC File Offset: 0x00707BCC
		internal List<uint> InstalledLanguages
		{
			get
			{
				if (this.installedLanguages == null)
				{
					this.InitializeInstalledLanguages();
				}
				return this.installedLanguages;
			}
		}

		// Token: 0x0601255C RID: 75100 RVA: 0x007099E4 File Offset: 0x00707BE4
		private void InitializeInstalledLanguages()
		{
			this.installedLanguages = new List<uint>();
			foreach (object obj in SPLanguageSettings.GetGlobalInstalledLanguages(this.web.Site.CompatibilityLevel))
			{
				SPLanguage splanguage = (SPLanguage)obj;
				this.installedLanguages.Add((uint)splanguage.LCID);
			}
		}

		// Token: 0x0601255D RID: 75101 RVA: 0x00709A64 File Offset: 0x00707C64
		private void EnsureAllCapabilities()
		{
			if (this.enabledFeatureDictionary == null || this.disabledFeatureDictionary == null || this.unavailableFeatureDictionary == null)
			{
				this.enabledFeatureDictionary = new Dictionary<string, List<SPCapability>>();
				this.disabledFeatureDictionary = new Dictionary<string, List<SPCapability>>();
				this.unavailableFeatureDictionary = new Dictionary<string, List<SPCapability>>();
				this.EnsureFeatureCapabilities();
			}
		}

		// Token: 0x0601255E RID: 75102 RVA: 0x00709AB0 File Offset: 0x00707CB0
		private void EnsureDeploymentCapabilities()
		{
			using (new SPMonitoredScope("SPAppPrerequisitesChecker: EnsureDeploymentCapabilities"))
			{
				SPCapability remoteWebHostCapability = SPDeploymentCapabilityChecker.GetRemoteWebHostCapability(this.Web);
				SPCapability databaseCapability = SPDeploymentCapabilityChecker.GetDatabaseCapability(this.Web);
				this.deploymentCapabilities = new Dictionary<string, SPCapability>();
				this.deploymentCapabilities.Add(remoteWebHostCapability.ID, remoteWebHostCapability);
				this.deploymentCapabilities.Add(databaseCapability.ID, databaseCapability);
			}
		}

		// Token: 0x0601255F RID: 75103 RVA: 0x00709B2C File Offset: 0x00707D2C
		private void EnsureFeatureCapabilities()
		{
			using (new SPMonitoredScope("SPAppPrerequisitesChecker: EnsureFeatureCapabilities"))
			{
				this.AddActivatedFeatureCapabilities(this.web.Site.Features);
				this.AddActivatedFeatureCapabilities(this.web.Site.WebApplication.Features);
				this.AddActivatedFeatureCapabilities(SPWebService.ContentService.Features);
				foreach (SPFeatureDefinition spfeatureDefinition in SPFarm.Local.GetFeatureDefinitionsByVersion(this.web.Site.CompatibilityLevel))
				{
					Guid empty = Guid.Empty;
					Version version = null;
					string text = null;
					SPFeatureScope spfeatureScope = SPFeatureScope.ScopeInvalid;
					if (this.TryGetFeatureProperties(spfeatureDefinition, out empty, out version, out text, out spfeatureScope) && !(empty == Guid.Empty) && !SPAppPrerequisitesCheckingContext.IsFeatureIncluded(this.enabledFeatureDictionary, empty, version))
					{
						if (this.FeaturePack == null || this.FeaturePack.Contains(spfeatureDefinition))
						{
							if (spfeatureScope == SPFeatureScope.Web)
							{
								SPCapability spcapability = new SPCapability(empty, text, version, SPCapabilityStatus.Enabled, SPCapabilityType.Feature);
								SPAppPrerequisitesCheckingContext.AddCapability(this.enabledFeatureDictionary, spcapability);
							}
							else if (spfeatureScope == SPFeatureScope.Site)
							{
								SPCapability spcapability2 = new SPCapability(empty, text, version, SPCapabilityStatus.Disabled, SPCapabilityType.Feature);
								SPAppPrerequisitesCheckingContext.AddCapability(this.disabledFeatureDictionary, spcapability2);
							}
							else
							{
								SPCapability spcapability3 = new SPCapability(empty, text, version, SPCapabilityStatus.Unavailable, SPCapabilityType.Feature);
								SPAppPrerequisitesCheckingContext.AddCapability(this.unavailableFeatureDictionary, spcapability3);
							}
						}
						else
						{
							SPCapability spcapability4 = new SPCapability(empty, text, version, SPCapabilityStatus.Unavailable, SPCapabilityType.Feature);
							SPAppPrerequisitesCheckingContext.AddCapability(this.unavailableFeatureDictionary, spcapability4);
						}
					}
				}
			}
		}

		// Token: 0x06012560 RID: 75104 RVA: 0x00709CE0 File Offset: 0x00707EE0
		private void AddActivatedFeatureCapabilities(SPFeatureCollection featureCollection)
		{
			foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)featureCollection))
			{
				SPCapability spcapability = this.CreateCapability(spfeature);
				if (spcapability != null)
				{
					SPAppPrerequisitesCheckingContext.AddCapability(this.enabledFeatureDictionary, spcapability);
				}
			}
		}

		// Token: 0x06012561 RID: 75105 RVA: 0x00709D38 File Offset: 0x00707F38
		private static bool IsFeatureIncluded(Dictionary<string, List<SPCapability>> capabilityDictionary, Guid featureID, Version featureVersion)
		{
			List<SPCapability> list = null;
			if (capabilityDictionary.TryGetValue(featureID.ToString("B"), out list))
			{
				foreach (SPCapability spcapability in list)
				{
					if (spcapability.Version == featureVersion)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06012562 RID: 75106 RVA: 0x00709DAC File Offset: 0x00707FAC
		private SPCapability CreateCapability(SPFeature feature)
		{
			return new SPCapability(feature.DefinitionId, string.Empty, feature.Version, SPCapabilityStatus.Enabled, SPCapabilityType.Feature);
		}

		// Token: 0x06012563 RID: 75107 RVA: 0x00709DD8 File Offset: 0x00707FD8
		private bool TryGetFeatureProperties(SPFeatureDefinition featureDefinition, out Guid featureId, out Version version, out string displayName, out SPFeatureScope scope)
		{
			bool flag;
			try
			{
				CultureInfo cultureInfo = (featureDefinition.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : this.web.LanguageCulture);
				featureId = featureDefinition.Id;
				displayName = featureDefinition.GetTitleWithDefault(cultureInfo);
				version = featureDefinition.Version;
				scope = featureDefinition.Scope;
				flag = true;
			}
			catch (SPException)
			{
				featureId = Guid.Empty;
				displayName = null;
				version = null;
				scope = SPFeatureScope.ScopeInvalid;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06012564 RID: 75108 RVA: 0x00709E5C File Offset: 0x0070805C
		internal SPCapabilityChecker GetCapabilityChecker(string capabilityIdAsString)
		{
			Guid empty = Guid.Empty;
			if (Guid.TryParse(capabilityIdAsString, out empty))
			{
				foreach (SPCapabilityChecker spcapabilityChecker in SPCapabilityChecker.CapabilityCheckers)
				{
					if (spcapabilityChecker.CapabilityID == empty)
					{
						return spcapabilityChecker;
					}
				}
			}
			return null;
		}

		// Token: 0x06012565 RID: 75109 RVA: 0x00709EC8 File Offset: 0x007080C8
		internal static void AddCapability(Dictionary<string, List<SPCapability>> capabilityDictionary, SPCapability capability)
		{
			if (capabilityDictionary == null)
			{
				throw new ArgumentNullException("capabilityDictionary");
			}
			if (capability == null)
			{
				throw new ArgumentNullException("capability");
			}
			List<SPCapability> list = null;
			if (!capabilityDictionary.TryGetValue(capability.ID, out list))
			{
				list = new List<SPCapability>();
				capabilityDictionary.Add(capability.ID, list);
			}
			else if (list.Count > 0)
			{
				ULS.SendTraceTag(2368330U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "This capability {1} has the same ID {0} as another capability {2}.", new object[]
				{
					capability.ID,
					capability.Name,
					list[0].Name
				});
			}
			list.Add(capability);
		}

		// Token: 0x0400C176 RID: 49526
		private SPWeb web;

		// Token: 0x0400C177 RID: 49527
		private Dictionary<string, List<SPCapability>> enabledFeatureDictionary;

		// Token: 0x0400C178 RID: 49528
		private Dictionary<string, List<SPCapability>> disabledFeatureDictionary;

		// Token: 0x0400C179 RID: 49529
		private Dictionary<string, List<SPCapability>> unavailableFeatureDictionary;

		// Token: 0x0400C17A RID: 49530
		private HashSet<SPFeatureDefinition> featurePackDefinitions;

		// Token: 0x0400C17B RID: 49531
		private bool featurePackDefinitionsInitialized;

		// Token: 0x0400C17C RID: 49532
		private Dictionary<string, SPCapability> deploymentCapabilities;

		// Token: 0x0400C17D RID: 49533
		private List<uint> installedLanguages;
	}
}
