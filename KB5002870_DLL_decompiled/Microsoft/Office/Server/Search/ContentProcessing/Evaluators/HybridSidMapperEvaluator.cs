using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.ContentProcessing.Hybrid;
using Microsoft.Office.Server.Search.ContentProcessing.Operators;

namespace Microsoft.Office.Server.Search.ContentProcessing.Evaluators;

public class HybridSidMapperEvaluator : ProducerEvaluator<HybridSidMapperOperator>
{
	private readonly ISidLookupService lookupService;

	public HybridSidMapperEvaluator(ISidLookupService lookupService)
	{
		this.lookupService = lookupService;
	}

	protected override IRecordProducer GetProducer(HybridSidMapperOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new HybridSidMapperProducer(lookupService);
	}
}
