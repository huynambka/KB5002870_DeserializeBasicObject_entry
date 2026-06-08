using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Microsoft.Practices.Unity.Utility;

public class MethodReflectionHelper
{
	private readonly MethodBase method;

	public bool MethodHasOpenGenericParameters => GetParameterReflectors().Any((ParameterReflectionHelper r) => r.IsOpenGeneric);

	public IEnumerable<Type> ParameterTypes
	{
		get
		{
			try
			{
				ParameterInfo[] parameters = method.GetParameters();
				foreach (ParameterInfo param in parameters)
				{
					yield return param.ParameterType;
				}
			}
			finally
			{
			}
		}
	}

	public MethodReflectionHelper(MethodBase method)
	{
		this.method = method;
	}

	public Type[] GetClosedParameterTypes(Type[] genericTypeArguments)
	{
		return GetClosedParameterTypesSequence(genericTypeArguments).ToArray();
	}

	private IEnumerable<ParameterReflectionHelper> GetParameterReflectors()
	{
		try
		{
			ParameterInfo[] parameters = method.GetParameters();
			foreach (ParameterInfo pi in parameters)
			{
				yield return new ParameterReflectionHelper(pi);
			}
		}
		finally
		{
		}
	}

	private IEnumerable<Type> GetClosedParameterTypesSequence(Type[] genericTypeArguments)
	{
		foreach (ParameterReflectionHelper r in GetParameterReflectors())
		{
			yield return r.GetClosedParameterType(genericTypeArguments);
		}
	}
}
