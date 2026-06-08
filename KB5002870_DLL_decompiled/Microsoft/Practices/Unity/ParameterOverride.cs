using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public class ParameterOverride : ResolverOverride
{
	private readonly string parameterName;

	private readonly InjectionParameterValue parameterValue;

	public ParameterOverride(string parameterName, object parameterValue)
	{
		this.parameterName = parameterName;
		this.parameterValue = InjectionParameterValue.ToParameter(parameterValue);
	}

	public override IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType)
	{
		Guard.ArgumentNotNull(context, "context");
		if (context.CurrentOperation is ConstructorArgumentResolveOperation constructorArgumentResolveOperation && constructorArgumentResolveOperation.ParameterName == parameterName)
		{
			return parameterValue.GetResolverPolicy(dependencyType);
		}
		return null;
	}
}
