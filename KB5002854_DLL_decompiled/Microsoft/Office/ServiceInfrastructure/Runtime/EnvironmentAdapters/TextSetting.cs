using System;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class TextSetting
{
	public string Name { get; private set; }

	public string Value { get; private set; }

	public Type DataType { get; private set; }

	public TextSetting(string name, string value, Type dataType)
	{
		Name = name;
		Value = value;
		DataType = dataType;
	}
}
