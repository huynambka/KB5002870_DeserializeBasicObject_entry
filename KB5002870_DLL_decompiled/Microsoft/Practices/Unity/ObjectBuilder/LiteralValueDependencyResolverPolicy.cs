using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity.ObjectBuilder;

public class LiteralValueDependencyResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
{
	private object dependencyValue;

	public LiteralValueDependencyResolverPolicy(object dependencyValue)
	{
		this.dependencyValue = dependencyValue;
	}

	public object Resolve(IBuilderContext context)
	{
		return dependencyValue;
	}
}
