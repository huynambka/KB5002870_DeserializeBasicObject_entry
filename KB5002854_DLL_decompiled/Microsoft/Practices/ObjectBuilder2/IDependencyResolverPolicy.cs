namespace Microsoft.Practices.ObjectBuilder2;

public interface IDependencyResolverPolicy : IBuilderPolicy
{
	object Resolve(IBuilderContext context);
}
