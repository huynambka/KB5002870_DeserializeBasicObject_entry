using Microsoft.Ceres.ContentEngine.NlpOperators.AnnotationResolver;
using Microsoft.Ceres.ContentEngine.NlpOperators.Dictionary.Deployment;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[DynamicComponent]
public class NlpOperatorSource : NamedPlugInSource<OperatorBase>
{
	protected override void AddPlugIns()
	{
		Add(typeof(WordBreakerOperator), () => new WordBreakerOperator());
		Add(typeof(StemmerOperator), () => new StemmerOperator());
		Add(typeof(LanguageDetectorOperator), () => new LanguageDetectorOperator());
		Add(typeof(QuerySuggestionOperator), () => new QuerySuggestionOperator());
		Add(typeof(QueryTreeModifierOperator), () => new QueryTreeModifierOperator());
		Add(typeof(ChatterOperator), () => (OperatorBase)(object)new ChatterOperator());
		Add(typeof(DictionaryCompilerOperator), () => (OperatorBase)(object)new DictionaryCompilerOperator());
		Add(typeof(DictionaryRepositoryWriterOperator), () => (OperatorBase)(object)new DictionaryRepositoryWriterOperator());
		Add(typeof(AnnotationResolverOperator), () => (OperatorBase)(object)new AnnotationResolverOperator());
		Add(typeof(MatchRegexOperator), () => new MatchRegexOperator());
		Add(typeof(DictionaryLookupOperator), () => new DictionaryLookupOperator());
		Add(typeof(FuzzyLookupOperator), () => new FuzzyLookupOperator());
		Add(typeof(AnnotationBasedClipperOperator), () => (OperatorBase)(object)new AnnotationBasedClipperOperator());
		Add(typeof(ParagraphDetectorOperator), () => new ParagraphDetectorOperator());
		Add(typeof(QueryIndexTokenizerOperator), () => new QueryIndexTokenizerOperator());
		Add(typeof(CCAGenerateMetadataOperator), () => new CCAGenerateMetadataOperator());
		Add(typeof(CCAPeopleCoreNameSearchOperator), () => new CCAPeopleCoreNameSearchOperator());
		Add(typeof(CCAPeopleIntentNameSearchOperator), () => new CCAPeopleIntentNameSearchOperator());
		Add(typeof(QueryCompletionAlternationProducerOperator), () => new QueryCompletionAlternationProducerOperator());
		Add(typeof(QueryScopeIteratorOperator), () => (OperatorBase)(object)new QueryScopeIteratorOperator());
		Add(typeof(StringToTokenOperator), () => new StringToTokenOperator());
		Add(typeof(TermExtractorOperator), () => new TermExtractorOperator());
		Add(typeof(ContentAlignmentFilterOperator), () => new ContentAlignmentFilterOperator());
		Add(typeof(CrawlerLanguageDetectorOperator), () => new CrawlerLanguageDetectorOperator());
		Add(typeof(TransformationCompilerOperator), () => (OperatorBase)(object)new TransformationCompilerOperator());
	}
}
