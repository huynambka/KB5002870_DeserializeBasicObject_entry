using System;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public abstract class TypedInjectionValue : InjectionParameterValue
{
	private readonly ReflectionHelper parameterReflector;

	public virtual Type ParameterType => parameterReflector.Type;

	public override string ParameterTypeName => parameterReflector.Type.Name;

	protected TypedInjectionValue(Type parameterType)
	{
		parameterReflector = new ReflectionHelper(parameterType);
	}

	public override bool MatchesType(Type t)
	{
		Guard.ArgumentNotNull(t, "t");
		ReflectionHelper reflectionHelper = new ReflectionHelper(t);
		if (reflectionHelper.IsOpenGeneric && parameterReflector.IsOpenGeneric)
		{
			return reflectionHelper.Type.GetGenericTypeDefinition() == parameterReflector.Type.GetGenericTypeDefinition();
		}
		return t.IsAssignableFrom(parameterReflector.Type);
	}
}
