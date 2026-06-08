using Microsoft.Office.Server.Search.DelveApi.DataModel;

namespace Microsoft.Office.Server.Search.DelveApi.Utils;

internal interface IVersionedDataStorageManager
{
	void AddToPersonMru(PersonMru person);

	void RemoveFromPersonMru(PersonMru person);

	string GetPersonMruString();

	void SetDelveFlags(int value);

	int GetDelveFlags();

	void SetCulture(DelveCultureData cultureData);

	DelveCultureData GetCulture();

	bool? GetYammerEnabled();

	void SetYammerEnabled(bool isEnabled);
}
