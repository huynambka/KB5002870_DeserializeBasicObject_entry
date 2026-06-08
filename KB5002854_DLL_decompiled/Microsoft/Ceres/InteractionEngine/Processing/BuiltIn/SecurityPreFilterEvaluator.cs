using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal sealed class SecurityPreFilterEvaluator : ProducerEvaluator<SecurityPreFilterOperator>
{
	protected override IRecordProducer GetProducer(SecurityPreFilterOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new SecurityPreFilterProducer();
	}
}
