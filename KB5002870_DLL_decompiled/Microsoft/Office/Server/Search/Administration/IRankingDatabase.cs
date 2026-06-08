using System;
using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.Admin.Config;

namespace Microsoft.Office.Server.Search.Administration;

internal interface IRankingDatabase
{
	IEnumerable<IRankingModel> GetAllRankingModelsForCeres();

	List<RankingModel> GetRankingModels(Ranking manager, RankingFilter rankingFilter);

	void AddRankingModel(Ranking manager, RankingModel model, int maxRankingModelsPerTenant);

	void RemoveRankingModel(Ranking manager, RankingModel model);

	void UpdateRankingModel(Ranking manager, RankingModel model);

	void SetDefaultRankingModel(Ranking manager, RankingModel model);

	void RemoveRelevanceSettingsForTenant(Guid tenantId);

	Dictionary<string, RankingParameter> GetSchemaRankingParameters(RankParamCollection parent);

	void AddAuthorityPage(string urlNormalized, int crc, int level, Guid SPSiteSubscriptionId);

	void UpdateAuthorityPageUrl(string oldUrlNormalized, string newUrlNormalized, int newCrc, Guid SPSiteSubscriptionId);

	void DeleteAuthorityPage(string url, Guid SPSiteSubscriptionId);

	List<AuthorityPage> GetAuthorityPages(AuthorityPageCollection authorityPages, Guid SPSiteSubscriptionId);

	List<string> GetQuerySuggestionCandidates(Guid sourceId, Guid SPSiteSubscriptionId, Guid SPSiteId, Guid SPWebId);

	void UpdateRankingParameter(string strParamName, float fParamValue);

	void AddDemotedSite(string urlNormalized, int crc, Guid SPSiteSubscriptionId);

	List<DemotedSite> GetDemotedSites(DemotedSiteCollection demotedSites, Guid SPSiteSubscriptionId);

	void DeleteDemotedSite(string url, Guid SPSiteSubscriptionId);
}
