using System;

namespace Microsoft.OData.UriParser;

public abstract class QueryNode
{
	public abstract QueryNodeKind Kind { get; }

	internal virtual InternalQueryNodeKind InternalKind
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		throw new NotImplementedException();
	}
}
