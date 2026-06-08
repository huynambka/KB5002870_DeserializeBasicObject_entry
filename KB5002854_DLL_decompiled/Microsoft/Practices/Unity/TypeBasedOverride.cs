using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public class TypeBasedOverride : ResolverOverride
{
	private readonly Type targetType;

	private readonly ResolverOverride innerOverride;

	public TypeBasedOverride(Type targetType, ResolverOverride innerOverride)
	{
		Guard.ArgumentNotNull(targetType, "targetType");
		Guard.ArgumentNotNull(innerOverride, "innerOverride");
		this.targetType = targetType;
		this.innerOverride = innerOverride;
	}

	public override IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType)
	{
		Guard.ArgumentNotNull(context, "context");
		if (context.CurrentOperation is BuildOperation buildOperation && buildOperation.TypeBeingConstructed == targetType)
		{
			return innerOverride.GetResolver(context, dependencyType);
		}
		return null;
	}
}
public class TypeBasedOverride<T> : TypeBasedOverride
{
	public TypeBasedOverride(ResolverOverride innerOverride)
		: base(typeof(T), innerOverride)
	{
	}
}
