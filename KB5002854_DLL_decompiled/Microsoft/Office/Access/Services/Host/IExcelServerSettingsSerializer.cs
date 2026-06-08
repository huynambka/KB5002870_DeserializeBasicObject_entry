namespace Microsoft.Office.Access.Services.Host;

internal interface IExcelServerSettingsSerializer
{
	void AddValue(string settingName, object settingValue);
}
