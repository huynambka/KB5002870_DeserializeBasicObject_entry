using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public class CollectionComplexNode : CollectionResourceNode
{
	private readonly SingleResourceNode source;

	private readonly IEdmProperty property;

	private readonly IEdmComplexTypeReference itemType;

	private readonly IEdmCollectionTypeReference collectionTypeReference;

	private readonly IEdmNavigationSource navigationSource;

	public SingleResourceNode Source => source;

	public IEdmProperty Property => property;

	public override IEdmTypeReference ItemType => (IEdmTypeReference)(object)itemType;

	public override IEdmCollectionTypeReference CollectionType => collectionTypeReference;

	public override IEdmStructuredTypeReference ItemStructuredType => (IEdmStructuredTypeReference)(object)itemType;

	public override IEdmNavigationSource NavigationSource => navigationSource;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.CollectionComplexNode;

	public CollectionComplexNode(SingleResourceNode source, IEdmProperty property)
		: this(ExceptionUtils.CheckArgumentNotNull(source, "source").NavigationSource, property)
	{
		this.source = source;
	}

	private CollectionComplexNode(IEdmNavigationSource navigationSource, IEdmProperty property)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull<IEdmProperty>(property, "property");
		if ((int)property.PropertyKind != 1)
		{
			throw new ArgumentException(Strings.Nodes_PropertyAccessShouldBeNonEntityProperty(((IEdmNamedElement)property).Name));
		}
		this.property = property;
		collectionTypeReference = EdmTypeSemantics.AsCollection(property.Type);
		itemType = EdmTypeSemantics.AsComplex(ExtensionMethods.ElementType(collectionTypeReference));
		this.navigationSource = navigationSource;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
