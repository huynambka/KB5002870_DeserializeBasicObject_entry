using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2;

public abstract class MethodSelectorPolicyBase<TMarkerAttribute> : IMethodSelectorPolicy, IBuilderPolicy where TMarkerAttribute : Attribute
{
	public virtual IEnumerable<SelectedMethod> SelectMethods(IBuilderContext context, IPolicyList resolverPolicyDestination)
	{
		Type t = context.BuildKey.Type;
		try
		{
			MethodInfo[] methods = t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			foreach (MethodInfo method in methods)
			{
				if (method.IsDefined(typeof(TMarkerAttribute), inherit: false))
				{
					yield return CreateSelectedMethod(context, resolverPolicyDestination, method);
				}
			}
		}
		finally
		{
		}
	}

	private SelectedMethod CreateSelectedMethod(IBuilderContext context, IPolicyList resolverPolicyDestination, MethodInfo method)
	{
		SelectedMethod selectedMethod = new SelectedMethod(method);
		ParameterInfo[] parameters = method.GetParameters();
		foreach (ParameterInfo parameter in parameters)
		{
			string text = Guid.NewGuid().ToString();
			IDependencyResolverPolicy policy = CreateResolver(parameter);
			resolverPolicyDestination.Set(policy, text);
			DependencyResolverTrackerPolicy.TrackKey(context.PersistentPolicies, context.BuildKey, text);
			selectedMethod.AddParameterKey(text);
		}
		return selectedMethod;
	}

	protected abstract IDependencyResolverPolicy CreateResolver(ParameterInfo parameter);
}
