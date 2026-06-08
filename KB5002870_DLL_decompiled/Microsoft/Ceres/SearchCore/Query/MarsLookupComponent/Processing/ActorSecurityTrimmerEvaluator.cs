using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal class ActorSecurityTrimmerEvaluator : ProducerEvaluator<ActorSecurityTrimmerOperator>
{
	private readonly IMarsLookupService lookup;

	public ActorSecurityTrimmerEvaluator(IMarsLookupService lookup)
	{
		this.lookup = lookup;
	}

	protected override IRecordProducer GetProducer(ActorSecurityTrimmerOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ActorSecurityTrimmerProducer(lookup, type);
	}
}
