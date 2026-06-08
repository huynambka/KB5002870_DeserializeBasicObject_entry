using System;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse;

public class SettingEventArgs : EventArgs
{
	private string settingContext;

	private SettingsScope scope;

	private string settingName;

	private object settingValue;

	public string Context => settingContext;

	public SettingsScope Scope => scope;

	public string Name => settingName;

	public object Value => settingValue;

	public SettingEventArgs(string settingContext, SettingsScope scope, string settingName, object settingValue)
	{
		this.settingContext = settingContext;
		this.settingName = settingName;
		this.scope = scope;
		this.settingValue = settingValue;
	}
}
