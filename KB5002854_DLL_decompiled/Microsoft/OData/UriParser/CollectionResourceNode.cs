using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public abstract class CollectionResourceNode : CollectionNode
{
	public abstract IEdmStructuredTypeReference ItemStructuredType { get; }

	public abstract IEdmNavigationSource NavigationSource { get; }
}
