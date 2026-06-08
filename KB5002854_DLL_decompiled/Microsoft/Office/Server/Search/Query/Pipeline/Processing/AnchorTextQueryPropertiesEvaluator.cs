using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

public class AnchorTextQueryPropertiesEvaluator : ProducerEvaluator<AnchorTextQueryPropertiesOperator>
{
	protected override IRecordProducer GetProducer(AnchorTextQueryPropertiesOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new AnchorTextQueryPropertiesProducer(context);
	}
}
