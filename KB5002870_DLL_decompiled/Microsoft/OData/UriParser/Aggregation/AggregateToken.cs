using System.Collections.Generic;

namespace Microsoft.OData.UriParser.Aggregation;

internal sealed class AggregateToken : ApplyTransformationToken
{
	private readonly IEnumerable<AggregateExpressionToken> expressions;

	public override QueryTokenKind Kind => QueryTokenKind.Aggregate;

	public IEnumerable<AggregateExpressionToken> Expressions => expressions;

	public AggregateToken(IEnumerable<AggregateExpressionToken> expressions)
	{
		ExceptionUtils.CheckArgumentNotNull(expressions, "expressions");
		this.expressions = expressions;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
