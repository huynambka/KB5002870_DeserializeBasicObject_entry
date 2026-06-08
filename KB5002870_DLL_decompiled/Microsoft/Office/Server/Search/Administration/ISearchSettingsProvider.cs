namespace Microsoft.Office.Server.Search.Administration;

public interface ISearchSettingsProvider
{
	object GetSetting(string name);

	void UpdateSetting(string name, object value);

	void RestoreDefaultSetting(string name);
}
