using System;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.ObjectBuilder2;

public class SettingPropertyOperation : PropertyOperation
{
	public SettingPropertyOperation(Type typeBeingConstructed, string propertyName)
		: base(typeBeingConstructed, propertyName)
	{
	}

	protected override string GetDescriptionFormat()
	{
		return Resources.SettingPropertyOperation;
	}
}
