using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public class ResolvedParameter : TypedInjectionValue
{
	private readonly string name;

	public ResolvedParameter(Type parameterType)
		: this(parameterType, null)
	{
	}

	public ResolvedParameter(Type parameterType, string name)
		: base(parameterType)
	{
		this.name = name;
	}

	public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
	{
		Guard.ArgumentNotNull(typeToBuild, "typeToBuild");
		ReflectionHelper reflectionHelper = new ReflectionHelper(ParameterType);
		if (reflectionHelper.IsGenericArray)
		{
			return CreateGenericArrayResolverPolicy(typeToBuild, reflectionHelper);
		}
		if (reflectionHelper.IsOpenGeneric)
		{
			return CreateGenericResolverPolicy(typeToBuild, reflectionHelper);
		}
		return CreateResolverPolicy(reflectionHelper.Type);
	}

	private IDependencyResolverPolicy CreateResolverPolicy(Type typeToResolve)
	{
		return new NamedTypeDependencyResolverPolicy(typeToResolve, name);
	}

	private IDependencyResolverPolicy CreateGenericResolverPolicy(Type typeToBuild, ReflectionHelper parameterReflector)
	{
		return new NamedTypeDependencyResolverPolicy(parameterReflector.GetClosedParameterType(typeToBuild.GetGenericArguments()), name);
	}

	private IDependencyResolverPolicy CreateGenericArrayResolverPolicy(Type typeToBuild, ReflectionHelper parameterReflector)
	{
		Type closedParameterType = parameterReflector.GetClosedParameterType(typeToBuild.GetGenericArguments());
		return new NamedTypeDependencyResolverPolicy(closedParameterType, name);
	}
}
public class ResolvedParameter<TParameter> : ResolvedParameter
{
	public ResolvedParameter()
		: base(typeof(TParameter))
	{
	}

	public ResolvedParameter(string name)
		: base(typeof(TParameter), name)
	{
	}
}
