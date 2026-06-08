using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class RankingManagerFactory
{
	private readonly SearchServiceApplication searchServiceApplication;

	private readonly SearchServiceApplicationProxy searchServiceApplicationProxy;

	internal RankingManagerFactory(SearchServiceApplication searchServiceApplication)
	{
		this.searchServiceApplication = searchServiceApplication;
	}

	internal RankingManagerFactory(SearchServiceApplicationProxy searchServiceApplicationProxy)
	{
		this.searchServiceApplicationProxy = searchServiceApplicationProxy;
	}

	internal RankingManager CreateRankingManager(SearchObjectOwner configurationOwner, RankingFilter rankingFilter)
	{
		if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
		{
			return new Ranking(searchServiceApplication, rankingFilter, configurationOwner);
		}
		return new RemoteRanking(searchServiceApplicationProxy, configurationOwner, rankingFilter);
	}
}
