using System;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

[ServiceContract]
public interface IRankingTunerServiceApplication
{
	[OperationContract]
	List<RankingModel> GetAllRankingModels(SearchObjectOwner owner, bool includeDrafts);

	[OperationContract]
	TunableRankingModel GetTunableModelDetails(SearchObjectOwner owner, Guid rankingModelId);

	[OperationContract]
	int SetTunableModelDetails(SearchObjectOwner owner, TunableRankingModel trm);

	[OperationContract]
	bool IsManuallyTunableModel(SearchObjectOwner owner, Guid rankingModelId);

	[OperationContract]
	int CopyModelForTuning(SearchObjectOwner owner, Guid baseModelId, Guid newModelId, Guid newDraftModelId, Guid sourceId, string newModelName, bool restrictToLinear);

	[OperationContract]
	int SaveTuningModel(SearchObjectOwner owner, Guid rankingModelId, Guid draftModelId, string modelName, bool restrictToLinear);

	[OperationContract]
	int CreateDraftModelForTuning(SearchObjectOwner owner, Guid rankingModelId, Guid newDraftModelId, bool restrictToLinear);

	[OperationContract]
	int DeleteDraftTuningModel(SearchObjectOwner owner, Guid rankingModelId);

	[OperationContract]
	int BeginTuningSession(SearchObjectOwner searchObjectOwner, Guid draftModelId);

	[OperationContract]
	bool VerifyTuningSession(SearchObjectOwner searchObjectOwner, Guid draftModelId, int sessionId);

	[OperationContract]
	int DeleteTuningModel(SearchObjectOwner owner, Guid rankingModelId);

	[OperationContract]
	List<StaticFeature> TunableStaticFeaturesInDB(SearchObjectOwner owner, bool includeExotic);

	[OperationContract]
	List<DynamicFeature> TunableDynamicFeaturesInDB(SearchObjectOwner owner, bool includeExotic);

	[OperationContract]
	Dictionary<int, string> PidToFriendlyNameMap(SearchObjectOwner owner);

	[OperationContract]
	Dictionary<string, int> FriendlyNameToPidMap(SearchObjectOwner owner);

	[OperationContract]
	List<StaticFeature> TunableStaticFeaturesInModel(SearchObjectOwner owner, Guid rankingModelId, bool restrictToLinear);

	[OperationContract]
	List<DynamicFeature> TunableDynamicFeaturesInModel(SearchObjectOwner owner, Guid rankingModelId, bool restrictToLinear);

	[OperationContract]
	List<QuerySet> GetAllQuerySets(SearchObjectOwner owner, Guid rankingModelId);

	[OperationContract]
	int CreateOrUpdateQuerySet(SearchObjectOwner owner, int querySetId, string querySetName, Guid rankingModelId);

	[OperationContract]
	int DeleteQuerySet(SearchObjectOwner owner, int querySetId);

	[OperationContract]
	List<TuningQuery> SampleQueriesForTuning(SearchObjectOwner owner, QuerySetConstructionMethods samplingMethod, int numQueries, Guid sourceId);

	[OperationContract]
	List<TuningQuery> GetQueriesInQuerySet(SearchObjectOwner owner, int querySetId);

	[OperationContract]
	int AddQueryToQuerySet(SearchObjectOwner owner, int querySetId, string userQuery);

	[OperationContract]
	int DeleteQueryFromSet(SearchObjectOwner owner, int querySetId, string userQuery);

	[OperationContract]
	int AddTuningDocument(SearchObjectOwner owner, string Url);

	[OperationContract]
	int AddSingleJudgementForTuningQuery(SearchObjectOwner owner, int queryId, int docId, short labelId);

	[OperationContract]
	int AddSingleJudgementForQuery(SearchObjectOwner owner, string userQuery, string Url, short labelId);

	[OperationContract]
	int AddJudgementsForQuery(SearchObjectOwner owner, TuningQuery queryWithJudgements);

	[OperationContract]
	List<JudgedDocument> GetJudgementsForTuningQuery(SearchObjectOwner owner, int queryId);

	[OperationContract]
	List<JudgedDocument> GetJudgementsForQuery(SearchObjectOwner owner, string userQuery);

	[OperationContract]
	Dictionary<int, double> GetAggregateMetricsForModel(SearchObjectOwner owner, Guid rankingModelId, DisplayMetrics MetricType);

	[OperationContract]
	Dictionary<int, double> GetQueryLevelMetricsForModel(SearchObjectOwner owner, Guid rankingModelId, int querySetId, DisplayMetrics MetricType);

	[OperationContract]
	int LogEvaluation(SearchObjectOwner owner, Guid rankingModelId, int queryId, DisplayMetrics MetricType, double Value);

	[OperationContract]
	int LogEvaluationRun(SearchObjectOwner owner, Guid rankingModelId, int querySetId, DisplayMetrics MetricType, double Value);

	[OperationContract]
	int CreateModel(SearchObjectOwner owner, Guid rankingModelId, Guid modelSource, string modelName, string modelDescription, List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures, List<double> secondLayerWeights, List<double> secondLayerThresholds, double defaultWeight);

	[OperationContract]
	Features GetFeaturesFromDB(SearchObjectOwner owner);

	[OperationContract]
	Fields GetFieldsFromDB(SearchObjectOwner owner);

	[OperationContract]
	int LogFeatureVectorForQDoc(SearchObjectOwner owner, int QueryId, int DocId, string rankLogXML, List<StaticFeature> staticFeaturesBeingExtracted, List<DynamicFeature> dynamicFeaturesBeingExtracted);

	[OperationContract]
	Dictionary<int, double> GetStaticFeaturesForDoc(SearchObjectOwner owner, int DocId);

	[OperationContract]
	Dictionary<int, double> GetDynamicFeaturesForQDoc(SearchObjectOwner owner, int QueryId, int DocId);

	[OperationContract]
	Features SetupRequiredTuningFeatures(SearchObjectOwner owner, List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures);

	[OperationContract]
	Fields SetupRequiredTuningFields(SearchObjectOwner owner, List<DynamicFeature> dynamicFeatures);

	[OperationContract]
	int GetIdForContextKey(SearchObjectOwner owner, string ContextName);

	[OperationContract]
	int AddContextValueFromIdForTuningQuery(SearchObjectOwner owner, int QueryId, int ContextId, string ContextVal);

	[OperationContract]
	int AddContextValueFromKeyForTuningQuery(SearchObjectOwner owner, int QueryId, string ContextKey, string ContextVal);

	[OperationContract]
	List<TuningQueryContext> GetContextValuesForTuningQuery(SearchObjectOwner owner, int QueryId);

	[OperationContract]
	List<TuningQueryContext> PickContextValuesForQuery(SearchObjectOwner owner, string UserQuery);

	[OperationContract]
	TuningQuery GetTuningQuery(SearchObjectOwner owner, int QueryId);

	[OperationContract]
	JudgedDocument GetTuningDocument(SearchObjectOwner owner, int DocId);

	[OperationContract]
	QuerySet AddSetForClicksOnHeadQueries(SearchObjectOwner owner, Guid rankingModelId, Guid sourceId);
}
