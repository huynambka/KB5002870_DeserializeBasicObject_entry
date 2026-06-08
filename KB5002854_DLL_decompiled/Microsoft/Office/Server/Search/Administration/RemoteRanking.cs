using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RemoteRanking : RankingManager
{
	private SearchServiceApplicationProxy proxy;

	private SearchObjectAccessChecker accessChecker;

	private SearchObjectOwner owner;

	private RankingFilter rankingFilter;

	public Guid TenantId => owner.SPSiteSubscriptionId;

	public override bool QuerySuggestionsEnabled
	{
		get
		{
			return proxy.IsQuerySuggestionEnabled(owner);
		}
		set
		{
			if (rankingFilter != RankingFilter.Administration)
			{
				throw new UnauthorizedAccessException();
			}
			accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
			proxy.SetQuerySuggestionEnabled(owner, value);
		}
	}

	internal override SearchObjectOwner Owner => owner;

	internal override ISearchServiceApplication Ssa => proxy;

	public RemoteRanking(SearchServiceApplicationProxy proxy, SearchObjectOwner owner, RankingFilter rankingFilter)
	{
		this.proxy = proxy;
		this.rankingFilter = rankingFilter;
		this.owner = owner;
		accessChecker = new SearchObjectAccessChecker();
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
	}

	internal override List<AuthorityPage> GetAuthorityPages()
	{
		if (owner.Level != SearchObjectLevel.SPSiteSubscription)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.Ranking_InvalidOwner));
		}
		return proxy.GetAuthorityPages(owner);
	}

	internal override void AddAuthorityPage(string url, int level)
	{
		if (owner.Level != SearchObjectLevel.SPSiteSubscription)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.Ranking_InvalidOwner));
		}
		if (rankingFilter != RankingFilter.Administration)
		{
			throw new UnauthorizedAccessException();
		}
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		proxy.AddAuthorityPage(owner, url, level);
	}

	internal override void DeleteAuthorityPage(string url)
	{
		if (owner.Level != SearchObjectLevel.SPSiteSubscription)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.Ranking_InvalidOwner));
		}
		if (rankingFilter != RankingFilter.Administration)
		{
			throw new UnauthorizedAccessException();
		}
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		proxy.DeleteAuthorityPage(owner, url);
	}

	internal override void UpdateAuthorityPageUrl(string oldUrl, string newUrl)
	{
		if (owner.Level != SearchObjectLevel.SPSiteSubscription)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.Ranking_InvalidOwner));
		}
		if (rankingFilter != RankingFilter.Administration)
		{
			throw new UnauthorizedAccessException();
		}
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		proxy.UpdateAuthorityPageUrl(owner, oldUrl, newUrl);
	}

	internal override List<DemotedSite> GetDemotedSites()
	{
		if (owner.Level != SearchObjectLevel.SPSiteSubscription)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.Ranking_InvalidOwner));
		}
		return proxy.GetDemotedSites(owner);
	}

	internal override void AddDemotedSite(string url)
	{
		if (owner.Level != SearchObjectLevel.SPSiteSubscription)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.Ranking_InvalidOwner));
		}
		proxy.AddDemotedSite(owner, url);
	}

	internal override void DeleteDemotedSite(string url)
	{
		if (owner.Level != SearchObjectLevel.SPSiteSubscription)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.Ranking_InvalidOwner));
		}
		if (rankingFilter != RankingFilter.Administration)
		{
			throw new UnauthorizedAccessException();
		}
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		proxy.DeleteDemotedSite(owner, url);
	}

	public override List<string> GetQuerySuggestionCandidates(Guid sourceId)
	{
		return proxy.GetQuerySuggestionCandidates(owner, sourceId);
	}

	internal override List<int> GetLanguageResources()
	{
		return proxy.GetLanguageResources(owner);
	}

	internal override List<LanguageResourcePhrase> GetLanguagePhrases(LanguageResourceType type, CultureInfo culture)
	{
		return proxy.GetLanguagePhrases(owner, type, culture);
	}

	internal override void AddLanguageResourcePhrase(LanguageResourcePhrase languageResourcePhrase)
	{
		if (rankingFilter != RankingFilter.Administration)
		{
			throw new UnauthorizedAccessException();
		}
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		proxy.AddLanguageResourcePhrase(owner, languageResourcePhrase);
	}

	internal override void RemoveLanguageResourcePhrase(LanguageResourcePhrase languageResourcePhrase)
	{
		if (rankingFilter != RankingFilter.Administration)
		{
			throw new UnauthorizedAccessException();
		}
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		proxy.RemoveLanguageResourcePhrase(owner, languageResourcePhrase);
	}

	internal override string GetSearchApplicationName()
	{
		return proxy.GetSearchApplicationName();
	}

	internal override List<RankingModel> GetRankingModels()
	{
		return proxy.GetRankingModels(owner, rankingFilter);
	}

	internal override void AddRankingModel(RankingModel model)
	{
		if (rankingFilter != RankingFilter.Administration)
		{
			throw new UnauthorizedAccessException();
		}
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		proxy.AddRankingModel(owner, model);
	}

	internal override void UpdateRankingModel(RankingModel model)
	{
		if (rankingFilter != RankingFilter.Administration)
		{
			throw new UnauthorizedAccessException();
		}
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		proxy.UpdateRankingModel(owner, model);
	}

	internal override void RemoveRankingModel(RankingModel model)
	{
		if (rankingFilter != RankingFilter.Administration)
		{
			throw new UnauthorizedAccessException();
		}
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		proxy.RemoveRankingModel(owner, model);
	}

	internal override void MakeDefault(RankingModel model)
	{
		if (rankingFilter != RankingFilter.Administration)
		{
			throw new UnauthorizedAccessException();
		}
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		proxy.MakeDefaultRankingModel(owner, model);
	}
}
