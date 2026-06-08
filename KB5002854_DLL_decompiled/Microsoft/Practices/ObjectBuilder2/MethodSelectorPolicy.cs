using System;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2;

public class MethodSelectorPolicy<TMarkerAttribute> : MethodSelectorPolicyBase<TMarkerAttribute> where TMarkerAttribute : Attribute
{
	protected override IDependencyResolverPolicy CreateResolver(ParameterInfo parameter)
	{
		return new FixedTypeResolverPolicy(parameter.ParameterType);
	}
}
