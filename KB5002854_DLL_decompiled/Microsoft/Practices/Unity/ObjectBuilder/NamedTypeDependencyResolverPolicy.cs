using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.ObjectBuilder;

public class NamedTypeDependencyResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
{
	private Type type;

	private string name;

	public Type Type => type;

	public string Name => name;

	public NamedTypeDependencyResolverPolicy(Type type, string name)
	{
		this.type = type;
		this.name = name;
	}

	public object Resolve(IBuilderContext context)
	{
		Guard.ArgumentNotNull(context, "context");
		return context.NewBuildUp(new NamedTypeBuildKey(type, name));
	}
}
