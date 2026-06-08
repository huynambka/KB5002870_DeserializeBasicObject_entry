using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal class ActorIdsListExtractorEvaluator : ProducerEvaluator<ActorIdsListExtractorOperator>
{
	protected override IRecordProducer GetProducer(ActorIdsListExtractorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ActorIdsListExtractorProducer();
	}
}
