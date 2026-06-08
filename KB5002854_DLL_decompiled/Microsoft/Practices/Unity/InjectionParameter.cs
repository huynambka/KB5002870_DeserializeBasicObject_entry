using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.Unity;

public class InjectionParameter : TypedInjectionValue
{
	private readonly object parameterValue;

	public InjectionParameter(object parameterValue)
		: this(GetParameterType(parameterValue), parameterValue)
	{
	}

	private static Type GetParameterType(object parameterValue)
	{
		if (parameterValue == null)
		{
			throw new ArgumentNullException("parameterValue", Resources.ExceptionNullParameterValue);
		}
		return parameterValue.GetType();
	}

	public InjectionParameter(Type parameterType, object parameterValue)
		: base(parameterType)
	{
		this.parameterValue = parameterValue;
	}

	public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
	{
		return new LiteralValueDependencyResolverPolicy(parameterValue);
	}
}
public class InjectionParameter<TParameter> : InjectionParameter
{
	public InjectionParameter(TParameter parameterValue)
		: base(typeof(TParameter), parameterValue)
	{
	}
}
