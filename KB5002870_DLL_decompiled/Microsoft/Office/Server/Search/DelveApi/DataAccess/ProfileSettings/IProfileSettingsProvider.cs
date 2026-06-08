using Microsoft.Office.Server.Search.DelveApi.DataModel;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.ProfileSettings;

internal interface IProfileSettingsProvider
{
	bool SetPersonProfileSettings(Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileSettings settings);

	Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileSettings GetPersonProfileSettings(string userName);

	bool SetPersonProfileBackgroundPhoto(byte[] photo);

	byte[] GetPersonProfileBackgroundPhoto(string userName);
}
