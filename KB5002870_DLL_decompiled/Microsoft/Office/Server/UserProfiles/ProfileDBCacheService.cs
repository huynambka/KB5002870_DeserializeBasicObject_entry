using System.Collections.Generic;
using Microsoft.Office.Server.UserProfiles.Cache;

namespace Microsoft.Office.Server.UserProfiles;

internal class ProfileDBCacheService : Microsoft.Office.Server.UserProfiles.IProfileDBCacheService
{
	protected delegate List<T> DBCacheFunction<T>(Microsoft.Office.Server.UserProfiles.Cache.IDBCache dbcache, Microsoft.Office.Server.UserProfiles.Cache.IDBCacheSearchCriteria searchCriteria);

	public Microsoft.Office.Server.UserProfiles.Cache.StreamedData<List<Microsoft.Office.Server.UserProfiles.Cache.UserData>> GetUserData(Microsoft.Office.Server.UserProfiles.Cache.UserSearchCriteria searchCriteria)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
