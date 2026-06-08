using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.Security;
using Microsoft.Ceres.ContentEngine.Processing.Security;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Office.Server.Search.ContentProcessing.Util;
using Microsoft.Office.Server.Search.DataLossPrevention.Query;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

public class QueryPipelineEvaluatorBinder : AbstractEvaluatorBinder
{
	private readonly QueryPipelineComponent _queryPipelineService;

	private readonly Lazy<ITopologyConfiguration> _topologyConfig;

	private readonly Lazy<string> constellationName;

	internal static INodeLocal LocalNode { get; private set; }

	public IEvaluationService EvaluationService { get; set; }

	public IOperatorDecorator Decorator { get; set; }

	public INodeLocal NodeLocal
	{
		get
		{
			return LocalNode;
		}
		set
		{
			LocalNode = value;
		}
	}

	public QueryPipelineEvaluatorBinder(QueryPipelineComponent service)
	{
		_queryPipelineService = service;
		RegisterClaimsData();
		_topologyConfig = new Lazy<ITopologyConfiguration>(() => SearchTopology.GetSettings((ISearchServiceApplicationAccessor)new SearchServiceApplicationAccessor(SsaUtil.GetSearchServiceApplication(LocalNode))));
		constellationName = new Lazy<string>(() => NodeLocal.NodeProperties["Managed.SystemManager.ConstellationName"] as string);
	}

	public override Evaluator BindEvaluator(OperatorBase op, IEvaluationContext context)
	{
		if (op is KeywordQueryParserOperator)
		{
			string nodeName = ((NodeLocal == null) ? "UnknownComponent" : NodeLocal.NodeProperties["Node.Name"].ToString());
			return (Evaluator)(object)new KeywordQueryParserEvaluator(_queryPipelineService, nodeName);
		}
		if (op is PeopleExpertiseOperator)
		{
			return (Evaluator)(object)new PeopleExpertiseEvaluator(_queryPipelineService, EvaluationService, Decorator);
		}
		if (op is ContextConditionCalculatorOperator)
		{
			return (Evaluator)(object)new ContextConditionCalculatorEvaluator(_queryPipelineService);
		}
		if (op is QueryTransformOperator)
		{
			return (Evaluator)(object)new QueryTransformEvaluator(_queryPipelineService);
		}
		if (op is QueryRouterOperator)
		{
			return (Evaluator)(object)new QueryRouterEvaluator(_queryPipelineService);
		}
		if (op is ResultsMixerOperator)
		{
			return (Evaluator)(object)new ResultsMixerEvaluator(_queryPipelineService);
		}
		if (op is QueryClassifierOperator)
		{
			return (Evaluator)(object)new QueryClassifierEvaluator(_queryPipelineService);
		}
		if (op is LayoutsSelectorOperator)
		{
			return (Evaluator)(object)new LayoutsSelectorEvaluator(_queryPipelineService);
		}
		if (op is BestbetsReader)
		{
			return (Evaluator)(object)new BestbetsReaderEvaluator(_queryPipelineService);
		}
		if (op is AcronymDefinitionDedupOperator)
		{
			return (Evaluator)(object)new AcronymDefinitionDedupEvaluator(_queryPipelineService);
		}
		if (op is AcronymDefinitionQueryModifierOperator)
		{
			return (Evaluator)(object)new AcronymDefinitionQueryModifierEvaluator(_queryPipelineService);
		}
		if (op is DeepLinksTrimmerOperator)
		{
			return (Evaluator)(object)new DeepLinksTrimmerEvaluator(_queryPipelineService, EvaluationService, Decorator);
		}
		if (op is QLogStatsReaderOperator)
		{
			return (Evaluator)(object)new QLogStatsReaderEvaluator(_queryPipelineService);
		}
		if (op is SummarizerOperator)
		{
			return (Evaluator)(object)new SummarizerEvaluator(_queryPipelineService);
		}
		if (op is ResultTypeCalculatorOperator)
		{
			return (Evaluator)(object)new ResultTypeCalculatorEvaluator(_queryPipelineService, EvaluationService);
		}
		if (op is ResultTypeFieldsOperator)
		{
			return (Evaluator)(object)new ResultTypeFieldsEvaluator(_queryPipelineService);
		}
		if (op is ExchangeReaderOperator)
		{
			return (Evaluator)(object)new ExchangeReaderEvaluator(_queryPipelineService);
		}
		if (op is PersonalFavoritesOperator)
		{
			return (Evaluator)(object)new PersonalFavoritesEvaluator(_queryPipelineService);
		}
		if (op is DuplicateRetrievalOperator)
		{
			return (Evaluator)(object)new DuplicateRetrievalEvaluator(_queryPipelineService, EvaluationService, Decorator);
		}
		if (op is OpenSearchReaderOperator)
		{
			return (Evaluator)(object)new OpenSearchReaderEvaluator(_queryPipelineService);
		}
		if (op is PersonalizationDataInjectionOperator)
		{
			return (Evaluator)(object)new PersonalizationDataInjectionEvaluator(_queryPipelineService);
		}
		if (op is PeopleNickNamesOperator)
		{
			return (Evaluator)(object)new PeopleNickNamesEvaluator(_queryPipelineService);
		}
		if (op is PeopleRecallOperator)
		{
			return (Evaluator)(object)new PeopleRecallEvaluator(_queryPipelineService);
		}
		if (op is ParserExecutorOperator)
		{
			return (Evaluator)(object)new ParserExecutorEvaluator(_queryPipelineService);
		}
		if (op is ParserExecutorOperator)
		{
			return (Evaluator)(object)new ParserExecutorEvaluator(_queryPipelineService);
		}
		if (op is PostProcessorExecutorOperator)
		{
			return (Evaluator)(object)new PostProcessorExecutorEvaluator(_queryPipelineService);
		}
		if (op is IndexLookupExecutorOperator)
		{
			return (Evaluator)(object)new IndexLookupExecutorEvaluator(_queryPipelineService);
		}
		if (op is PeoplePreprocessorExecutorOperator)
		{
			return (Evaluator)(object)new PeoplePreprocessorExecutorEvaluator(_queryPipelineService);
		}
		if (op is LinguisticQueryProcessingOperator)
		{
			return (Evaluator)(object)new LinguisticQueryProcessingEvaluator(_queryPipelineService);
		}
		if (op is AnchorTextQueryPropertiesOperator)
		{
			return (Evaluator)(object)new AnchorTextQueryPropertiesEvaluator();
		}
		if (op is RecommendationSecurityTrimmerOperator)
		{
			return (Evaluator)(object)new RecommendationSecurityTrimmerEvaluator(_queryPipelineService);
		}
		if (op is GloMloMergerOperator)
		{
			return (Evaluator)(object)new GloMloMergerEvaluator();
		}
		if (op is TenantIndexSystemMappingQueryOperator)
		{
			return (Evaluator)(object)new TenantIndexSystemMappingQueryEvaluator(_topologyConfig.Value, constellationName.Value);
		}
		if (op is QueryLanguageDetectionOperator)
		{
			return (Evaluator)(object)new QueryLanguageDetectionEvaluator(_queryPipelineService);
		}
		if (op is DLPQuerySecurityOperator)
		{
			return (Evaluator)(object)new DLPQuerySecurityEvaluator();
		}
		if (op is DLPQuerySensitiveResultTranslationOperator)
		{
			return (Evaluator)(object)new DLPQuerySensitiveResultTranslationEvaluator();
		}
		if (op is DLPQuerySensitiveTypeTranslationOperator)
		{
			return (Evaluator)(object)new DLPQuerySensitiveTypeTranslationEvaluator();
		}
		if (op is SiteGroupQueryTranslationOperator)
		{
			return (Evaluator)(object)new SiteGroupQueryTranslationEvaluator();
		}
		if (op is SiteGroupResultTranslationOperator)
		{
			return (Evaluator)(object)new SiteGroupResultTranslationEvaluator();
		}
		return null;
	}

	protected override void AddBoundOperators()
	{
		((AbstractEvaluatorBinder)this).Add(typeof(KeywordQueryParserOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(PeopleExpertiseOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ContextConditionCalculatorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QueryTransformOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QueryRouterOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ResultsMixerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QueryClassifierOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QLogStatsReaderOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(LayoutsSelectorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(BestbetsReader));
		((AbstractEvaluatorBinder)this).Add(typeof(AcronymDefinitionDedupOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(AcronymDefinitionQueryModifierOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(PersonalizationDataInjectionOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(SummarizerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ResultTypeCalculatorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ResultTypeFieldsOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ExchangeReaderOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(PersonalFavoritesOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DuplicateRetrievalOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DeepLinksTrimmerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(OpenSearchReaderOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(PeopleNickNamesOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(PeopleRecallOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ParserExecutorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(PostProcessorExecutorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(IndexLookupExecutorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(PeoplePreprocessorExecutorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(LinguisticQueryProcessingOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(AnchorTextQueryPropertiesOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(RecommendationSecurityTrimmerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(GloMloMergerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(TenantIndexSystemMappingQueryOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DLPQuerySecurityOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DLPQuerySensitiveResultTranslationOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DLPQuerySensitiveTypeTranslationOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(SiteGroupQueryTranslationOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(SiteGroupResultTranslationOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QueryLanguageDetectionOperator));
	}

	private void RegisterClaimsData()
	{
		if (AbstractClaimsConverterProducer<ClaimsConverterOperator>.RegisteredClaimTypes != null)
		{
			return;
		}
		SPClaimProviderManager local = SPClaimProviderManager.Local;
		if (!((SPPersistedObject)(object)local != (SPPersistedObject)null))
		{
			return;
		}
		Dictionary<char, string> dictionary = new Dictionary<char, string>();
		foreach (KeyValuePair<char, string> claimTypeEncoding in local.GetClaimTypeEncodings())
		{
			dictionary.Add(claimTypeEncoding.Key, claimTypeEncoding.Value);
		}
		AbstractClaimsConverterProducer<ClaimsConverterOperator>.RegisteredClaimTypes = dictionary;
	}
}
