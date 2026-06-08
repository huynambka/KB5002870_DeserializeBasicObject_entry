using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

internal class SiteGroupQueryTranslationEvaluator : ProducerEvaluator<SiteGroupQueryTranslationOperator>
{
	protected override IRecordProducer GetProducer(SiteGroupQueryTranslationOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new SiteGroupQueryTranslationProducer(context);
	}
}
