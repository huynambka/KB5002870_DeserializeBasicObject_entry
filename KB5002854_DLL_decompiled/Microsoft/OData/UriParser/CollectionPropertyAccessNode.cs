using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class CollectionPropertyAccessNode : CollectionNode
{
	private readonly SingleValueNode source;

	private readonly IEdmProperty property;

	private readonly IEdmTypeReference itemType;

	private readonly IEdmCollectionTypeReference collectionTypeReference;

	public SingleValueNode Source => source;

	public IEdmProperty Property => property;

	public override IEdmTypeReference ItemType => itemType;

	public override IEdmCollectionTypeReference CollectionType => collectionTypeReference;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.CollectionPropertyAccess;

	public CollectionPropertyAccessNode(SingleValueNode source, IEdmProperty property)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull(source, "source");
		ExceptionUtils.CheckArgumentNotNull<IEdmProperty>(property, "property");
		if ((int)property.PropertyKind != 1)
		{
			throw new ArgumentException(Strings.Nodes_PropertyAccessShouldBeNonEntityProperty(((IEdmNamedElement)property).Name));
		}
		if (!EdmTypeSemantics.IsCollection(property.Type))
		{
			throw new ArgumentException(Strings.Nodes_PropertyAccessTypeMustBeCollection(((IEdmNamedElement)property).Name));
		}
		this.source = source;
		this.property = property;
		collectionTypeReference = EdmTypeSemantics.AsCollection(property.Type);
		itemType = ExtensionMethods.ElementType(collectionTypeReference);
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
