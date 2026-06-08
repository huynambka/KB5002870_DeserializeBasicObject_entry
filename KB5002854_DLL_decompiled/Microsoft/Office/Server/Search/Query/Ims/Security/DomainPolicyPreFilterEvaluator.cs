using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

public class DomainPolicyPreFilterEvaluator : AbstractPolicyPreFilterEvaluator<DomainPolicyPreFilterOperator>
{
	protected override IRecordProducer GetProducer(DomainPolicyPreFilterOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new DomainPolicyPreFilterProducer();
	}
}
