using System;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal class GraphLookupEvaluator : ProducerEvaluator<GraphLookupOperator>
{
	private readonly IMarsLookupService lookup;

	private readonly Func<ISchemaCatalog> schema;

	private readonly IQueryHealthMonitoringService queryHealthMonitoringService;

	public GraphLookupEvaluator(IMarsLookupService lookup, Func<ISchemaCatalog> schema, IQueryHealthMonitoringService queryHealthMonitoringService)
	{
		this.lookup = lookup;
		this.schema = schema;
		this.queryHealthMonitoringService = queryHealthMonitoringService;
	}

	protected override IRecordProducer GetProducer(GraphLookupOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new GraphLookupProducer(lookup, schema, queryHealthMonitoringService, type);
	}
}
