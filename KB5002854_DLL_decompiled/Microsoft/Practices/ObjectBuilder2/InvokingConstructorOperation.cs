using System;
using System.Globalization;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.ObjectBuilder2;

public class InvokingConstructorOperation : BuildOperation
{
	private readonly string constructorSignature;

	public string ConstructorSignature => constructorSignature;

	public InvokingConstructorOperation(Type typeBeingConstructed, string constructorSignature)
		: base(typeBeingConstructed)
	{
		this.constructorSignature = constructorSignature;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, Resources.InvokingConstructorOperation, constructorSignature);
	}
}
