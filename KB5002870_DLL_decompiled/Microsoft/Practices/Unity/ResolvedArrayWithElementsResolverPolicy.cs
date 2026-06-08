using System;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public class ResolvedArrayWithElementsResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
{
	private delegate object Resolver(IBuilderContext context, IDependencyResolverPolicy[] elementPolicies);

	private readonly Resolver resolver;

	private readonly IDependencyResolverPolicy[] elementPolicies;

	public ResolvedArrayWithElementsResolverPolicy(Type elementType, params IDependencyResolverPolicy[] elementPolicies)
	{
		Guard.ArgumentNotNull(elementType, "elementType");
		MethodInfo method = typeof(ResolvedArrayWithElementsResolverPolicy).GetMethod("DoResolve", BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.NonPublic).MakeGenericMethod(elementType);
		resolver = (Resolver)Delegate.CreateDelegate(typeof(Resolver), method);
		this.elementPolicies = elementPolicies;
	}

	public object Resolve(IBuilderContext context)
	{
		Guard.ArgumentNotNull(context, "context");
		return resolver(context, elementPolicies);
	}

	private static object DoResolve<T>(IBuilderContext context, IDependencyResolverPolicy[] elementPolicies)
	{
		T[] array = new T[elementPolicies.Length];
		for (int i = 0; i < elementPolicies.Length; i++)
		{
			array[i] = (T)elementPolicies[i].Resolve(context);
		}
		return array;
	}
}
