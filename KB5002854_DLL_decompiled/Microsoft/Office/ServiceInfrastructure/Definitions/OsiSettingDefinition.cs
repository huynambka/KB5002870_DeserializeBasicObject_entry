using System;

namespace Microsoft.Office.ServiceInfrastructure.Definitions;

public class OsiSettingDefinition
{
	public string BrsSettingName { get; private set; }

	public string SettingsAssemblyPropertyName { get; private set; }

	public string Description { get; private set; }

	public Type DataType { get; private set; }

	public string DefaultValueString { get; private set; }

	public OsiSettingDefinition(string brsSettingName, string settingsAssemblyPropertyName, Type type, string description)
		: this(brsSettingName, settingsAssemblyPropertyName, type, description, null)
	{
	}

	public OsiSettingDefinition(string brsSettingName, string settingsAssemblyPropertyName, Type type, string description, string defaultValue)
	{
		BrsSettingName = brsSettingName;
		SettingsAssemblyPropertyName = settingsAssemblyPropertyName;
		DataType = type;
		Description = description;
		DefaultValueString = defaultValue;
	}
}
