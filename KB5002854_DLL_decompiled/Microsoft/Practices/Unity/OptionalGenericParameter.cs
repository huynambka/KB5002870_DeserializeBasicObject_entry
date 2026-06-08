using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

public class OptionalGenericParameter : GenericParameterBase
{
	public OptionalGenericParameter(string genericParameterName)
		: base(genericParameterName)
	{
	}

	public OptionalGenericParameter(string genericParameterName, string resolutionKey)
		: base(genericParameterName, resolutionKey)
	{
	}

	protected override IDependencyResolverPolicy DoGetResolverPolicy(Type typeToResolve, string resolutionKey)
	{
		return new OptionalDependencyResolverPolicy(typeToResolve, resolutionKey);
	}
}
