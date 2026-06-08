namespace Microsoft.OData.UriParser;

internal abstract class PathSegmentToken
{
	private PathSegmentToken nextToken;

	public PathSegmentToken NextToken => nextToken;

	public abstract string Identifier { get; }

	public bool IsStructuralProperty { get; set; }

	protected PathSegmentToken(PathSegmentToken nextToken)
	{
		this.nextToken = nextToken;
	}

	public abstract bool IsNamespaceOrContainerQualified();

	public abstract T Accept<T>(IPathSegmentTokenVisitor<T> visitor);

	public abstract void Accept(IPathSegmentTokenVisitor visitor);

	internal void SetNextToken(PathSegmentToken nextTokenIn)
	{
		nextToken = nextTokenIn;
	}
}
