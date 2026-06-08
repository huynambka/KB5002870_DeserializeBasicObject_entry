namespace Microsoft.Practices.ObjectBuilder2;

public interface IDependencyResolverTrackerPolicy : IBuilderPolicy
{
	void AddResolverKey(object key);

	void RemoveResolvers(IPolicyList policies);
}
