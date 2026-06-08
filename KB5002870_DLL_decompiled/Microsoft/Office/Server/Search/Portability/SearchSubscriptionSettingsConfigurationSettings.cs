using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Ceres.Flighting;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;
using Microsoft.Office.Server.Search.Portability.SearchConfiguration;
using Microsoft.Office.Server.Search.lib.OM.SearchSubscriptionSettings;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Portability;

[DataContract]
public sealed class SearchSubscriptionSettingsConfigurationSettings : ISearchConfiguration
{
	[DataMember]
	public IDictionary<string, object> Settings { get; set; }

	[DataMember]
	public SearchTenantSettings SearchSettings { get; set; }

	void ISearchConfiguration.Import(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext, SearchObjectOwner configurationOwner)
	{
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1286082469) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchSubscriptionSettings))
		{
			searchConfigurationPortabilityContext.SearchSubscriptionSettingsOperations.ImportSearchSubscriptionSettings(configurationOwner, this);
		}
	}

	bool ISearchConfiguration.IsEquivalentConfiguration(ISearchConfiguration other)
	{
		if (!(other is SearchSubscriptionSettingsConfigurationSettings searchSubscriptionSettingsConfigurationSettings))
		{
			return false;
		}
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchTenantSettingsImportExport) || SearchSettings == null)
		{
			if (Settings == null)
			{
				return searchSubscriptionSettingsConfigurationSettings.Settings == null;
			}
			if (searchSubscriptionSettingsConfigurationSettings.Settings == null)
			{
				return false;
			}
			if (Settings.Count != searchSubscriptionSettingsConfigurationSettings.Settings.Count)
			{
				return false;
			}
			foreach (KeyValuePair<string, object> setting in Settings)
			{
				if (!searchSubscriptionSettingsConfigurationSettings.Settings.TryGetValue(setting.Key, out var value) || setting.Value.Equals(value))
				{
					return false;
				}
			}
			return true;
		}
		return SearchSettings.Equals(searchSubscriptionSettingsConfigurationSettings.SearchSettings);
	}

	public int GetConfigurationEqivalenceConsistentHash()
	{
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchTenantSettingsImportExport) || SearchSettings == null)
		{
			if (Settings == null)
			{
				return 0;
			}
			return Settings.Aggregate(0, (int i, KeyValuePair<string, object> setting) => i ^ (setting.Key.GetHashCode() * 397) ^ setting.Value.GetHashCode());
		}
		return SearchSettings.GetHashCode();
	}
}
