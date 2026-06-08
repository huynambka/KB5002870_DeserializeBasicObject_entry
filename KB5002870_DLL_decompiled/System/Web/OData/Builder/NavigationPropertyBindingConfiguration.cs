using System.Collections.Generic;
using System.Reflection;

namespace System.Web.OData.Builder;

public class NavigationPropertyBindingConfiguration
{
	public NavigationPropertyConfiguration NavigationProperty { get; private set; }

	public NavigationSourceConfiguration TargetNavigationSource { get; private set; }

	public IList<MemberInfo> Path { get; private set; }

	public string BindingPath => Path.ConvertBindingPath();

	public NavigationPropertyBindingConfiguration(NavigationPropertyConfiguration navigationProperty, NavigationSourceConfiguration navigationSource)
		: this(navigationProperty, navigationSource, new MemberInfo[1] { navigationProperty.PropertyInfo })
	{
	}

	public NavigationPropertyBindingConfiguration(NavigationPropertyConfiguration navigationProperty, NavigationSourceConfiguration navigationSource, IList<MemberInfo> path)
	{
		if (navigationProperty == null)
		{
			throw new ArgumentNullException("navigationProperty");
		}
		if (navigationSource == null)
		{
			throw new ArgumentNullException("navigationSource");
		}
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		NavigationProperty = navigationProperty;
		TargetNavigationSource = navigationSource;
		Path = path;
	}
}
