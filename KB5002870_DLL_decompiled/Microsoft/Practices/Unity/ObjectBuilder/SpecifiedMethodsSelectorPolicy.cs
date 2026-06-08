using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.ObjectBuilder;

public class SpecifiedMethodsSelectorPolicy : IMethodSelectorPolicy, IBuilderPolicy
{
	private readonly List<Pair<MethodInfo, IEnumerable<InjectionParameterValue>>> methods = new List<Pair<MethodInfo, IEnumerable<InjectionParameterValue>>>();

	public void AddMethodAndParameters(MethodInfo method, IEnumerable<InjectionParameterValue> parameters)
	{
		methods.Add(Pair.Make(method, parameters));
	}

	public IEnumerable<SelectedMethod> SelectMethods(IBuilderContext context, IPolicyList resolverPolicyDestination)
	{
		foreach (Pair<MethodInfo, IEnumerable<InjectionParameterValue>> method in methods)
		{
			Type typeToBuild = context.BuildKey.Type;
			ReflectionHelper typeReflector = new ReflectionHelper(method.First.DeclaringType);
			MethodReflectionHelper methodReflector = new MethodReflectionHelper(method.First);
			SelectedMethod selectedMethod;
			if (!methodReflector.MethodHasOpenGenericParameters && !typeReflector.IsOpenGeneric)
			{
				selectedMethod = new SelectedMethod(method.First);
			}
			else
			{
				Type[] closedParameterTypes = methodReflector.GetClosedParameterTypes(typeToBuild.GetGenericArguments());
				selectedMethod = new SelectedMethod(typeToBuild.GetMethod(method.First.Name, closedParameterTypes));
			}
			SpecifiedMemberSelectorHelper.AddParameterResolvers(typeToBuild, resolverPolicyDestination, method.Second, selectedMethod);
			yield return selectedMethod;
		}
	}
}
