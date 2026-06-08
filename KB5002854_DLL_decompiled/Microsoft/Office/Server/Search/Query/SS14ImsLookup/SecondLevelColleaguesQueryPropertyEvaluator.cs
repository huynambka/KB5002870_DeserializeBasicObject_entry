using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

internal class SecondLevelColleaguesQueryPropertyEvaluator : ProducerEvaluator<SecondLevelColleaguesQueryPropertyOperator>
{
	protected override IRecordProducer GetProducer(SecondLevelColleaguesQueryPropertyOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new SecondLevelColleaguesQueryPropertyProducer(context);
	}
}
