using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

public class HierarchicalLifetimeStrategy : BuilderStrategy
{
	public override void PreBuildUp(IBuilderContext context)
	{
		IPolicyList containingPolicyList;
		ILifetimePolicy lifetimePolicy = context.PersistentPolicies.Get<ILifetimePolicy>(context.BuildKey, out containingPolicyList);
		if (lifetimePolicy is HierarchicalLifetimeManager && !object.ReferenceEquals(containingPolicyList, context.PersistentPolicies))
		{
			HierarchicalLifetimeManager hierarchicalLifetimeManager = new HierarchicalLifetimeManager();
			hierarchicalLifetimeManager.InUse = true;
			HierarchicalLifetimeManager hierarchicalLifetimeManager2 = hierarchicalLifetimeManager;
			context.PersistentPolicies.Set((ILifetimePolicy)hierarchicalLifetimeManager2, (object)context.BuildKey);
			context.Lifetime.Add(hierarchicalLifetimeManager2);
		}
	}
}
