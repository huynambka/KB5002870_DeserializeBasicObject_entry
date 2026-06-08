using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class RankingManager
{
	protected AuthorityPageCollection authorityPages;

	protected DemotedSiteCollection demotedSites;

	protected LanguageResourcesCollection languageResources;

	protected RankingModelCollection rankingModels;

	public AuthorityPageCollection AuthorityPages
	{
		get
		{
			if (authorityPages == null)
			{
				authorityPages = new AuthorityPageCollection(this);
			}
			return authorityPages;
		}
	}

	public DemotedSiteCollection DemotedSites
	{
		get
		{
			if (demotedSites == null)
			{
				demotedSites = new DemotedSiteCollection(this);
			}
			return demotedSites;
		}
	}

	public LanguageResourcesCollection LanguageResources
	{
		get
		{
			if (languageResources == null)
			{
				languageResources = new LanguageResourcesCollection(this);
			}
			return languageResources;
		}
	}

	public RankingModelCollection RankingModels
	{
		get
		{
			if (rankingModels == null)
			{
				rankingModels = new RankingModelCollection(this);
			}
			return rankingModels;
		}
	}

	public abstract bool QuerySuggestionsEnabled { get; set; }

	internal abstract SearchObjectOwner Owner { get; }

	internal abstract ISearchServiceApplication Ssa { get; }

	internal abstract List<AuthorityPage> GetAuthorityPages();

	internal abstract void AddAuthorityPage(string url, int level);

	internal abstract void DeleteAuthorityPage(string url);

	internal abstract void UpdateAuthorityPageUrl(string oldUrl, string newUrl);

	internal abstract List<DemotedSite> GetDemotedSites();

	internal abstract void AddDemotedSite(string url);

	internal abstract void DeleteDemotedSite(string url);

	public abstract List<string> GetQuerySuggestionCandidates(Guid sourceId);

	internal abstract List<int> GetLanguageResources();

	internal abstract List<LanguageResourcePhrase> GetLanguagePhrases(LanguageResourceType type, CultureInfo culture);

	internal abstract void AddLanguageResourcePhrase(LanguageResourcePhrase languageResourcePhrase);

	internal abstract void RemoveLanguageResourcePhrase(LanguageResourcePhrase languageResourcePhrase);

	internal abstract string GetSearchApplicationName();

	internal abstract List<RankingModel> GetRankingModels();

	internal abstract void AddRankingModel(RankingModel model);

	internal abstract void RemoveRankingModel(RankingModel model);

	internal abstract void UpdateRankingModel(RankingModel model);

	internal abstract void MakeDefault(RankingModel model);

	internal List<LanguageResourcePhrase> GetAllLanguagePhrasesForTenant(IEnumerable<LanguageResourceType> languageResourceTypes)
	{
		List<int> source = GetLanguageResources();
		IEnumerable<CultureInfo> enumerable = source.Select(CultureInfo.GetCultureInfo);
		List<LanguageResourcePhrase> list = new List<LanguageResourcePhrase>();
		foreach (CultureInfo item in enumerable)
		{
			foreach (LanguageResourceType languageResourceType in languageResourceTypes)
			{
				list.AddRange(GetLanguagePhrases(languageResourceType, item));
			}
		}
		return list;
	}

	internal void RemoveAllLanguagePhrasesForTenant()
	{
		IEnumerable<LanguageResourceType> languageResourceTypes = Enum.GetValues(typeof(LanguageResourceType)).Cast<LanguageResourceType>();
		List<LanguageResourcePhrase> allLanguagePhrasesForTenant = GetAllLanguagePhrasesForTenant(languageResourceTypes);
		foreach (LanguageResourcePhrase item in allLanguagePhrasesForTenant)
		{
			RemoveLanguageResourcePhrase(item);
		}
	}
}
