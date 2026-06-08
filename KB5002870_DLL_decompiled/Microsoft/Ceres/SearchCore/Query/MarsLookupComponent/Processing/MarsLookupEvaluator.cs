using System;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal class MarsLookupEvaluator : BasicMarsLookupEvaluator<MarsLookupOperator>
{
	private readonly IMarsLookupService lookup;

	private readonly Func<ISchemaCatalog> schema;

	private readonly IQueryHealthMonitoringService queryHealthMonitoringService;

	protected override Edge MainOutput
	{
		get
		{
			MarsLookupOperator marsLookupOperator = (MarsLookupOperator)((Evaluator)this).Op;
			bool found;
			int output = MarsLookupUtils.GetOutput(marsLookupOperator.QueryRecordOutputLabel, out found, marsLookupOperator.Outputs);
			return ((Evaluator)this).Op.Outputs[output];
		}
	}

	public MarsLookupEvaluator(IMarsLookupService lookup, Func<ISchemaCatalog> schema, IQueryHealthMonitoringService queryHealthMonitoringService)
	{
		this.lookup = lookup;
		this.schema = schema;
		this.queryHealthMonitoringService = queryHealthMonitoringService;
	}

	protected override IRecordProducer GetProducer(MarsLookupOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new MarsLookupProducer(lookup, schema, queryHealthMonitoringService);
	}
}
