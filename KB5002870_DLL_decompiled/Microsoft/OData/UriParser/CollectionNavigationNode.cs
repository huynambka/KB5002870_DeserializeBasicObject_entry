using System;
using System.Collections.Generic;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

public sealed class CollectionNavigationNode : CollectionResourceNode
{
	private readonly IEdmNavigationProperty navigationProperty;

	private readonly IEdmEntityTypeReference edmEntityTypeReference;

	private readonly IEdmCollectionTypeReference collectionTypeReference;

	private readonly SingleResourceNode source;

	private readonly IEdmNavigationSource navigationSource;

	private readonly List<ODataPathSegment> parsedSegments;

	private readonly IEdmPathExpression bindingPath;

	public SingleResourceNode Source => source;

	public EdmMultiplicity TargetMultiplicity => ExtensionMethods.TargetMultiplicity(navigationProperty);

	public IEdmNavigationProperty NavigationProperty => navigationProperty;

	public override IEdmTypeReference ItemType => (IEdmTypeReference)(object)edmEntityTypeReference;

	public override IEdmCollectionTypeReference CollectionType => collectionTypeReference;

	public IEdmEntityTypeReference EntityItemType => edmEntityTypeReference;

	public override IEdmStructuredTypeReference ItemStructuredType => (IEdmStructuredTypeReference)(object)edmEntityTypeReference;

	public override IEdmNavigationSource NavigationSource => navigationSource;

	public IEdmPathExpression BindingPath => bindingPath;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.CollectionNavigationNode;

	public CollectionNavigationNode(SingleResourceNode source, IEdmNavigationProperty navigationProperty, IEdmPathExpression bindingPath)
		: this(ExceptionUtils.CheckArgumentNotNull(source, "source").NavigationSource, navigationProperty, bindingPath)
	{
		this.source = source;
	}

	internal CollectionNavigationNode(IEdmNavigationSource navigationSource, IEdmNavigationProperty navigationProperty, IEdmPathExpression bindingPath)
		: this(navigationProperty)
	{
		this.bindingPath = bindingPath;
		this.navigationSource = ((navigationSource != null) ? navigationSource.FindNavigationTarget(navigationProperty, bindingPath) : null);
	}

	internal CollectionNavigationNode(SingleResourceNode source, IEdmNavigationProperty navigationProperty, List<ODataPathSegment> parsedSegments)
		: this(ExceptionUtils.CheckArgumentNotNull(source, "source").NavigationSource, navigationProperty, parsedSegments)
	{
		this.source = source;
	}

	private CollectionNavigationNode(IEdmNavigationSource navigationSource, IEdmNavigationProperty navigationProperty, List<ODataPathSegment> parsedSegments)
		: this(navigationProperty)
	{
		this.parsedSegments = parsedSegments;
		this.navigationSource = navigationSource?.FindNavigationTarget(navigationProperty, BindingPathHelper.MatchBindingPath, this.parsedSegments, out bindingPath);
	}

	private CollectionNavigationNode(IEdmNavigationProperty navigationProperty)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull<IEdmNavigationProperty>(navigationProperty, "navigationProperty");
		if ((int)ExtensionMethods.TargetMultiplicity(navigationProperty) != 3)
		{
			throw new ArgumentException(Strings.Nodes_CollectionNavigationNode_MustHaveManyMultiplicity);
		}
		this.navigationProperty = navigationProperty;
		collectionTypeReference = EdmTypeSemantics.AsCollection(((IEdmProperty)navigationProperty).Type);
		edmEntityTypeReference = ExtensionMethods.ElementType(collectionTypeReference).AsEntityOrNull();
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
