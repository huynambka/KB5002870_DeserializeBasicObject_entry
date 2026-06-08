using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity.ObjectBuilder;

public class DefaultUnityPropertySelectorPolicy : PropertySelectorBase<DependencyResolutionAttribute>
{
	protected override IDependencyResolverPolicy CreateResolver(PropertyInfo property)
	{
		List<DependencyResolutionAttribute> list = property.GetCustomAttributes(typeof(DependencyResolutionAttribute), inherit: false).OfType<DependencyResolutionAttribute>().ToList();
		return list[0].CreateResolver(property.PropertyType);
	}
}
