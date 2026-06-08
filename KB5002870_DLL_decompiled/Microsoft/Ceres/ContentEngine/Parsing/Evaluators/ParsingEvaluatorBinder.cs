using Microsoft.Ceres.ContentEngine.Parsing.Evaluators.Json;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.ContentEngine.Services.AliasLookupTable;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

public class ParsingEvaluatorBinder : AbstractEvaluatorBinder
{
	internal IAliasLookupService AliasLookupService { get; set; }

	internal IJsonParserConfiguration JsonParserConfiguration { get; set; }

	public override Evaluator BindEvaluator(OperatorBase op, IEvaluationContext context)
	{
		if (op is FormatDetectorOperator)
		{
			return (Evaluator)(object)new FormatDetectorEvaluator();
		}
		if (op is DocumentParserOperator)
		{
			return (Evaluator)(object)new DocumentParserEvaluator();
		}
		if (op is DocVizOperator)
		{
			return (Evaluator)(object)new DocVizEvaluator();
		}
		if (op is XmlParserOperator)
		{
			return (Evaluator)(object)new XmlParserEvaluator();
		}
		if (op is TeaserVectorExtractorOperator)
		{
			return (Evaluator)(object)new TeaserVectorExtractorEvaluator();
		}
		if (op is DocumentMergerOperator)
		{
			return (Evaluator)(object)new DocumentMergerEvaluator();
		}
		if (op is CreateEmptyBucketOperator)
		{
			return (Evaluator)(object)new CreateEmptyBucketEvaluator();
		}
		if (op is ParseSubFlowInitOperator)
		{
			return (Evaluator)(object)new ParseSubFlowInitEvaluator();
		}
		if (op is ExcelOdbcExtractorOperator)
		{
			return (Evaluator)(object)new ExcelOdbcExtractorEvaluator();
		}
		if (op is MetadataExtractorOperator)
		{
			return (Evaluator)(object)new MetadataExtractorEvaluator(AliasLookupService);
		}
		if (op is JsonParserOperator)
		{
			return (Evaluator)(object)new JsonParserEvaluator(JsonParserConfiguration);
		}
		return null;
	}

	protected override void AddBoundOperators()
	{
		((AbstractEvaluatorBinder)this).Add(typeof(DocumentParserOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(XmlParserOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(FormatDetectorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(TeaserVectorExtractorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DocumentMergerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(CreateEmptyBucketOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ExcelOdbcExtractorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ParseSubFlowInitOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(MetadataExtractorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(JsonParserOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DocVizOperator));
	}
}
