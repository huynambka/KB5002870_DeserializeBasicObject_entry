namespace Microsoft.Office.Access.Server.Host;

internal interface IExcelServerSettingsSerializer
{
	void AddValue(string settingName, object settingValue);
}
