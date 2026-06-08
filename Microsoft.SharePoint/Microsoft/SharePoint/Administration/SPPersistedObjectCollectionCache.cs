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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000962 RID: 2402
	internal static class SPPersistedObjectCollectionCache
	{
		// Token: 0x17001C31 RID: 7217
		// (get) Token: 0x06006388 RID: 25480 RVA: 0x002EBD8C File Offset: 0x002E9F8C
		internal static string CacheDirectory
		{
			get
			{
				return SPAdministrationServiceUtilities.ConfigurationCacheDirectoryPath + "ObjectCollection\\";
			}
		}

		// Token: 0x17001C32 RID: 7218
		// (get) Token: 0x06006389 RID: 25481 RVA: 0x002EBD9D File Offset: 0x002E9F9D
		internal static string CollectionCacheFileExtension
		{
			get
			{
				return ".rsv";
			}
		}

		// Token: 0x17001C33 RID: 7219
		// (get) Token: 0x0600638A RID: 25482 RVA: 0x002EBDA4 File Offset: 0x002E9FA4
		internal static string DisableFileCacheFlag
		{
			get
			{
				return "Disabled";
			}
		}

		// Token: 0x17001C34 RID: 7220
		// (get) Token: 0x0600638B RID: 25483 RVA: 0x002EBDAB File Offset: 0x002E9FAB
		internal static string PermanentlyDisableFileCacheFlag
		{
			get
			{
				return "PermanentlyDisabled";
			}
		}

		// Token: 0x17001C35 RID: 7221
		// (get) Token: 0x0600638C RID: 25484 RVA: 0x002EBDB2 File Offset: 0x002E9FB2
		// (set) Token: 0x0600638D RID: 25485 RVA: 0x002EBDE4 File Offset: 0x002E9FE4
		internal static bool FileCacheEnabled
		{
			get
			{
				return !File.Exists(Path.Combine(SPPersistedObjectCollectionCache.CacheDirectory, SPPersistedObjectCollectionCache.DisableFileCacheFlag)) && !File.Exists(Path.Combine(SPPersistedObjectCollectionCache.CacheDirectory, SPPersistedObjectCollectionCache.PermanentlyDisableFileCacheFlag));
			}
			set
			{
				using (SecurityContext.RevertToSelf())
				{
					bool flag = File.Exists(Path.Combine(SPPersistedObjectCollectionCache.CacheDirectory, SPPersistedObjectCollectionCache.DisableFileCacheFlag));
					bool flag2 = File.Exists(Path.Combine(SPPersistedObjectCollectionCache.CacheDirectory, SPPersistedObjectCollectionCache.PermanentlyDisableFileCacheFlag));
					if (value && flag && !flag2)
					{
						ULS.SendTraceTag(6563276U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.set_FileCacheEnabled: Enabling collection file cache.");
						try
						{
							SPPersistedObjectCollectionCache.DeleteCollectionCacheFiles();
							SPServer.DeleteFileOrDirectory(new FileInfo(Path.Combine(SPPersistedObjectCollectionCache.CacheDirectory, SPPersistedObjectCollectionCache.DisableFileCacheFlag)));
							goto IL_0123;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(6686723U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache: Cannot enabled file cache. Exception: {0}", new object[] { ex });
							goto IL_0123;
						}
					}
					if (!value && !flag)
					{
						ULS.SendTraceTag(6686724U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.set_FileCacheEnabled: Disabling collection file cache and delete all cache files.");
						try
						{
							SPPersistedObjectCollectionCache.EnsureCacheDirectoryExists();
							SPPersistedObjectCollectionCache.DeleteCollectionCacheFiles();
							using (FileStream fileStream = SPServer.OpenFile(new FileInfo(Path.Combine(SPPersistedObjectCollectionCache.CacheDirectory, SPPersistedObjectCollectionCache.DisableFileCacheFlag)), true))
							{
								fileStream.Flush();
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(6686725U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache: Cannot disable file cache. Exception: {0}", new object[] { ex2 });
						}
					}
					IL_0123:;
				}
			}
		}

		// Token: 0x17001C36 RID: 7222
		// (get) Token: 0x0600638E RID: 25486 RVA: 0x002EBF84 File Offset: 0x002EA184
		internal static bool UseGetCollectionQueriesCTE
		{
			get
			{
				return SPConfigurationDatabase.Local != null && SPConfigurationDatabase.Local.SupportsGetCollectionQueriesCTE;
			}
		}

		// Token: 0x17001C37 RID: 7223
		// (get) Token: 0x0600638F RID: 25487 RVA: 0x002EBF9F File Offset: 0x002EA19F
		public static SPPersistedObjectDerivedCollectionCache ContainerFieldsCollectionCache
		{
			get
			{
				return SPPersistedObjectCollectionCache.s_ContainerFieldsCollectionCache;
			}
		}

		// Token: 0x06006390 RID: 25488 RVA: 0x002EBFA8 File Offset: 0x002EA1A8
		public static void EnsureCacheDirectoryExists()
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(SPPersistedObjectCollectionCache.CacheDirectory);
			if (!directoryInfo.Exists)
			{
				try
				{
					SPServer.CreateDirectory(SPPersistedObjectCollectionCache.CacheDirectory, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6686726U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Cannot create collection cache folder. Exception: {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x06006391 RID: 25489 RVA: 0x002EC00C File Offset: 0x002EA20C
		public static List<Guid> Get<T>(SPPersistedObjectCollection<T> collection) where T : SPPersistedObject
		{
			return SPPersistedObjectCollectionCache.Get<T>(collection, true, true, true, true);
		}

		// Token: 0x06006392 RID: 25490 RVA: 0x002EC018 File Offset: 0x002EA218
		public static void SetCacheState(SPConfigurationDatabase configDb, bool enabled)
		{
			if (enabled && SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
			{
				SPPersistedObjectDerivedCollectionCache.RefreshDerivedMemoryCaches(configDb);
				return;
			}
			SPPersistedObjectDerivedCollectionCache.ClearDerivedMemoryCaches();
		}

		// Token: 0x06006393 RID: 25491 RVA: 0x002EC034 File Offset: 0x002EA234
		public static bool DerivedCollectionCacheEnabled(SPConfigurationDatabase configDb)
		{
			bool flag = false;
			if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
			{
				List<SPPersistedObjectContainerFields> list = null;
				List<SPPersistedObjectContainerFields> list2 = null;
				Dictionary<Guid, SPPersistedObjectContainerFields> dictionary = null;
				List<SPPersistedObjectDependencyRecord> list3 = null;
				SPPersistedObjectClassDictionary sppersistedObjectClassDictionary = null;
				if (SPPersistedObjectDerivedCollectionCache.FetchDerivedMemoryCaches(configDb, out list, out list2, out dictionary, out list3, out sppersistedObjectClassDictionary))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06006394 RID: 25492 RVA: 0x002EC06B File Offset: 0x002EA26B
		public static bool TrustDerivedCollectionCacheEnabled(SPConfigurationDatabase configDb)
		{
			return SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh && !SPConfigurationDatabase.FailedLastRefreshInThisProcess && SPPersistedObjectCollectionCache.DerivedCollectionCacheEnabled(configDb);
		}

		// Token: 0x06006395 RID: 25493 RVA: 0x002EC083 File Offset: 0x002EA283
		public static bool ValidateDerivedCollectionCacheUpdateEnabled(SPConfigurationDatabase configDb)
		{
			return SPConfigurationDatabaseDebuggingSettings.ValidateDerivedCollectionCacheUpdate && !SPConfigurationDatabase.FailedLastRefreshInThisProcess && SPPersistedObjectCollectionCache.DerivedCollectionCacheEnabled(configDb);
		}

		// Token: 0x06006396 RID: 25494 RVA: 0x002EC09B File Offset: 0x002EA29B
		internal static List<Guid> Get<T>(SPPersistedObjectCollection<T> collection, bool checkInMemoryCache, bool checkFileSystemCache, bool checkDatabase, bool updateMemoryCache) where T : SPPersistedObject
		{
			return SPPersistedObjectCollectionCache.Get(collection.Parent, collection.CollectionType, typeof(T), checkInMemoryCache, checkFileSystemCache, checkDatabase, updateMemoryCache, true);
		}

		// Token: 0x06006397 RID: 25495 RVA: 0x002EC0C0 File Offset: 0x002EA2C0
		internal static List<Guid> Get(SPPersistedObject collectionParentObject, SPPersistedObjectCollectionType collectionType, Type collectionMemberType, bool checkInMemoryCache, bool checkFileSystemCache, bool checkDatabase, bool updateMemoryCache, bool returnEmptyCollection)
		{
			SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids> spvolatileCache = null;
			List<Guid> list = null;
			try
			{
				switch (collectionType)
				{
				case SPPersistedObjectCollectionType.Children:
					spvolatileCache = SPPersistedObjectCollectionCache.s_ChildCollectionCache[collectionMemberType];
					break;
				case SPPersistedObjectCollectionType.Dependency:
					spvolatileCache = SPPersistedObjectCollectionCache.s_DependencyCollectionCache[collectionMemberType];
					break;
				}
				ULS.SendTraceTag(6686727U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.Get: object type={0}, parent=[{1}], memberType={2}", new object[] { collectionMemberType, collectionParentObject, collectionMemberType.FullName });
				bool flag = false;
				bool flag2 = false;
				SPConfigurationDatabase spconfigurationDatabase = collectionParentObject.ConfigurationDatabase;
				if (spconfigurationDatabase == null)
				{
					ULS.SendTraceTag(17945986U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.Get: Parent object ConfigurationDatabase member is null. Stack Trace: {0}", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium) });
					if (!SPFarm.IsBeingCreated)
					{
						ULS.SendTraceTag(17945987U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.Get: Attempting to fall back to SPConfigurationDatabase.Local.");
						spconfigurationDatabase = SPConfigurationDatabase.Local;
					}
					if (spconfigurationDatabase == null)
					{
						ULS.SendTraceTag(17945988U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectCollectionCache.Get: Exiting because configDb is still null.");
						goto IL_0524;
					}
				}
				if (!SPTypeSerializer.s_TypeGuidMap.ContainsKey(collectionMemberType.GUID))
				{
					SPTypeSerializer.s_TypeGuidMap[collectionMemberType.GUID] = collectionMemberType;
				}
				if (checkInMemoryCache && spvolatileCache != null)
				{
					SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementMemoryCacheCounter();
					SPPersistedObjectCollectionCache.DirtiableListOfGuids dirtiableListOfGuids = spvolatileCache[collectionParentObject.Id];
					if (dirtiableListOfGuids != null)
					{
						flag = dirtiableListOfGuids.IsDirty;
						list = dirtiableListOfGuids.Ids;
						if (list != null)
						{
							if (!flag)
							{
								ULS.SendTraceTag(6686728U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.Get: memory cache hit. objectIDs count={0}", new object[] { list.Count });
								updateMemoryCache = false;
							}
							else
							{
								ULS.SendTraceTag(16921177U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Skipping collection cache because the value is dirty for {0}:{1}:{2}", new object[] { collectionType, collectionMemberType, collectionParentObject.Id });
							}
						}
					}
				}
				bool flag3 = false;
				bool flag4 = false;
				if (checkFileSystemCache && (list == null || flag))
				{
					if (SPPersistedObjectCollectionCache.FileCacheEnabled)
					{
						if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
						{
							flag3 = true;
							list = SPPersistedObjectCollectionCache.GetFromContainerCache(spconfigurationDatabase, collectionType, collectionParentObject.Id, collectionMemberType.GUID);
							ULS.SendTraceTag(17945989U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.Get: got collection cache result for {0} with parent {1} [{2}] and type {3} [{4}]. objectIDs count={5}, objectIDs is {6}.", new object[]
							{
								collectionType,
								collectionParentObject.Id,
								collectionParentObject.GetType().FullName,
								collectionMemberType.GUID,
								collectionMemberType.FullName,
								(list == null) ? 0 : list.Count,
								(list == null) ? "null" : "not null"
							});
						}
						else
						{
							list = null;
						}
						if (!flag && !SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
						{
							FileInfo fileInfo = SPPersistedObjectCollectionCache.GetFileInfo(collectionType, collectionParentObject.Id, collectionMemberType);
							if (fileInfo != null && fileInfo.Exists)
							{
								SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementFileCacheCounter();
								List<Guid> list2 = SPPersistedObjectCollectionCache.FetchObjectCollectionFromFile(fileInfo);
								if (list2 != null)
								{
									flag4 = true;
									ULS.SendTraceTag(6686729U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.Get: look up file ({0}). objectIDs count={1}", new object[]
									{
										SPPersistedObjectCollectionCache.GetFileInfo(collectionType, collectionParentObject.Id, collectionMemberType).Name,
										list2.Count
									});
									if (list != null && SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
									{
										SPPersistedObjectCollectionCache.TraceCollectionComparison(collectionParentObject.Id, collectionParentObject.ToString(), collectionType, collectionMemberType, list, "derived", list2, "file");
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
				if (checkDatabase && (flag5 || ((!checkFileSystemCache || !flag3) && (!checkInMemoryCache || flag)) || (!flag4 && SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && !SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(spconfigurationDatabase)) || SPConfigurationDatabaseDebuggingSettings.ValidateDerivedCollectionCacheQuery))
				{
					List<Guid> list3 = null;
					try
					{
						flag2 = true;
						list3 = SPPersistedObjectCollectionCache.FetchObjectCollectionFromDatabase(spconfigurationDatabase, collectionType, collectionParentObject.Id, collectionMemberType.GUID);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17945990U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Monitorable, "SPPersistedObjectCollectionCache.Get: Database query for {0} failed: Exception {1}", new object[]
						{
							SPPersistedObjectCollectionCache.GetFileInfo(collectionType, collectionParentObject.Id, collectionMemberType).Name,
							ex
						});
						list3 = null;
					}
					bool flag6 = SPPersistedObjectCollectionCache.TraceCollectionComparison(collectionParentObject.Id, collectionParentObject.ToString(), collectionType, collectionMemberType, list, "file", list3, "DB");
					if (checkDatabase && list3 != null && (flag5 || !flag3 || !SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(spconfigurationDatabase)))
					{
						list = list3;
					}
					if (flag2 && list3 == null)
					{
						updateMemoryCache = false;
					}
					if (list3 != null && list3.Count > 0 && SPPersistedObjectCollectionCache.FileCacheEnabled)
					{
						ULS.SendTraceTag(6686730U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.Get: got SQL result. objectIDs count={0}", new object[] { list3.Count });
						ULSTraceLevel ulstraceLevel = (SPSecurity.CurrentProcessIsWebServer() ? ULSTraceLevel.High : ULSTraceLevel.Medium);
						if (flag2)
						{
							ULS.SendTraceTag(6563278U, ULSCat.msoulscat_WSS_ConfigDB, ulstraceLevel, "SPPersistedObjectCollectionCache: Missed memory and file cache, falling back to SQL query. CollectionType={0}, ObjectType={1}, CollectionParentId={2}, Object Count={3}, Stack={4}", new object[]
							{
								collectionType,
								collectionMemberType,
								collectionParentObject.Id,
								list3.Count,
								SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigDB, ulstraceLevel)
							});
						}
						if (!flag6 && !SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
						{
							SPPersistedObjectCollectionCache.PutObjectCollectionToFile(SPPersistedObjectCollectionCache.GetFileInfo(collectionType, collectionParentObject.Id, collectionMemberType), list3);
						}
					}
				}
				IL_0524:
				if (list != null)
				{
					if (updateMemoryCache)
					{
						SPPersistedObjectCollectionCache.Set(collectionParentObject, collectionType, collectionMemberType, list);
					}
				}
				else
				{
					if (flag2)
					{
						ULS.SendTraceTag(6686731U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.Get: cannot get result from SQL or file cache: Stack trace: {0}.", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium) });
					}
					else
					{
						ULS.SendTraceTag(17945996U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.Get: cannot get result from cache: Stack trace: {0}.", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium) });
					}
					if (returnEmptyCollection)
					{
						list = new List<Guid>();
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17945997U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache.Get: Hit exception while retrieving collection: {0}.", new object[] { ex2 });
				throw;
			}
			return list;
		}

		// Token: 0x06006398 RID: 25496 RVA: 0x002EC6D4 File Offset: 0x002EA8D4
		private static bool TraceCollectionComparison(Guid collectionParentObjectId, string collectionParentObjectName, SPPersistedObjectCollectionType collectionType, Type collectionMemberType, List<Guid> leftList, string leftName, List<Guid> rightList, string rightName)
		{
			bool flag = false;
			if (leftList != null && rightList != null)
			{
				if (SPPersistedObjectCollectionCache.CompareObjectIdListEqual(leftList, rightList, true))
				{
					flag = true;
					ULS.SendTraceTag(17945991U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache: {0} and {1} match for {2}.", new object[]
					{
						leftName,
						rightName,
						SPPersistedObjectCollectionCache.GetFileInfo(collectionType, collectionParentObjectId, collectionMemberType).Name
					});
				}
				else
				{
					ULS.SendTraceTag(17945992U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache: Detected mismatch for {0} collection for object {1} [{2}] of type {3}, {4} has {5} records and {6} has {7} records. StackTrace: {8}", new object[]
					{
						collectionType,
						collectionParentObjectId,
						collectionParentObjectName,
						collectionMemberType.FullName,
						leftName,
						(leftList == null) ? 0 : leftList.Count,
						rightName,
						(rightList == null) ? 0 : rightList.Count,
						SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium)
					});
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
							list = new List<Guid>(leftList.Except<Guid>(rightList));
							list2 = new List<Guid>(rightList.Except<Guid>(leftList));
						}
						foreach (Guid guid in list)
						{
							ULS.SendTraceTag(17945993U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache: Detected mismatch for collection file name: [{0}]: {1} has [{2}] but {3} does not.", new object[]
							{
								SPPersistedObjectCollectionCache.GetFileInfo(collectionType, collectionParentObjectId, collectionMemberType).Name,
								leftName,
								guid,
								rightName
							});
						}
						foreach (Guid guid2 in list2)
						{
							ULS.SendTraceTag(17945994U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache: Detected mismatch for collection file name: [{0}]: {1} has [{2}] but {3} does not.", new object[]
							{
								SPPersistedObjectCollectionCache.GetFileInfo(collectionType, collectionParentObjectId, collectionMemberType).Name,
								rightName,
								guid2,
								leftName
							});
						}
					}
					ULS.SendTraceTag(17945995U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache: {0} and {1} mismatch for {2}: {0} count is {3} and {1} count is {4}.", new object[]
					{
						leftName,
						rightName,
						SPPersistedObjectCollectionCache.GetFileInfo(collectionType, collectionParentObjectId, collectionMemberType).Name,
						(leftList == null) ? 0 : leftList.Count,
						(rightList == null) ? 0 : rightList.Count
					});
				}
			}
			return flag;
		}

		// Token: 0x06006399 RID: 25497 RVA: 0x002EC98C File Offset: 0x002EAB8C
		internal static List<Guid> GetFromContainerCache(SPConfigurationDatabase configDb, SPPersistedObjectCollectionType collectionType, Guid parentId, Guid classId)
		{
			List<Guid> list = null;
			Type type = SPTypeSerializer.s_TypeGuidMap[classId];
			if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
			{
				ULS.SendTraceTag(17945998U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.GetFromContainerCache:  Checking container cache for collection type={0}, parent=[{1}], class=[{2} [{3}]]", new object[]
				{
					collectionType,
					parentId,
					(type == null) ? "" : type.FullName,
					classId
				});
				switch (collectionType)
				{
				case SPPersistedObjectCollectionType.Children:
					list = SPPersistedObjectDerivedCollectionCache.GetChildCollection(configDb, parentId, classId);
					break;
				case SPPersistedObjectCollectionType.Dependency:
					list = SPPersistedObjectDerivedCollectionCache.GetDependencyCollection(configDb, parentId, classId);
					break;
				}
			}
			else
			{
				ULS.SendTraceTag(17945999U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.GetFromContainerCache: Skipping container cache check for collection type={0}, parent=[{1}], class=[{2} [{3}]] since we are not set up to trust it.", new object[]
				{
					collectionType,
					parentId,
					(type == null) ? "" : type.FullName,
					classId
				});
			}
			return list;
		}

		// Token: 0x0600639A RID: 25498 RVA: 0x002ECA81 File Offset: 0x002EAC81
		public static void Set<T>(SPPersistedObjectCollection<T> collection, List<Guid> list) where T : SPPersistedObject
		{
			SPPersistedObjectCollectionCache.Set(collection.Parent, collection.CollectionType, typeof(T), list);
		}

		// Token: 0x0600639B RID: 25499 RVA: 0x002ECAA0 File Offset: 0x002EACA0
		internal static void Set(SPPersistedObject collectionParentObject, SPPersistedObjectCollectionType collectionType, Type collectionMemberType, List<Guid> list)
		{
			ULS.SendTraceTag(6686732U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.Set: object type={0}, parent={1}, memberType={2}, objectIDs count={3}", new object[] { collectionMemberType, collectionParentObject, collectionMemberType.FullName, list.Count });
			SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids> spvolatileCache = null;
			switch (collectionType)
			{
			case SPPersistedObjectCollectionType.Children:
				spvolatileCache = SPPersistedObjectCollectionCache.s_ChildCollectionCache[collectionMemberType];
				break;
			case SPPersistedObjectCollectionType.Dependency:
				spvolatileCache = SPPersistedObjectCollectionCache.s_DependencyCollectionCache[collectionMemberType];
				break;
			}
			if (spvolatileCache == null)
			{
				spvolatileCache = new SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids>();
				switch (collectionType)
				{
				case SPPersistedObjectCollectionType.Children:
					SPPersistedObjectCollectionCache.s_ChildCollectionCache[collectionMemberType] = spvolatileCache;
					break;
				case SPPersistedObjectCollectionType.Dependency:
					SPPersistedObjectCollectionCache.s_DependencyCollectionCache[collectionMemberType] = spvolatileCache;
					break;
				}
			}
			spvolatileCache[collectionParentObject.Id] = new SPPersistedObjectCollectionCache.DirtiableListOfGuids(list);
			SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementMemoryUpdateCounter();
		}

		// Token: 0x0600639C RID: 25500 RVA: 0x002ECB69 File Offset: 0x002EAD69
		public static void Clear()
		{
			SPPersistedObjectCollectionCache.Clear(true);
		}

		// Token: 0x0600639D RID: 25501 RVA: 0x002ECB74 File Offset: 0x002EAD74
		public static void Clear(bool invalidateFileCache)
		{
			ULS.SendTraceTag(6563279U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache: Clearing config collection caches, invalidateFileCache={0}.{1}", new object[]
			{
				invalidateFileCache,
				invalidateFileCache ? SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium) : string.Empty
			});
			using (new SPLoggingLockTag(7399300U, SPPersistedObjectCollectionCache.s_cacheLock))
			{
				SPPersistedObjectCollectionCache.s_DependencyCollectionCache.Clear();
				SPPersistedObjectCollectionCache.s_ChildCollectionCache.Clear();
				SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementCacheClearCounter();
			}
			SPPersistedObjectDerivedCollectionCache.ClearDerivedMemoryCaches();
			if (invalidateFileCache)
			{
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						SPPersistedObjectCollectionCache.DeleteCollectionCacheFiles();
						SPPersistedObjectDerivedCollectionCache.DeleteCollectionCacheFiles();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6563280U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache: Clear config collection file cache failed. {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x0600639E RID: 25502 RVA: 0x002ECC74 File Offset: 0x002EAE74
		public static FileInfo GetFileInfo<T>(SPPersistedObjectCollection<T> collection) where T : SPPersistedObject
		{
			FileInfo fileInfo = null;
			if (collection != null && collection.Parent != null)
			{
				SPConfigurationDatabase configurationDatabase = collection.Parent.ConfigurationDatabase;
				if (configurationDatabase != null)
				{
					fileInfo = SPPersistedObjectCollectionCache.GetFileInfo(collection.CollectionType, collection.Parent.Id, typeof(T));
				}
			}
			return fileInfo;
		}

		// Token: 0x0600639F RID: 25503 RVA: 0x002ECCCB File Offset: 0x002EAECB
		public static FileInfo GetFileInfo(SPPersistedObjectCollectionType collectionType, Guid collectionParentId, Type objectType)
		{
			return SPPersistedObjectCollectionCache.GetFileInfo(collectionType, collectionParentId, objectType.GUID);
		}

		// Token: 0x060063A0 RID: 25504 RVA: 0x002ECCDC File Offset: 0x002EAEDC
		public static FileInfo GetFileInfo(SPPersistedObjectCollectionType collectionType, Guid collectionParentId, Guid objectTypeGuid)
		{
			return new FileInfo(Path.Combine(SPPersistedObjectCollectionCache.CacheDirectory, string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}{3}", new object[]
			{
				objectTypeGuid,
				collectionParentId,
				collectionType,
				SPPersistedObjectCollectionCache.CollectionCacheFileExtension
			})));
		}

		// Token: 0x060063A1 RID: 25505 RVA: 0x002ECD34 File Offset: 0x002EAF34
		public static bool TryParseFileInfo(FileInfo collectionFileInfo, out SPPersistedObjectCollectionType collectionType, out Guid collectionParentId, out Guid objectTypeGuid)
		{
			collectionType = SPPersistedObjectCollectionType.Children;
			collectionParentId = Guid.Empty;
			objectTypeGuid = Guid.Empty;
			if (collectionFileInfo == null)
			{
				return false;
			}
			if (collectionFileInfo == null || string.IsNullOrEmpty(collectionFileInfo.Name) || !SPPersistedObjectCollectionCache.CollectionCacheFileExtension.Equals(collectionFileInfo.Extension, StringComparison.InvariantCultureIgnoreCase))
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
				ULS.SendTraceTag(6563281U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache.TryParseFileInfo: exception: {0}", new object[] { ex });
			}
			return false;
		}

		// Token: 0x060063A2 RID: 25506 RVA: 0x002ECE1C File Offset: 0x002EB01C
		public static void RefreshCache(SPConfigurationDatabase configDb)
		{
			if (configDb == null)
			{
				ULS.SendTraceTag(6563282U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache.RefreshCache: null parameter 'configDb'.");
				return;
			}
			if (!SPPersistedObjectCollectionCache.FileCacheEnabled)
			{
				ULS.SendTraceTag(6563283U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.RefreshCache: skipping refresh file cache due to file cache not enabled.");
				return;
			}
			if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
			{
				ULS.SendTraceTag(17946000U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.RefreshCache: skipping refresh file cache since derived collection cache is enabled.");
				return;
			}
			using (new SPMonitoredScope("Refreshing object collection file cache.", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				try
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(SPPersistedObjectCollectionCache.CacheDirectory);
					if (directoryInfo != null && directoryInfo.Exists)
					{
						FileInfo[] files = directoryInfo.GetFiles("*" + SPPersistedObjectCollectionCache.CollectionCacheFileExtension);
						int num = 0;
						int num2 = 0;
						int num3 = 0;
						foreach (FileInfo fileInfo in files)
						{
							try
							{
								num++;
								SPPersistedObjectCollectionType sppersistedObjectCollectionType;
								Guid guid;
								Guid guid2;
								bool flag = SPPersistedObjectCollectionCache.TryParseFileInfo(fileInfo, out sppersistedObjectCollectionType, out guid, out guid2);
								if (flag)
								{
									SPPersistedObject @object = configDb.GetObject(guid);
									if (@object == null)
									{
										SPServer.DeleteFileOrDirectory(fileInfo);
									}
									else
									{
										if (sppersistedObjectCollectionType == SPPersistedObjectCollectionType.Children)
										{
											num2++;
										}
										else
										{
											num3++;
										}
										List<Guid> list = null;
										if (fileInfo != null && fileInfo.Exists)
										{
											list = SPPersistedObjectCollectionCache.FetchObjectCollectionFromFile(fileInfo);
										}
										List<Guid> list2 = SPPersistedObjectCollectionCache.FetchObjectCollectionFromDatabase(configDb, sppersistedObjectCollectionType, guid, guid2);
										if (list2 != null && !SPPersistedObjectCollectionCache.CompareObjectIdListEqual(list2, list, false))
										{
											if (list2.Count > 0)
											{
												SPPersistedObjectCollectionCache.PutObjectCollectionToFile(fileInfo, list2);
											}
											else
											{
												SPServer.DeleteFileOrDirectory(fileInfo);
											}
										}
									}
								}
								else
								{
									ULS.SendTraceTag(6563284U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache.RefreshCache: Skipping unrecognized object collection file name: {0}", new object[] { fileInfo.FullName });
								}
							}
							catch (IOException ex)
							{
								ULS.SendTraceTag(6563285U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectCollectionCache.RefreshCache: Skipping the file {0} due to IOException: {1}", new object[] { fileInfo.FullName, ex.Message });
							}
						}
						ULS.SendTraceTag(8217352U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.RefreshCache: Processed {0} collection files.Child collection count={1};Dependency collection count={2}.", new object[] { num, num2, num3 });
					}
					else
					{
						ULS.SendTraceTag(6563286U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.RefreshCache: cache folder doesn't exist. it should be at {0}", new object[] { SPPersistedObjectCollectionCache.CacheDirectory });
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(6563287U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Exception in SPPersistedObjectCollectionCache.RefreshCache. Exception message :{0}", new object[] { ex2.Message });
					throw;
				}
			}
		}

		// Token: 0x060063A3 RID: 25507 RVA: 0x002ED0F0 File Offset: 0x002EB2F0
		public static void InvalidateCache(SPPersistedObject obj, bool updateFileCache, bool justDirtyCollections)
		{
			if (obj == null)
			{
				ULS.SendTraceTag(6563292U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.InvalidateCache: null parameter obj.");
				return;
			}
			SPPersistedObjectCollectionCache.InvalidateCache(obj.PersistedStoreProvider as SPConfigurationDatabase, obj.Id, obj.GetType(), SPPersistedObjectChangeEvent.Create, updateFileCache, justDirtyCollections);
		}

		// Token: 0x060063A4 RID: 25508 RVA: 0x002ED13C File Offset: 0x002EB33C
		public static void InvalidateCache(SPConfigurationDatabase configDb, Guid objectId, Type objectType, SPPersistedObjectChangeEvent changeType, bool updateFileCache, bool justDirtyCollections)
		{
			if (configDb == null || objectId == Guid.Empty || (objectType == null && changeType != SPPersistedObjectChangeEvent.Delete))
			{
				ULS.SendTraceTag(6563298U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.InvalidateCache: invalid parameter configDb={0}, objectId={1}, objectType={2}", new object[] { configDb, objectId, objectType });
				return;
			}
			ULS.SendTraceTag(16921178U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.InvalidateCache: Parameters configDb={0}, objectId={1}, objectType={2}, changeType={3}, updateFileCache={4}, justDirtyCollections={5}", new object[] { configDb, objectId, objectType, changeType, updateFileCache, justDirtyCollections });
			using (new SPLoggingLockTag(7399302U, SPPersistedObjectCollectionCache.s_cacheLock))
			{
				TraceSeverity traceSeverity = (justDirtyCollections ? TraceSeverity.Verbose : TraceSeverity.Medium);
				using (new SPMonitoredScope("Updating collection file cache.", traceSeverity, new ISPScopedPerformanceMonitor[0]))
				{
					Dictionary<FileInfo, List<Guid>> dictionary = new Dictionary<FileInfo, List<Guid>>();
					if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
					{
						SPPersistedObjectCollectionCache.UpdateCollectionCacheForObject(configDb, SPPersistedObjectCollectionType.Children, objectId, objectType, changeType, dictionary, justDirtyCollections);
						SPPersistedObjectCollectionCache.UpdateCollectionCacheForObject(configDb, SPPersistedObjectCollectionType.Dependency, objectId, objectType, changeType, dictionary, justDirtyCollections);
					}
					else
					{
						SPPersistedObjectCollectionCache.UpdateChildCollectionCacheForObject(configDb, objectId, objectType, changeType, dictionary, justDirtyCollections);
						SPPersistedObjectCollectionCache.UpdateDependencyCollectionCacheForObject(configDb, objectId, objectType, changeType, dictionary, justDirtyCollections);
					}
					if (SPPersistedObjectCollectionCache.FileCacheEnabled && updateFileCache && !SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
					{
						foreach (KeyValuePair<FileInfo, List<Guid>> keyValuePair in dictionary)
						{
							SPPersistedObjectCollectionCache.PutObjectCollectionToFile(keyValuePair.Key, keyValuePair.Value);
						}
					}
				}
			}
		}

		// Token: 0x060063A5 RID: 25509 RVA: 0x002ED2F8 File Offset: 0x002EB4F8
		public static void GetPerfCounters(out long memoryReadCount, out long fileReadCount, out long dbReadCount, out long cacheClearCount, out long memoryWriteCount, out long fileWriteCount)
		{
			memoryReadCount = SPPersistedObjectCollectionCache.s_CollectionCacheProvider.GetMemoryCacheCounter();
			fileReadCount = SPPersistedObjectCollectionCache.s_CollectionCacheProvider.GetFileCacheCounter();
			dbReadCount = SPPersistedObjectCollectionCache.s_CollectionCacheProvider.GetDBReadCounter();
			cacheClearCount = SPPersistedObjectCollectionCache.s_CollectionCacheProvider.GetCacheClearCounter();
			memoryWriteCount = SPPersistedObjectCollectionCache.s_CollectionCacheProvider.GetMemoryUpdateCounter();
			fileWriteCount = SPPersistedObjectCollectionCache.s_CollectionCacheProvider.GetFileUpdateCounter();
		}

		// Token: 0x060063A6 RID: 25510 RVA: 0x002ED350 File Offset: 0x002EB550
		public static void RefreshDirtyCollections(SPConfigurationDatabase configDb)
		{
			using (new SPLoggingLockTag(16921179U, SPPersistedObjectCollectionCache.s_cacheLock))
			{
				using (new SPMonitoredScope("Refreshing dirty collections", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
				{
					if (SPPersistedObjectDerivedCollectionCache.RefreshDerivedMemoryCaches(configDb) && !SPKillSwitch.IsActivated(SPPersistedObjectCollectionCache.s_SPEED_ConfigDB_invalidateMemoryCollectionCacheOnInterveningUpdate, "03/12/2016", "invalidateMemoryCollectionCacheOnInterveningUpdate") && SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(configDb))
					{
						ULS.SendTraceTag(18429698U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.RefreshDirtyCollections(): detected intervening update to collection cache file, dirtying all in-memory collection caches.");
						SPPersistedObjectCollectionCache.DirtyCollections(configDb, SPPersistedObjectCollectionType.Children);
						SPPersistedObjectCollectionCache.DirtyCollections(configDb, SPPersistedObjectCollectionType.Dependency);
					}
					SPPersistedObjectCollectionCache.RefreshDirtyCollections(configDb, SPPersistedObjectCollectionType.Children);
					SPPersistedObjectCollectionCache.RefreshDirtyCollections(configDb, SPPersistedObjectCollectionType.Dependency);
				}
			}
		}

		// Token: 0x060063A7 RID: 25511 RVA: 0x002ED40C File Offset: 0x002EB60C
		public static void DirtyAllCollections(SPConfigurationDatabase configDb)
		{
			using (new SPLoggingLockTag(17946001U, SPPersistedObjectCollectionCache.s_cacheLock))
			{
				using (new SPMonitoredScope("Dirtying all collections", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
				{
					SPPersistedObjectDerivedCollectionCache.RefreshDerivedMemoryCaches(configDb);
					SPPersistedObjectCollectionCache.DirtyCollections(configDb, SPPersistedObjectCollectionType.Children);
					SPPersistedObjectCollectionCache.DirtyCollections(configDb, SPPersistedObjectCollectionType.Dependency);
				}
			}
		}

		// Token: 0x060063A8 RID: 25512 RVA: 0x002ED488 File Offset: 0x002EB688
		private static List<Guid> FetchObjectCollectionFromDatabase(SPConfigurationDatabase configDb, SPPersistedObjectCollectionType collectionType, Guid collectionParentId, Guid objectTypeGuid)
		{
			List<Guid> list = new List<Guid>();
			if (configDb == null || collectionParentId == Guid.Empty || objectTypeGuid == Guid.Empty)
			{
				ULS.SendTraceTag(6563328U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.FetchObjectCollectionFromDatabase: invalid parameter configDb={0}, collectionParentId={1}, objectTypeGuid={2}", new object[] { configDb, collectionParentId, objectTypeGuid });
				return list;
			}
			SPMonitoredScope spmonitoredScope2;
			SPMonitoredScope spmonitoredScope = (spmonitoredScope2 = new SPMonitoredScope(TaggingUtilities.ReserveTag(18127040U), ULSCat.msoulscat_WSS_ConfigDB, TraceSeverity.Medium, "Fetch collection from DB", new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}));
			try
			{
				SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementDBReadCounter();
				switch (collectionType)
				{
				case SPPersistedObjectCollectionType.Children:
				{
					using (SPSqlCommand spsqlCommand = (SPPersistedObjectCollectionCache.UseGetCollectionQueriesCTE ? SPStoredProceduresConfig.proc_getObjectsByBaseClass_CTE(new Guid?(objectTypeGuid), new Guid?(collectionParentId)) : SPStoredProceduresConfig.proc_getObjectsByBaseClass(new Guid?(objectTypeGuid), new Guid?(collectionParentId))))
					{
						using (SqlDataReader sqlDataReader = configDb.SqlSession.ExecuteReader(spsqlCommand, true))
						{
							while (sqlDataReader.Read())
							{
								list.Add(sqlDataReader.GetGuid(0));
							}
						}
						goto IL_019F;
					}
					break;
				}
				case SPPersistedObjectCollectionType.Dependency:
					break;
				default:
					goto IL_019F;
				}
				using (SPSqlCommand spsqlCommand2 = (SPPersistedObjectCollectionCache.UseGetCollectionQueriesCTE ? SPStoredProceduresConfig.proc_getDependentObjectsByBaseClass_CTE(new Guid?(objectTypeGuid), new Guid?(collectionParentId)) : SPStoredProceduresConfig.proc_getDependentObjectsByBaseClass(new Guid?(objectTypeGuid), new Guid?(collectionParentId))))
				{
					using (SqlDataReader sqlDataReader2 = configDb.SqlSession.ExecuteReader(spsqlCommand2, true))
					{
						while (sqlDataReader2.Read())
						{
							list.Add(sqlDataReader2.GetGuid(0));
						}
					}
				}
				IL_019F:;
			}
			finally
			{
				if (spmonitoredScope2 != null)
				{
					((IDisposable)spmonitoredScope2).Dispose();
				}
			}
			Type type = SPTypeSerializer.s_TypeGuidMap[objectTypeGuid];
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
			if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh && !SPConfigurationDatabaseDebuggingSettings.ValidateDerivedCollectionCacheQuery)
			{
				ulstraceLevel = ULSTraceLevel.Medium;
			}
			ULS.SendTraceTag(17877138U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.FetchObjectCollectionFromDatabase: Parameters collectionType={0}, collectionParentId={1}, objectTypeGuid=[{2}][{3}], Object Count={4}, FailedLastRefresh={5} {6}", new object[]
			{
				collectionType,
				collectionParentId,
				objectTypeGuid,
				(type == null) ? "" : type.FullName,
				(list != null) ? list.Count : 0,
				SPConfigurationDatabase.FailedLastRefreshInThisProcess,
				SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigDB, ulstraceLevel)
			});
			SPPersistedObjectStatisticsProvider.LogSPPersistedObjectStatistic(collectionParentId, objectTypeGuid.ToString(), string.Empty, SPPersistedObjectOperation.FetchCollection, (list != null) ? list.Count : 0, spmonitoredScope);
			return list;
		}

		// Token: 0x060063A9 RID: 25513 RVA: 0x002ED798 File Offset: 0x002EB998
		private static List<Guid> FetchObjectCollectionFromFile(FileInfo collectionCacheFileInfo)
		{
			List<Guid> list = null;
			if (collectionCacheFileInfo == null || !collectionCacheFileInfo.Exists)
			{
				ULS.SendTraceTag(6563331U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.FetchObjectCollectionFromFile: non-exist collection cache file={0}, stack={1}", new object[]
				{
					collectionCacheFileInfo,
					SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium)
				});
				return list;
			}
			int i = 0;
			SPMonitoredScope spmonitoredScope2;
			SPMonitoredScope spmonitoredScope = (spmonitoredScope2 = new SPMonitoredScope("Fetch collection from File", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}));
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
						while (i < SPConstants.MaxFileAccessAttempts >> 1)
						{
							try
							{
								using (FileStream fileStream = collectionCacheFileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read))
								{
									if (fileStream != null)
									{
										using (StreamReader streamReader = new StreamReader(fileStream))
										{
											list = new List<Guid>();
											while (!streamReader.EndOfStream)
											{
												string text = streamReader.ReadLine().Trim();
												if (!string.IsNullOrEmpty(text))
												{
													Guid empty = Guid.Empty;
													if (!Guid.TryParse(text, out empty))
													{
														ULS.SendTraceTag(7148641U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.FetchObjectCollectionFromFile: corrupted line \"{0}\", file={1}, stack={2}", new object[]
														{
															text,
															collectionCacheFileInfo,
															SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium)
														});
														list = null;
														break;
													}
													list.Add(empty);
												}
											}
											break;
										}
									}
								}
							}
							catch (IOException ex)
							{
								ULS.SendTraceTag(8176064U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.FetchObjectCollectionFromFile() got IOException. Try # {0}. Message: {1}", new object[] { i, ex.Message });
								Thread.Sleep(SPServer.GetDelay(i));
								i++;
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
			finally
			{
				if (spmonitoredScope2 != null)
				{
					((IDisposable)spmonitoredScope2).Dispose();
				}
			}
			SPPersistedObjectCollectionType sppersistedObjectCollectionType;
			Guid guid;
			Guid guid2;
			if (SPPersistedObjectCollectionCache.TryParseFileInfo(collectionCacheFileInfo, out sppersistedObjectCollectionType, out guid, out guid2))
			{
				SPPersistedObjectStatisticsProvider.LogSPPersistedObjectStatistic(guid, guid2.ToString(), string.Empty, SPPersistedObjectOperation.FetchCollectionFromFile, (list != null) ? list.Count : 0, spmonitoredScope);
			}
			return list;
		}

		// Token: 0x060063AA RID: 25514 RVA: 0x002EDA8C File Offset: 0x002EBC8C
		private static void PutObjectCollectionToFile(FileInfo collectionFileInfo, List<Guid> objIds)
		{
			if (collectionFileInfo == null || objIds == null)
			{
				ULS.SendTraceTag(6563332U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.PutObjectCollectionToFile: invalid parameters collectionFileInfo={0}, objIds={1}", new object[] { collectionFileInfo, objIds });
				return;
			}
			if (!SPSecurity.AdministrationAllowedInCurrentProcess)
			{
				ULS.SendTraceTag(7148642U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.PutObjectCollectionToFile: no-op since current process is not administrative process.");
				return;
			}
			SPMonitoredScope spmonitoredScope2;
			SPMonitoredScope spmonitoredScope = (spmonitoredScope2 = new SPMonitoredScope("Save object collection to File", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]));
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					SPPersistedObjectCollectionCache.EnsureCacheDirectoryExists();
					if (collectionFileInfo != null)
					{
						string fullName = collectionFileInfo.FullName;
						string text = fullName + "_tmp";
						FileInfo fileInfo = new FileInfo(text);
						int i = 0;
						while (i < SPConstants.MaxFileAccessAttempts)
						{
							try
							{
								using (FileStream fileStream = fileInfo.Open(FileMode.Create, FileAccess.ReadWrite, FileShare.Delete))
								{
									if (fileStream != null)
									{
										using (StreamWriter streamWriter = new StreamWriter(fileStream))
										{
											foreach (Guid guid in objIds)
											{
												streamWriter.WriteLine(guid);
											}
											streamWriter.Flush();
										}
									}
									SPServer.CopyFile(fileInfo, fullName, true);
									ULS.SendTraceTag(6563333U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.PutObjectCollectionToFile(...) successed. Updated file {0}, object ID count={1}", new object[] { fullName, objIds.Count });
								}
								break;
							}
							catch (IOException ex)
							{
								ULS.SendTraceTag(7148643U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectCollectionCache.PutObjectCollectionToFile(...) got IOException. Try # {0}. Message: {1}", new object[] { i, ex.Message });
								Thread.Sleep(SPServer.GetDelay(i));
								i++;
							}
							finally
							{
								try
								{
									File.Delete(text);
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(17946002U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectCollectionCache.PutObjectCollectionToFile(...) could not delete temp file {0}. Exception: {1}", new object[] { text, ex2 });
								}
							}
						}
					}
				}
				SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementFileUpdateCounter();
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(6563334U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache:PutObjectCollectionToFile: An persisted object collection item could not be added to the configuration file system cache.  The item will be placed in the cache on the next fetch. {0}", new object[] { ex3.ToString() });
			}
			finally
			{
				if (spmonitoredScope2 != null)
				{
					((IDisposable)spmonitoredScope2).Dispose();
				}
			}
			SPPersistedObjectCollectionType sppersistedObjectCollectionType;
			Guid guid2;
			Guid guid3;
			if (SPPersistedObjectCollectionCache.TryParseFileInfo(collectionFileInfo, out sppersistedObjectCollectionType, out guid2, out guid3))
			{
				SPPersistedObjectStatisticsProvider.LogSPPersistedObjectStatistic(guid2, guid3.ToString(), string.Empty, SPPersistedObjectOperation.PutCollectionInFile, objIds.Count, spmonitoredScope);
			}
		}

		// Token: 0x060063AB RID: 25515 RVA: 0x002EDDE4 File Offset: 0x002EBFE4
		private static bool UpdateDependencyCollectionCacheForObject(SPConfigurationDatabase configDb, Guid objectId, Type objectType, SPPersistedObjectChangeEvent changeType, Dictionary<FileInfo, List<Guid>> hotCollections, bool justDirtyCollections)
		{
			bool flag = false;
			if (configDb == null || objectId == Guid.Empty || hotCollections == null)
			{
				ULS.SendTraceTag(6563335U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.UpdateDependencyCollectionCacheForObject: invalid parameters configDb={0}, objectId={1}, objectType={2}, changeType={3}, hotCollections={4}", new object[] { configDb, objectId, objectType, changeType, hotCollections });
				return flag;
			}
			TraceSeverity traceSeverity = (justDirtyCollections ? TraceSeverity.Verbose : TraceSeverity.Medium);
			using (new SPMonitoredScope("Updating dependency collection file cache.", traceSeverity, new ISPScopedPerformanceMonitor[0]))
			{
				SPVolatileCache<Type, SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids>> spvolatileCache = SPPersistedObjectCollectionCache.s_DependencyCollectionCache;
				if (changeType != SPPersistedObjectChangeEvent.Delete)
				{
					configDb.GetObject(objectId, true, true);
				}
				foreach (Type type in spvolatileCache.Keys)
				{
					if (spvolatileCache[type] != null)
					{
						foreach (Guid guid in spvolatileCache[type].Keys)
						{
							if (guid == objectId)
							{
								spvolatileCache[type].Invalidate(guid);
								FileInfo fileInfo = SPPersistedObjectCollectionCache.GetFileInfo(SPPersistedObjectCollectionType.Dependency, guid, type);
								if (fileInfo.Exists)
								{
									try
									{
										SPServer.DeleteFileOrDirectory(fileInfo);
									}
									catch
									{
										ULS.SendTraceTag(6686733U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Cannot delete file {0} to invalidate file cache, clearing all caches", new object[] { fileInfo.Name });
										SPPersistedObjectCollectionCache.Clear();
									}
								}
							}
						}
					}
				}
				foreach (Type type2 in spvolatileCache.Keys)
				{
					SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids> spvolatileCache2 = spvolatileCache[type2];
					if (spvolatileCache2 != null)
					{
						foreach (Guid guid2 in spvolatileCache2.Keys)
						{
							if (justDirtyCollections)
							{
								if (spvolatileCache2[guid2] != null && SPPersistedObjectCollectionCache.CouldDirtyCollection(type2, SPPersistedObjectCollectionType.Dependency))
								{
									spvolatileCache2[guid2].IsDirty = true;
								}
							}
							else
							{
								List<Guid> list = SPPersistedObjectCollectionCache.FetchObjectCollectionFromDatabase(configDb, SPPersistedObjectCollectionType.Dependency, guid2, type2.GUID);
								if (list != null)
								{
									ULS.SendTraceTag(8176065U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.UpdateDependencyCollectionCacheForObject: Got {0} objects from DB", new object[] { list.Count });
									spvolatileCache2[guid2] = new SPPersistedObjectCollectionCache.DirtiableListOfGuids(list);
								}
								flag = true;
								FileInfo fileInfo2 = SPPersistedObjectCollectionCache.GetFileInfo(SPPersistedObjectCollectionType.Dependency, guid2, type2);
								if (!hotCollections.ContainsKey(fileInfo2))
								{
									hotCollections.Add(fileInfo2, spvolatileCache2[guid2].Ids);
								}
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x060063AC RID: 25516 RVA: 0x002EE0BC File Offset: 0x002EC2BC
		private static bool UpdateChildCollectionCacheForObject(SPConfigurationDatabase configDb, Guid objectId, Type objectType, SPPersistedObjectChangeEvent changeType, Dictionary<FileInfo, List<Guid>> hotCollections, bool justDirtyCollections)
		{
			bool flag = false;
			if (configDb == null || objectId == Guid.Empty || objectType == null || hotCollections == null)
			{
				ULS.SendTraceTag(6563336U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.UpdateChildCollectionCacheForObject: invalid parameters configDb={0}, objectId={1}, objectType={2}, changeType={3}, hotCollections={4}", new object[] { configDb, objectId, objectType, changeType, hotCollections });
				return flag;
			}
			TraceSeverity traceSeverity = (justDirtyCollections ? TraceSeverity.Verbose : TraceSeverity.Medium);
			using (new SPMonitoredScope("Updating child collection file cache.", traceSeverity, new ISPScopedPerformanceMonitor[0]))
			{
				SPVolatileCache<Type, SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids>> spvolatileCache = SPPersistedObjectCollectionCache.s_ChildCollectionCache;
				if (changeType != SPPersistedObjectChangeEvent.Delete)
				{
					SPPersistedObject @object = configDb.GetObject(objectId, true, true);
					if (@object != null)
					{
						Guid parentId = @object.ParentId;
						if (spvolatileCache[objectType] == null)
						{
							spvolatileCache[objectType] = new SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids>();
						}
						foreach (Type type in spvolatileCache.Keys)
						{
							if (spvolatileCache[type] != null && (objectType.Equals(type) || objectType.IsSubclassOf(type)))
							{
								SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids> spvolatileCache2 = spvolatileCache[type];
								if (justDirtyCollections)
								{
									if (spvolatileCache2[parentId] != null)
									{
										spvolatileCache2[parentId].IsDirty = true;
									}
								}
								else
								{
									List<Guid> list = SPPersistedObjectCollectionCache.FetchObjectCollectionFromDatabase(configDb, SPPersistedObjectCollectionType.Children, parentId, type.GUID);
									if (list != null)
									{
										ULS.SendTraceTag(8176066U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.UpdateChildCollectionCacheForObject: Got {0} objects from DB", new object[] { list.Count });
										flag = true;
										FileInfo fileInfo = SPPersistedObjectCollectionCache.GetFileInfo(SPPersistedObjectCollectionType.Children, parentId, type);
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
									spvolatileCache[type][parentId] = new SPPersistedObjectCollectionCache.DirtiableListOfGuids(list);
								}
							}
						}
					}
				}
				else
				{
					foreach (Type type2 in spvolatileCache.Keys)
					{
						if (spvolatileCache[type2] != null && (objectType.Equals(type2) || objectType.IsSubclassOf(type2)))
						{
							foreach (Guid guid in spvolatileCache[type2].Keys)
							{
								if (spvolatileCache[type2][guid] != null && spvolatileCache[type2][guid].Ids != null && spvolatileCache[type2][guid].Ids.Contains(objectId))
								{
									List<Guid> list2 = new List<Guid>(spvolatileCache[type2][guid].Ids);
									list2.Remove(objectId);
									spvolatileCache[type2][guid] = new SPPersistedObjectCollectionCache.DirtiableListOfGuids(list2);
									flag = true;
									FileInfo fileInfo2 = SPPersistedObjectCollectionCache.GetFileInfo(SPPersistedObjectCollectionType.Children, guid, type2);
									if (!hotCollections.ContainsKey(fileInfo2))
									{
										hotCollections.Add(fileInfo2, null);
									}
									hotCollections[fileInfo2] = spvolatileCache[type2][guid].Ids;
								}
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x060063AD RID: 25517 RVA: 0x002EE418 File Offset: 0x002EC618
		private static bool UpdateCollectionCacheForObject(SPConfigurationDatabase configDb, SPPersistedObjectCollectionType collectionType, Guid objectId, Type objectType, SPPersistedObjectChangeEvent changeType, Dictionary<FileInfo, List<Guid>> hotCollections, bool justDirtyCollections)
		{
			bool flag = false;
			if (configDb == null || objectId == Guid.Empty || (objectType == null && changeType != SPPersistedObjectChangeEvent.Delete && collectionType != SPPersistedObjectCollectionType.Dependency) || hotCollections == null)
			{
				ULS.SendTraceTag(17946003U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.UpdateCollectionCacheForObject: invalid parameters configDb={0}, collectionType={1}, objectId={2}, objectType={3}, changeType={4}, hotCollections={5}", new object[] { configDb, collectionType, objectId, objectType, changeType, hotCollections });
				return flag;
			}
			TraceSeverity traceSeverity = (justDirtyCollections ? TraceSeverity.Verbose : TraceSeverity.Medium);
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Updating {0} collection cache.", new object[] { collectionType }), traceSeverity, new ISPScopedPerformanceMonitor[0]))
			{
				SPVolatileCache<Type, SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids>> spvolatileCache = ((collectionType == SPPersistedObjectCollectionType.Children) ? SPPersistedObjectCollectionCache.s_ChildCollectionCache : SPPersistedObjectCollectionCache.s_DependencyCollectionCache);
				if (collectionType == SPPersistedObjectCollectionType.Children && changeType != SPPersistedObjectChangeEvent.Delete)
				{
					SPPersistedObject @object = configDb.GetObject(objectId, true, true);
					if (@object != null)
					{
						Guid parentId = @object.ParentId;
						if (spvolatileCache[objectType] == null)
						{
							spvolatileCache[objectType] = new SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids>();
						}
						foreach (Type type in spvolatileCache.Keys)
						{
							if (spvolatileCache[type] != null && (objectType.Equals(type) || objectType.IsSubclassOf(type)))
							{
								SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids> spvolatileCache2 = spvolatileCache[type];
								if (justDirtyCollections)
								{
									if (spvolatileCache2[parentId] != null && SPPersistedObjectCollectionCache.CouldDirtyCollection(type, collectionType))
									{
										spvolatileCache2[parentId].IsDirty = true;
									}
								}
								else if (!SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
								{
									List<Guid> list = SPPersistedObjectCollectionCache.FetchObjectCollectionFromDatabase(configDb, collectionType, parentId, type.GUID);
									if (list != null)
									{
										ULS.SendTraceTag(17946004U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.UpdateCollectionCacheForObject: Got {0} objects from DB", new object[] { list.Count });
										flag = true;
										FileInfo fileInfo = SPPersistedObjectCollectionCache.GetFileInfo(collectionType, parentId, type);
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
									spvolatileCache[type][parentId] = new SPPersistedObjectCollectionCache.DirtiableListOfGuids(list);
								}
							}
						}
					}
				}
				else
				{
					foreach (Type type2 in spvolatileCache.Keys)
					{
						if (spvolatileCache[type2] != null && (changeType == SPPersistedObjectChangeEvent.Delete || !(objectType != null) || objectType.Equals(type2) || objectType.IsSubclassOf(type2)))
						{
							if (spvolatileCache[type2].ContainsKey(objectId))
							{
								spvolatileCache[type2].Invalidate(objectId);
								if (!SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
								{
									FileInfo fileInfo2 = SPPersistedObjectCollectionCache.GetFileInfo(collectionType, objectId, type2);
									if (fileInfo2.Exists)
									{
										int k = 0;
										while (k < SPConstants.MaxFileAccessAttempts)
										{
											try
											{
												SPServer.DeleteFileOrDirectory(fileInfo2);
												break;
											}
											catch (Exception ex)
											{
												ULS.SendTraceTag(17946005U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Cannot delete file {0} to invalidate file cache, attempt #{1}. Exception: {2}", new object[] { fileInfo2.Name, k, ex });
												Thread.Sleep(SPServer.GetDelay(k));
												k++;
											}
										}
										if (k >= SPConstants.MaxFileAccessAttempts)
										{
											ULS.SendTraceTag(17946006U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Cannot delete file {0} to invalidate file cache, clearing memory cache.", new object[] { fileInfo2.Name });
											SPPersistedObjectCollectionCache.Clear(false);
										}
									}
								}
							}
							foreach (Guid guid in spvolatileCache[type2].Keys)
							{
								if (spvolatileCache[type2][guid] != null && (collectionType == SPPersistedObjectCollectionType.Dependency || (spvolatileCache[type2][guid].Ids != null && spvolatileCache[type2][guid].Ids.Contains(objectId))))
								{
									if (justDirtyCollections && SPPersistedObjectCollectionCache.CouldDirtyCollection(type2, collectionType))
									{
										spvolatileCache[type2][guid].IsDirty = true;
									}
									else if (!SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
									{
										if (changeType == SPPersistedObjectChangeEvent.Delete)
										{
											List<Guid> list2 = new List<Guid>(spvolatileCache[type2][guid].Ids);
											list2.Remove(objectId);
											spvolatileCache[type2][guid] = new SPPersistedObjectCollectionCache.DirtiableListOfGuids(list2);
										}
										else
										{
											List<Guid> list3 = SPPersistedObjectCollectionCache.FetchObjectCollectionFromDatabase(configDb, collectionType, guid, type2.GUID);
											if (list3 != null)
											{
												ULS.SendTraceTag(17946007U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.UpdateCollectionCacheForObject: Got {0} objects from DB", new object[] { list3.Count });
												spvolatileCache[type2][guid] = new SPPersistedObjectCollectionCache.DirtiableListOfGuids(list3);
											}
										}
										flag = true;
										FileInfo fileInfo3 = SPPersistedObjectCollectionCache.GetFileInfo(collectionType, guid, type2);
										if (!hotCollections.ContainsKey(fileInfo3))
										{
											hotCollections.Add(fileInfo3, null);
										}
										hotCollections[fileInfo3] = spvolatileCache[type2][guid].Ids;
									}
								}
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x060063AE RID: 25518 RVA: 0x002EE978 File Offset: 0x002ECB78
		private static void DirtyCollections(SPConfigurationDatabase configDb, SPPersistedObjectCollectionType collectionType)
		{
			SPVolatileCache<Type, SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids>> spvolatileCache = ((collectionType == SPPersistedObjectCollectionType.Children) ? SPPersistedObjectCollectionCache.s_ChildCollectionCache : SPPersistedObjectCollectionCache.s_DependencyCollectionCache);
			foreach (Type type in spvolatileCache.Keys)
			{
				int num = 0;
				SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids> spvolatileCache2 = spvolatileCache[type];
				if (spvolatileCache2 != null && SPPersistedObjectCollectionCache.CouldDirtyCollection(type, collectionType))
				{
					foreach (Guid guid in spvolatileCache2.Keys)
					{
						SPPersistedObjectCollectionCache.DirtiableListOfGuids dirtiableListOfGuids = spvolatileCache2[guid];
						if (dirtiableListOfGuids != null)
						{
							dirtiableListOfGuids.IsDirty = true;
							num++;
						}
					}
					if (num > 0)
					{
						ULS.SendTraceTag(17946008U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Dirtied {0} {1}:{2} [{3}] Collections", new object[] { num, collectionType, type.FullName, type.GUID });
					}
				}
			}
		}

		// Token: 0x060063AF RID: 25519 RVA: 0x002EEA70 File Offset: 0x002ECC70
		private static void RefreshDirtyCollections(SPConfigurationDatabase configDb, SPPersistedObjectCollectionType collectionType)
		{
			SPVolatileCache<Type, SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids>> spvolatileCache = ((collectionType == SPPersistedObjectCollectionType.Children) ? SPPersistedObjectCollectionCache.s_ChildCollectionCache : SPPersistedObjectCollectionCache.s_DependencyCollectionCache);
			foreach (Type type in spvolatileCache.Keys)
			{
				int num = 0;
				SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids> spvolatileCache2 = spvolatileCache[type];
				if (spvolatileCache2 != null)
				{
					foreach (Guid guid in spvolatileCache2.Keys)
					{
						SPPersistedObjectCollectionCache.DirtiableListOfGuids dirtiableListOfGuids = spvolatileCache2[guid];
						if (dirtiableListOfGuids != null && dirtiableListOfGuids.IsDirty)
						{
							num++;
							List<Guid> list = null;
							SPPersistedObject @object = configDb.GetObject(guid);
							if (@object != null)
							{
								list = SPPersistedObjectCollectionCache.Get(@object, collectionType, type, false, true, true, false, false);
							}
							if (list != null)
							{
								ULS.SendTraceTag(16921180U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectCollectionCache.RefreshDirtyCollections: Got {0} objects from DB", new object[] { list.Count });
								spvolatileCache2[guid] = new SPPersistedObjectCollectionCache.DirtiableListOfGuids(list);
							}
							else
							{
								spvolatileCache2[guid] = null;
							}
						}
					}
					if (num > 0)
					{
						ULS.SendTraceTag(16921181U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Refreshed {0} {1}:{2} Dirty Collections", new object[] { num, collectionType, type.GUID });
					}
				}
			}
		}

		// Token: 0x060063B0 RID: 25520 RVA: 0x002EEBD0 File Offset: 0x002ECDD0
		private static void UpdateCollectionCache(SPPersistedObjectCollectionType collectionType, Guid collectionParentId, Guid objectTypeGuid, List<Guid> objectIdList)
		{
			if (collectionParentId == Guid.Empty || objectTypeGuid == Guid.Empty)
			{
				ULS.SendTraceTag(6563337U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectCollectionCache.UpdateCollectionCache: invalid parameters collectionParentId={0}, objectTypeGuid={1}", new object[] { collectionParentId, objectTypeGuid });
				return;
			}
			SPVolatileCache<Type, SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids>> spvolatileCache = ((collectionType == SPPersistedObjectCollectionType.Children) ? SPPersistedObjectCollectionCache.s_ChildCollectionCache : SPPersistedObjectCollectionCache.s_DependencyCollectionCache);
			Type[] keys = spvolatileCache.Keys;
			int i = 0;
			while (i < keys.Length)
			{
				Type type = keys[i];
				if (type.GUID.Equals(objectTypeGuid))
				{
					SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids> spvolatileCache2 = spvolatileCache[type];
					if (spvolatileCache2 != null && spvolatileCache2.ContainsKey(collectionParentId))
					{
						spvolatileCache2[collectionParentId] = new SPPersistedObjectCollectionCache.DirtiableListOfGuids(objectIdList);
						return;
					}
					break;
				}
				else
				{
					i++;
				}
			}
		}

		// Token: 0x060063B1 RID: 25521 RVA: 0x002EEC90 File Offset: 0x002ECE90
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
			foreach (Guid guid in objectIds1)
			{
				if (!hashSet.Contains(guid))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060063B2 RID: 25522 RVA: 0x002EED30 File Offset: 0x002ECF30
		private static void DeleteCollectionCacheFiles()
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(SPPersistedObjectCollectionCache.CacheDirectory);
			if (directoryInfo != null && directoryInfo.Exists)
			{
				FileInfo[] files = directoryInfo.GetFiles("*" + SPPersistedObjectCollectionCache.CollectionCacheFileExtension);
				foreach (FileInfo fileInfo in files)
				{
					SPServer.DeleteFileOrDirectory(fileInfo);
				}
			}
			SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementCacheClearCounter();
		}

		// Token: 0x17001C38 RID: 7224
		// (get) Token: 0x060063B3 RID: 25523 RVA: 0x002EED92 File Offset: 0x002ECF92
		internal static bool WebAppCachingEnabled
		{
			get
			{
				return SPPersistedObjectCollectionCache.r_webAppCachingEnabled && SPGlobal.IsSPO;
			}
		}

		// Token: 0x060063B4 RID: 25524 RVA: 0x002EEDA4 File Offset: 0x002ECFA4
		private static bool CouldDirtyCollection(Type collectionObjectType, SPPersistedObjectCollectionType collectionType)
		{
			bool flag = true;
			if (SPPersistedObjectCollectionCache.WebAppCachingEnabled && collectionType == SPPersistedObjectCollectionType.Dependency && collectionObjectType.GUID == typeof(SPWebApplication).GUID)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x04003B79 RID: 15225
		private static SPVolatileCache<Type, SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids>> s_ChildCollectionCache = new SPVolatileCache<Type, SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids>>();

		// Token: 0x04003B7A RID: 15226
		private static SPVolatileCache<Type, SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids>> s_DependencyCollectionCache = new SPVolatileCache<Type, SPVolatileCache<Guid, SPPersistedObjectCollectionCache.DirtiableListOfGuids>>();

		// Token: 0x04003B7B RID: 15227
		private static SPPersistedObjectDerivedCollectionCache s_ContainerFieldsCollectionCache = new SPPersistedObjectDerivedCollectionCache();

		// Token: 0x04003B7C RID: 15228
		private static object s_cacheLock = new object();

		// Token: 0x04003B7D RID: 15229
		internal static SPCachePerformanceProvider s_CollectionCacheProvider = new SPCachePerformanceProvider();

		// Token: 0x04003B7E RID: 15230
		private static readonly Guid s_SPEED_ConfigDB_invalidateMemoryCollectionCacheOnInterveningUpdate = new Guid("D5B48BC7-6CC5-4259-935E-9FE599A8A6DD");

		// Token: 0x04003B7F RID: 15231
		private static readonly bool r_webAppCachingEnabled = true;

		// Token: 0x02000963 RID: 2403
		private class DirtiableListOfGuids
		{
			// Token: 0x17001C39 RID: 7225
			// (get) Token: 0x060063B6 RID: 25526 RVA: 0x002EEE34 File Offset: 0x002ED034
			// (set) Token: 0x060063B7 RID: 25527 RVA: 0x002EEE3C File Offset: 0x002ED03C
			public bool IsDirty
			{
				get
				{
					return this.isDirty;
				}
				set
				{
					this.isDirty = value;
				}
			}

			// Token: 0x17001C3A RID: 7226
			// (get) Token: 0x060063B8 RID: 25528 RVA: 0x002EEE45 File Offset: 0x002ED045
			// (set) Token: 0x060063B9 RID: 25529 RVA: 0x002EEE57 File Offset: 0x002ED057
			public List<Guid> Ids
			{
				get
				{
					if (!this.IsDirty)
					{
						return this.ids;
					}
					return null;
				}
				set
				{
					this.ids = value;
				}
			}

			// Token: 0x060063BA RID: 25530 RVA: 0x002EEE60 File Offset: 0x002ED060
			public DirtiableListOfGuids(List<Guid> ids)
			{
				this.Ids = ids;
				this.IsDirty = false;
			}

			// Token: 0x04003B80 RID: 15232
			private bool isDirty;

			// Token: 0x04003B81 RID: 15233
			private List<Guid> ids;
		}
	}
}
