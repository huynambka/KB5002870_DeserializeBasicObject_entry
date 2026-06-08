using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class LanguageDetectorEvaluator : ProducerEvaluator<LanguageDetectorOperator>
{
	protected override IRecordProducer GetProducer(LanguageDetectorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new LanguageDetectorProducer(op, type);
	}
}
