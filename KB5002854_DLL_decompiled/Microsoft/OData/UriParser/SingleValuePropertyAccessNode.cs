using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class SingleValuePropertyAccessNode : SingleValueNode
{
	private readonly SingleValueNode source;

	private readonly IEdmProperty property;

	public SingleValueNode Source => source;

	public IEdmProperty Property => property;

	public override IEdmTypeReference TypeReference => Property.Type;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.SingleValuePropertyAccess;

	public SingleValuePropertyAccessNode(SingleValueNode source, IEdmProperty property)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull(source, "source");
		ExceptionUtils.CheckArgumentNotNull<IEdmProperty>(property, "property");
		if ((int)property.PropertyKind != 1)
		{
			throw new ArgumentException(Strings.Nodes_PropertyAccessShouldBeNonEntityProperty(((IEdmNamedElement)property).Name));
		}
		if (EdmTypeSemantics.IsCollection(property.Type))
		{
			throw new ArgumentException(Strings.Nodes_PropertyAccessTypeShouldNotBeCollection(((IEdmNamedElement)property).Name));
		}
		this.source = source;
		this.property = property;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
