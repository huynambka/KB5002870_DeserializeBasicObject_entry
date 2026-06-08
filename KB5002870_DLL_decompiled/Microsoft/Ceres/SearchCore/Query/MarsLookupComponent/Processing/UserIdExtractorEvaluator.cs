using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal class UserIdExtractorEvaluator : ProducerEvaluator<UserIdExtractorOperator>
{
	private readonly IMarsLookupService lookup;

	private readonly IQueryHealthMonitoringService queryHealthMonitoringService;

	public UserIdExtractorEvaluator(IMarsLookupService lookup, IQueryHealthMonitoringService queryHealthMonitoringService)
	{
		this.lookup = lookup;
		this.queryHealthMonitoringService = queryHealthMonitoringService;
	}

	protected override IRecordProducer GetProducer(UserIdExtractorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new UserIdExtractorProducer(lookup, queryHealthMonitoringService, type);
	}
}
