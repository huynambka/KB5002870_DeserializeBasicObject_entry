using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public class SingleComplexNode : SingleResourceNode
{
	private readonly SingleResourceNode source;

	private readonly IEdmProperty property;

	private readonly IEdmComplexTypeReference typeReference;

	private readonly IEdmNavigationSource navigationSource;

	public SingleResourceNode Source => source;

	public IEdmProperty Property => property;

	public override IEdmTypeReference TypeReference => (IEdmTypeReference)(object)typeReference;

	public override IEdmNavigationSource NavigationSource => navigationSource;

	public override IEdmStructuredTypeReference StructuredTypeReference => (IEdmStructuredTypeReference)(object)typeReference;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.SingleComplexNode;

	public SingleComplexNode(SingleResourceNode source, IEdmProperty property)
		: this(ExceptionUtils.CheckArgumentNotNull(source, "source").NavigationSource, property)
	{
		this.source = source;
	}

	private SingleComplexNode(IEdmNavigationSource navigationSource, IEdmProperty property)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull<IEdmProperty>(property, "property");
		if ((int)property.PropertyKind != 1)
		{
			throw new ArgumentException(Strings.Nodes_PropertyAccessShouldBeNonEntityProperty(((IEdmNamedElement)property).Name));
		}
		this.property = property;
		this.navigationSource = navigationSource;
		typeReference = EdmTypeSemantics.AsComplex(property.Type);
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
