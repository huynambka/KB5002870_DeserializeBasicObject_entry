using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

internal sealed class ScopeFilterAdderEvaluator : ProducerEvaluator<ScopeFilterAdderOperator>
{
	protected override IRecordProducer GetProducer(ScopeFilterAdderOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ScopeFilterAdderProducer();
	}
}
