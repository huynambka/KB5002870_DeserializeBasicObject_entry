using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public class InjectionMethod : InjectionMember
{
	private readonly string methodName;

	private readonly List<InjectionParameterValue> methodParameters;

	public InjectionMethod(string methodName, params object[] methodParameters)
	{
		this.methodName = methodName;
		this.methodParameters = InjectionParameterValue.ToParameters(methodParameters).ToList();
	}

	public override void AddPolicies(Type serviceType, Type implementationType, string name, IPolicyList policies)
	{
		MethodInfo method = FindMethod(implementationType);
		ValidateMethodCanBeInjected(method, implementationType);
		SpecifiedMethodsSelectorPolicy selectorPolicy = GetSelectorPolicy(policies, implementationType, name);
		selectorPolicy.AddMethodAndParameters(method, methodParameters);
	}

	protected virtual bool MethodNameMatches(MemberInfo targetMethod, string nameToMatch)
	{
		return targetMethod.Name == nameToMatch;
	}

	private MethodInfo FindMethod(Type typeToCreate)
	{
		ParameterMatcher parameterMatcher = new ParameterMatcher(methodParameters);
		MethodInfo[] methods = typeToCreate.GetMethods();
		foreach (MethodInfo methodInfo in methods)
		{
			if (MethodNameMatches(methodInfo, methodName) && parameterMatcher.Matches(methodInfo.GetParameters()))
			{
				return methodInfo;
			}
		}
		return null;
	}

	private void ValidateMethodCanBeInjected(MethodInfo method, Type typeToCreate)
	{
		GuardMethodNotNull(method, typeToCreate);
		GuardMethodNotStatic(method, typeToCreate);
		GuardMethodNotGeneric(method, typeToCreate);
		GuardMethodHasNoOutParams(method, typeToCreate);
		GuardMethodHasNoRefParams(method, typeToCreate);
	}

	private void GuardMethodNotNull(MethodInfo info, Type typeToCreate)
	{
		if (info == null)
		{
			ThrowIllegalInjectionMethod(Resources.NoSuchMethod, typeToCreate);
		}
	}

	private void GuardMethodNotStatic(MethodInfo info, Type typeToCreate)
	{
		if (info.IsStatic)
		{
			ThrowIllegalInjectionMethod(Resources.CannotInjectStaticMethod, typeToCreate);
		}
	}

	private void GuardMethodNotGeneric(MethodInfo info, Type typeToCreate)
	{
		if (info.IsGenericMethodDefinition)
		{
			ThrowIllegalInjectionMethod(Resources.CannotInjectGenericMethod, typeToCreate);
		}
	}

	private void GuardMethodHasNoOutParams(MethodInfo info, Type typeToCreate)
	{
		if (info.GetParameters().Any((ParameterInfo param) => param.IsOut))
		{
			ThrowIllegalInjectionMethod(Resources.CannotInjectMethodWithOutParams, typeToCreate);
		}
	}

	private void GuardMethodHasNoRefParams(MethodInfo info, Type typeToCreate)
	{
		if (info.GetParameters().Any((ParameterInfo param) => param.ParameterType.IsByRef))
		{
			ThrowIllegalInjectionMethod(Resources.CannotInjectMethodWithRefParams, typeToCreate);
		}
	}

	private void ThrowIllegalInjectionMethod(string message, Type typeToCreate)
	{
		throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, message, typeToCreate.Name, methodName, methodParameters.JoinStrings(", ", (InjectionParameterValue mp) => mp.ParameterTypeName)));
	}

	private static SpecifiedMethodsSelectorPolicy GetSelectorPolicy(IPolicyList policies, Type typeToCreate, string name)
	{
		NamedTypeBuildKey buildKey = new NamedTypeBuildKey(typeToCreate, name);
		IMethodSelectorPolicy methodSelectorPolicy = policies.GetNoDefault<IMethodSelectorPolicy>(buildKey, localOnly: false);
		if (methodSelectorPolicy == null || !(methodSelectorPolicy is SpecifiedMethodsSelectorPolicy))
		{
			methodSelectorPolicy = new SpecifiedMethodsSelectorPolicy();
			policies.Set(methodSelectorPolicy, buildKey);
		}
		return (SpecifiedMethodsSelectorPolicy)methodSelectorPolicy;
	}
}
