using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal sealed class RemoteRankingTuner
{
	private SearchServiceApplicationProxy proxy;

	private SearchObjectOwner owner;

	private SearchObjectAccessChecker accessChecker;

	public RemoteRankingTuner(SearchServiceApplicationProxy proxy, SearchObjectOwner owner)
	{
		this.proxy = proxy;
		this.owner = owner;
		accessChecker = new SearchObjectAccessChecker();
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
	}

	internal List<RankingModel> GetAllRankingModels(bool includeDrafts)
	{
		List<RankingModel> list = new List<RankingModel>();
		RemoteRanking rankingManager = new RemoteRanking(proxy, owner, RankingFilter.Administration);
		foreach (RankingModel allRankingModel in proxy.GetAllRankingModels(owner, includeDrafts))
		{
			allRankingModel.rankingManager = rankingManager;
			list.Add(allRankingModel);
		}
		return list;
	}

	internal TunableRankingModel GetTunableModelDetails(Guid modelId)
	{
		return proxy.GetTunableModelDetails(owner, modelId);
	}

	internal int SetTunableModelDetails(TunableRankingModel trm)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.SetTunableModelDetails(owner, trm);
	}

	internal int CopyModelForTuning(Guid baseModelId, Guid newModelId, Guid newDraftModelId, Guid sourceId, string newModelName, bool restrictToLinear)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.CopyModelForTuning(owner, baseModelId, newModelId, newDraftModelId, sourceId, newModelName, restrictToLinear);
	}

	internal int DeleteTuningModel(Guid modelId)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.DeleteTuningModel(owner, modelId);
	}

	internal bool IsManuallyTunableModel(Guid rankingModelId)
	{
		return proxy.IsManuallyTunableModel(owner, rankingModelId);
	}

	internal int CreateDraftModelForTuning(Guid modelId, Guid newDraftModelId, bool restrictToLinear)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.CreateDraftModelForTuning(owner, modelId, newDraftModelId, restrictToLinear);
	}

	internal int DeleteDraftTuningModel(Guid draftModelId)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.DeleteDraftTuningModel(owner, draftModelId);
	}

	internal int BeginTuningSession(Guid draftModelId)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.BeginTuningSession(owner, draftModelId);
	}

	internal bool VerifyTuningSession(Guid draftModelId, int sessionId)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return proxy.VerifyTuningSession(owner, draftModelId, sessionId);
	}

	internal int SaveTuningModel(Guid modelId, Guid draftModelId, string modelName, bool restrictToLinear)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.SaveTuningModel(owner, modelId, draftModelId, modelName, restrictToLinear);
	}

	internal List<QuerySet> GetAllQuerySets(Guid rankingModelId)
	{
		return proxy.GetAllQuerySets(owner, rankingModelId);
	}

	internal int CreateOrUpdateQuerySet(int Id, string Name, Guid ModelId)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.CreateOrUpdateQuerySet(owner, Id, Name, ModelId);
	}

	internal int DeleteQuerySet(int Id)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.DeleteQuerySet(owner, Id);
	}

	internal QuerySet AddSetForClicksOnHeadQueries(Guid rankingModelId, Guid sourceId)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.AddSetForClicksOnHeadQueries(owner, rankingModelId, sourceId);
	}

	internal List<TuningQuery> GetQueriesInQuerySet(int QuerySetId)
	{
		return proxy.GetQueriesInQuerySet(owner, QuerySetId);
	}

	internal int AddQueryToQuerySet(int QuerySetId, string userQuery)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.AddQueryToQuerySet(owner, QuerySetId, userQuery);
	}

	internal int DeleteQueryFromSet(int QuerySetId, string userQuery)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.DeleteQueryFromSet(owner, QuerySetId, userQuery);
	}

	internal List<TuningQuery> SampleQueriesForTuning(QuerySetConstructionMethods samplingMethod, int numQueries, Guid sourceId)
	{
		return proxy.SampleQueriesForTuning(owner, samplingMethod, numQueries, sourceId);
	}

	internal List<JudgedDocument> GetJudgementsForQuery(string userQuery)
	{
		return proxy.GetJudgementsForQuery(owner, userQuery);
	}

	internal List<JudgedDocument> GetJudgementsForTuningQuery(int QueryId)
	{
		return proxy.GetJudgementsForTuningQuery(owner, QueryId);
	}

	internal int AddTuningDocument(string Url)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.AddTuningDocument(owner, Url);
	}

	internal int AddJudgementsForQuery(TuningQuery queryWithJudgements)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.AddJudgementsForQuery(owner, queryWithJudgements);
	}

	internal TuningQuery GetTuningQuery(int QueryId)
	{
		return proxy.GetTuningQuery(owner, QueryId);
	}

	internal JudgedDocument GetTuningDocument(int DocId)
	{
		return proxy.GetTuningDocument(owner, DocId);
	}

	internal List<TuningQueryContext> GetContextValuesForTuningQuery(int QueryId)
	{
		return proxy.GetContextValuesForTuningQuery(owner, QueryId);
	}

	internal int AddContextValueFromIdForTuningQuery(int QueryId, int ContextId, string ContextVal)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.AddContextValueFromIdForTuningQuery(owner, QueryId, ContextId, ContextVal);
	}

	internal int AddContextValueFromKeyForTuningQuery(int QueryId, string ContextKey, string ContextVal)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.AddContextValueFromKeyForTuningQuery(owner, QueryId, ContextKey, ContextVal);
	}

	internal int AddSingleJudgementForQuery(string UserQuery, string Url, short LabelId)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.AddSingleJudgementForQuery(owner, UserQuery, Url, LabelId);
	}

	internal int AddSingleJudgementForTuningQuery(int QueryId, int DocId, short LabelId)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.AddSingleJudgementForTuningQuery(owner, QueryId, DocId, LabelId);
	}

	internal List<StaticFeature> TunableStaticFeaturesInDB(bool includeExotic)
	{
		return proxy.TunableStaticFeaturesInDB(owner, includeExotic);
	}

	internal List<DynamicFeature> TunableDynamicFeaturesInDB(bool includeExotic)
	{
		return proxy.TunableDynamicFeaturesInDB(owner, includeExotic);
	}

	internal Dictionary<int, string> PidToFriendlyNameMap()
	{
		return proxy.PidToFriendlyNameMap(owner);
	}

	internal Dictionary<string, int> FriendlyNameToPidMap()
	{
		return proxy.FriendlyNameToPidMap(owner);
	}

	internal List<StaticFeature> TunableStaticFeaturesInModel(Guid rankingModelId, bool restrictToLinear)
	{
		return proxy.TunableStaticFeaturesInModel(owner, rankingModelId, restrictToLinear);
	}

	internal List<DynamicFeature> TunableDynamicFeaturesInModel(Guid rankingModelId, bool restrictToLinear)
	{
		return proxy.TunableDynamicFeaturesInModel(owner, rankingModelId, restrictToLinear);
	}

	internal int CreateModel(Guid rankingModelId, Guid modelSource, string modelName, string modelDescription, List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures, List<double> secondLayerWeights, List<double> secondLayerThresholds, double defaultWeight)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.CreateModel(owner, rankingModelId, modelSource, modelName, modelDescription, staticFeatures, dynamicFeatures, secondLayerWeights, secondLayerThresholds, defaultWeight);
	}

	internal Features SetupRequiredTuningFeatures(List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.SetupRequiredTuningFeatures(owner, staticFeatures, dynamicFeatures);
	}

	internal Fields SetupRequiredTuningFields(List<DynamicFeature> dynamicFeatures)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.SetupRequiredTuningFields(owner, dynamicFeatures);
	}

	internal Features GetFeaturesFromDB()
	{
		return proxy.GetFeaturesFromDB(owner);
	}

	internal Fields GetFieldsFromDB()
	{
		return proxy.GetFieldsFromDB(owner);
	}

	internal int LogFeatureVectorForQDoc(int QueryId, int DocId, string rankLogXML, List<StaticFeature> staticFeaturesBeingExtracted, List<DynamicFeature> dynamicFeaturesBeingExtracted)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.LogFeatureVectorForQDoc(owner, QueryId, DocId, rankLogXML, staticFeaturesBeingExtracted, dynamicFeaturesBeingExtracted);
	}

	internal Dictionary<int, double> GetAggregateMetricsForModel(Guid rankingModelId, DisplayMetrics MetricType)
	{
		return proxy.GetAggregateMetricsForModel(owner, rankingModelId, MetricType);
	}

	internal Dictionary<int, double> GetQueryLevelMetricsForModel(Guid rankingModelId, int QuerySetId, DisplayMetrics MetricType)
	{
		return proxy.GetQueryLevelMetricsForModel(owner, rankingModelId, QuerySetId, MetricType);
	}

	internal int LogEvaluation(Guid modelId, int QueryId, DisplayMetrics MetricType, double Value)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.LogEvaluation(owner, modelId, QueryId, MetricType, Value);
	}

	internal int LogEvaluationRun(Guid modelId, int QuerySetId, DisplayMetrics MetricType, double Value)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return proxy.LogEvaluationRun(owner, modelId, QuerySetId, MetricType, Value);
	}

	internal Dictionary<int, double> GetStaticFeaturesForDoc(int DocId)
	{
		return proxy.GetStaticFeaturesForDoc(owner, DocId);
	}

	internal Dictionary<int, double> GetDynamicFeaturesForQDoc(int QueryId, int DocId)
	{
		return proxy.GetDynamicFeaturesForQDoc(owner, QueryId, DocId);
	}
}
