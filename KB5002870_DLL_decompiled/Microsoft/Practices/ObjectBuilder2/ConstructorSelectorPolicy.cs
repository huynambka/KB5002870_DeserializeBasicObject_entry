using System;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2;

public class ConstructorSelectorPolicy<TInjectionConstructorMarkerAttribute> : ConstructorSelectorPolicyBase<TInjectionConstructorMarkerAttribute> where TInjectionConstructorMarkerAttribute : Attribute
{
	protected override IDependencyResolverPolicy CreateResolver(ParameterInfo parameter)
	{
		return new FixedTypeResolverPolicy(parameter.ParameterType);
	}
}
