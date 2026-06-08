using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.UserProfiles.Cache;

internal class UserProfileDBCache : Microsoft.Office.Server.UserProfiles.Cache.DBCache
{
	protected const string SprocIsSection = "IsSection";

	protected const string SprocLookupValue = "LookupValue";

	protected const string SprocPropertyID = "PropertyID";

	protected const string SprocPropertyName = "PropertyName";

	protected const string SprocPropertyVal = "PropertyVal";

	internal UserProfileDBCache(Microsoft.Office.Server.Administration.UserProfileApplication userProfileApplication, object itemCreationCookie)
	{
	}

	public override void Dispose()
	{
	}

	internal static List<string> GetExtendedPropertyNamesFor(List<string> columnNames)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected DateTime GetLatestDBChangeTime()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override Microsoft.Office.Server.UserProfiles.Cache.PartitionData InitializeNewPartition(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected Microsoft.Office.Server.UserProfiles.Cache.PartitionData InitPartitionInfo(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected Microsoft.Office.Server.UserProfiles.Cache.PartitionData GetPartitionData(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected void FillDBItemExtendedPropsFromSqlRecord(SqlDataReader dr, ref List<Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem> itemList, Hashtable recordIDToObjectMap, Microsoft.Office.Server.UserProfiles.Cache.PartitionData partitionData)
	{
	}

	public override List<Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem> GetBulk(Microsoft.Office.Server.UserProfiles.Cache.IDBCacheSearchCriteria searchCriteria, IList keyValues)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem> GetBulk(Microsoft.Office.Server.UserProfiles.Cache.IDBCacheSearchCriteria searchCriteria, IList keyValues, bool respectUserNotFoundCache)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override bool IsBulkGetSupported(string columnName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override void GetBulkDBItemsByKey(string keyName, Guid partitionID, Hashtable keyValueToIndexMap, string strKeyValues, ref List<Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem> itemsList)
	{
	}

	protected override Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem GetDBItemByKey(string keyName, Guid partitionID, object keyValue)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem DoCacheLookup(string searchColumn, Guid partitionID, string keyValueString)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override void DBLookForChanges()
	{
	}

	protected override void DBRefreshCache()
	{
	}

	protected List<object> GetChangedDBItemsPrimaryKeys(Guid partitionID, DateTime timeWhenLastChangeSeen, long tokenWhenLastChangeSeen, out DateTime latestChangeTimeReturned, out long latestChangeTokenReturned, string allPropertyIDs)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
