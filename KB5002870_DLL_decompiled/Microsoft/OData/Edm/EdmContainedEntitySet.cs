using System.Collections.Generic;

namespace Microsoft.OData.Edm;

internal class EdmContainedEntitySet : EdmEntitySetBase, IEdmContainedEntitySet, IEdmEntitySetBase, IEdmNavigationSource, IEdmNamedElement, IEdmElement
{
	private readonly IEdmNavigationSource parentNavigationSource;

	private readonly IEdmNavigationProperty navigationProperty;

	private IEdmPathExpression path;

	public override IEdmPathExpression Path => path ?? (path = ComputePath());

	public IEdmNavigationSource ParentNavigationSource => parentNavigationSource;

	public IEdmNavigationProperty NavigationProperty => navigationProperty;

	public EdmContainedEntitySet(IEdmNavigationSource parentNavigationSource, IEdmNavigationProperty navigationProperty)
		: base(navigationProperty.Name, navigationProperty.ToEntityType())
	{
		EdmUtil.CheckArgumentNull(parentNavigationSource, "parentNavigationSource");
		EdmUtil.CheckArgumentNull(navigationProperty, "navigationProperty");
		this.parentNavigationSource = parentNavigationSource;
		this.navigationProperty = navigationProperty;
	}

	public override IEnumerable<IEdmNavigationPropertyBinding> FindNavigationPropertyBindings(IEdmNavigationProperty navigationProperty)
	{
		return parentNavigationSource.FindNavigationPropertyBindings(navigationProperty);
	}

	public override IEdmNavigationSource FindNavigationTarget(IEdmNavigationProperty navigationProperty)
	{
		IEdmPathExpression bindingPath = ((!Type.AsElementType().IsOrInheritsFrom(navigationProperty.DeclaringType)) ? new EdmPathExpression(base.Name, navigationProperty.DeclaringType.FullTypeName(), navigationProperty.Name) : new EdmPathExpression(base.Name, navigationProperty.Name));
		return FindNavigationTarget(navigationProperty, bindingPath);
	}

	public override IEdmNavigationSource FindNavigationTarget(IEdmNavigationProperty property, IEdmPathExpression bindingPath)
	{
		IEdmNavigationSource edmNavigationSource = base.FindNavigationTarget(property, bindingPath);
		if (edmNavigationSource is IEdmUnknownEntitySet)
		{
			return parentNavigationSource.FindNavigationTarget(property, bindingPath);
		}
		return edmNavigationSource;
	}

	private IEdmPathExpression ComputePath()
	{
		List<string> list = new List<string>(parentNavigationSource.Path.PathSegments);
		list.Add(navigationProperty.Name);
		return new EdmPathExpression(list.ToArray());
	}
}
