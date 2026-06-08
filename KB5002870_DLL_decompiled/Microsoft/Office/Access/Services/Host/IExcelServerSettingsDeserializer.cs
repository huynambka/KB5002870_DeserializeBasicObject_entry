namespace Microsoft.Office.Access.Services.Host;

internal interface IExcelServerSettingsDeserializer
{
	bool TryGetValue<T>(string settingName, out T settingValue);

	bool TryGetValue<T>(string settingName, out T settingValue, T defaultValue);
}
