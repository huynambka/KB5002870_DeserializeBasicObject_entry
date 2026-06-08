using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

public class SearchTermExpansionEvaluator : ProducerEvaluator<SearchTermExpansionOperator>
{
	protected override IRecordProducer GetProducer(SearchTermExpansionOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new SearchTermExpansionProducer(op);
	}
}
