using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

public abstract class InjectionMember
{
	public void AddPolicies(Type typeToCreate, IPolicyList policies)
	{
		AddPolicies(null, typeToCreate, null, policies);
	}

	public abstract void AddPolicies(Type serviceType, Type implementationType, string name, IPolicyList policies);
}
