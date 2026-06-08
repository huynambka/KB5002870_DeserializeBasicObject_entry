using Microsoft.Ceres.ContentEngine.NlpEvaluators.AnnotationResolver;
using Microsoft.Ceres.ContentEngine.NlpEvaluators.Dictionary.Compilation;
using Microsoft.Ceres.ContentEngine.NlpEvaluators.Dictionary.Deployment;
using Microsoft.Ceres.ContentEngine.NlpEvaluators.Tokenizer;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.NlpOperators.AnnotationResolver;
using Microsoft.Ceres.ContentEngine.NlpOperators.Dictionary.Compilation;
using Microsoft.Ceres.ContentEngine.NlpOperators.Dictionary.Deployment;
using Microsoft.Ceres.ContentEngine.Processing.Iterators;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Services;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

public class NlpEvaluatorBinder : AbstractEvaluatorBinder
{
	private readonly NlpEvaluatorBinderSource dynamicComponentThatGetServicesInjected;

	public IEvaluationService EvaluationService { get; set; }

	public IOperatorDecorator Decorator { get; set; }

	public NlpEvaluatorBinder(NlpEvaluatorBinderSource dynamicComponentThatGetServicesInjected)
	{
		this.dynamicComponentThatGetServicesInjected = dynamicComponentThatGetServicesInjected;
	}

	public override Evaluator BindEvaluator(OperatorBase op, IEvaluationContext context)
	{
		if (op is QuerySuggestionOperator)
		{
			return (Evaluator)(object)new QuerySuggestionEvaluator();
		}
		if (op is QueryTreeModifierOperator)
		{
			return (Evaluator)(object)new QueryTreeModifierEvaluator();
		}
		if (op is WordBreakerOperator wordBreakerOperator)
		{
			if (!string.IsNullOrEmpty(wordBreakerOperator.FieldListProvider) || (wordBreakerOperator.FieldList != null && wordBreakerOperator.FieldList.Count > 0))
			{
				return (Evaluator)(object)new NewFieldIteratorEvaluator<WordBreakerOperator>((Evaluator)(object)new WordBreakerEvaluator());
			}
			return (Evaluator)(object)new WordBreakerEvaluator();
		}
		if (op is StemmerOperator)
		{
			return (Evaluator)(object)new StemmerEvaluator();
		}
		if (op is LanguageDetectorOperator)
		{
			return (Evaluator)(object)new LanguageDetectorEvaluator();
		}
		if (op is ChatterOperator)
		{
			return (Evaluator)(object)new ChatterEvaluator();
		}
		if (op is DictionaryCompilerOperator)
		{
			return (Evaluator)(object)new DictionaryCompilerEvaluator();
		}
		if (op is DictionaryCompilerConverterOperatorInternal)
		{
			return (Evaluator)(object)new DictionaryCompilerConverterEvaluator();
		}
		if (op is DictionaryRepositoryWriterOperator)
		{
			return (Evaluator)(object)new DictionaryRepositoryWriterEvaluator(dynamicComponentThatGetServicesInjected);
		}
		if (op is AnnotationResolverOperator)
		{
			return (Evaluator)(object)new AnnotationResolverEvaluator();
		}
		if (op is MatchRegexOperator)
		{
			return (Evaluator)(object)new MatchRegexEvaluator();
		}
		if (op is DictionaryLookupOperator)
		{
			return (Evaluator)(object)new DictionaryLookupEvaluator<DictionaryLookupOperator>();
		}
		if (op is FuzzyLookupOperator)
		{
			return (Evaluator)(object)new DictionaryLookupEvaluator<FuzzyLookupOperator>();
		}
		if (op is AnnotationBasedClipperOperator)
		{
			return (Evaluator)(object)new AnnotationBasedClipperEvaluator();
		}
		if (op is ParagraphDetectorOperator)
		{
			return (Evaluator)(object)new ParagraphDetectorEvaluator();
		}
		if (op is QueryCompletionAlternationProducerOperator)
		{
			return (Evaluator)(object)new QueryCompletionAlternationProducerEvaluator();
		}
		if (op is QueryIndexTokenizerOperator)
		{
			return (Evaluator)(object)new QueryIndexTokenizerEvaluator();
		}
		if (op is TermExtractorOperator)
		{
			return (Evaluator)(object)new TermExtractorEvaluator();
		}
		if (op is CCAGenerateMetadataOperator)
		{
			return (Evaluator)(object)new CCAGenerateMetadataEvaluator();
		}
		if (op is CCAPeopleCoreNameSearchOperator)
		{
			return (Evaluator)(object)new CCAPeopleCoreNameSearchEvaluator(EvaluationService, Decorator);
		}
		if (op is CCAPeopleIntentNameSearchOperator)
		{
			return (Evaluator)(object)new CCAPeopleIntentNameSearchEvaluator(EvaluationService, Decorator);
		}
		if (op is QueryScopeIteratorOperator queryScopeIteratorOperator)
		{
			return (Evaluator)(object)new QueryScopeIteratorEvaluator(queryScopeIteratorOperator);
		}
		if (op is StringToTokenOperator)
		{
			return (Evaluator)(object)new StringToTokenEvaluator();
		}
		if (op is ContentAlignmentFilterOperator)
		{
			return (Evaluator)(object)new ContentAlignmentFilterEvaluator();
		}
		if (op is CrawlerLanguageDetectorOperator)
		{
			return (Evaluator)(object)new CrawlerLanguageDetectorEvaluator();
		}
		if (op is TransformationCompilerOperator)
		{
			return (Evaluator)(object)new TransformationCompilerEvaluator();
		}
		return null;
	}

	protected override void AddBoundOperators()
	{
		((AbstractEvaluatorBinder)this).Add(typeof(WordBreakerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(StemmerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(LanguageDetectorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ChatterOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DictionaryCompilerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DictionaryCompilerConverterOperatorInternal));
		((AbstractEvaluatorBinder)this).Add(typeof(DictionaryRepositoryWriterOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(AnnotationResolverOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(MatchRegexOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DictionaryLookupOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(FuzzyLookupOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(AnnotationBasedClipperOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ParagraphDetectorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QueryIndexTokenizerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(CCAGenerateMetadataOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(CCAPeopleCoreNameSearchOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(CCAPeopleIntentNameSearchOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QueryCompletionAlternationProducerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QuerySuggestionOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QueryTreeModifierOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QueryScopeIteratorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(StringToTokenOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(TermExtractorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ContentAlignmentFilterOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(CrawlerLanguageDetectorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(TransformationCompilerOperator));
	}
}
