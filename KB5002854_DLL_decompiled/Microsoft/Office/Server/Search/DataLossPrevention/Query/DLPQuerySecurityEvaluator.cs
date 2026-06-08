using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

public class DLPQuerySecurityEvaluator : ProducerEvaluator<DLPQuerySecurityOperator>
{
	protected override IRecordProducer GetProducer(DLPQuerySecurityOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new DLPQuerySecurityProducer(context);
	}
}
