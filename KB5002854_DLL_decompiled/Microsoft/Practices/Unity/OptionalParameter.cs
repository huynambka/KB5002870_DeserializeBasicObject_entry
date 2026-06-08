using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public class OptionalParameter : TypedInjectionValue
{
	private readonly string name;

	public OptionalParameter(Type type)
		: this(type, null)
	{
	}

	public OptionalParameter(Type type, string name)
		: base(type)
	{
		this.name = name;
	}

	public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
	{
		Guard.ArgumentNotNull(typeToBuild, "typeToBuild");
		ReflectionHelper reflectionHelper = new ReflectionHelper(ParameterType);
		Type type = reflectionHelper.Type;
		if (reflectionHelper.IsOpenGeneric)
		{
			type = reflectionHelper.GetClosedParameterType(typeToBuild.GetGenericArguments());
		}
		return new OptionalDependencyResolverPolicy(type, name);
	}
}
public class OptionalParameter<T> : OptionalParameter
{
	public OptionalParameter()
		: base(typeof(T))
	{
	}

	public OptionalParameter(string name)
		: base(typeof(T), name)
	{
	}
}
