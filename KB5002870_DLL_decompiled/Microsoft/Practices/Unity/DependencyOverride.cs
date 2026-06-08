using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

public class DependencyOverride : ResolverOverride
{
	private readonly InjectionParameterValue dependencyValue;

	private readonly Type typeToConstruct;

	public DependencyOverride(Type typeToConstruct, object dependencyValue)
	{
		this.typeToConstruct = typeToConstruct;
		this.dependencyValue = InjectionParameterValue.ToParameter(dependencyValue);
	}

	public override IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType)
	{
		IDependencyResolverPolicy result = null;
		if (dependencyType == typeToConstruct)
		{
			result = dependencyValue.GetResolverPolicy(dependencyType);
		}
		return result;
	}
}
public class DependencyOverride<T> : DependencyOverride
{
	public DependencyOverride(object dependencyValue)
		: base(typeof(T), dependencyValue)
	{
	}
}
