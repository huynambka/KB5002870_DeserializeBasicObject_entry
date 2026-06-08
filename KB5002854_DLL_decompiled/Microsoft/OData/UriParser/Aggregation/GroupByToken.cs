using System.Collections.Generic;

namespace Microsoft.OData.UriParser.Aggregation;

internal sealed class GroupByToken : ApplyTransformationToken
{
	private readonly IEnumerable<EndPathToken> properties;

	private readonly ApplyTransformationToken child;

	public override QueryTokenKind Kind => QueryTokenKind.AggregateGroupBy;

	public IEnumerable<EndPathToken> Properties => properties;

	public ApplyTransformationToken Child => child;

	public GroupByToken(IEnumerable<EndPathToken> properties, ApplyTransformationToken child)
	{
		ExceptionUtils.CheckArgumentNotNull(properties, "properties");
		this.properties = properties;
		this.child = child;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
