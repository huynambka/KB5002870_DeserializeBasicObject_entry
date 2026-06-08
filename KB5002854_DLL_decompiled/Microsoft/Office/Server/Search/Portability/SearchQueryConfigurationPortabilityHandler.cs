using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.SearchConfiguration;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.Portability;

internal sealed class SearchQueryConfigurationPortabilityHandler : ISearchConfigurationPortabilityHandler, ISearchConfigurationHandler
{
	private readonly ISearchQueryConfigurationPortabilityHandler exportImportManager;

	public SearchQueryConfigurationPortabilityHandler(ExportImportManager exportImportManager)
	{
		this.exportImportManager = exportImportManager;
	}

	public void Export(SearchObjectOwner owningScope, SearchConfigurationSettings outPackage)
	{
		SearchQueryConfigurationSettings item = ExportDataFromExportManager(owningScope);
		List<SearchQueryConfigurationSettings> list = new List<SearchQueryConfigurationSettings>();
		list.Add(item);
		List<SearchQueryConfigurationSettings> searchQueryConfigurationSettings = list;
		outPackage.SearchQueryConfigurationSettings = searchQueryConfigurationSettings;
	}

	private SearchQueryConfigurationSettings ExportDataFromExportManager(SearchObjectOwner owningScope)
	{
		exportImportManager.ExportQueryConfiguration(owningScope, out var outPackage);
		return outPackage;
	}

	public void Import(SearchObjectOwner owningScope, SearchConfigurationSettings package)
	{
		foreach (SearchQueryConfigurationSettings searchQueryConfigurationSetting in package.SearchQueryConfigurationSettings)
		{
			searchQueryConfigurationSetting.Import(exportImportManager, owningScope, isFullTenantImport: false);
		}
	}

	public void Delete(SearchObjectOwner owningScope, SearchConfigurationSettings package)
	{
		foreach (SearchQueryConfigurationSettings searchQueryConfigurationSetting in package.SearchQueryConfigurationSettings)
		{
			exportImportManager.DeleteQueryConfiguration(searchQueryConfigurationSetting.DeployToParent ? GetParentScope(owningScope) : owningScope, searchQueryConfigurationSetting);
		}
	}

	public void Import(SearchObjectOwner owningScope, SearchConfigurationSettings package, Dictionary<string, string> tokens)
	{
		Import(owningScope, package, tokens, isFullTenantImport: false);
	}

	public void Import(SearchObjectOwner owningScope, SearchConfigurationSettings package, Dictionary<string, string> tokens, bool isFullTenantImport)
	{
		foreach (SearchQueryConfigurationSettings searchQueryConfigurationSetting in package.SearchQueryConfigurationSettings)
		{
			exportImportManager.ImportQueryConfigurationFull(searchQueryConfigurationSetting.DeployToParent ? GetParentScope(owningScope) : owningScope, searchQueryConfigurationSetting, tokens, isFullTenantImport);
		}
	}

	private SearchObjectOwner GetParentScope(SearchObjectOwner owningScope)
	{
		if (owningScope.Level == SearchObjectLevel.SPWeb)
		{
			return new SearchObjectOwner(Guid.Empty, owningScope.SPSiteId, owningScope.SPSiteSubscriptionId, owningScope.SPFarmId);
		}
		if (owningScope.Level == SearchObjectLevel.SPSite)
		{
			return new SearchObjectOwner(Guid.Empty, Guid.Empty, owningScope.SPSiteSubscriptionId, owningScope.SPFarmId);
		}
		return owningScope;
	}

	public ISearchConfiguration Export(SearchObjectOwner configurationOwner)
	{
		return ExportDataFromExportManager(configurationOwner);
	}

	public Type GetConfigurationType()
	{
		return typeof(SearchQueryConfigurationSettings);
	}
}
