using System;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2;

public class PropertySelectorPolicy<TResolutionAttribute> : PropertySelectorBase<TResolutionAttribute> where TResolutionAttribute : Attribute
{
	protected override IDependencyResolverPolicy CreateResolver(PropertyInfo property)
	{
		return new FixedTypeResolverPolicy(property.PropertyType);
	}
}
