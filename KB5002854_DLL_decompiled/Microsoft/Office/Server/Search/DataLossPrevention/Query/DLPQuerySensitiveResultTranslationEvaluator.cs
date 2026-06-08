using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

internal class DLPQuerySensitiveResultTranslationEvaluator : ProducerEvaluator<DLPQuerySensitiveResultTranslationOperator>
{
	protected override IRecordProducer GetProducer(DLPQuerySensitiveResultTranslationOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new DLPQuerySensitiveResultTranslationProducer();
	}
}
