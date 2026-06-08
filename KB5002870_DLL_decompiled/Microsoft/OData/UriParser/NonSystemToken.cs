using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

internal sealed class NonSystemToken : PathSegmentToken
{
	private readonly IEnumerable<NamedValue> namedValues;

	private readonly string identifier;

	public IEnumerable<NamedValue> NamedValues => namedValues;

	public override string Identifier => identifier;

	public NonSystemToken(string identifier, IEnumerable<NamedValue> namedValues, PathSegmentToken nextToken)
		: base(nextToken)
	{
		ExceptionUtils.CheckArgumentNotNull(identifier, "identifier");
		this.identifier = identifier;
		this.namedValues = namedValues;
	}

	public override bool IsNamespaceOrContainerQualified()
	{
		return identifier.Contains(".");
	}

	public override T Accept<T>(IPathSegmentTokenVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}

	public override void Accept(IPathSegmentTokenVisitor visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		visitor.Visit(this);
	}
}
