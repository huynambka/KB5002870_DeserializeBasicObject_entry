using System;

namespace Microsoft.OData.UriParser;

internal abstract class PathSegmentTokenVisitor<T> : IPathSegmentTokenVisitor<T>
{
	public virtual T Visit(SystemToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(NonSystemToken tokenIn)
	{
		throw new NotImplementedException();
	}
}
internal abstract class PathSegmentTokenVisitor : IPathSegmentTokenVisitor
{
	public virtual void Visit(SystemToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual void Visit(NonSystemToken tokenIn)
	{
		throw new NotImplementedException();
	}
}
