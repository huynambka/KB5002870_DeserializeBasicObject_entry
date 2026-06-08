using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

public class SearchResultCollectorEvaluator : ProducerEvaluator<SearchResultCollectorOperator>
{
	protected override IRecordProducer GetProducer(SearchResultCollectorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new SearchResultCollectorProducer(op);
	}
}
