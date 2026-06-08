using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Edm;

public abstract class EdmNavigationSource : EdmNamedElement, IEdmNavigationSource, IEdmNamedElement, IEdmElement
{
	private readonly Dictionary<IEdmNavigationProperty, Dictionary<string, IEdmNavigationPropertyBinding>> navigationPropertyMappings = new Dictionary<IEdmNavigationProperty, Dictionary<string, IEdmNavigationPropertyBinding>>();

	private readonly Dictionary<IEdmNavigationProperty, IEdmContainedEntitySet> containedNavigationPropertyCache = new Dictionary<IEdmNavigationProperty, IEdmContainedEntitySet>();

	private readonly Dictionary<IEdmNavigationProperty, IEdmUnknownEntitySet> unknownNavigationPropertyCache = new Dictionary<IEdmNavigationProperty, IEdmUnknownEntitySet>();

	private readonly Cache<EdmNavigationSource, IEnumerable<IEdmNavigationPropertyBinding>> navigationTargetsCache = new Cache<EdmNavigationSource, IEnumerable<IEdmNavigationPropertyBinding>>();

	private static readonly Func<EdmNavigationSource, IEnumerable<IEdmNavigationPropertyBinding>> ComputeNavigationTargetsFunc = (EdmNavigationSource me) => me.ComputeNavigationTargets();

	public IEnumerable<IEdmNavigationPropertyBinding> NavigationPropertyBindings => navigationTargetsCache.GetValue(this, ComputeNavigationTargetsFunc, null);

	public abstract IEdmType Type { get; }

	public abstract IEdmPathExpression Path { get; }

	protected EdmNavigationSource(string name)
		: base(name)
	{
	}

	public void AddNavigationTarget(IEdmNavigationProperty navigationProperty, IEdmNavigationSource target)
	{
		EdmUtil.CheckArgumentNull(navigationProperty, "navigationProperty");
		EdmUtil.CheckArgumentNull(target, "navigation target");
		string text = navigationProperty.Name;
		if (!Type.AsElementType().IsOrInheritsFrom(navigationProperty.DeclaringType))
		{
			text = navigationProperty.DeclaringType.FullTypeName() + '/' + text;
		}
		if (!navigationPropertyMappings.ContainsKey(navigationProperty))
		{
			navigationPropertyMappings[navigationProperty] = new Dictionary<string, IEdmNavigationPropertyBinding>();
		}
		navigationPropertyMappings[navigationProperty][text] = new EdmNavigationPropertyBinding(navigationProperty, target, new EdmPathExpression(text));
		navigationTargetsCache.Clear(null);
	}

	public void AddNavigationTarget(IEdmNavigationProperty navigationProperty, IEdmNavigationSource target, IEdmPathExpression bindingPath)
	{
		EdmUtil.CheckArgumentNull(navigationProperty, "navigationProperty");
		EdmUtil.CheckArgumentNull(target, "navigation target");
		EdmUtil.CheckArgumentNull(bindingPath, "binding path");
		if (navigationProperty.Name != bindingPath.PathSegments.Last())
		{
			throw new ArgumentException(Strings.NavigationPropertyBinding_PathIsNotValid);
		}
		if (!navigationPropertyMappings.ContainsKey(navigationProperty))
		{
			navigationPropertyMappings[navigationProperty] = new Dictionary<string, IEdmNavigationPropertyBinding>();
		}
		navigationPropertyMappings[navigationProperty][bindingPath.Path] = new EdmNavigationPropertyBinding(navigationProperty, target, bindingPath);
		navigationTargetsCache.Clear(null);
	}

	public virtual IEnumerable<IEdmNavigationPropertyBinding> FindNavigationPropertyBindings(IEdmNavigationProperty navigationProperty)
	{
		EdmUtil.CheckArgumentNull(navigationProperty, "navigationProperty");
		if (navigationPropertyMappings.TryGetValue(navigationProperty, out var value))
		{
			return value.Select((KeyValuePair<string, IEdmNavigationPropertyBinding> item) => item.Value);
		}
		return null;
	}

	public virtual IEdmNavigationSource FindNavigationTarget(IEdmNavigationProperty navigationProperty)
	{
		EdmUtil.CheckArgumentNull(navigationProperty, "property");
		IEdmPathExpression bindingPath = ((!Type.AsElementType().IsOrInheritsFrom(navigationProperty.DeclaringType)) ? new EdmPathExpression(navigationProperty.DeclaringType.FullTypeName(), navigationProperty.Name) : new EdmPathExpression(navigationProperty.Name));
		return FindNavigationTarget(navigationProperty, bindingPath);
	}

	public virtual IEdmNavigationSource FindNavigationTarget(IEdmNavigationProperty navigationProperty, IEdmPathExpression bindingPath)
	{
		EdmUtil.CheckArgumentNull(navigationProperty, "navigationProperty");
		if (!navigationProperty.ContainsTarget && bindingPath != null)
		{
			if (navigationPropertyMappings.TryGetValue(navigationProperty, out var value) && value.TryGetValue(bindingPath.Path, out var value2))
			{
				return value2.Target;
			}
		}
		else if (navigationProperty.ContainsTarget)
		{
			return EdmUtil.DictionaryGetOrUpdate(containedNavigationPropertyCache, navigationProperty, (IEdmNavigationProperty navProperty) => new EdmContainedEntitySet(this, navProperty));
		}
		return EdmUtil.DictionaryGetOrUpdate(unknownNavigationPropertyCache, navigationProperty, (IEdmNavigationProperty navProperty) => new EdmUnknownEntitySet(this, navProperty));
	}

	private IEnumerable<IEdmNavigationPropertyBinding> ComputeNavigationTargets()
	{
		List<IEdmNavigationPropertyBinding> list = new List<IEdmNavigationPropertyBinding>();
		foreach (KeyValuePair<IEdmNavigationProperty, Dictionary<string, IEdmNavigationPropertyBinding>> navigationPropertyMapping in navigationPropertyMappings)
		{
			foreach (KeyValuePair<string, IEdmNavigationPropertyBinding> item in navigationPropertyMapping.Value)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}
}
