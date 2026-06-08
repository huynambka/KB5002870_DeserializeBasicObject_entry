using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.UserProfiles.Cache;

internal interface IDBCache : IDisposable
{
	Guid ApplicationId { get; }

	string CacheType { get; }

	object ItemCreationCookie { get; }

	string TableName { get; }

	Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem Get(Microsoft.Office.Server.UserProfiles.Cache.IDBCacheSearchCriteria searchCriteria, object primaryKey);

	List<Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem> GetBulk(Microsoft.Office.Server.UserProfiles.Cache.IDBCacheSearchCriteria searchCriteria, IList keyValues);

	List<Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem> GetByIndex(Microsoft.Office.Server.UserProfiles.Cache.IDBCacheSearchCriteria searchCriteria, object keyValue);
}
