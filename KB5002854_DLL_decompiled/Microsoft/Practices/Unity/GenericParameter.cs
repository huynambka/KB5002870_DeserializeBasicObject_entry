using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;

namespace Microsoft.Practices.Unity;

public class GenericParameter : GenericParameterBase
{
	public GenericParameter(string genericParameterName)
		: base(genericParameterName)
	{
	}

	public GenericParameter(string genericParameterName, string resolutionKey)
		: base(genericParameterName, resolutionKey)
	{
	}

	protected override IDependencyResolverPolicy DoGetResolverPolicy(Type typeToResolve, string resolutionKey)
	{
		return new NamedTypeDependencyResolverPolicy(typeToResolve, resolutionKey);
	}
}
