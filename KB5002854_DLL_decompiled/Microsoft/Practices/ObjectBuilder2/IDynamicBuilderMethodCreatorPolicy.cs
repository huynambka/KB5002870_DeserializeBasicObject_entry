using System;
using System.Reflection.Emit;

namespace Microsoft.Practices.ObjectBuilder2;

public interface IDynamicBuilderMethodCreatorPolicy : IBuilderPolicy
{
	DynamicMethod CreateBuilderMethod(Type typeToBuild, string methodName);
}
