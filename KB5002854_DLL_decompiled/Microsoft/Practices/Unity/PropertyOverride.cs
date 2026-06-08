using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public class PropertyOverride : ResolverOverride
{
	private readonly string propertyName;

	private readonly InjectionParameterValue propertyValue;

	public PropertyOverride(string propertyName, object propertyValue)
	{
		this.propertyName = propertyName;
		this.propertyValue = InjectionParameterValue.ToParameter(propertyValue);
	}

	public override IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType)
	{
		Guard.ArgumentNotNull(context, "context");
		if (context.CurrentOperation is ResolvingPropertyValueOperation resolvingPropertyValueOperation && resolvingPropertyValueOperation.PropertyName == propertyName)
		{
			return propertyValue.GetResolverPolicy(dependencyType);
		}
		return null;
	}
}
