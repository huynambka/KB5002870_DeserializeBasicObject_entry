using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public abstract class SingleEntityNode : SingleResourceNode
{
	public abstract IEdmEntityTypeReference EntityTypeReference { get; }
}
