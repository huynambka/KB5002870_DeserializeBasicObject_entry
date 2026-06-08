using System;

namespace Microsoft.OData.UriParser;

public abstract class SelectItemTranslator<T>
{
	public virtual T Translate(WildcardSelectItem item)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(PathSelectItem item)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(NamespaceQualifiedWildcardSelectItem item)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(ExpandedNavigationSelectItem item)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(ExpandedReferenceSelectItem item)
	{
		throw new NotImplementedException();
	}
}
