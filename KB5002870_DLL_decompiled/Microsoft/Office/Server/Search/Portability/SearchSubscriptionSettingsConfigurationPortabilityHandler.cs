using System;
using System.Collections.Generic;
using Microsoft.Ceres.Flighting;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;
using Microsoft.Office.Server.Search.Portability.SearchConfiguration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Portability;

internal sealed class SearchSubscriptionSettingsConfigurationPortabilityHandler : ISearchConfigurationPortabilityHandler, ISearchConfigurationHandler
{
	private readonly ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext;

	public SearchSubscriptionSettingsConfigurationPortabilityHandler(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext)
	{
		this.searchConfigurationPortabilityContext = searchConfigurationPortabilityContext;
	}

	public void Export(SearchObjectOwner owningScope, SearchConfigurationSettings outPackage)
	{
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1286082469) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchSubscriptionSettings))
		{
			outPackage.SearchSubscriptionSettingsConfigurationSettings = searchConfigurationPortabilityContext.SearchSubscriptionSettingsOperations.ExportSearchSubscriptionSettings(owningScope);
		}
	}

	public void Import(SearchObjectOwner owningScope, SearchConfigurationSettings package)
	{
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1286082469) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchSubscriptionSettings))
		{
			((ISearchConfiguration)package.SearchSubscriptionSettingsConfigurationSettings).Import(searchConfigurationPortabilityContext, owningScope);
		}
	}

	public void Import(SearchObjectOwner owningScope, SearchConfigurationSettings package, Dictionary<string, string> tokens)
	{
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1286082469) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchSubscriptionSettings))
		{
			Import(owningScope, package);
		}
	}

	public void Delete(SearchObjectOwner owningScope, SearchConfigurationSettings package)
	{
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1286082469) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchSubscriptionSettings))
		{
			searchConfigurationPortabilityContext.SearchSubscriptionSettingsOperations.DeleteSearchSubscriptionSettings(owningScope);
		}
	}

	public ISearchConfiguration Export(SearchObjectOwner configurationOwner)
	{
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1286082469) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchSubscriptionSettings))
		{
			return searchConfigurationPortabilityContext.SearchSubscriptionSettingsOperations.ExportSearchSubscriptionSettings(configurationOwner);
		}
		return null;
	}

	public Type GetConfigurationType()
	{
		return typeof(SearchSubscriptionSettingsConfigurationSettings);
	}
}
