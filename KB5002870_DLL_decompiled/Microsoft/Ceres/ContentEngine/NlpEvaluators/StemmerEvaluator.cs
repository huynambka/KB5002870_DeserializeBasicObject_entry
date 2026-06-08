using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class StemmerEvaluator : ProducerEvaluator<StemmerOperator>
{
	protected override IRecordProducer GetProducer(StemmerOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new StemmerProducer(op, context);
	}
}
