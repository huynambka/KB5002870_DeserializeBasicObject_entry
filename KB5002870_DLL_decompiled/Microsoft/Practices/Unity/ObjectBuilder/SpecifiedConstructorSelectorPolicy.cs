using System;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.ObjectBuilder;

public class SpecifiedConstructorSelectorPolicy : IConstructorSelectorPolicy, IBuilderPolicy
{
	private readonly ConstructorInfo ctor;

	private readonly MethodReflectionHelper ctorReflector;

	private readonly InjectionParameterValue[] parameterValues;

	public SpecifiedConstructorSelectorPolicy(ConstructorInfo ctor, InjectionParameterValue[] parameterValues)
	{
		this.ctor = ctor;
		ctorReflector = new MethodReflectionHelper(ctor);
		this.parameterValues = parameterValues;
	}

	public SelectedConstructor SelectConstructor(IBuilderContext context, IPolicyList resolverPolicyDestination)
	{
		Type type = context.BuildKey.Type;
		ReflectionHelper reflectionHelper = new ReflectionHelper(ctor.DeclaringType);
		SelectedConstructor result;
		if (!ctorReflector.MethodHasOpenGenericParameters && !reflectionHelper.IsOpenGeneric)
		{
			result = new SelectedConstructor(ctor);
		}
		else
		{
			Type[] closedParameterTypes = ctorReflector.GetClosedParameterTypes(type.GetGenericArguments());
			result = new SelectedConstructor(type.GetConstructor(closedParameterTypes));
		}
		SpecifiedMemberSelectorHelper.AddParameterResolvers(type, resolverPolicyDestination, parameterValues, result);
		return result;
	}
}
