using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

internal sealed class RefinerObfuscatorEvaluator : ProducerEvaluator<RefinerObfuscatorOperator>
{
	protected override IRecordProducer GetProducer(RefinerObfuscatorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new RefinerObfuscatorProducer();
	}
}
