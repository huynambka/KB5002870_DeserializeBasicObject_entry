using System;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.ObjectBuilder2;

public class ResolvingPropertyValueOperation : PropertyOperation
{
	public ResolvingPropertyValueOperation(Type typeBeingConstructed, string propertyName)
		: base(typeBeingConstructed, propertyName)
	{
	}

	protected override string GetDescriptionFormat()
	{
		return Resources.ResolvingPropertyValueOperation;
	}
}
