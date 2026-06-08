using System;
using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class SingleNavigationNode : SingleEntityNode
{
	private readonly IEdmNavigationSource navigationSource;

	private readonly SingleResourceNode source;

	private readonly IEdmNavigationProperty navigationProperty;

	private readonly IEdmEntityTypeReference entityTypeReference;

	private readonly List<ODataPathSegment> parsedSegments;

	private readonly IEdmPathExpression bindingPath;

	public SingleResourceNode Source => source;

	public IEdmNavigationProperty NavigationProperty => navigationProperty;

	public EdmMultiplicity TargetMultiplicity => ExtensionMethods.TargetMultiplicity(NavigationProperty);

	public override IEdmTypeReference TypeReference => (IEdmTypeReference)(object)entityTypeReference;

	public override IEdmEntityTypeReference EntityTypeReference => entityTypeReference;

	public override IEdmNavigationSource NavigationSource => navigationSource;

	public override IEdmStructuredTypeReference StructuredTypeReference => (IEdmStructuredTypeReference)(object)entityTypeReference;

	public IEdmPathExpression BindingPath => bindingPath;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.SingleNavigationNode;

	public SingleNavigationNode(SingleResourceNode source, IEdmNavigationProperty navigationProperty, IEdmPathExpression bindingPath)
		: this(ExceptionUtils.CheckArgumentNotNull(source, "source").NavigationSource, navigationProperty, bindingPath)
	{
		this.source = source;
	}

	internal SingleNavigationNode(IEdmNavigationSource navigationSource, IEdmNavigationProperty navigationProperty, IEdmPathExpression bindingPath)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull<IEdmNavigationProperty>(navigationProperty, "navigationProperty");
		EdmMultiplicity val = ExtensionMethods.TargetMultiplicity(navigationProperty);
		if ((int)val != 2 && (int)val != 1)
		{
			throw new ArgumentException(Strings.Nodes_CollectionNavigationNode_MustHaveSingleMultiplicity);
		}
		this.navigationProperty = navigationProperty;
		entityTypeReference = (IEdmEntityTypeReference)((IEdmProperty)NavigationProperty).Type;
		this.bindingPath = bindingPath;
		this.navigationSource = ((navigationSource != null) ? navigationSource.FindNavigationTarget(navigationProperty, bindingPath) : null);
	}

	internal SingleNavigationNode(SingleResourceNode source, IEdmNavigationProperty navigationProperty, List<ODataPathSegment> segments)
		: this(ExceptionUtils.CheckArgumentNotNull(source, "source").NavigationSource, navigationProperty, segments)
	{
		this.source = source;
	}

	private SingleNavigationNode(IEdmNavigationSource navigationSource, IEdmNavigationProperty navigationProperty, List<ODataPathSegment> segments)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull<IEdmNavigationProperty>(navigationProperty, "navigationProperty");
		EdmMultiplicity val = ExtensionMethods.TargetMultiplicity(navigationProperty);
		if ((int)val != 2 && (int)val != 1)
		{
			throw new ArgumentException(Strings.Nodes_CollectionNavigationNode_MustHaveSingleMultiplicity);
		}
		this.navigationProperty = navigationProperty;
		entityTypeReference = (IEdmEntityTypeReference)((IEdmProperty)NavigationProperty).Type;
		parsedSegments = segments;
		this.navigationSource = navigationSource?.FindNavigationTarget(navigationProperty, BindingPathHelper.MatchBindingPath, parsedSegments, out bindingPath);
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
