using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;

namespace Microsoft.Office.Server.Search.Portability.SearchConfiguration;

internal sealed class SearchQuerySuggestionConfigurationHandler : ISearchConfigurationHandler
{
	private readonly ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext;

	private static readonly IEnumerable<LanguageResourceType> LanguageReosurceTypes = new LanguageResourceType[3]
	{
		LanguageResourceType.QuerySuggestionAlwaysSuggest,
		LanguageResourceType.QuerySuggestionBlockList,
		LanguageResourceType.QuerySuggestionSubstitution
	};

	public SearchQuerySuggestionConfigurationHandler(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext)
	{
		this.searchConfigurationPortabilityContext = searchConfigurationPortabilityContext;
	}

	public ISearchConfiguration Export(SearchObjectOwner configurationOwner)
	{
		RankingManager rankingManager = searchConfigurationPortabilityContext.RankingManagerFactory.CreateRankingManager(configurationOwner, RankingFilter.Administration);
		List<LanguageResourcePhrase> allLanguagePhrasesForTenant = rankingManager.GetAllLanguagePhrasesForTenant(LanguageReosurceTypes);
		bool isQuerySuggestionsEnabled = searchConfigurationPortabilityContext.SearchSiteAdministrationServiceApplication.IsQuerySuggestionEnabled(configurationOwner);
		return new SearchQuerySuggestionConfiguration(allLanguagePhrasesForTenant, isQuerySuggestionsEnabled);
	}

	public Type GetConfigurationType()
	{
		return typeof(SearchQuerySuggestionConfiguration);
	}
}
