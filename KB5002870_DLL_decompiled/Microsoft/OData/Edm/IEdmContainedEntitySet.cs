namespace Microsoft.OData.Edm;

public interface IEdmContainedEntitySet : IEdmEntitySetBase, IEdmNavigationSource, IEdmNamedElement, IEdmElement
{
	IEdmNavigationSource ParentNavigationSource { get; }

	IEdmNavigationProperty NavigationProperty { get; }
}
