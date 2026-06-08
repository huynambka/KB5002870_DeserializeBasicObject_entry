using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

public class PropertyQueryTreeCreatorEvaluator : ProducerEvaluator<PropertyQueryTreeCreatorOperator>
{
	protected override IRecordProducer GetProducer(PropertyQueryTreeCreatorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new PropertyQueryTreeCreatorProducer();
	}
}
