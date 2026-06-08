using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;
using Microsoft.Office.Server.Search.Portability.SearchConfiguration;

namespace Microsoft.Office.Server.Search.Portability;

internal sealed class SearchRankingModelConfigurationPortabilityHandler : ISearchConfigurationPortabilityHandler, ISearchConfigurationHandler
{
	private readonly ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext;

	public SearchRankingModelConfigurationPortabilityHandler(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext)
	{
		this.searchConfigurationPortabilityContext = searchConfigurationPortabilityContext;
	}

	public void Export(SearchObjectOwner owningScopeSearch, SearchConfigurationSettings outPackage)
	{
		SearchRankingModelConfigurationSettings searchRankingModelConfigurationSettings = ExportRankingSettings(owningScopeSearch);
		outPackage.SearchRankingModelConfigurationSettings = searchRankingModelConfigurationSettings;
	}

	private SearchRankingModelConfigurationSettings ExportRankingSettings(SearchObjectOwner owningScopeSearch)
	{
		RankingManager rankingManager = searchConfigurationPortabilityContext.RankingManagerFactory.CreateRankingManager(owningScopeSearch, RankingFilter.Administration);
		List<string> rankingModels = (from RankingModel model in rankingManager.RankingModels
			where !model.IsBuiltIn
			select model.RankingModelXML).ToList();
		return new SearchRankingModelConfigurationSettings(rankingModels);
	}

	public void Import(SearchObjectOwner owningScope, SearchConfigurationSettings package)
	{
		package.SearchRankingModelConfigurationSettings.Import(searchConfigurationPortabilityContext, owningScope);
	}

	public void Import(SearchObjectOwner owningScope, SearchConfigurationSettings package, Dictionary<string, string> tokens)
	{
		Import(owningScope, package);
	}

	public void Delete(SearchObjectOwner owningScope, SearchConfigurationSettings package)
	{
	}

	public ISearchConfiguration Export(SearchObjectOwner configurationOwner)
	{
		return ExportRankingSettings(configurationOwner);
	}

	public Type GetConfigurationType()
	{
		return typeof(SearchRankingModelConfigurationSettings);
	}
}
