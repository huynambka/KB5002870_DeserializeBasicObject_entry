using System;
using System.Collections.Generic;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class ExternalMethodApiAttribute : Attribute
{
	public string MethodName { get; private set; }

	public IEnumerable<Type> ArgumentTypes { get; private set; }

	public ExternalMethodApiAttribute(string methodName, params Type[] argumentTypes)
	{
		MethodName = methodName;
		ArgumentTypes = argumentTypes;
	}
}
