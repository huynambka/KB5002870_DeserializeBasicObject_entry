using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.UserProfiles.Cache;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface IProfileDBCacheService
{
	Microsoft.Office.Server.UserProfiles.Cache.StreamedData<List<Microsoft.Office.Server.UserProfiles.Cache.UserData>> GetUserData(Microsoft.Office.Server.UserProfiles.Cache.UserSearchCriteria searchCriteria);
}
