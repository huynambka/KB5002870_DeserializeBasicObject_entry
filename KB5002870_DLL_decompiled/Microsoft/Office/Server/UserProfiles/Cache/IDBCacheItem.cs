using System;

namespace Microsoft.Office.Server.UserProfiles.Cache;

internal interface IDBCacheItem : IDisposable
{
	object OtherPrimaryKey { get; }

	Guid PartitionID { get; }

	object PrimaryKey { get; }

	void InitializeAfterEmptyCreate(Microsoft.Office.Server.UserProfiles.Cache.IDBCache idbCache);
}
