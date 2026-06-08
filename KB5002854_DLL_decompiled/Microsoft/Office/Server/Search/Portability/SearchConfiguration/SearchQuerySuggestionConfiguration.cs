using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;

namespace Microsoft.Office.Server.Search.Portability.SearchConfiguration;

[DataContract]
internal sealed class SearchQuerySuggestionConfiguration : ISearchConfiguration
{
	private sealed class ResourcePhraseComparer : IEqualityComparer<LanguageResourcePhrase>
	{
		public bool Equals(LanguageResourcePhrase x, LanguageResourcePhrase y)
		{
			if (x.Author == y.Author && x.Created == y.Created && x.Culture.LCID == y.Culture.LCID && x.Phrase == y.Phrase)
			{
				return x.Mapping == y.Mapping;
			}
			return false;
		}

		public int GetHashCode(LanguageResourcePhrase obj)
		{
			return obj.Phrase.GetHashCode();
		}
	}

	[DataMember]
	private List<LanguageResourcePhrase> ResourcePhrases { get; set; }

	[DataMember]
	private bool IsQuerySuggestionsEnabled { get; set; }

	public SearchQuerySuggestionConfiguration(List<LanguageResourcePhrase> resourcePhrases, bool isQuerySuggestionsEnabled)
	{
		ResourcePhrases = resourcePhrases;
		IsQuerySuggestionsEnabled = isQuerySuggestionsEnabled;
	}

	public void Import(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext, SearchObjectOwner configurationOwner)
	{
		RankingManager rankingManager = searchConfigurationPortabilityContext.RankingManagerFactory.CreateRankingManager(configurationOwner, RankingFilter.Administration);
		foreach (LanguageResourcePhrase resourcePhrase in ResourcePhrases)
		{
			rankingManager.AddLanguageResourcePhrase(resourcePhrase);
		}
		searchConfigurationPortabilityContext.SearchSiteAdministrationServiceApplication.SetQuerySuggestionEnabled(configurationOwner, IsQuerySuggestionsEnabled);
	}

	public bool IsEquivalentConfiguration(ISearchConfiguration other)
	{
		if (other is SearchQuerySuggestionConfiguration searchQuerySuggestionConfiguration)
		{
			return !ResourcePhrases.Except(searchQuerySuggestionConfiguration.ResourcePhrases, new ResourcePhraseComparer()).Any();
		}
		return false;
	}

	public int GetConfigurationEqivalenceConsistentHash()
	{
		return ResourcePhrases.Aggregate(0, (int current, LanguageResourcePhrase resourcePhrase) => current ^ resourcePhrase.Phrase.GetHashCode());
	}
}
