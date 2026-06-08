namespace Microsoft.OData.UriParser;

internal sealed class PathReverser : PathSegmentTokenVisitor<PathSegmentToken>
{
	private readonly PathSegmentToken childToken;

	public PathReverser()
	{
		childToken = null;
	}

	private PathReverser(PathSegmentToken childToken)
	{
		this.childToken = childToken;
	}

	public override PathSegmentToken Visit(NonSystemToken tokenIn)
	{
		ExceptionUtils.CheckArgumentNotNull(tokenIn, "tokenIn");
		if (tokenIn.NextToken != null)
		{
			NonSystemToken nextChildToken = new NonSystemToken(tokenIn.Identifier, tokenIn.NamedValues, childToken);
			return BuildNextStep(tokenIn.NextToken, nextChildToken);
		}
		return new NonSystemToken(tokenIn.Identifier, tokenIn.NamedValues, childToken);
	}

	public override PathSegmentToken Visit(SystemToken tokenIn)
	{
		ExceptionUtils.CheckArgumentNotNull(tokenIn, "tokenIn");
		if (tokenIn.NextToken != null)
		{
			SystemToken nextChildToken = new SystemToken(tokenIn.Identifier, childToken);
			return BuildNextStep(tokenIn.NextToken, nextChildToken);
		}
		return new SystemToken(tokenIn.Identifier, childToken);
	}

	private static PathSegmentToken BuildNextStep(PathSegmentToken nextLevelToken, PathSegmentToken nextChildToken)
	{
		PathReverser visitor = new PathReverser(nextChildToken);
		return nextLevelToken.Accept(visitor);
	}
}
