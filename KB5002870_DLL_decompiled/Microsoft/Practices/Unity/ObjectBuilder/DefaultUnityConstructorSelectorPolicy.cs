using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity.ObjectBuilder;

public class DefaultUnityConstructorSelectorPolicy : ConstructorSelectorPolicyBase<InjectionConstructorAttribute>
{
	protected override IDependencyResolverPolicy CreateResolver(ParameterInfo parameter)
	{
		List<DependencyResolutionAttribute> list = parameter.GetCustomAttributes(inherit: false).OfType<DependencyResolutionAttribute>().ToList();
		if (list.Count > 0)
		{
			return list[0].CreateResolver(parameter.ParameterType);
		}
		return new NamedTypeDependencyResolverPolicy(parameter.ParameterType, null);
	}
}
