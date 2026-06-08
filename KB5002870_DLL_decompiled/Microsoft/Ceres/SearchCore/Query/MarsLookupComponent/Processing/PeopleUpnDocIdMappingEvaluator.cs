using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

public class PeopleUpnDocIdMappingEvaluator : ProducerEvaluator<PeopleUpnDocIdMappingOperator>
{
	private readonly IMarsLookupService lookupService;

	public PeopleUpnDocIdMappingEvaluator()
	{
	}

	public PeopleUpnDocIdMappingEvaluator(IMarsLookupService lookupService)
	{
		this.lookupService = lookupService;
	}

	protected override IRecordProducer GetProducer(PeopleUpnDocIdMappingOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new PeopleUpnDocIdMappingProducer(lookupService);
	}
}
