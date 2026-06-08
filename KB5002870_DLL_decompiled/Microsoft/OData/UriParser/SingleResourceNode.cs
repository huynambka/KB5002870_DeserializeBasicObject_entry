using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public abstract class SingleResourceNode : SingleValueNode
{
	public abstract IEdmNavigationSource NavigationSource { get; }

	public abstract IEdmStructuredTypeReference StructuredTypeReference { get; }
}
