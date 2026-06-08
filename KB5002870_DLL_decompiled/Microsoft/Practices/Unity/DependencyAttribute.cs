using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;

namespace Microsoft.Practices.Unity;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
public sealed class DependencyAttribute : DependencyResolutionAttribute
{
	private readonly string name;

	public string Name => name;

	public DependencyAttribute()
		: this(null)
	{
	}

	public DependencyAttribute(string name)
	{
		this.name = name;
	}

	public override IDependencyResolverPolicy CreateResolver(Type typeToResolve)
	{
		return new NamedTypeDependencyResolverPolicy(typeToResolve, name);
	}
}
