using System;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

public interface IOsiSetting
{
	string BrsName { get; }

	string CodeName { get; }

	string Description { get; }

	string DefaultValueString { get; }

	Type DataType { get; }

	bool BrsEnabled { get; }

	bool IniEnabled { get; }

	bool IsSecret { get; }

	event EventHandler<SettingChangedEventArgs> OnChanged;
}
public interface IOsiSetting<T> : IOsiSetting
{
	T CurrentValue { get; set; }

	bool TryGetCurrentValue(out T value);
}
