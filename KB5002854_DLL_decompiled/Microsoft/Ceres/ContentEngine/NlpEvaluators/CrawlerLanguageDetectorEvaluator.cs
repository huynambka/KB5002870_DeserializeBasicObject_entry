using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal sealed class CrawlerLanguageDetectorEvaluator : ProducerEvaluator<CrawlerLanguageDetectorOperator>
{
	protected override IRecordProducer GetProducer(CrawlerLanguageDetectorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new CrawlerLanguageDetectorProducer(op, type);
	}
}
