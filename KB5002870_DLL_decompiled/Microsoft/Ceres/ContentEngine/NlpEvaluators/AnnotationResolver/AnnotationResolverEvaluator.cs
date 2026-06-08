using Microsoft.Ceres.ContentEngine.NlpOperators.AnnotationResolver;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.AnnotationResolver;

public class AnnotationResolverEvaluator : ProducerEvaluator<AnnotationResolverOperator>
{
	protected override IRecordProducer GetProducer(AnnotationResolverOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new AnnotationResolverProducer(op, type);
	}
}
