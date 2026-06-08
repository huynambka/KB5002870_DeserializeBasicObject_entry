using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

internal class AlternateAccessMapperEvaluator : ProducerEvaluator<AlternateAccessMapperOperator>
{
	protected override IRecordProducer GetProducer(AlternateAccessMapperOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new AlternateAccessMapperProducer(context);
	}
}
