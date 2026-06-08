using System.Collections.Generic;

namespace Microsoft.OData.UriParser.Aggregation;

public sealed class AggregateTransformationNode : TransformationNode
{
	private readonly IEnumerable<AggregateExpression> expressions;

	public IEnumerable<AggregateExpression> Expressions => expressions;

	public override TransformationNodeKind Kind => TransformationNodeKind.Aggregate;

	public AggregateTransformationNode(IEnumerable<AggregateExpression> expressions)
	{
		ExceptionUtils.CheckArgumentNotNull(expressions, "expressions");
		this.expressions = expressions;
	}
}
