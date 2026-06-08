using System;
using System.Globalization;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.ObjectBuilder2;

public class InvokingMethodOperation : BuildOperation
{
	private readonly string methodSignature;

	public string MethodSignature => methodSignature;

	public InvokingMethodOperation(Type typeBeingConstructed, string methodSignature)
		: base(typeBeingConstructed)
	{
		this.methodSignature = methodSignature;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, Resources.InvokingMethodOperation, base.TypeBeingConstructed.Name, methodSignature);
	}
}
