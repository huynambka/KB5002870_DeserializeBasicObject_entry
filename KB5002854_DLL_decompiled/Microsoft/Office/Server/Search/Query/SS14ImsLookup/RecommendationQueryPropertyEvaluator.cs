using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

internal class RecommendationQueryPropertyEvaluator : ProducerEvaluator<RecommendationQueryPropertyOperator>
{
	protected override IRecordProducer GetProducer(RecommendationQueryPropertyOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new RecommendationQueryPropertyProducer(context);
	}
}
