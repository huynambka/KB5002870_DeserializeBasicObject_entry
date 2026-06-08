using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPPersistedObjectCollectionCache
{
	private class DirtiableListOfGuids
	{
		private bool isDirty;

		private List<Guid> ids;

		public bool IsDirty
		{
			get
			{
				return isDirty;
			}
			set
			{
				isDirty = value;
			}
		}

		public List<Guid> Ids
		{
			get
			{
				if (!IsDirty)
				{
					return ids;
				}
				return null;
			}
			set
			{
				ids = value;
			}
		}

		public DirtiableListOfGuids(List<Guid> ids)
		{
			Ids = ids;
			IsDirty = false;
		}
	}

	private static SPVolatileCache<Type, SPVolatileCache<Guid, DirtiableListOfGuids>> s_ChildCollectionCache = new SPVolatileCache<Type, SPVolatileCache<Guid, DirtiableListOfGuids>>();

	private static SPVolatileCache<Type, SPVolatileCache<Guid, DirtiableListOfGuids>> s_DependencyCollectionCache = new SPVolatileCache<Type, SPVolatileCache<Guid, DirtiableListOfGuids>>();

	private static SPPersistedObjectDerivedCollectionCache s_ContainerFieldsCollectionCache = new SPPersistedObjectDerivedCollectionCache();

	private static object s_cacheLock = new object();

	internal static SPCachePerformanceProvider s_CollectionCacheProvider = new SPCachePerformanceProvider();

	private static readonly Guid s_SPEED_ConfigDB_invalidateMemoryCollectionCacheOnInterveningUpdate = new Guid("D5B48BC7-6CC5-4259-935E-9FE599A8A6DD");

	private static readonly bool r_webAppCachingEnabled = true;

	internal static string CacheDirectory => SPAdministrationServiceUtilities.ConfigurationCacheDirectoryPath + "ObjectCollection\\";

	internal static string CollectionCacheFileExtension => ".rsv";

	internal static string DisableFileCacheFlag => "Disabled";

	internal static string PermanentlyDisableFileCacheFlag => "PermanentlyDisabled";

	internal static bool FileCacheEnabled
	{
		get
		{
			if (!File.Exists(Path.Combine(CacheDirectory, DisableFileCacheFlag)))
			{
				return !File.Exists(Path.Combine(CacheDirectory, PermanentlyDisableFileCacheFlag));
			}
			return false;
		}
		set
		{
			using (SecurityContext.RevertToSelf())
			{
				bool flag = File.Exists(Path.Combine(CacheDirectory, DisableFileCacheFlag));
				bool flag2 = File.Exists(Path.Combine(CacheDirectory, PermanentlyDisableFileCacheFlag));
				if (value && flag && !flag2)
				{
					ULS.SendTraceTag(6563276u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.set_FileCacheEnabled: Enabling collection file cache.");
					try
					{
						DeleteCollectionCacheFiles();
						SPServer.DeleteFileOrDirectory(new FileInfo(Path.Combine(CacheDirectory, DisableFileCacheFlag)));
						return;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6686723u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache: Cannot enabled file cache. Exception: {0}", ex);
						return;
					}
				}
				if (value || flag)
				{
					return;
				}
				ULS.SendTraceTag(6686724u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.set_FileCacheEnabled: Disabling collection file cache and delete all cache files.");
				try
				{
					EnsureCacheDirectoryExists();
					DeleteCollectionCacheFiles();
					using FileStream fileStream = SPServer.OpenFile(new FileInfo(Path.Combine(CacheDirectory, DisableFileCacheFlag)), forWriting: true);
					fileStream.Flush();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(6686725u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache: Cannot disable file cache. Exception: {0}", ex2);
				}
			}
		}
	}

	internal static bool UseGetCollectionQueriesCTE
	{
		get
		{
			if (SPConfigurationDatabase.Local != null)
			{
				return SPConfigurationDatabase.Local.SupportsGetCollectionQueriesCTE;
			}
			return false;
		}
	}

	public static SPPersistedObjectDerivedCollectionCache ContainerFieldsCollectionCache => s_ContainerFieldsCollectionCache;

	internal static bool WebAppCachingEnabled
	{
		get
		{
			if (r_webAppCachingEnabled)
			{
				return SPGlobal.IsSPO;
			}
			return false;
		}
	}

	public static void EnsureCacheDirectoryExists()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(CacheDirectory);
		if (!directoryInfo.Exists)
		{
			try
			{
				SPServer.CreateDirectory(CacheDirectory, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6686726u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Cannot create collection cache folder. Exception: {0}", ex);
			}
		}
	}

	public static List<Guid> Get<T>(SPPersistedObjectCollection<T> collection) where T : SPPersistedObject
	{
		return Get(collection, checkInMemoryCache: true, checkFileSystemCache: true, checkDatabase: true, updateMemoryCache: true);
	}

	public static void SetCacheState(SPConfigurationDatabase configDb, bool enabled)
	{
		if (enabled && SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
		{
			SPPersistedObjectDerivedCollectionCache.RefreshDerivedMemoryCaches(configDb);
		}
		else
		{
			SPPersistedObjectDerivedCollectionCache.ClearDerivedMemoryCaches();
		}
	}

	public static bool DerivedCollectionCacheEnabled(SPConfigurationDatabase configDb)
	{
		bool result = false;
		if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
		{
			List<SPPersistedObjectContainerFields> objectContainerFields = null;
			List<SPPersistedObjectContainerFields> objectContainerFieldsById = null;
			Dictionary<Guid, SPPersistedObjectContainerFields> objectContainerFieldsByIdDict = null;
			List<SPPersistedObjectDependencyRecord> dependencyRecords = null;
			SPPersistedObjectClassDictionary classDict = null;
			if (SPPersistedObjectDerivedCollectionCache.FetchDerivedMemoryCaches(configDb, out objectContainerFields, out objectContainerFieldsById, out objectContainerFieldsByIdDict, out dependencyRecords, out classDict))
			{
				result = true;
			}
		}
		return result;
	}

	public static bool TrustDerivedCollectionCacheEnabled(SPConfigurationDatabase configDb)
	{
		if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh && !SPConfigurationDatabase.FailedLastRefreshInThisProcess)
		{
			return DerivedCollectionCacheEnabled(configDb);
		}
		return false;
	}

	public static bool ValidateDerivedCollectionCacheUpdateEnabled(SPConfigurationDatabase configDb)
	{
		if (SPConfigurationDatabaseDebuggingSettings.ValidateDerivedCollectionCacheUpdate && !SPConfigurationDatabase.FailedLastRefreshInThisProcess)
		{
			return DerivedCollectionCacheEnabled(configDb);
		}
		return false;
	}

	internal static List<Guid> Get<T>(SPPersistedObjectCollection<T> collection, bool checkInMemoryCache, bool checkFileSystemCache, bool checkDatabase, bool updateMemoryCache) where T : SPPersistedObject
	{
		return Get(collection.Parent, collection.CollectionType, typeof(T), checkInMemoryCache, checkFileSystemCache, checkDatabase, updateMemoryCache, returnEmptyCollection: true);
	}

	internal static List<Guid> Get(SPPersistedObject collectionParentObject, SPPersistedObjectCollectionType collectionType, Type collectionMemberType, bool checkInMemoryCache, bool checkFileSystemCache, bool checkDatabase, bool updateMemoryCache, bool returnEmptyCollection)
	{
		SPVolatileCache<Guid, DirtiableListOfGuids> sPVolatileCache = null;
		List<Guid> list = null;
		try
		{
			switch (collectionType)
			{
			case SPPersistedObjectCollectionType.Children:
				sPVolatileCache = s_ChildCollectionCache[collectionMemberType];
				break;
			case SPPersistedObjectCollectionType.Dependency:
				sPVolatileCache = s_DependencyCollectionCache[collectionMemberType];
				break;
			}
			ULS.SendTraceTag(6686727u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.Get: object type={0}, parent=[{1}], memberType={2}", collectionMemberType, collectionParentObject, collectionMemberType.FullName);
			bool flag = false;
			bool flag2 = false;
			SPConfigurationDatabase sPConfigurationDatabase = collectionParentObject.ConfigurationDatabase;
			if (sPConfigurationDatabase == null)
			{
				ULS.SendTraceTag(17945986u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.Get: Parent object ConfigurationDatabase member is null. Stack Trace: {0}", SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium));
				if (!SPFarm.IsBeingCreated)
				{
					ULS.SendTraceTag(17945987u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.Get: Attempting to fall back to SPConfigurationDatabase.Local.");
					sPConfigurationDatabase = SPConfigurationDatabase.Local;
				}
				if (sPConfigurationDatabase == null)
				{
					ULS.SendTraceTag(17945988u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectCollectionCache.Get: Exiting because configDb is still null.");
					goto IL_0524;
				}
			}
			if (!SPTypeSerializer.s_TypeGuidMap.ContainsKey(collectionMemberType.GUID))
			{
				SPTypeSerializer.s_TypeGuidMap[collectionMemberType.GUID] = collectionMemberType;
			}
			if (checkInMemoryCache && sPVolatileCache != null)
			{
				s_CollectionCacheProvider.IncrementMemoryCacheCounter();
				DirtiableListOfGuids dirtiableListOfGuids = sPVolatileCache[collectionParentObject.Id];
				if (dirtiableListOfGuids != null)
				{
					flag = dirtiableListOfGuids.IsDirty;
					list = dirtiableListOfGuids.Ids;
					if (list != null)
					{
						if (!flag)
						{
							ULS.SendTraceTag(6686728u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.Get: memory cache hit. objectIDs count={0}", list.Count);
							updateMemoryCache = false;
						}
						else
						{
							ULS.SendTraceTag(16921177u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Skipping collection cache because the value is dirty for {0}:{1}:{2}", collectionType, collectionMemberType, collectionParentObject.Id);
						}
					}
				}
			}
			bool flag3 = false;
			bool flag4 = false;
			if (checkFileSystemCache && (list == null || flag))
			{
				if (FileCacheEnabled)
				{
					if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
					{
						flag3 = true;
						list = GetFromContainerCache(sPConfigurationDatabase, collectionType, collectionParentObject.Id, collectionMemberType.GUID);
						ULS.SendTraceTag(17945989u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.Get: got collection cache result for {0} with parent {1} [{2}] and type {3} [{4}]. objectIDs count={5}, objectIDs is {6}.", collectionType, collectionParentObject.Id, collectionParentObject.GetType().FullName, collectionMemberType.GUID, collectionMemberType.FullName, list?.Count ?? 0, (list == null) ? "null" : "not null");
					}
					else
					{
						list = null;
					}
					if (!flag && !SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
					{
						FileInfo fileInfo = GetFileInfo(collectionType, collectionParentObject.Id, collectionMemberType);
						if (fileInfo != null && fileInfo.Exists)
						{
							s_CollectionCacheProvider.IncrementFileCacheCounter();
							List<Guid> list2 = FetchObjectCollectionFromFile(fileInfo);
							if (list2 != null)
							{
								flag4 = true;
								ULS.SendTraceTag(6686729u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.Get: look up file ({0}). objectIDs count={1}", GetFileInfo(collectionType, collectionParentObject.Id, collectionMemberType).Name, list2.Count);
								if (list != null && SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
								{
									TraceCollectionComparison(collectionParentObject.Id, collectionParentObject.ToString(), collectionType, collectionMemberType, list, "derived", list2, "file");
								}
								list = list2;
							}
							else
							{
								list = null;
							}
						}
					}
				}
				else
				{
					list = null;
				}
			}
			bool flag5 = list == null;
			if (checkDatabase && (flag5 || ((!checkFileSystemCache || !flag3) && (!checkInMemoryCache || flag)) || (!flag4 && SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && !TrustDerivedCollectionCacheEnabled(sPConfigurationDatabase)) || SPConfigurationDatabaseDebuggingSettings.ValidateDerivedCollectionCacheQuery))
			{
				List<Guid> list3 = null;
				try
				{
					flag2 = true;
					list3 = FetchObjectCollectionFromDatabase(sPConfigurationDatabase, collectionType, collectionParentObject.Id, collectionMemberType.GUID);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17945990u, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Monitorable, "SPPersistedObjectCollectionCache.Get: Database query for {0} failed: Exception {1}", GetFileInfo(collectionType, collectionParentObject.Id, collectionMemberType).Name, ex);
					list3 = null;
				}
				bool flag6 = TraceCollectionComparison(collectionParentObject.Id, collectionParentObject.ToString(), collectionType, collectionMemberType, list, "file", list3, "DB");
				if (checkDatabase && list3 != null && (flag5 || !flag3 || !TrustDerivedCollectionCacheEnabled(sPConfigurationDatabase)))
				{
					list = list3;
				}
				if (flag2 && list3 == null)
				{
					updateMemoryCache = false;
				}
				if (list3 != null && list3.Count > 0 && FileCacheEnabled)
				{
					ULS.SendTraceTag(6686730u, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.Get: got SQL result. objectIDs count={0}", list3.Count);
					ULSTraceLevel level = (SPSecurity.CurrentProcessIsWebServer() ? ULSTraceLevel.High : ULSTraceLevel.Medium);
					if (flag2)
					{
						ULS.SendTraceTag(6563278u, ULSCat.msoulscat_WSS_ConfigDB, level, "SPPersistedObjectCollectionCache: Missed memory and file cache, falling back to SQL query. CollectionType={0}, ObjectType={1}, CollectionParentId={2}, Object Count={3}, Stack={4}", collectionType, collectionMemberType, collectionParentObject.Id, list3.Count, SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigDB, level));
					}
					if (!flag6 && !SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
					{
						PutObjectCollectionToFile(GetFileInfo(collectionType, collectionParentObject.Id, collectionMemberType), list3);
					}
				}
			}
			goto IL_0524;
			IL_0524:
			if (list != null)
			{
				if (updateMemoryCache)
				{
					Set(collectionParentObject, collectionType, collectionMemberType, list);
				}
			}
			else
			{
				if (flag2)
				{
					ULS.SendTraceTag(6686731u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.Get: cannot get result from SQL or file cache: Stack trace: {0}.", SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium));
				}
				else
				{
					ULS.SendTraceTag(17945996u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.Get: cannot get result from cache: Stack trace: {0}.", SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium));
				}
				if (returnEmptyCollection)
				{
					list = new List<Guid>();
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(17945997u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache.Get: Hit exception while retrieving collection: {0}.", ex2);
			throw;
		}
		return list;
	}

	private static bool TraceCollectionComparison(Guid collectionParentObjectId, string collectionParentObjectName, SPPersistedObjectCollectionType collectionType, Type collectionMemberType, List<Guid> leftList, string leftName, List<Guid> rightList, string rightName)
	{
		bool result = false;
		if (leftList != null && rightList != null)
		{
			if (CompareObjectIdListEqual(leftList, rightList, equateNullAndEmpty: true))
			{
				result = true;
				ULS.SendTraceTag(17945991u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache: {0} and {1} match for {2}.", leftName, rightName, GetFileInfo(collectionType, collectionParentObjectId, collectionMemberType).Name);
			}
			else
			{
				ULS.SendTraceTag(17945992u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache: Detected mismatch for {0} collection for object {1} [{2}] of type {3}, {4} has {5} records and {6} has {7} records. StackTrace: {8}", collectionType, collectionParentObjectId, collectionParentObjectName, collectionMemberType.FullName, leftName, leftList?.Count ?? 0, rightName, rightList?.Count ?? 0, SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium));
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium))
				{
					List<Guid> list;
					List<Guid> list2;
					if (leftList == null)
					{
						list = new List<Guid>();
						list2 = rightList;
					}
					else if (rightList == null)
					{
						list = leftList;
						list2 = new List<Guid>();
					}
					else
					{
						list = new List<Guid>(leftList.Except(rightList));
						list2 = new List<Guid>(rightList.Except(leftList));
					}
					foreach (Guid item in list)
					{
						ULS.SendTraceTag(17945993u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache: Detected mismatch for collection file name: [{0}]: {1} has [{2}] but {3} does not.", GetFileInfo(collectionType, collectionParentObjectId, collectionMemberType).Name, leftName, item, rightName);
					}
					foreach (Guid item2 in list2)
					{
						ULS.SendTraceTag(17945994u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache: Detected mismatch for collection file name: [{0}]: {1} has [{2}] but {3} does not.", GetFileInfo(collectionType, collectionParentObjectId, collectionMemberType).Name, rightName, item2, leftName);
					}
				}
				ULS.SendTraceTag(17945995u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache: {0} and {1} mismatch for {2}: {0} count is {3} and {1} count is {4}.", leftName, rightName, GetFileInfo(collectionType, collectionParentObjectId, collectionMemberType).Name, leftList?.Count ?? 0, rightList?.Count ?? 0);
			}
		}
		return result;
	}

	internal static List<Guid> GetFromContainerCache(SPConfigurationDatabase configDb, SPPersistedObjectCollectionType collectionType, Guid parentId, Guid classId)
	{
		List<Guid> result = null;
		Type type = SPTypeSerializer.s_TypeGuidMap[classId];
		if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
		{
			ULS.SendTraceTag(17945998u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.GetFromContainerCache:  Checking container cache for collection type={0}, parent=[{1}], class=[{2} [{3}]]", collectionType, parentId, (type == null) ? "" : type.FullName, classId);
			switch (collectionType)
			{
			case SPPersistedObjectCollectionType.Children:
				result = SPPersistedObjectDerivedCollectionCache.GetChildCollection(configDb, parentId, classId);
				break;
			case SPPersistedObjectCollectionType.Dependency:
				result = SPPersistedObjectDerivedCollectionCache.GetDependencyCollection(configDb, parentId, classId);
				break;
			}
		}
		else
		{
			ULS.SendTraceTag(17945999u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.GetFromContainerCache: Skipping container cache check for collection type={0}, parent=[{1}], class=[{2} [{3}]] since we are not set up to trust it.", collectionType, parentId, (type == null) ? "" : type.FullName, classId);
		}
		return result;
	}

	public static void Set<T>(SPPersistedObjectCollection<T> collection, List<Guid> list) where T : SPPersistedObject
	{
		Set(collection.Parent, collection.CollectionType, typeof(T), list);
	}

	internal static void Set(SPPersistedObject collectionParentObject, SPPersistedObjectCollectionType collectionType, Type collectionMemberType, List<Guid> list)
	{
		ULS.SendTraceTag(6686732u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.Set: object type={0}, parent={1}, memberType={2}, objectIDs count={3}", collectionMemberType, collectionParentObject, collectionMemberType.FullName, list.Count);
		SPVolatileCache<Guid, DirtiableListOfGuids> sPVolatileCache = null;
		switch (collectionType)
		{
		case SPPersistedObjectCollectionType.Children:
			sPVolatileCache = s_ChildCollectionCache[collectionMemberType];
			break;
		case SPPersistedObjectCollectionType.Dependency:
			sPVolatileCache = s_DependencyCollectionCache[collectionMemberType];
			break;
		}
		if (sPVolatileCache == null)
		{
			sPVolatileCache = new SPVolatileCache<Guid, DirtiableListOfGuids>();
			switch (collectionType)
			{
			case SPPersistedObjectCollectionType.Children:
				s_ChildCollectionCache[collectionMemberType] = sPVolatileCache;
				break;
			case SPPersistedObjectCollectionType.Dependency:
				s_DependencyCollectionCache[collectionMemberType] = sPVolatileCache;
				break;
			}
		}
		sPVolatileCache[collectionParentObject.Id] = new DirtiableListOfGuids(list);
		s_CollectionCacheProvider.IncrementMemoryUpdateCounter();
	}

	public static void Clear()
	{
		Clear(invalidateFileCache: true);
	}

	public static void Clear(bool invalidateFileCache)
	{
		ULS.SendTraceTag(6563279u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache: Clearing config collection caches, invalidateFileCache={0}.{1}", invalidateFileCache, invalidateFileCache ? SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium) : string.Empty);
		using (new SPLoggingLockTag(7399300u, s_cacheLock))
		{
			s_DependencyCollectionCache.Clear();
			s_ChildCollectionCache.Clear();
			s_CollectionCacheProvider.IncrementCacheClearCounter();
		}
		SPPersistedObjectDerivedCollectionCache.ClearDerivedMemoryCaches();
		if (!invalidateFileCache)
		{
			return;
		}
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				DeleteCollectionCacheFiles();
				SPPersistedObjectDerivedCollectionCache.DeleteCollectionCacheFiles();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6563280u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache: Clear config collection file cache failed. {0}", ex);
		}
	}

	public static FileInfo GetFileInfo<T>(SPPersistedObjectCollection<T> collection) where T : SPPersistedObject
	{
		FileInfo result = null;
		if (collection != null && collection.Parent != null)
		{
			SPConfigurationDatabase configurationDatabase = collection.Parent.ConfigurationDatabase;
			if (configurationDatabase != null)
			{
				result = GetFileInfo(collection.CollectionType, collection.Parent.Id, typeof(T));
			}
		}
		return result;
	}

	public static FileInfo GetFileInfo(SPPersistedObjectCollectionType collectionType, Guid collectionParentId, Type objectType)
	{
		return GetFileInfo(collectionType, collectionParentId, objectType.GUID);
	}

	public static FileInfo GetFileInfo(SPPersistedObjectCollectionType collectionType, Guid collectionParentId, Guid objectTypeGuid)
	{
		return new FileInfo(Path.Combine(CacheDirectory, string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}{3}", objectTypeGuid, collectionParentId, collectionType, CollectionCacheFileExtension)));
	}

	public static bool TryParseFileInfo(FileInfo collectionFileInfo, out SPPersistedObjectCollectionType collectionType, out Guid collectionParentId, out Guid objectTypeGuid)
	{
		collectionType = SPPersistedObjectCollectionType.Children;
		collectionParentId = Guid.Empty;
		objectTypeGuid = Guid.Empty;
		if (collectionFileInfo == null)
		{
			return false;
		}
		if (collectionFileInfo == null || string.IsNullOrEmpty(collectionFileInfo.Name) || !CollectionCacheFileExtension.Equals(collectionFileInfo.Extension, StringComparison.InvariantCultureIgnoreCase))
		{
			return false;
		}
		try
		{
			string[] array = Path.GetFileNameWithoutExtension(collectionFileInfo.Name).Split("_".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			if (array != null && array.Length == 3)
			{
				objectTypeGuid = Guid.Parse(array[0]);
				collectionParentId = Guid.Parse(array[1]);
				collectionType = (SPPersistedObjectCollectionType)Enum.Parse(typeof(SPPersistedObjectCollectionType), array[2]);
				return true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6563281u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache.TryParseFileInfo: exception: {0}", ex);
		}
		return false;
	}

	public static void RefreshCache(SPConfigurationDatabase configDb)
	{
		if (configDb == null)
		{
			ULS.SendTraceTag(6563282u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache.RefreshCache: null parameter 'configDb'.");
			return;
		}
		if (!FileCacheEnabled)
		{
			ULS.SendTraceTag(6563283u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.RefreshCache: skipping refresh file cache due to file cache not enabled.");
			return;
		}
		if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
		{
			ULS.SendTraceTag(17946000u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.RefreshCache: skipping refresh file cache since derived collection cache is enabled.");
			return;
		}
		using (new SPMonitoredScope("Refreshing object collection file cache.", TraceSeverity.Medium))
		{
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(CacheDirectory);
				if (directoryInfo != null && directoryInfo.Exists)
				{
					FileInfo[] files = directoryInfo.GetFiles("*" + CollectionCacheFileExtension);
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					FileInfo[] array = files;
					foreach (FileInfo fileInfo in array)
					{
						try
						{
							num++;
							if (TryParseFileInfo(fileInfo, out var collectionType, out var collectionParentId, out var objectTypeGuid))
							{
								SPPersistedObject sPPersistedObject = configDb.GetObject(collectionParentId);
								if (sPPersistedObject == null)
								{
									SPServer.DeleteFileOrDirectory(fileInfo);
									continue;
								}
								if (collectionType == SPPersistedObjectCollectionType.Children)
								{
									num2++;
								}
								else
								{
									num3++;
								}
								List<Guid> objectIds = null;
								if (fileInfo != null && fileInfo.Exists)
								{
									objectIds = FetchObjectCollectionFromFile(fileInfo);
								}
								List<Guid> list = FetchObjectCollectionFromDatabase(configDb, collectionType, collectionParentId, objectTypeGuid);
								if (list != null && !CompareObjectIdListEqual(list, objectIds, equateNullAndEmpty: false))
								{
									if (list.Count > 0)
									{
										PutObjectCollectionToFile(fileInfo, list);
									}
									else
									{
										SPServer.DeleteFileOrDirectory(fileInfo);
									}
								}
							}
							else
							{
								ULS.SendTraceTag(6563284u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache.RefreshCache: Skipping unrecognized object collection file name: {0}", fileInfo.FullName);
							}
						}
						catch (IOException ex)
						{
							ULS.SendTraceTag(6563285u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache.RefreshCache: Skipping the file {0} due to IOException: {1}", fileInfo.FullName, ex.Message);
						}
					}
					ULS.SendTraceTag(8217352u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.RefreshCache: Processed {0} collection files.Child collection count={1};Dependency collection count={2}.", num, num2, num3);
				}
				else
				{
					ULS.SendTraceTag(6563286u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.RefreshCache: cache folder doesn't exist. it should be at {0}", CacheDirectory);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(6563287u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Exception in SPPersistedObjectCollectionCache.RefreshCache. Exception message :{0}", ex2.Message);
				throw;
			}
		}
	}

	public static void InvalidateCache(SPPersistedObject obj, bool updateFileCache, bool justDirtyCollections)
	{
		if (obj == null)
		{
			ULS.SendTraceTag(6563292u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.InvalidateCache: null parameter obj.");
		}
		else
		{
			InvalidateCache(obj.PersistedStoreProvider as SPConfigurationDatabase, obj.Id, obj.GetType(), SPPersistedObjectChangeEvent.Create, updateFileCache, justDirtyCollections);
		}
	}

	public static void InvalidateCache(SPConfigurationDatabase configDb, Guid objectId, Type objectType, SPPersistedObjectChangeEvent changeType, bool updateFileCache, bool justDirtyCollections)
	{
		if (configDb == null || objectId == Guid.Empty || (objectType == null && changeType != SPPersistedObjectChangeEvent.Delete))
		{
			ULS.SendTraceTag(6563298u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.InvalidateCache: invalid parameter configDb={0}, objectId={1}, objectType={2}", configDb, objectId, objectType);
			return;
		}
		ULS.SendTraceTag(16921178u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.InvalidateCache: Parameters configDb={0}, objectId={1}, objectType={2}, changeType={3}, updateFileCache={4}, justDirtyCollections={5}", configDb, objectId, objectType, changeType, updateFileCache, justDirtyCollections);
		using (new SPLoggingLockTag(7399302u, s_cacheLock))
		{
			TraceSeverity traceLevel = (justDirtyCollections ? TraceSeverity.Verbose : TraceSeverity.Medium);
			using (new SPMonitoredScope("Updating collection file cache.", traceLevel))
			{
				Dictionary<FileInfo, List<Guid>> dictionary = new Dictionary<FileInfo, List<Guid>>();
				if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
				{
					UpdateCollectionCacheForObject(configDb, SPPersistedObjectCollectionType.Children, objectId, objectType, changeType, dictionary, justDirtyCollections);
					UpdateCollectionCacheForObject(configDb, SPPersistedObjectCollectionType.Dependency, objectId, objectType, changeType, dictionary, justDirtyCollections);
				}
				else
				{
					UpdateChildCollectionCacheForObject(configDb, objectId, objectType, changeType, dictionary, justDirtyCollections);
					UpdateDependencyCollectionCacheForObject(configDb, objectId, objectType, changeType, dictionary, justDirtyCollections);
				}
				if (!FileCacheEnabled || !updateFileCache || SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
				{
					return;
				}
				foreach (KeyValuePair<FileInfo, List<Guid>> item in dictionary)
				{
					PutObjectCollectionToFile(item.Key, item.Value);
				}
			}
		}
	}

	public static void GetPerfCounters(out long memoryReadCount, out long fileReadCount, out long dbReadCount, out long cacheClearCount, out long memoryWriteCount, out long fileWriteCount)
	{
		memoryReadCount = s_CollectionCacheProvider.GetMemoryCacheCounter();
		fileReadCount = s_CollectionCacheProvider.GetFileCacheCounter();
		dbReadCount = s_CollectionCacheProvider.GetDBReadCounter();
		cacheClearCount = s_CollectionCacheProvider.GetCacheClearCounter();
		memoryWriteCount = s_CollectionCacheProvider.GetMemoryUpdateCounter();
		fileWriteCount = s_CollectionCacheProvider.GetFileUpdateCounter();
	}

	public static void RefreshDirtyCollections(SPConfigurationDatabase configDb)
	{
		using (new SPLoggingLockTag(16921179u, s_cacheLock))
		{
			using (new SPMonitoredScope("Refreshing dirty collections", TraceSeverity.Medium))
			{
				if (SPPersistedObjectDerivedCollectionCache.RefreshDerivedMemoryCaches(configDb) && !SPKillSwitch.IsActivated(s_SPEED_ConfigDB_invalidateMemoryCollectionCacheOnInterveningUpdate, "03/12/2016", "invalidateMemoryCollectionCacheOnInterveningUpdate") && TrustDerivedCollectionCacheEnabled(configDb))
				{
					ULS.SendTraceTag(18429698u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.RefreshDirtyCollections(): detected intervening update to collection cache file, dirtying all in-memory collection caches.");
					DirtyCollections(configDb, SPPersistedObjectCollectionType.Children);
					DirtyCollections(configDb, SPPersistedObjectCollectionType.Dependency);
				}
				RefreshDirtyCollections(configDb, SPPersistedObjectCollectionType.Children);
				RefreshDirtyCollections(configDb, SPPersistedObjectCollectionType.Dependency);
			}
		}
	}

	public static void DirtyAllCollections(SPConfigurationDatabase configDb)
	{
		using (new SPLoggingLockTag(17946001u, s_cacheLock))
		{
			using (new SPMonitoredScope("Dirtying all collections", TraceSeverity.Medium))
			{
				SPPersistedObjectDerivedCollectionCache.RefreshDerivedMemoryCaches(configDb);
				DirtyCollections(configDb, SPPersistedObjectCollectionType.Children);
				DirtyCollections(configDb, SPPersistedObjectCollectionType.Dependency);
			}
		}
	}

	private static List<Guid> FetchObjectCollectionFromDatabase(SPConfigurationDatabase configDb, SPPersistedObjectCollectionType collectionType, Guid collectionParentId, Guid objectTypeGuid)
	{
		List<Guid> list = new List<Guid>();
		if (configDb == null || collectionParentId == Guid.Empty || objectTypeGuid == Guid.Empty)
		{
			ULS.SendTraceTag(6563328u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.FetchObjectCollectionFromDatabase: invalid parameter configDb={0}, collectionParentId={1}, objectTypeGuid={2}", configDb, collectionParentId, objectTypeGuid);
			return list;
		}
		SPMonitoredScope scope;
		using (scope = new SPMonitoredScope(TaggingUtilities.ReserveTag(18127040u), ULSCat.msoulscat_WSS_ConfigDB, TraceSeverity.Medium, "Fetch collection from DB", new SPCPUCycleCounter()))
		{
			s_CollectionCacheProvider.IncrementDBReadCounter();
			switch (collectionType)
			{
			case SPPersistedObjectCollectionType.Children:
			{
				using (SPSqlCommand sPSqlCommand2 = (UseGetCollectionQueriesCTE ? SPStoredProceduresConfig.proc_getObjectsByBaseClass_CTE(objectTypeGuid, collectionParentId) : SPStoredProceduresConfig.proc_getObjectsByBaseClass(objectTypeGuid, collectionParentId)))
				{
					using SqlDataReader sqlDataReader2 = configDb.SqlSession.ExecuteReader(sPSqlCommand2, retryForDeadLock: true);
					while (sqlDataReader2.Read())
					{
						list.Add(sqlDataReader2.GetGuid(0));
					}
				}
				break;
			}
			case SPPersistedObjectCollectionType.Dependency:
			{
				using (SPSqlCommand sPSqlCommand = (UseGetCollectionQueriesCTE ? SPStoredProceduresConfig.proc_getDependentObjectsByBaseClass_CTE(objectTypeGuid, collectionParentId) : SPStoredProceduresConfig.proc_getDependentObjectsByBaseClass(objectTypeGuid, collectionParentId)))
				{
					using SqlDataReader sqlDataReader = configDb.SqlSession.ExecuteReader(sPSqlCommand, retryForDeadLock: true);
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetGuid(0));
					}
				}
				break;
			}
			}
		}
		Type type = SPTypeSerializer.s_TypeGuidMap[objectTypeGuid];
		ULSTraceLevel level = ULSTraceLevel.Verbose;
		if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh && !SPConfigurationDatabaseDebuggingSettings.ValidateDerivedCollectionCacheQuery)
		{
			level = ULSTraceLevel.Medium;
		}
		ULS.SendTraceTag(17877138u, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.FetchObjectCollectionFromDatabase: Parameters collectionType={0}, collectionParentId={1}, objectTypeGuid=[{2}][{3}], Object Count={4}, FailedLastRefresh={5} {6}", collectionType, collectionParentId, objectTypeGuid, (type == null) ? "" : type.FullName, list?.Count ?? 0, SPConfigurationDatabase.FailedLastRefreshInThisProcess, SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigDB, level));
		SPPersistedObjectStatisticsProvider.LogSPPersistedObjectStatistic(collectionParentId, objectTypeGuid.ToString(), string.Empty, SPPersistedObjectOperation.FetchCollection, list?.Count ?? 0, scope);
		return list;
	}

	private static List<Guid> FetchObjectCollectionFromFile(FileInfo collectionCacheFileInfo)
	{
		List<Guid> list = null;
		if (collectionCacheFileInfo == null || !collectionCacheFileInfo.Exists)
		{
			ULS.SendTraceTag(6563331u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.FetchObjectCollectionFromFile: non-exist collection cache file={0}, stack={1}", collectionCacheFileInfo, SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium));
			return list;
		}
		int num = 0;
		SPMonitoredScope scope;
		using (scope = new SPMonitoredScope("Fetch collection from File", TraceSeverity.Medium, new SPCPUCycleCounter()))
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					if (collectionCacheFileInfo != null && collectionCacheFileInfo.Exists)
					{
						collectionCacheFileInfo.Refresh();
						if (!collectionCacheFileInfo.Exists)
						{
							return null;
						}
						while (num < SPConstants.MaxFileAccessAttempts >> 1)
						{
							try
							{
								using FileStream fileStream = collectionCacheFileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
								if (fileStream == null)
								{
									continue;
								}
								using (StreamReader streamReader = new StreamReader(fileStream))
								{
									list = new List<Guid>();
									while (!streamReader.EndOfStream)
									{
										string text = streamReader.ReadLine().Trim();
										if (!string.IsNullOrEmpty(text))
										{
											Guid result = Guid.Empty;
											if (!Guid.TryParse(text, out result))
											{
												ULS.SendTraceTag(7148641u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.FetchObjectCollectionFromFile: corrupted line \"{0}\", file={1}, stack={2}", text, collectionCacheFileInfo, SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium));
												list = null;
												break;
											}
											list.Add(result);
										}
									}
								}
								break;
							}
							catch (IOException ex)
							{
								ULS.SendTraceTag(8176064u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.FetchObjectCollectionFromFile() got IOException. Try # {0}. Message: {1}", num, ex.Message);
								Thread.Sleep(SPServer.GetDelay(num));
								num++;
							}
						}
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (FileNotFoundException)
			{
			}
			catch (DirectoryNotFoundException)
			{
			}
			catch (Exception)
			{
				throw;
			}
		}
		if (TryParseFileInfo(collectionCacheFileInfo, out var _, out var collectionParentId, out var objectTypeGuid))
		{
			SPPersistedObjectStatisticsProvider.LogSPPersistedObjectStatistic(collectionParentId, objectTypeGuid.ToString(), string.Empty, SPPersistedObjectOperation.FetchCollectionFromFile, list?.Count ?? 0, scope);
		}
		return list;
	}

	private static void PutObjectCollectionToFile(FileInfo collectionFileInfo, List<Guid> objIds)
	{
		if (collectionFileInfo == null || objIds == null)
		{
			ULS.SendTraceTag(6563332u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.PutObjectCollectionToFile: invalid parameters collectionFileInfo={0}, objIds={1}", collectionFileInfo, objIds);
			return;
		}
		if (!SPSecurity.AdministrationAllowedInCurrentProcess)
		{
			ULS.SendTraceTag(7148642u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.PutObjectCollectionToFile: no-op since current process is not administrative process.");
			return;
		}
		SPMonitoredScope scope;
		using (scope = new SPMonitoredScope("Save object collection to File", TraceSeverity.Medium))
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					EnsureCacheDirectoryExists();
					if (collectionFileInfo != null)
					{
						string fullName = collectionFileInfo.FullName;
						string text = fullName + "_tmp";
						FileInfo fileInfo = new FileInfo(text);
						int num = 0;
						while (num < SPConstants.MaxFileAccessAttempts)
						{
							try
							{
								using FileStream fileStream = fileInfo.Open(FileMode.Create, FileAccess.ReadWrite, FileShare.Delete);
								if (fileStream != null)
								{
									using StreamWriter streamWriter = new StreamWriter(fileStream);
									foreach (Guid objId in objIds)
									{
										streamWriter.WriteLine(objId);
									}
									streamWriter.Flush();
								}
								SPServer.CopyFile(fileInfo, fullName, overwrite: true);
								ULS.SendTraceTag(6563333u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.PutObjectCollectionToFile(...) successed. Updated file {0}, object ID count={1}", fullName, objIds.Count);
							}
							catch (IOException ex)
							{
								ULS.SendTraceTag(7148643u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.PutObjectCollectionToFile(...) got IOException. Try # {0}. Message: {1}", num, ex.Message);
								Thread.Sleep(SPServer.GetDelay(num));
								num++;
								continue;
							}
							finally
							{
								try
								{
									File.Delete(text);
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(17946002u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectCollectionCache.PutObjectCollectionToFile(...) could not delete temp file {0}. Exception: {1}", text, ex2);
								}
							}
							break;
						}
					}
				}
				s_CollectionCacheProvider.IncrementFileUpdateCounter();
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(6563334u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache:PutObjectCollectionToFile: An persisted object collection item could not be added to the configuration file system cache.  The item will be placed in the cache on the next fetch. {0}", ex3.ToString());
			}
		}
		if (TryParseFileInfo(collectionFileInfo, out var _, out var collectionParentId, out var objectTypeGuid))
		{
			SPPersistedObjectStatisticsProvider.LogSPPersistedObjectStatistic(collectionParentId, objectTypeGuid.ToString(), string.Empty, SPPersistedObjectOperation.PutCollectionInFile, objIds.Count, scope);
		}
	}

	private static bool UpdateDependencyCollectionCacheForObject(SPConfigurationDatabase configDb, Guid objectId, Type objectType, SPPersistedObjectChangeEvent changeType, Dictionary<FileInfo, List<Guid>> hotCollections, bool justDirtyCollections)
	{
		bool result = false;
		if (configDb == null || objectId == Guid.Empty || hotCollections == null)
		{
			ULS.SendTraceTag(6563335u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.UpdateDependencyCollectionCacheForObject: invalid parameters configDb={0}, objectId={1}, objectType={2}, changeType={3}, hotCollections={4}", configDb, objectId, objectType, changeType, hotCollections);
			return result;
		}
		TraceSeverity traceLevel = (justDirtyCollections ? TraceSeverity.Verbose : TraceSeverity.Medium);
		using (new SPMonitoredScope("Updating dependency collection file cache.", traceLevel))
		{
			SPVolatileCache<Type, SPVolatileCache<Guid, DirtiableListOfGuids>> sPVolatileCache = s_DependencyCollectionCache;
			if (changeType != SPPersistedObjectChangeEvent.Delete)
			{
				configDb.GetObject(objectId, checkInMemoryCache: true, checkFileSystemCache: true);
			}
			Type[] keys = sPVolatileCache.Keys;
			foreach (Type type in keys)
			{
				if (sPVolatileCache[type] == null)
				{
					continue;
				}
				Guid[] keys2 = sPVolatileCache[type].Keys;
				foreach (Guid guid in keys2)
				{
					if (!(guid == objectId))
					{
						continue;
					}
					sPVolatileCache[type].Invalidate(guid);
					FileInfo fileInfo = GetFileInfo(SPPersistedObjectCollectionType.Dependency, guid, type);
					if (fileInfo.Exists)
					{
						try
						{
							SPServer.DeleteFileOrDirectory(fileInfo);
						}
						catch
						{
							ULS.SendTraceTag(6686733u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Cannot delete file {0} to invalidate file cache, clearing all caches", fileInfo.Name);
							Clear();
						}
					}
				}
			}
			Type[] keys3 = sPVolatileCache.Keys;
			foreach (Type type2 in keys3)
			{
				SPVolatileCache<Guid, DirtiableListOfGuids> sPVolatileCache2 = sPVolatileCache[type2];
				if (sPVolatileCache2 == null)
				{
					continue;
				}
				Guid[] keys4 = sPVolatileCache2.Keys;
				foreach (Guid guid2 in keys4)
				{
					if (justDirtyCollections)
					{
						if (sPVolatileCache2[guid2] != null && CouldDirtyCollection(type2, SPPersistedObjectCollectionType.Dependency))
						{
							sPVolatileCache2[guid2].IsDirty = true;
						}
						continue;
					}
					List<Guid> list = FetchObjectCollectionFromDatabase(configDb, SPPersistedObjectCollectionType.Dependency, guid2, type2.GUID);
					if (list != null)
					{
						ULS.SendTraceTag(8176065u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.UpdateDependencyCollectionCacheForObject: Got {0} objects from DB", list.Count);
						sPVolatileCache2[guid2] = new DirtiableListOfGuids(list);
					}
					result = true;
					FileInfo fileInfo2 = GetFileInfo(SPPersistedObjectCollectionType.Dependency, guid2, type2);
					if (!hotCollections.ContainsKey(fileInfo2))
					{
						hotCollections.Add(fileInfo2, sPVolatileCache2[guid2].Ids);
					}
				}
			}
			return result;
		}
	}

	private static bool UpdateChildCollectionCacheForObject(SPConfigurationDatabase configDb, Guid objectId, Type objectType, SPPersistedObjectChangeEvent changeType, Dictionary<FileInfo, List<Guid>> hotCollections, bool justDirtyCollections)
	{
		bool result = false;
		if (configDb == null || objectId == Guid.Empty || objectType == null || hotCollections == null)
		{
			ULS.SendTraceTag(6563336u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.UpdateChildCollectionCacheForObject: invalid parameters configDb={0}, objectId={1}, objectType={2}, changeType={3}, hotCollections={4}", configDb, objectId, objectType, changeType, hotCollections);
			return result;
		}
		TraceSeverity traceLevel = (justDirtyCollections ? TraceSeverity.Verbose : TraceSeverity.Medium);
		using (new SPMonitoredScope("Updating child collection file cache.", traceLevel))
		{
			SPVolatileCache<Type, SPVolatileCache<Guid, DirtiableListOfGuids>> sPVolatileCache = s_ChildCollectionCache;
			if (changeType != SPPersistedObjectChangeEvent.Delete)
			{
				SPPersistedObject sPPersistedObject = configDb.GetObject(objectId, checkInMemoryCache: true, checkFileSystemCache: true);
				if (sPPersistedObject != null)
				{
					Guid parentId = sPPersistedObject.ParentId;
					if (sPVolatileCache[objectType] == null)
					{
						sPVolatileCache[objectType] = new SPVolatileCache<Guid, DirtiableListOfGuids>();
					}
					Type[] keys = sPVolatileCache.Keys;
					foreach (Type type in keys)
					{
						if (sPVolatileCache[type] == null || (!objectType.Equals(type) && !objectType.IsSubclassOf(type)))
						{
							continue;
						}
						SPVolatileCache<Guid, DirtiableListOfGuids> sPVolatileCache2 = sPVolatileCache[type];
						if (justDirtyCollections)
						{
							if (sPVolatileCache2[parentId] != null)
							{
								sPVolatileCache2[parentId].IsDirty = true;
							}
							continue;
						}
						List<Guid> list = FetchObjectCollectionFromDatabase(configDb, SPPersistedObjectCollectionType.Children, parentId, type.GUID);
						if (list != null)
						{
							ULS.SendTraceTag(8176066u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.UpdateChildCollectionCacheForObject: Got {0} objects from DB", list.Count);
							result = true;
							FileInfo fileInfo = GetFileInfo(SPPersistedObjectCollectionType.Children, parentId, type);
							if (!hotCollections.ContainsKey(fileInfo))
							{
								hotCollections.Add(fileInfo, null);
							}
							hotCollections[fileInfo] = list;
						}
						else
						{
							list = new List<Guid>();
						}
						sPVolatileCache[type][parentId] = new DirtiableListOfGuids(list);
					}
				}
			}
			else
			{
				Type[] keys2 = sPVolatileCache.Keys;
				foreach (Type type2 in keys2)
				{
					if (sPVolatileCache[type2] == null || (!objectType.Equals(type2) && !objectType.IsSubclassOf(type2)))
					{
						continue;
					}
					Guid[] keys3 = sPVolatileCache[type2].Keys;
					foreach (Guid guid in keys3)
					{
						if (sPVolatileCache[type2][guid] != null && sPVolatileCache[type2][guid].Ids != null && sPVolatileCache[type2][guid].Ids.Contains(objectId))
						{
							List<Guid> list2 = new List<Guid>(sPVolatileCache[type2][guid].Ids);
							list2.Remove(objectId);
							sPVolatileCache[type2][guid] = new DirtiableListOfGuids(list2);
							result = true;
							FileInfo fileInfo2 = GetFileInfo(SPPersistedObjectCollectionType.Children, guid, type2);
							if (!hotCollections.ContainsKey(fileInfo2))
							{
								hotCollections.Add(fileInfo2, null);
							}
							hotCollections[fileInfo2] = sPVolatileCache[type2][guid].Ids;
						}
					}
				}
			}
		}
		return result;
	}

	private static bool UpdateCollectionCacheForObject(SPConfigurationDatabase configDb, SPPersistedObjectCollectionType collectionType, Guid objectId, Type objectType, SPPersistedObjectChangeEvent changeType, Dictionary<FileInfo, List<Guid>> hotCollections, bool justDirtyCollections)
	{
		bool result = false;
		if (configDb == null || objectId == Guid.Empty || (objectType == null && changeType != SPPersistedObjectChangeEvent.Delete && collectionType != SPPersistedObjectCollectionType.Dependency) || hotCollections == null)
		{
			ULS.SendTraceTag(17946003u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.UpdateCollectionCacheForObject: invalid parameters configDb={0}, collectionType={1}, objectId={2}, objectType={3}, changeType={4}, hotCollections={5}", configDb, collectionType, objectId, objectType, changeType, hotCollections);
			return result;
		}
		TraceSeverity traceLevel = (justDirtyCollections ? TraceSeverity.Verbose : TraceSeverity.Medium);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Updating {0} collection cache.", new object[1] { collectionType }), traceLevel))
		{
			SPVolatileCache<Type, SPVolatileCache<Guid, DirtiableListOfGuids>> sPVolatileCache = ((collectionType == SPPersistedObjectCollectionType.Children) ? s_ChildCollectionCache : s_DependencyCollectionCache);
			if (collectionType == SPPersistedObjectCollectionType.Children && changeType != SPPersistedObjectChangeEvent.Delete)
			{
				SPPersistedObject sPPersistedObject = configDb.GetObject(objectId, checkInMemoryCache: true, checkFileSystemCache: true);
				if (sPPersistedObject != null)
				{
					Guid parentId = sPPersistedObject.ParentId;
					if (sPVolatileCache[objectType] == null)
					{
						sPVolatileCache[objectType] = new SPVolatileCache<Guid, DirtiableListOfGuids>();
					}
					Type[] keys = sPVolatileCache.Keys;
					foreach (Type type in keys)
					{
						if (sPVolatileCache[type] == null || (!objectType.Equals(type) && !objectType.IsSubclassOf(type)))
						{
							continue;
						}
						SPVolatileCache<Guid, DirtiableListOfGuids> sPVolatileCache2 = sPVolatileCache[type];
						if (justDirtyCollections)
						{
							if (sPVolatileCache2[parentId] != null && CouldDirtyCollection(type, collectionType))
							{
								sPVolatileCache2[parentId].IsDirty = true;
							}
						}
						else
						{
							if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
							{
								continue;
							}
							List<Guid> list = FetchObjectCollectionFromDatabase(configDb, collectionType, parentId, type.GUID);
							if (list != null)
							{
								ULS.SendTraceTag(17946004u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.UpdateCollectionCacheForObject: Got {0} objects from DB", list.Count);
								result = true;
								FileInfo fileInfo = GetFileInfo(collectionType, parentId, type);
								if (!hotCollections.ContainsKey(fileInfo))
								{
									hotCollections.Add(fileInfo, null);
								}
								hotCollections[fileInfo] = list;
							}
							else
							{
								list = new List<Guid>();
							}
							sPVolatileCache[type][parentId] = new DirtiableListOfGuids(list);
						}
					}
				}
			}
			else
			{
				Type[] keys2 = sPVolatileCache.Keys;
				foreach (Type type2 in keys2)
				{
					if (sPVolatileCache[type2] == null || (changeType != SPPersistedObjectChangeEvent.Delete && objectType != null && !objectType.Equals(type2) && !objectType.IsSubclassOf(type2)))
					{
						continue;
					}
					if (sPVolatileCache[type2].ContainsKey(objectId))
					{
						sPVolatileCache[type2].Invalidate(objectId);
						if (!SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
						{
							FileInfo fileInfo2 = GetFileInfo(collectionType, objectId, type2);
							if (fileInfo2.Exists)
							{
								int num = 0;
								while (num < SPConstants.MaxFileAccessAttempts)
								{
									try
									{
										SPServer.DeleteFileOrDirectory(fileInfo2);
									}
									catch (Exception ex)
									{
										ULS.SendTraceTag(17946005u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Cannot delete file {0} to invalidate file cache, attempt #{1}. Exception: {2}", fileInfo2.Name, num, ex);
										Thread.Sleep(SPServer.GetDelay(num));
										num++;
										continue;
									}
									break;
								}
								if (num >= SPConstants.MaxFileAccessAttempts)
								{
									ULS.SendTraceTag(17946006u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Cannot delete file {0} to invalidate file cache, clearing memory cache.", fileInfo2.Name);
									Clear(invalidateFileCache: false);
								}
							}
						}
					}
					Guid[] keys3 = sPVolatileCache[type2].Keys;
					foreach (Guid guid in keys3)
					{
						if (sPVolatileCache[type2][guid] == null || (collectionType != SPPersistedObjectCollectionType.Dependency && (sPVolatileCache[type2][guid].Ids == null || !sPVolatileCache[type2][guid].Ids.Contains(objectId))))
						{
							continue;
						}
						if (justDirtyCollections && CouldDirtyCollection(type2, collectionType))
						{
							sPVolatileCache[type2][guid].IsDirty = true;
						}
						else
						{
							if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
							{
								continue;
							}
							if (changeType == SPPersistedObjectChangeEvent.Delete)
							{
								List<Guid> list2 = new List<Guid>(sPVolatileCache[type2][guid].Ids);
								list2.Remove(objectId);
								sPVolatileCache[type2][guid] = new DirtiableListOfGuids(list2);
							}
							else
							{
								List<Guid> list3 = FetchObjectCollectionFromDatabase(configDb, collectionType, guid, type2.GUID);
								if (list3 != null)
								{
									ULS.SendTraceTag(17946007u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.UpdateCollectionCacheForObject: Got {0} objects from DB", list3.Count);
									sPVolatileCache[type2][guid] = new DirtiableListOfGuids(list3);
								}
							}
							result = true;
							FileInfo fileInfo3 = GetFileInfo(collectionType, guid, type2);
							if (!hotCollections.ContainsKey(fileInfo3))
							{
								hotCollections.Add(fileInfo3, null);
							}
							hotCollections[fileInfo3] = sPVolatileCache[type2][guid].Ids;
						}
					}
				}
			}
		}
		return result;
	}

	private static void DirtyCollections(SPConfigurationDatabase configDb, SPPersistedObjectCollectionType collectionType)
	{
		SPVolatileCache<Type, SPVolatileCache<Guid, DirtiableListOfGuids>> sPVolatileCache = ((collectionType == SPPersistedObjectCollectionType.Children) ? s_ChildCollectionCache : s_DependencyCollectionCache);
		Type[] keys = sPVolatileCache.Keys;
		foreach (Type type in keys)
		{
			int num = 0;
			SPVolatileCache<Guid, DirtiableListOfGuids> sPVolatileCache2 = sPVolatileCache[type];
			if (sPVolatileCache2 == null || !CouldDirtyCollection(type, collectionType))
			{
				continue;
			}
			Guid[] keys2 = sPVolatileCache2.Keys;
			foreach (Guid key in keys2)
			{
				DirtiableListOfGuids dirtiableListOfGuids = sPVolatileCache2[key];
				if (dirtiableListOfGuids != null)
				{
					dirtiableListOfGuids.IsDirty = true;
					num++;
				}
			}
			if (num > 0)
			{
				ULS.SendTraceTag(17946008u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Dirtied {0} {1}:{2} [{3}] Collections", num, collectionType, type.FullName, type.GUID);
			}
		}
	}

	private static void RefreshDirtyCollections(SPConfigurationDatabase configDb, SPPersistedObjectCollectionType collectionType)
	{
		SPVolatileCache<Type, SPVolatileCache<Guid, DirtiableListOfGuids>> sPVolatileCache = ((collectionType == SPPersistedObjectCollectionType.Children) ? s_ChildCollectionCache : s_DependencyCollectionCache);
		Type[] keys = sPVolatileCache.Keys;
		foreach (Type type in keys)
		{
			int num = 0;
			SPVolatileCache<Guid, DirtiableListOfGuids> sPVolatileCache2 = sPVolatileCache[type];
			if (sPVolatileCache2 == null)
			{
				continue;
			}
			Guid[] keys2 = sPVolatileCache2.Keys;
			foreach (Guid guid in keys2)
			{
				DirtiableListOfGuids dirtiableListOfGuids = sPVolatileCache2[guid];
				if (dirtiableListOfGuids != null && dirtiableListOfGuids.IsDirty)
				{
					num++;
					List<Guid> list = null;
					SPPersistedObject sPPersistedObject = configDb.GetObject(guid);
					if (sPPersistedObject != null)
					{
						list = Get(sPPersistedObject, collectionType, type, checkInMemoryCache: false, checkFileSystemCache: true, checkDatabase: true, updateMemoryCache: false, returnEmptyCollection: false);
					}
					if (list != null)
					{
						ULS.SendTraceTag(16921180u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.RefreshDirtyCollections: Got {0} objects from DB", list.Count);
						sPVolatileCache2[guid] = new DirtiableListOfGuids(list);
					}
					else
					{
						sPVolatileCache2[guid] = null;
					}
				}
			}
			if (num > 0)
			{
				ULS.SendTraceTag(16921181u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Refreshed {0} {1}:{2} Dirty Collections", num, collectionType, type.GUID);
			}
		}
	}

	private static void UpdateCollectionCache(SPPersistedObjectCollectionType collectionType, Guid collectionParentId, Guid objectTypeGuid, List<Guid> objectIdList)
	{
		if (collectionParentId == Guid.Empty || objectTypeGuid == Guid.Empty)
		{
			ULS.SendTraceTag(6563337u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.UpdateCollectionCache: invalid parameters collectionParentId={0}, objectTypeGuid={1}", collectionParentId, objectTypeGuid);
			return;
		}
		SPVolatileCache<Type, SPVolatileCache<Guid, DirtiableListOfGuids>> sPVolatileCache = ((collectionType == SPPersistedObjectCollectionType.Children) ? s_ChildCollectionCache : s_DependencyCollectionCache);
		Type[] keys = sPVolatileCache.Keys;
		foreach (Type type in keys)
		{
			if (type.GUID.Equals(objectTypeGuid))
			{
				SPVolatileCache<Guid, DirtiableListOfGuids> sPVolatileCache2 = sPVolatileCache[type];
				if (sPVolatileCache2 != null && sPVolatileCache2.ContainsKey(collectionParentId))
				{
					sPVolatileCache2[collectionParentId] = new DirtiableListOfGuids(objectIdList);
				}
				break;
			}
		}
	}

	internal static bool CompareObjectIdListEqual(List<Guid> objectIds1, List<Guid> objectIds2, bool equateNullAndEmpty)
	{
		if (objectIds1 == null && objectIds2 == null)
		{
			return true;
		}
		if (equateNullAndEmpty && (objectIds1 == null || objectIds1.Count == 0) && (objectIds2 == null || objectIds2.Count == 0))
		{
			return true;
		}
		if (objectIds1 == null || objectIds2 == null)
		{
			return false;
		}
		if (objectIds1.Count != objectIds2.Count)
		{
			return false;
		}
		HashSet<Guid> hashSet = new HashSet<Guid>(objectIds2);
		foreach (Guid item in objectIds1)
		{
			if (!hashSet.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	private static void DeleteCollectionCacheFiles()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(CacheDirectory);
		if (directoryInfo != null && directoryInfo.Exists)
		{
			FileInfo[] files = directoryInfo.GetFiles("*" + CollectionCacheFileExtension);
			FileInfo[] array = files;
			foreach (FileInfo fi in array)
			{
				SPServer.DeleteFileOrDirectory(fi);
			}
		}
		s_CollectionCacheProvider.IncrementCacheClearCounter();
	}

	private static bool CouldDirtyCollection(Type collectionObjectType, SPPersistedObjectCollectionType collectionType)
	{
		bool result = true;
		if (WebAppCachingEnabled && collectionType == SPPersistedObjectCollectionType.Dependency && collectionObjectType.GUID == typeof(SPWebApplication).GUID)
		{
			result = false;
		}
		return result;
	}
}
