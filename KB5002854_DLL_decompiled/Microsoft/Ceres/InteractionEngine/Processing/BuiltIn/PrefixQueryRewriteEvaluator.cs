using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

public class PrefixQueryRewriteEvaluator : ProducerEvaluator<PrefixQueryRewriteOperator>
{
	protected override IRecordProducer GetProducer(PrefixQueryRewriteOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new PrefixQueryRewriteProducer();
	}
}
