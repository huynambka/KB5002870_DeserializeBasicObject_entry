using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal class DocumentIdLookupEvaluator : ProducerEvaluator<DocumentIdLookupOperator>
{
	private readonly IMarsLookupService lookup;

	private readonly IQueryHealthMonitoringService queryHealthMonitoringService;

	public DocumentIdLookupEvaluator(IMarsLookupService lookup, IQueryHealthMonitoringService queryHealthMonitoringService)
	{
		this.lookup = lookup;
		this.queryHealthMonitoringService = queryHealthMonitoringService;
	}

	protected override IRecordProducer GetProducer(DocumentIdLookupOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new DocumentIdLookupProducer(lookup, queryHealthMonitoringService, type);
	}
}
