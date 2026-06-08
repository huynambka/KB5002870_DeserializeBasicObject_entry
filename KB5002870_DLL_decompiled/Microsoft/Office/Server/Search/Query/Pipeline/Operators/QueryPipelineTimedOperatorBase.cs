using Microsoft.Ceres.Evaluation.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

public abstract class QueryPipelineTimedOperatorBase<TOperator> : QueryPipelineOperatorBase<TOperator>, IEventSourceOperator where TOperator : OperatorBase
{
}
