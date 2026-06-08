using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class ResourceRangeVariable : RangeVariable
{
	private readonly string name;

	private readonly CollectionResourceNode collectionResourceNode;

	private readonly IEdmNavigationSource navigationSource;

	private readonly IEdmStructuredTypeReference structuredTypeReference;

	public override string Name => name;

	public CollectionResourceNode CollectionResourceNode => collectionResourceNode;

	public IEdmNavigationSource NavigationSource => navigationSource;

	public override IEdmTypeReference TypeReference => (IEdmTypeReference)(object)structuredTypeReference;

	public IEdmStructuredTypeReference StructuredTypeReference => structuredTypeReference;

	public override int Kind => 0;

	public ResourceRangeVariable(string name, IEdmStructuredTypeReference structuredType, CollectionResourceNode collectionResourceNode)
	{
		ExceptionUtils.CheckArgumentNotNull(name, "name");
		ExceptionUtils.CheckArgumentNotNull<IEdmStructuredTypeReference>(structuredType, "structuredType");
		this.name = name;
		structuredTypeReference = structuredType;
		this.collectionResourceNode = collectionResourceNode;
		navigationSource = collectionResourceNode?.NavigationSource;
	}

	public ResourceRangeVariable(string name, IEdmStructuredTypeReference structuredType, IEdmNavigationSource navigationSource)
	{
		ExceptionUtils.CheckArgumentNotNull(name, "name");
		ExceptionUtils.CheckArgumentNotNull<IEdmStructuredTypeReference>(structuredType, "structuredType");
		this.name = name;
		structuredTypeReference = structuredType;
		collectionResourceNode = null;
		this.navigationSource = navigationSource;
	}
}
