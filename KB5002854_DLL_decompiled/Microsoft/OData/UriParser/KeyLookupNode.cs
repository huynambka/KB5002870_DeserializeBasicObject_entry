using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class KeyLookupNode : SingleEntityNode
{
	private readonly CollectionResourceNode source;

	private readonly IEdmNavigationSource navigationSource;

	private readonly IEdmEntityTypeReference entityTypeReference;

	private readonly IEnumerable<KeyPropertyValue> keyPropertyValues;

	public CollectionResourceNode Source => source;

	public IEnumerable<KeyPropertyValue> KeyPropertyValues => keyPropertyValues;

	public override IEdmTypeReference TypeReference => (IEdmTypeReference)(object)entityTypeReference;

	public override IEdmEntityTypeReference EntityTypeReference => entityTypeReference;

	public override IEdmNavigationSource NavigationSource => navigationSource;

	public override IEdmStructuredTypeReference StructuredTypeReference => (IEdmStructuredTypeReference)(object)entityTypeReference;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.KeyLookup;

	public KeyLookupNode(CollectionResourceNode source, IEnumerable<KeyPropertyValue> keyPropertyValues)
	{
		ExceptionUtils.CheckArgumentNotNull(source, "source");
		this.source = source;
		navigationSource = source.NavigationSource;
		ref IEdmEntityTypeReference reference = ref entityTypeReference;
		IEdmStructuredTypeReference itemStructuredType = source.ItemStructuredType;
		reference = (IEdmEntityTypeReference)(object)((itemStructuredType is IEdmEntityTypeReference) ? itemStructuredType : null);
		this.keyPropertyValues = keyPropertyValues;
	}
}
