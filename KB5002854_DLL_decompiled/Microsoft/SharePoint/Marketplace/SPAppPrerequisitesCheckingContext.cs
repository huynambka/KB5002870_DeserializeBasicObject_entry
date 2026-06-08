using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace;

internal class SPAppPrerequisitesCheckingContext
{
	private SPWeb web;

	private Dictionary<string, List<SPCapability>> enabledFeatureDictionary;

	private Dictionary<string, List<SPCapability>> disabledFeatureDictionary;

	private Dictionary<string, List<SPCapability>> unavailableFeatureDictionary;

	private HashSet<SPFeatureDefinition> featurePackDefinitions;

	private bool featurePackDefinitionsInitialized;

	private Dictionary<string, SPCapability> deploymentCapabilities;

	private List<uint> installedLanguages;

	internal Dictionary<string, List<SPCapability>> EnabledFeatureDictionary
	{
		get
		{
			EnsureAllCapabilities();
			return enabledFeatureDictionary;
		}
	}

	internal Dictionary<string, List<SPCapability>> DisabledFeatureDictionary
	{
		get
		{
			EnsureAllCapabilities();
			return disabledFeatureDictionary;
		}
	}

	internal Dictionary<string, List<SPCapability>> UnavailableFeatureDictionary
	{
		get
		{
			EnsureAllCapabilities();
			return unavailableFeatureDictionary;
		}
	}

	internal Dictionary<string, SPCapability> DeploymentCapabilities
	{
		get
		{
			if (deploymentCapabilities == null)
			{
				EnsureDeploymentCapabilities();
			}
			return deploymentCapabilities;
		}
	}

	internal Dictionary<string, List<SPCapability>> KnownCapabilityCheckerResults { get; private set; }

	private HashSet<SPFeatureDefinition> FeaturePack
	{
		get
		{
			if (!featurePackDefinitionsInitialized)
			{
				SPSiteSubscription siteSubscription = web.Site.SiteSubscription;
				if (siteSubscription != null)
				{
					try
					{
						SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
						featurePackDefinitions = settings.GetFeaturePackFeatureDefinitions();
					}
					catch (SPException)
					{
						featurePackDefinitions = new HashSet<SPFeatureDefinition>();
					}
				}
				featurePackDefinitionsInitialized = true;
			}
			return featurePackDefinitions;
		}
	}

	internal SPWeb Web => web;

	internal List<uint> InstalledLanguages
	{
		get
		{
			if (installedLanguages == null)
			{
				InitializeInstalledLanguages();
			}
			return installedLanguages;
		}
	}

	internal SPAppPrerequisitesCheckingContext(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		this.web = web;
		KnownCapabilityCheckerResults = new Dictionary<string, List<SPCapability>>();
	}

	private void InitializeInstalledLanguages()
	{
		installedLanguages = new List<uint>();
		foreach (SPLanguage globalInstalledLanguage in SPLanguageSettings.GetGlobalInstalledLanguages(web.Site.CompatibilityLevel))
		{
			installedLanguages.Add((uint)globalInstalledLanguage.LCID);
		}
	}

	private void EnsureAllCapabilities()
	{
		if (enabledFeatureDictionary == null || disabledFeatureDictionary == null || unavailableFeatureDictionary == null)
		{
			enabledFeatureDictionary = new Dictionary<string, List<SPCapability>>();
			disabledFeatureDictionary = new Dictionary<string, List<SPCapability>>();
			unavailableFeatureDictionary = new Dictionary<string, List<SPCapability>>();
			EnsureFeatureCapabilities();
		}
	}

	private void EnsureDeploymentCapabilities()
	{
		using (new SPMonitoredScope("SPAppPrerequisitesChecker: EnsureDeploymentCapabilities"))
		{
			SPCapability remoteWebHostCapability = SPDeploymentCapabilityChecker.GetRemoteWebHostCapability(Web);
			SPCapability databaseCapability = SPDeploymentCapabilityChecker.GetDatabaseCapability(Web);
			deploymentCapabilities = new Dictionary<string, SPCapability>();
			deploymentCapabilities.Add(remoteWebHostCapability.ID, remoteWebHostCapability);
			deploymentCapabilities.Add(databaseCapability.ID, databaseCapability);
		}
	}

	private void EnsureFeatureCapabilities()
	{
		using (new SPMonitoredScope("SPAppPrerequisitesChecker: EnsureFeatureCapabilities"))
		{
			AddActivatedFeatureCapabilities(web.Site.Features);
			AddActivatedFeatureCapabilities(web.Site.WebApplication.Features);
			AddActivatedFeatureCapabilities(SPWebService.ContentService.Features);
			foreach (SPFeatureDefinition item in SPFarm.Local.GetFeatureDefinitionsByVersion(web.Site.CompatibilityLevel))
			{
				Guid featureId = Guid.Empty;
				Version version = null;
				string displayName = null;
				SPFeatureScope scope = SPFeatureScope.ScopeInvalid;
				if (!TryGetFeatureProperties(item, out featureId, out version, out displayName, out scope) || featureId == Guid.Empty || IsFeatureIncluded(enabledFeatureDictionary, featureId, version))
				{
					continue;
				}
				if (FeaturePack == null || FeaturePack.Contains(item))
				{
					switch (scope)
					{
					case SPFeatureScope.Web:
					{
						SPCapability capability3 = new SPCapability(featureId, displayName, version, SPCapabilityStatus.Enabled, SPCapabilityType.Feature);
						AddCapability(enabledFeatureDictionary, capability3);
						break;
					}
					case SPFeatureScope.Site:
					{
						SPCapability capability2 = new SPCapability(featureId, displayName, version, SPCapabilityStatus.Disabled, SPCapabilityType.Feature);
						AddCapability(disabledFeatureDictionary, capability2);
						break;
					}
					default:
					{
						SPCapability capability = new SPCapability(featureId, displayName, version, SPCapabilityStatus.Unavailable, SPCapabilityType.Feature);
						AddCapability(unavailableFeatureDictionary, capability);
						break;
					}
					}
				}
				else
				{
					SPCapability capability4 = new SPCapability(featureId, displayName, version, SPCapabilityStatus.Unavailable, SPCapabilityType.Feature);
					AddCapability(unavailableFeatureDictionary, capability4);
				}
			}
		}
	}

	private void AddActivatedFeatureCapabilities(SPFeatureCollection featureCollection)
	{
		foreach (SPFeature item in (IEnumerable<SPFeature>)featureCollection)
		{
			SPCapability sPCapability = CreateCapability(item);
			if (sPCapability != null)
			{
				AddCapability(enabledFeatureDictionary, sPCapability);
			}
		}
	}

	private static bool IsFeatureIncluded(Dictionary<string, List<SPCapability>> capabilityDictionary, Guid featureID, Version featureVersion)
	{
		List<SPCapability> value = null;
		if (capabilityDictionary.TryGetValue(featureID.ToString("B"), out value))
		{
			foreach (SPCapability item in value)
			{
				if (item.Version == featureVersion)
				{
					return true;
				}
			}
		}
		return false;
	}

	private SPCapability CreateCapability(SPFeature feature)
	{
		SPCapability sPCapability = null;
		return new SPCapability(feature.DefinitionId, string.Empty, feature.Version, SPCapabilityStatus.Enabled, SPCapabilityType.Feature);
	}

	private bool TryGetFeatureProperties(SPFeatureDefinition featureDefinition, out Guid featureId, out Version version, out string displayName, out SPFeatureScope scope)
	{
		try
		{
			CultureInfo ci = (featureDefinition.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : web.LanguageCulture);
			featureId = featureDefinition.Id;
			displayName = featureDefinition.GetTitleWithDefault(ci);
			version = featureDefinition.Version;
			scope = featureDefinition.Scope;
			return true;
		}
		catch (SPException)
		{
			featureId = Guid.Empty;
			displayName = null;
			version = null;
			scope = SPFeatureScope.ScopeInvalid;
			return false;
		}
	}

	internal SPCapabilityChecker GetCapabilityChecker(string capabilityIdAsString)
	{
		Guid result = Guid.Empty;
		if (Guid.TryParse(capabilityIdAsString, out result))
		{
			foreach (SPCapabilityChecker capabilityChecker in SPCapabilityChecker.CapabilityCheckers)
			{
				if (capabilityChecker.CapabilityID == result)
				{
					return capabilityChecker;
				}
			}
		}
		return null;
	}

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
		List<SPCapability> value = null;
		if (!capabilityDictionary.TryGetValue(capability.ID, out value))
		{
			value = new List<SPCapability>();
			capabilityDictionary.Add(capability.ID, value);
		}
		else if (value.Count > 0)
		{
			ULS.SendTraceTag(2368330u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "This capability {1} has the same ID {0} as another capability {2}.", capability.ID, capability.Name, value[0].Name);
		}
		value.Add(capability);
	}
}
