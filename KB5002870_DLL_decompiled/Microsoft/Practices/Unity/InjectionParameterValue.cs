using System;
using System.Collections.Generic;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

public abstract class InjectionParameterValue
{
	public abstract string ParameterTypeName { get; }

	public abstract bool MatchesType(Type t);

	public abstract IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild);

	public static IEnumerable<InjectionParameterValue> ToParameters(params object[] values)
	{
		try
		{
			foreach (object value in values)
			{
				yield return ToParameter(value);
			}
		}
		finally
		{
		}
	}

	public static InjectionParameterValue ToParameter(object value)
	{
		if (value is InjectionParameterValue result)
		{
			return result;
		}
		if (value is Type parameterType)
		{
			return new ResolvedParameter(parameterType);
		}
		return new InjectionParameter(value);
	}
}
