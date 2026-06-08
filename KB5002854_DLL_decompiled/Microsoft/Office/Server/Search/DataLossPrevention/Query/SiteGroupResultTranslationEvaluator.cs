using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

internal class SiteGroupResultTranslationEvaluator : ProducerEvaluator<SiteGroupResultTranslationOperator>
{
	protected override IRecordProducer GetProducer(SiteGroupResultTranslationOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new SiteGroupResultTranslationProducer();
	}
}
