using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class DocVizEvaluator : ProducerEvaluator<DocVizOperator>
{
	protected override IRecordProducer GetProducer(DocVizOperator writerOperator, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new DocVizProducer(writerOperator, type, context);
	}
}
