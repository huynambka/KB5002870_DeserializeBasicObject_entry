using System;
using System.Globalization;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.ObjectBuilder2;

public class ConstructorArgumentResolveOperation : BuildOperation
{
	private readonly string constructorSignature;

	private readonly string parameterName;

	public string ConstructorSignature => constructorSignature;

	public string ParameterName => parameterName;

	public ConstructorArgumentResolveOperation(Type typeBeingConstructed, string constructorSignature, string parameterName)
		: base(typeBeingConstructed)
	{
		this.constructorSignature = constructorSignature;
		this.parameterName = parameterName;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, Resources.ConstructorArgumentResolveOperation, parameterName, constructorSignature);
	}
}
