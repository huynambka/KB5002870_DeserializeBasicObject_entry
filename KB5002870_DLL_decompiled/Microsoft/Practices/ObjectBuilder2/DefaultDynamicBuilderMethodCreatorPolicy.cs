using System;
using System.Reflection.Emit;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2;

public class DefaultDynamicBuilderMethodCreatorPolicy : IDynamicBuilderMethodCreatorPolicy, IBuilderPolicy
{
	public DynamicMethod CreateBuilderMethod(Type typeToBuild, string methodName)
	{
		Guard.ArgumentNotNull(typeToBuild, "typeToBuild");
		Guard.ArgumentNotNullOrEmpty(methodName, "methodName");
		return new DynamicMethod(methodName, typeof(void), new Type[1] { typeof(IBuilderContext) }, restrictedSkipVisibility: true);
	}
}
