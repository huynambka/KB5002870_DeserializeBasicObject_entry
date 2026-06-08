namespace Microsoft.OData.UriParser;

internal sealed class SystemToken : PathSegmentToken
{
	private readonly string identifier;

	public override string Identifier => identifier;

	public SystemToken(string identifier, PathSegmentToken nextToken)
		: base(nextToken)
	{
		ExceptionUtils.CheckArgumentNotNull(identifier, "identifier");
		this.identifier = identifier;
	}

	public override bool IsNamespaceOrContainerQualified()
	{
		return false;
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
