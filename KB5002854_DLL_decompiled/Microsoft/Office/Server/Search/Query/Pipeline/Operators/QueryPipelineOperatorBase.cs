using System;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Serializable]
public abstract class QueryPipelineOperatorBase<TOperator> : TypedOperatorBase<TOperator>, ITransformationBasedOperator where TOperator : OperatorBase
{
	public TransformationSpecification Specification { get; protected set; }
}
