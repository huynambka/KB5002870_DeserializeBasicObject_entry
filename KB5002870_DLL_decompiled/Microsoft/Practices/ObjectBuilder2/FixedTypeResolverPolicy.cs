using System;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2;

public class FixedTypeResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
{
	private readonly NamedTypeBuildKey keyToBuild;

	public FixedTypeResolverPolicy(Type typeToBuild)
	{
		keyToBuild = new NamedTypeBuildKey(typeToBuild);
	}

	public object Resolve(IBuilderContext context)
	{
		Guard.ArgumentNotNull(context, "context");
		return context.NewBuildUp(keyToBuild);
	}
}
