using System;

namespace Microsoft.OData.UriParser;

public abstract class SelectItemHandler
{
	public virtual void Handle(WildcardSelectItem item)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(PathSelectItem item)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(NamespaceQualifiedWildcardSelectItem item)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(ExpandedNavigationSelectItem item)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(ExpandedReferenceSelectItem item)
	{
		throw new NotImplementedException();
	}
}
