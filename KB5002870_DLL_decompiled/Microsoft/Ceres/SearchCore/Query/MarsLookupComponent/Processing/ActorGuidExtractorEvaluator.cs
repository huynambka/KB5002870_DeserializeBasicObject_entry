using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal class ActorGuidExtractorEvaluator : ProducerEvaluator<ActorGuidExtractorOperator>
{
	protected override IRecordProducer GetProducer(ActorGuidExtractorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ActorGuidExtractorProducer();
	}
}
