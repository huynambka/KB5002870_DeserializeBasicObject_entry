using System;
using System.Reflection;

namespace Microsoft.Practices.Unity.Utility;

public class ParameterReflectionHelper : ReflectionHelper
{
	public ParameterReflectionHelper(ParameterInfo parameter)
		: base(TypeFromParameterInfo(parameter))
	{
	}

	private static Type TypeFromParameterInfo(ParameterInfo parameter)
	{
		Guard.ArgumentNotNull(parameter, "parameter");
		return parameter.ParameterType;
	}
}
