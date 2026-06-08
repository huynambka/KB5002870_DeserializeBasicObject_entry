using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

public class PeopleSearchPreFilterEvaluator : AbstractPolicyPreFilterEvaluator<PeopleSearchPreFilterOperator>
{
	protected override IRecordProducer GetProducer(PeopleSearchPreFilterOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new PeopleSearchPreFilterProducer();
	}
}
