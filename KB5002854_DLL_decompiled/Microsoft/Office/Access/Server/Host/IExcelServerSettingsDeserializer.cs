namespace Microsoft.Office.Access.Server.Host;

internal interface IExcelServerSettingsDeserializer
{
	bool TryGetValue<T>(string settingName, out T settingValue);

	bool TryGetValue<T>(string settingName, out T settingValue, T defaultValue);
}
