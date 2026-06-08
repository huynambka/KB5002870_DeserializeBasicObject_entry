using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public class InjectionFactory : InjectionMember
{
	private readonly Func<IUnityContainer, Type, string, object> factoryFunc;

	public InjectionFactory(Func<IUnityContainer, object> factoryFunc)
		: this((IUnityContainer c, Type t, string s) => factoryFunc(c))
	{
	}

	public InjectionFactory(Func<IUnityContainer, Type, string, object> factoryFunc)
	{
		Guard.ArgumentNotNull(factoryFunc, "factoryFunc");
		this.factoryFunc = factoryFunc;
	}

	public override void AddPolicies(Type serviceType, Type implementationType, string name, IPolicyList policies)
	{
		Guard.ArgumentNotNull(implementationType, "implementationType");
		Guard.ArgumentNotNull(policies, "policies");
		FactoryDelegateBuildPlanPolicy policy = new FactoryDelegateBuildPlanPolicy(factoryFunc);
		policies.Set((IBuildPlanPolicy)policy, (object)new NamedTypeBuildKey(implementationType, name));
	}
}
