using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Office.Server.Search.DataLossPrevention.Query;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

public class QueryPipelineOperatorSource : NamedPlugInSource<OperatorBase>
{
	private readonly QueryPipelineComponent _QueryPipelineComponent;

	internal QueryPipelineOperatorSource(QueryPipelineComponent queryPipelineComponent)
	{
		_QueryPipelineComponent = queryPipelineComponent;
	}

	protected override void AddPlugIns()
	{
		Add(typeof(KeywordQueryParserOperator), () => new KeywordQueryParserOperator());
		Add(typeof(PeopleExpertiseOperator), () => new PeopleExpertiseOperator());
		Add(typeof(ContextConditionCalculatorOperator), () => new ContextConditionCalculatorOperator());
		Add(typeof(QueryTransformOperator), () => new QueryTransformOperator());
		Add(typeof(QueryRouterOperator), () => new QueryRouterOperator());
		Add(typeof(ResultsMixerOperator), () => new ResultsMixerOperator());
		Add(typeof(QueryClassifierOperator), () => new QueryClassifierOperator());
		Add(typeof(GloMloMergerOperator), () => new GloMloMergerOperator());
		Add(typeof(QLogStatsReaderOperator), () => new QLogStatsReaderOperator());
		Add(typeof(LayoutsSelectorOperator), () => new LayoutsSelectorOperator());
		Add(typeof(BestbetsReader), () => new BestbetsReader());
		Add(typeof(AcronymDefinitionDedupOperator), () => new AcronymDefinitionDedupOperator());
		Add(typeof(AcronymDefinitionQueryModifierOperator), () => new AcronymDefinitionQueryModifierOperator());
		Add(typeof(PersonalizationDataInjectionOperator), () => new PersonalizationDataInjectionOperator());
		Add(typeof(SummarizerOperator), () => new SummarizerOperator());
		Add(typeof(ResultTypeCalculatorOperator), () => new ResultTypeCalculatorOperator());
		Add(typeof(ResultTypeFieldsOperator), () => new ResultTypeFieldsOperator());
		Add(typeof(ExchangeReaderOperator), () => new ExchangeReaderOperator());
		Add(typeof(PersonalFavoritesOperator), () => new PersonalFavoritesOperator());
		Add(typeof(DuplicateRetrievalOperator), () => new DuplicateRetrievalOperator());
		Add(typeof(DeepLinksTrimmerOperator), () => new DeepLinksTrimmerOperator());
		Add(typeof(OpenSearchReaderOperator), () => (OperatorBase)(object)new OpenSearchReaderOperator());
		Add(typeof(PeopleNickNamesOperator), () => new PeopleNickNamesOperator());
		Add(typeof(PeopleRecallOperator), () => new PeopleRecallOperator());
		Add(typeof(ParserExecutorOperator), () => new ParserExecutorOperator
		{
			QueryPipelineComponent = _QueryPipelineComponent
		});
		Add(typeof(PostProcessorExecutorOperator), () => new PostProcessorExecutorOperator
		{
			QueryPipelineComponent = _QueryPipelineComponent
		});
		Add(typeof(IndexLookupExecutorOperator), () => new IndexLookupExecutorOperator
		{
			QueryPipelineComponent = _QueryPipelineComponent
		});
		Add(typeof(PeoplePreprocessorExecutorOperator), () => new PeoplePreprocessorExecutorOperator
		{
			QueryPipelineComponent = _QueryPipelineComponent
		});
		Add(typeof(LinguisticQueryProcessingOperator), () => new LinguisticQueryProcessingOperator
		{
			QueryPipelineComponent = _QueryPipelineComponent
		});
		Add(typeof(AnchorTextQueryPropertiesOperator), () => new AnchorTextQueryPropertiesOperator());
		Add(typeof(RecommendationSecurityTrimmerOperator), () => new RecommendationSecurityTrimmerOperator
		{
			QueryPipelineComponent = _QueryPipelineComponent
		});
		Add(typeof(DLPQuerySecurityOperator), () => new DLPQuerySecurityOperator());
		Add(typeof(DLPQuerySensitiveResultTranslationOperator), () => new DLPQuerySensitiveResultTranslationOperator());
		Add(typeof(DLPQuerySensitiveTypeTranslationOperator), () => new DLPQuerySensitiveTypeTranslationOperator());
		Add(typeof(SiteGroupQueryTranslationOperator), () => new SiteGroupQueryTranslationOperator());
		Add(typeof(SiteGroupResultTranslationOperator), () => new SiteGroupResultTranslationOperator());
		Add(typeof(QueryLanguageDetectionOperator), () => new QueryLanguageDetectionOperator());
	}
}
