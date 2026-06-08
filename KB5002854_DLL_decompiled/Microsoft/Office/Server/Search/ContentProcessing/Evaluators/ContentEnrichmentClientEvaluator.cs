using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.ContentProcessing.Operators;

namespace Microsoft.Office.Server.Search.ContentProcessing.Evaluators;

public class ContentEnrichmentClientEvaluator : ProducerEvaluator<ContentEnrichmentClientOperator>
{
	protected override IRecordProducer GetProducer(ContentEnrichmentClientOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ContentEnrichmentClientProducer(op, type, context);
	}
}
