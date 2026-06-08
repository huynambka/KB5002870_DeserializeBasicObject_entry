using System;
using System.Globalization;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.ObjectBuilder2;

public class MethodArgumentResolveOperation : BuildOperation
{
	private readonly string methodSignature;

	private readonly string parameterName;

	public string MethodSignature => methodSignature;

	public string ParameterName => parameterName;

	public MethodArgumentResolveOperation(Type typeBeingConstructed, string methodSignature, string parameterName)
		: base(typeBeingConstructed)
	{
		this.methodSignature = methodSignature;
		this.parameterName = parameterName;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, Resources.MethodArgumentResolveOperation, parameterName, base.TypeBeingConstructed.Name, methodSignature);
	}
}
