using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class OpenSearchReaderEvaluator : BasicReaderEvaluator<OpenSearchReaderOperator>
{
	protected IQueryPipelineService QueryPipelineService { get; private set; }

	internal OpenSearchReaderEvaluator(IQueryPipelineService queryPipelineService)
	{
		QueryPipelineService = queryPipelineService;
	}

	protected override IRecordProducer GetProducer(OpenSearchReaderOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new OpenSearchReaderProducer(QueryPipelineService);
	}
}
