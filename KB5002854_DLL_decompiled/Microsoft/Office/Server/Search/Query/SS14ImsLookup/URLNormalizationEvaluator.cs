using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

internal class URLNormalizationEvaluator : ProducerEvaluator<URLNormalizationOperator>
{
	protected override IRecordProducer GetProducer(URLNormalizationOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new URLNormalizationProducer(context);
	}
}
