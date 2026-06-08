using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

public sealed class RankingTunerServiceApplication
{
	private SearchServiceApplication _searchServiceApp;

	private SearchObjectOwner _searchObjectOwner;

	private RankingTuner RankingTunerImpl => new RankingTuner(_searchServiceApp, _searchObjectOwner);

	public RankingTunerServiceApplication(SearchServiceApplication app, SearchObjectOwner owner)
	{
		if ((SPPersistedObject)(object)app == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("app");
		}
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		_searchServiceApp = app;
		_searchObjectOwner = owner;
	}

	public List<RankingModel> GetAllRankingModels(bool includeDrafts)
	{
		return RankingTunerImpl.GetAllRankingModels(includeDrafts);
	}

	public TunableRankingModel GetTunableModelDetails(Guid rankingModelId)
	{
		return RankingTunerImpl.GetTunableModelDetails(rankingModelId);
	}

	public int SetTunableModelDetails(TunableRankingModel trm)
	{
		return RankingTunerImpl.SetTunableModelDetails(trm);
	}

	public bool IsManuallyTunableModel(Guid rankingModelId)
	{
		return RankingTunerImpl.IsManuallyTunableModel(rankingModelId);
	}

	public int CopyModelForTuning(Guid baseModelId, Guid newModelId, Guid newDraftModelId, Guid sourceId, string newModelName, bool restrictToLinear)
	{
		return RankingTunerImpl.CopyModelForTuning(baseModelId, newModelId, newDraftModelId, sourceId, newModelName, restrictToLinear);
	}

	public int SaveTuningModel(Guid rankingModelId, Guid draftModelId, string modelName, bool restrictToLinear)
	{
		return RankingTunerImpl.SaveTuningModel(rankingModelId, draftModelId, modelName, restrictToLinear);
	}

	public int CreateDraftModelForTuning(Guid rankingModelId, Guid newDraftModelId, bool restrictToLinear)
	{
		return RankingTunerImpl.CreateDraftModelForTuning(rankingModelId, newDraftModelId, restrictToLinear);
	}

	public int DeleteDraftTuningModel(Guid rankingModelId)
	{
		return RankingTunerImpl.DeleteDraftTuningModel(rankingModelId);
	}

	public int BeginTuningSession(Guid draftModelId)
	{
		return RankingTunerImpl.BeginTuningSession(draftModelId);
	}

	public bool VerifyTuningSession(Guid draftModelId, int sessionId)
	{
		return RankingTunerImpl.VerifyTuningSession(draftModelId, sessionId);
	}

	public int DeleteTuningModel(Guid rankingModelId)
	{
		return RankingTunerImpl.DeleteTuningModel(rankingModelId);
	}

	public int CreateOrUpdateQuerySet(int querySetId, string querySetName, Guid rankingModelId)
	{
		return RankingTunerImpl.CreateOrUpdateQuerySet(querySetId, querySetName, rankingModelId);
	}

	public int DeleteQuerySet(int querySetId)
	{
		return RankingTunerImpl.DeleteQuerySet(querySetId);
	}

	public List<StaticFeature> TunableStaticFeaturesInDB(bool includeExotic)
	{
		return RankingTunerImpl.TunableStaticFeaturesInDB(includeExotic);
	}

	public List<DynamicFeature> TunableDynamicFeaturesInDB(bool includeExotic)
	{
		return RankingTunerImpl.TunableDynamicFeaturesInDB(includeExotic);
	}

	public Dictionary<int, string> PidToFriendlyNameMap()
	{
		return RankingTunerImpl.PidToFriendlyNameMap();
	}

	public Dictionary<string, int> FriendlyNameToPidMap()
	{
		return RankingTunerImpl.FriendlyNameToPidMap();
	}

	public List<StaticFeature> TunableStaticFeaturesInModel(Guid rankingModelId, bool restrictToLinear)
	{
		return RankingTunerImpl.TunableStaticFeaturesInModel(rankingModelId, restrictToLinear);
	}

	public List<DynamicFeature> TunableDynamicFeaturesInModel(Guid rankingModelId, bool restrictToLinear)
	{
		return RankingTunerImpl.TunableDynamicFeaturesInModel(rankingModelId, restrictToLinear);
	}

	public List<QuerySet> GetAllQuerySets(Guid rankingModelId)
	{
		return RankingTunerImpl.GetAllQuerySets(rankingModelId);
	}

	public List<TuningQuery> SampleQueriesForTuning(QuerySetConstructionMethods samplingMethod, int numQueries, Guid sourceId)
	{
		return RankingTunerImpl.SampleQueriesForTuning(samplingMethod, numQueries, sourceId);
	}

	public List<TuningQuery> GetQueriesInQuerySet(int querySetId)
	{
		return RankingTunerImpl.GetQueriesInQuerySet(querySetId);
	}

	public int AddQueryToQuerySet(int querySetId, string userQuery)
	{
		return RankingTunerImpl.AddQueryToQuerySet(querySetId, userQuery);
	}

	public int DeleteQueryFromSet(int querySetId, string userQuery)
	{
		return RankingTunerImpl.DeleteQueryFromSet(querySetId, userQuery);
	}

	public int AddTuningDocument(string Url)
	{
		return RankingTunerImpl.AddTuningDocument(Url);
	}

	public int AddSingleJudgementForQuery(string userQuery, string Url, short labelId)
	{
		return RankingTunerImpl.AddSingleJudgementForQuery(userQuery, Url, labelId);
	}

	public int AddSingleJudgementForTuningQuery(int queryId, int docId, short labelId)
	{
		return RankingTunerImpl.AddSingleJudgementForQuery(queryId, docId, labelId);
	}

	public int AddJudgementsForQuery(TuningQuery queryWithJudgements)
	{
		return RankingTunerImpl.AddJudgementsForQuery(queryWithJudgements);
	}

	public List<JudgedDocument> GetJudgementsForTuningQuery(int queryId)
	{
		return RankingTunerImpl.GetJudgementsForTuningQuery(queryId);
	}

	public List<JudgedDocument> GetJudgementsForQuery(string userQuery)
	{
		return RankingTunerImpl.GetJudgementsForQuery(userQuery);
	}

	public Dictionary<int, double> GetAggregateMetricsForModel(Guid rankingModelId, DisplayMetrics MetricType)
	{
		return RankingTunerImpl.GetAggregateMetricsForModel(rankingModelId, MetricType);
	}

	public Dictionary<int, double> GetQueryLevelMetricsForModel(Guid rankingModelId, int querySetId, DisplayMetrics MetricType)
	{
		return RankingTunerImpl.GetQueryLevelMetricsForModel(rankingModelId, querySetId, MetricType);
	}

	public int LogEvaluation(Guid rankingModelId, int queryId, DisplayMetrics MetricType, double Value)
	{
		return RankingTunerImpl.LogEvaluation(rankingModelId, queryId, MetricType, Value);
	}

	public int LogEvaluationRun(Guid rankingModelId, int querySetId, DisplayMetrics MetricType, double Value)
	{
		return RankingTunerImpl.LogEvaluationRun(rankingModelId, querySetId, MetricType, Value);
	}

	public int CreateModel(Guid rankingModelId, Guid modelSource, string modelName, string modelDescription, List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures, List<double> secondLayerWeights, List<double> secondLayerThresholds, double defaultWeight)
	{
		return RankingTunerImpl.CreateModel(rankingModelId, modelSource, modelName, modelDescription, staticFeatures, dynamicFeatures, secondLayerWeights, secondLayerThresholds, defaultWeight);
	}

	public Features SetupRequiredTuningFeatures(List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures)
	{
		CoffinHelper coffinHelper = new CoffinHelper(_searchServiceApp, _searchObjectOwner);
		return coffinHelper.SetupRequiredTuningFeatures(staticFeatures, dynamicFeatures);
	}

	public Features GetFeaturesFromDB()
	{
		CoffinHelper coffinHelper = new CoffinHelper(_searchServiceApp, _searchObjectOwner);
		return coffinHelper.GetFeaturesFromDB();
	}

	public Fields GetFieldsFromDB()
	{
		CoffinHelper coffinHelper = new CoffinHelper(_searchServiceApp, _searchObjectOwner);
		return coffinHelper.GetFieldsFromDB();
	}

	public int LogFeatureVectorForQDoc(int QueryId, int DocId, string rankLogXML, List<StaticFeature> staticFeaturesBeingExtracted, List<DynamicFeature> dynamicFeaturesBeingExtracted)
	{
		return RankingTunerImpl.LogFeatureVectorForQDoc(QueryId, DocId, rankLogXML, staticFeaturesBeingExtracted, dynamicFeaturesBeingExtracted);
	}

	public Dictionary<int, double> GetStaticFeaturesForDoc(int DocId)
	{
		return RankingTunerImpl.GetStaticFeaturesForDoc(DocId);
	}

	public Dictionary<int, double> GetDynamicFeaturesForQDoc(int QueryId, int DocId)
	{
		return RankingTunerImpl.GetDynamicFeaturesForQDoc(QueryId, DocId);
	}

	public Fields SetupRequiredTuningFields(List<DynamicFeature> dynamicFeatures)
	{
		CoffinHelper coffinHelper = new CoffinHelper(_searchServiceApp, _searchObjectOwner);
		return coffinHelper.SetupRequiredTuningFields(dynamicFeatures);
	}

	public int GetIdForContextKey(string ContextName)
	{
		return RankingTunerImpl.GetIdForContextKey(ContextName);
	}

	public int AddContextValueFromIdForTuningQuery(int QueryId, int ContextId, string ContextVal)
	{
		return RankingTunerImpl.AddContextValueForTuningQuery(QueryId, ContextId, ContextVal);
	}

	public int AddContextValueFromKeyForTuningQuery(int QueryId, string ContextKey, string ContextVal)
	{
		return RankingTunerImpl.AddContextValueFromKeyForTuningQuery(QueryId, ContextKey, ContextVal);
	}

	public List<TuningQueryContext> GetContextValuesForTuningQuery(int QueryId)
	{
		return RankingTunerImpl.GetContextValuesForTuningQuery(QueryId);
	}

	public List<TuningQueryContext> PickContextValuesForQuery(string UserQuery)
	{
		return RankingTunerImpl.PickContextValuesForQuery(UserQuery);
	}

	public TuningQuery GetTuningQuery(int QueryId)
	{
		return RankingTunerImpl.GetTuningQuery(QueryId);
	}

	public JudgedDocument GetTuningDocument(int DocId)
	{
		return RankingTunerImpl.GetTuningDocument(DocId);
	}

	public QuerySet AddSetForClicksOnHeadQueries(Guid rankingModelId, Guid sourceId)
	{
		return RankingTunerImpl.AddSetForClicksOnHeadQueries(rankingModelId, sourceId);
	}
}
