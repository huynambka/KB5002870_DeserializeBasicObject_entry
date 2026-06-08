using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Office.Server.Search.DelveApi.DataModel;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal interface IUserProfileApplication
{
	Task<bool> GetDelveSettingsFlag(int flag);

	Task<bool> SetDelveSettingsFlag(int flag, bool state);

	Task<bool> SetDelveSettingsFlags(int flags);

	Task<int> SetOfficeGraphEnabled(bool enabled);

	Task<List<ProfileProperty>> UpdateProfileProperties(ProfileProperty[] properties);

	Task<List<ProfilePropertyValue>> AddPropertyMultiValue(string propertyName, ProfilePropertyValue[] values);

	Task<List<ProfilePropertyValue>> DeletePropertyMultiValue(string propertyName, ProfilePropertyValue[] valuesToRemove);

	Task<ProfileViewEditPolicies> GetProfilePropertyPolicies();

	Task<TaxonomicProperties> GetTaxonomicProperties();

	Task<bool> AddToPersonMru(string name, string email);

	Task<bool> RemoveFromPersonMru(string name, string email);

	Task<bool> GetOfficeGraphEnabled();

	Task<object> GetDelveProfileData(string userId, ProfileDataQueryOptions options);

	Task<List<User>> GetDelveProfileManagers(string userId);

	Task<List<User>> GetDelveProfileDirects(string userId);

	Task<UserFullProperties> GetDelveProfilePrimary(string userId);

	Task<User> GetDelveProfilePrimaryCore(string userId);

	Task<User> GetUserAndOrganization(string userId, bool includeManagerChain, bool includeDirects, bool includePeers);

	Task<IList<User>> GetUsersDirects(string userId);

	Task<DelveCultureData> GetDelveCultureData();

	Task<List<ProfileCustomProperty>> GetCustomPropertyData(string userId);

	Task<bool> GetYammerEnabled();
}
