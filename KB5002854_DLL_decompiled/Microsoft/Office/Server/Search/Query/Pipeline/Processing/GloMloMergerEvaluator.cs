using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class GloMloMergerEvaluator : ProducerEvaluator<GloMloMergerOperator>
{
	protected override IRecordProducer GetProducer(GloMloMergerOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new GloMloMergerProducer(type);
	}
}
