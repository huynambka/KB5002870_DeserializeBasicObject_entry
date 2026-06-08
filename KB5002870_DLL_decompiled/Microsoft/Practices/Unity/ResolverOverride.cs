using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

public abstract class ResolverOverride
{
	public abstract IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType);

	public ResolverOverride OnType<T>()
	{
		return new TypeBasedOverride<T>(this);
	}

	public ResolverOverride OnType(Type typeToOverride)
	{
		return new TypeBasedOverride(typeToOverride, this);
	}
}
