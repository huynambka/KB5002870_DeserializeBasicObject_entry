using System;
using System.Collections.Generic;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace Microsoft.OData;

internal static class EdmExtensionMethods
{
	public static IEdmNavigationSource FindNavigationTarget(this IEdmNavigationSource navigationSource, IEdmNavigationProperty navigationProperty, Func<IEdmPathExpression, bool> matchBindingPath)
	{
		if (navigationProperty.ContainsTarget)
		{
			return navigationSource.FindNavigationTarget(navigationProperty);
		}
		IEnumerable<IEdmNavigationPropertyBinding> enumerable = navigationSource.FindNavigationPropertyBindings(navigationProperty);
		if (enumerable != null)
		{
			foreach (IEdmNavigationPropertyBinding item in enumerable)
			{
				if (matchBindingPath(item.Path))
				{
					return item.Target;
				}
			}
		}
		return (IEdmNavigationSource)(object)new UnknownEntitySet(navigationSource, navigationProperty);
	}

	public static IEdmNavigationSource FindNavigationTarget(this IEdmNavigationSource navigationSource, IEdmNavigationProperty navigationProperty, Func<IEdmPathExpression, List<ODataPathSegment>, bool> matchBindingPath, List<ODataPathSegment> parsedSegments, out IEdmPathExpression bindingPath)
	{
		bindingPath = null;
		if (navigationProperty.ContainsTarget)
		{
			return navigationSource.FindNavigationTarget(navigationProperty);
		}
		IEnumerable<IEdmNavigationPropertyBinding> enumerable = navigationSource.FindNavigationPropertyBindings(navigationProperty);
		if (enumerable != null)
		{
			foreach (IEdmNavigationPropertyBinding item in enumerable)
			{
				if (matchBindingPath(item.Path, parsedSegments))
				{
					bindingPath = item.Path;
					return item.Target;
				}
			}
		}
		return (IEdmNavigationSource)(object)new UnknownEntitySet(navigationSource, navigationProperty);
	}

	public static bool HasKey(IEdmNavigationSource currentNavigationSource, IEdmStructuredType currentResourceType)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		if (currentResourceType is IEdmComplexType)
		{
			return false;
		}
		if (currentNavigationSource is IEdmEntitySet)
		{
			return true;
		}
		IEdmContainedEntitySet val = (IEdmContainedEntitySet)(object)((currentNavigationSource is IEdmContainedEntitySet) ? currentNavigationSource : null);
		if (val != null && (int)ExtensionMethods.TypeKind(((IEdmProperty)val.NavigationProperty).Type) == 4)
		{
			return true;
		}
		return false;
	}
}
