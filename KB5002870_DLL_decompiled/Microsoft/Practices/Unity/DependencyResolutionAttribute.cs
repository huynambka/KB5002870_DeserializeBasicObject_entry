using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

public abstract class DependencyResolutionAttribute : Attribute
{
	public abstract IDependencyResolverPolicy CreateResolver(Type typeToResolve);
}
