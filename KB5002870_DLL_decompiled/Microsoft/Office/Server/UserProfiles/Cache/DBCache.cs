using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Reflection;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.ObjectCache;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.Server.UserProfiles.Cache;

internal abstract class DBCache : Microsoft.Office.Server.UserProfiles.Cache.IDBCache, IDisposable
{
	internal const long DefaultPollFrequncy = 60L;

	internal const long DefaultRetentionPeriod = 28800L;

	protected const string GetChanges_MaxEventID = "EventID";

	protected const string GetChanges_OverallMaxEventID = "OverallMaxEventID";

	protected const string GetChanges_OverallMinEventID = "OverallMinEventID";

	protected const string GetChanges_ThisBatchSize = "ThisBatchSize";

	protected const string GetChanges_TotalRecordIDs = "TotalRecordIDs";

	internal const string IDColumnName = "ID";

	protected const int MainPrimaryKeyPosition = 1;

	protected const ulong MaxCacheSize = 268435456uL;

	protected const int MaxRowBatchSize = 900;

	internal const long MaxSeconds = 2147483L;

	internal const string MemberGroupsTable_DSGroupType = "DSGroupType";

	internal const string MemberGroupsTable_DataSource = "DataSource";

	internal const string MemberGroupsTable_Description = "Description";

	internal const string MemberGroupsTable_DisplayName = "DisplayName";

	internal const string MemberGroupsTable_ID = "ID";

	internal const string MemberGroupsTable_LastUpdate = "LastUpdate";

	internal const string MemberGroupsTable_MailNickName = "MailNickName";

	internal const string MemberGroupsTable_MemberCount = "MemberCount";

	internal const string MemberGroupsTable_SID = "SID";

	internal const string MemberGroupsTable_Source = "Source";

	internal const string MemberGroupsTable_SourceAndSourceReference = "SourceAndSourceReference";

	internal const string MemberGroupsTable_SourceReference = "SourceReference";

	internal const string MemberGroupsTable_Type = "Type";

	internal const string MemberGroupsTable_Url = "Url";

	internal const string MemberGroupsTable_UserCreated = "UserCreated";

	internal const string MemberGroupsTable_WebID = "WebID";

	internal const string MemberGroupsTable_cs_SourceReference = "cs_SourceReference";

	protected const string PROFILE_GetChangedUsers = "profile_GetChangedUsers";

	internal const string PartitionIDColumnName = "PartitionID";

	protected const int PartitionIDPrimaryKeyPosition = 0;

	protected const string PartitionListLockPrefix = "PartitionList";

	protected const PriorityType Priority = PriorityType.High;

	internal const string RecordIDColumnName = "RecordID";

	internal const string SIDColumnName = "SID";

	protected const string SprocBulkValue = "Bulk";

	protected const int SprocIndividualValueMaxlength = 400;

	protected const string SprocKeyColumnValue = "KeyColumn";

	protected const int SprocKeyValueMaxLength = 4000;

	internal const string UserMembershipsTable_GroupTitle = "GroupTitle";

	internal const string UserMembershipsTable_GroupType = "GroupType";

	internal const string UserMembershipsTable_ID = "ID";

	internal const string UserMembershipsTable_IsExpanded = "IsExpanded";

	internal const string UserMembershipsTable_ItemSecurity = "ItemSecurity";

	internal const string UserMembershipsTable_MemberGroupID = "MemberGroupID";

	internal const string UserMembershipsTable_PolicyID = "PolicyId";

	internal const string UserMembershipsTable_RecordID = "RecordID";

	internal const string UserMembershipsTable_SID = "SID";

	internal const string UserProfileExtendedProperty_AboutMe = "AboutMe";

	internal const string UserProfileExtendedProperty_AccountName = "AccountName";

	internal const string UserProfileExtendedProperty_DelveFlags = "DelveFlags";

	internal const string UserProfileExtendedProperty_Department = "Department";

	internal const string UserProfileExtendedProperty_EmailOptin = "SPS-EmailOptin";

	internal const string UserProfileExtendedProperty_FeedIdentifier = "SPS-FeedIdentifier";

	internal const string UserProfileExtendedProperty_GUID = "UserProfile_GUID";

	internal const string UserProfileExtendedProperty_HideFromAddressLists = "SPS-HideFromAddressLists";

	internal const string UserProfileExtendedProperty_Manager = "Manager";

	internal const string UserProfileExtendedProperty_O15FirstRunExperience = "SPS-O15FirstRunExperience";

	internal const string UserProfileExtendedProperty_OfficeGraphEnabled = "OfficeGraphEnabled";

	internal const string UserProfileExtendedProperty_PersonalSiteCapabilities = "SPS-PersonalSiteCapabilities";

	internal const string UserProfileExtendedProperty_PersonalSiteFirstCreationError = "SPS-PersonalSiteFirstCreationError";

	internal const string UserProfileExtendedProperty_PersonalSiteFirstCreationTime = "SPS-PersonalSiteFirstCreationTime";

	internal const string UserProfileExtendedProperty_PersonalSiteInstantiationState = "SPS-PersonalSiteInstantiationState";

	internal const string UserProfileExtendedProperty_PersonalSiteLastCreationTime = "SPS-PersonalSiteLastCreationTime";

	internal const string UserProfileExtendedProperty_PersonalSiteNumberOfRetries = "SPS-PersonalSiteNumberOfRetries";

	internal const string UserProfileExtendedProperty_PersonalSpace = "PersonalSpace";

	internal const string UserProfileExtendedProperty_PictureExchangeSyncState = "SPS-PictureExchangeSyncState";

	internal const string UserProfileExtendedProperty_PicturePlaceholderState = "SPS-PicturePlaceholderState";

	internal const string UserProfileExtendedProperty_PictureTimestamp = "SPS-PictureTimestamp";

	internal const string UserProfileExtendedProperty_PictureUrl = "PictureUrl";

	internal const string UserProfileExtendedProperty_PreferredDataLocation = "PreferredDataLocation";

	internal const string UserProfileExtendedProperty_PreferredName = "PreferredName";

	internal const string UserProfileExtendedProperty_PrivacyActivity = "SPS-PrivacyActivity";

	internal const string UserProfileExtendedProperty_PrivacyPeople = "SPS-PrivacyPeople";

	internal const string UserProfileExtendedProperty_PulseMRUPeople = "PulseMRUPeople";

	internal const string UserProfileExtendedProperty_RecipientTypeDetails = "SPS-RecipientTypeDetails";

	internal const string UserProfileExtendedProperty_SID = "SID";

	internal const string UserProfileExtendedProperty_SipAddress = "SPS-SipAddress";

	internal const string UserProfileExtendedProperty_StatusNotes = "SPS-StatusNotes";

	internal const string UserProfileExtendedProperty_Title = "Title";

	internal const string UserProfileExtendedProperty_UserType = "SPS-UserType";

	internal const string UserProfileExtendedProperty_WorkEmail = "WorkEmail";

	internal const string UserProfileTableName = "UserProfile_Full";

	internal const string UserProfileTable_Email = "Email";

	internal static Hashtable UserProfileTable_ExtendedPropertyMapping;

	internal const string UserProfileTable_LastUpdate = "LastUpdate";

	internal const string UserProfileTable_Manager = "Manager";

	internal const string UserProfileTable_MasterRecordID = "MasterRecordID";

	internal const string UserProfileTable_NTName = "NTName";

	internal const string UserProfileTable_PictureUrl = "PictureUrl";

	internal const string UserProfileTable_PreferredName = "PreferredName";

	internal const string UserProfileTable_ProfileSubtypeID = "ProfileSubtypeID";

	internal const string UserProfileTable_RecordID = "RecordID";

	internal const string UserProfileTable_SID = "SID";

	internal const string UserProfileTable_SipAddress = "SipAddress";

	internal const string UserProfileTable_UserID = "UserID";

	internal const string UserProfileTable_bDeleted = "bDeleted";

	protected List<string> m_AllPropertyNames;

	protected Guid m_ApplicationId;

	protected ISPReaderWriterLock m_CacheLock;

	protected string m_CacheType;

	protected TimeSpan m_ChangePollInterval;

	protected ConstructorInfo m_CtorDefault;

	protected List<string> m_ExtendedPropNames;

	protected List<MethodInfo> m_GetMethodListSearchOnlySecondaryKeys;

	protected List<MethodInfo> m_GetMethodListSecondaryKeys;

	protected string m_MainPrimaryKeyColumnName;

	protected List<string> m_NonKeyColumnNames;

	protected Dictionary<Guid, Microsoft.Office.Server.UserProfiles.Cache.PartitionData> m_PartitionDataMap;

	protected ISPReaderWriterLock m_PartitionDataMapLock;

	protected List<string> m_PrimaryKeyPartColumnNames;

	protected TimeSpan m_RetentionPeriod;

	protected List<string> m_SearchOnlySecondaryKeyColumnNames;

	protected List<string> m_SecondaryKeyColumnNames;

	protected List<MethodInfo> m_SetMethodListExtendedProps;

	protected List<MethodInfo> m_SetMethodListNonKeys;

	protected List<MethodInfo> m_SetMethodListPrimaryKeyParts;

	protected List<MethodInfo> m_SetMethodListSecondaryKeys;

	protected string m_TableName;

	Guid Microsoft.Office.Server.UserProfiles.Cache.IDBCache.ApplicationId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	string Microsoft.Office.Server.UserProfiles.Cache.IDBCache.CacheType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	object Microsoft.Office.Server.UserProfiles.Cache.IDBCache.ItemCreationCookie
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	string Microsoft.Office.Server.UserProfiles.Cache.IDBCache.TableName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Microsoft.Office.Server.UserProfiles.Cache.IDBCache GetDBCache(string tableName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.UserProfiles.Cache.IDBCache CreateDBCache(Microsoft.Office.Server.Administration.UserProfileApplication userProfileApplication, string tableName, object itemCreationCookie)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected DBCache(Microsoft.Office.Server.Administration.UserProfileApplication userProfileApplication, string tableName, Type itemType, object itemCreationCookie, PriorityType priority, ulong maxCacheSize)
	{
	}

	public virtual void Dispose()
	{
	}

	protected abstract Microsoft.Office.Server.UserProfiles.Cache.PartitionData InitializeNewPartition(Guid partitionID);

	protected bool EnsurePartitionID(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SqlSession GetProfileDatabaseSqlSession(Guid partitionId, out string schemaName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected static string PKToString(object pk)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected static bool GetSafeBool(object objData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected void ReflectOnItemType(Type itemType)
	{
	}

	protected void EnsureAllPropertyNames()
	{
	}

	protected static DateTime GetCurrentSystemTime()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected object GetPrimaryKeyFromSqlRecord(SqlDataReader sqlRecord)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem FillDBItemFromSqlRecord(SqlDataReader sqlRecord)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected abstract bool IsBulkGetSupported(string columnName);

	protected abstract void GetBulkDBItemsByKey(string columnName, Guid partitionID, Hashtable keyValueToIndexMap, string strKeyValues, ref List<Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem> itemsList);

	protected abstract Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem GetDBItemByKey(string keyName, Guid partitionID, object keyValue);

	protected List<Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem> GetBulkDBItemsByKeyWrapper(string keyName, Guid partitionID, Hashtable keyValueToIndexMap)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual List<Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem> GetBulk(Microsoft.Office.Server.UserProfiles.Cache.IDBCacheSearchCriteria searchCriteria, IList keyValues)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem Get(Microsoft.Office.Server.UserProfiles.Cache.IDBCacheSearchCriteria searchCriteria, object primaryKey)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual List<Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem> GetByIndex(Microsoft.Office.Server.UserProfiles.Cache.IDBCacheSearchCriteria searchCriteria, object keyValue)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected void Put(Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem item)
	{
	}

	internal static string ArrayToKeyValue(object obj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual List<KeyValuePair> GetKeyValuePairs(Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem item)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected void DoDatabaseLookup(Hashtable keyIndexMap, List<int> keyIndexes, string searchColumn, Guid partitionID, ref List<Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem> itemList)
	{
	}

	protected virtual Microsoft.Office.Server.UserProfiles.Cache.IDBCacheItem DoCacheLookup(string searchColumn, Guid partitionID, string keyValueString)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected abstract void DBLookForChanges();

	protected abstract void DBRefreshCache();
}
