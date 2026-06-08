using System.Collections.Generic;

namespace Microsoft.OData.Edm;

internal class EdmUnknownEntitySet : EdmEntitySetBase, IEdmUnknownEntitySet, IEdmEntitySetBase, IEdmNavigationSource, IEdmNamedElement, IEdmElement
{
	private readonly IEdmNavigationProperty navigationProperty;

	private readonly IEdmNavigationSource parentNavigationSource;

	private IEdmPathExpression path;

	public override IEdmPathExpression Path => path ?? (path = ComputePath());

	public override IEdmType Type => navigationProperty.Type.Definition;

	public EdmUnknownEntitySet(IEdmNavigationSource parentNavigationSource, IEdmNavigationProperty navigationProperty)
		: base(navigationProperty.Name, navigationProperty.ToEntityType())
	{
		EdmUtil.CheckArgumentNull(parentNavigationSource, "parentNavigationSource");
		EdmUtil.CheckArgumentNull(navigationProperty, "navigationProperty");
		this.parentNavigationSource = parentNavigationSource;
		this.navigationProperty = navigationProperty;
	}

	public override IEdmNavigationSource FindNavigationTarget(IEdmNavigationProperty property)
	{
		return null;
	}

	private IEdmPathExpression ComputePath()
	{
		List<string> list = new List<string>(parentNavigationSource.Path.PathSegments);
		list.Add(navigationProperty.Name);
		return new EdmPathExpression(list.ToArray());
	}
}
