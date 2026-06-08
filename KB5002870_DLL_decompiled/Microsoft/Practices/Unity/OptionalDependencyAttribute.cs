using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class OptionalDependencyAttribute : DependencyResolutionAttribute
{
	private readonly string name;

	public string Name => name;

	public OptionalDependencyAttribute()
		: this(null)
	{
	}

	public OptionalDependencyAttribute(string name)
	{
		this.name = name;
	}

	public override IDependencyResolverPolicy CreateResolver(Type typeToResolve)
	{
		return new OptionalDependencyResolverPolicy(typeToResolve, name);
	}
}
