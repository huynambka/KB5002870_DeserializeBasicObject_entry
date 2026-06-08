using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal class UnknownEntitySet : IEdmUnknownEntitySet, IEdmEntitySetBase, IEdmNavigationSource, IEdmNamedElement, IEdmElement
{
	private readonly IEdmNavigationProperty navigationProperty;

	private readonly IEdmNavigationSource parentNavigationSource;

	private IEdmPathExpression path;

	public string Name => ((IEdmNamedElement)navigationProperty).Name;

	public IEnumerable<IEdmNavigationPropertyBinding> NavigationPropertyBindings => null;

	public IEdmPathExpression Path => path ?? (path = ComputePath());

	public IEdmType Type => ((IEdmProperty)navigationProperty).Type.Definition;

	public UnknownEntitySet(IEdmNavigationSource parentNavigationSource, IEdmNavigationProperty navigationProperty)
	{
		this.parentNavigationSource = parentNavigationSource;
		this.navigationProperty = navigationProperty;
	}

	public IEdmNavigationSource FindNavigationTarget(IEdmNavigationProperty navigationProperty)
	{
		return null;
	}

	public IEdmNavigationSource FindNavigationTarget(IEdmNavigationProperty navigationProperty, IEdmPathExpression bindingPath)
	{
		return null;
	}

	public IEnumerable<IEdmNavigationPropertyBinding> FindNavigationPropertyBindings(IEdmNavigationProperty navigationProperty)
	{
		return null;
	}

	private IEdmPathExpression ComputePath()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		List<string> list = new List<string>(parentNavigationSource.Path.PathSegments);
		list.Add(((IEdmNamedElement)navigationProperty).Name);
		return (IEdmPathExpression)new EdmPathExpression(list.ToArray());
	}
}
