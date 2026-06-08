using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000972 RID: 2418
	internal class SPPersistedObjectDerivedCollectionCache
	{
		// Token: 0x17001C43 RID: 7235
		// (get) Token: 0x060063E3 RID: 25571 RVA: 0x002EF7E2 File Offset: 0x002ED9E2
		internal static object CacheLock
		{
			get
			{
				return LazyInitializer.EnsureInitialized<object>(ref SPPersistedObjectDerivedCollectionCache.s_cacheLock);
			}
		}

		// Token: 0x17001C44 RID: 7236
		// (get) Token: 0x060063E4 RID: 25572 RVA: 0x002EF7EE File Offset: 0x002ED9EE
		internal static string CacheDirectory
		{
			get
			{
				return SPAdministrationServiceUtilities.ConfigurationCacheDirectoryPath + "DerivedCollection\\";
			}
		}

		// Token: 0x17001C45 RID: 7237
		// (get) Token: 0x060063E5 RID: 25573 RVA: 0x002EF7FF File Offset: 0x002ED9FF
		internal static string CacheFileName
		{
			get
			{
				return SPPersistedObjectDerivedCollectionCache.CacheDirectory + "Collections" + SPPersistedObjectDerivedCollectionCache.CacheFileExtension;
			}
		}

		// Token: 0x17001C46 RID: 7238
		// (get) Token: 0x060063E6 RID: 25574 RVA: 0x002EF815 File Offset: 0x002EDA15
		internal static string CacheFileExtension
		{
			get
			{
				return ".dcc";
			}
		}

		// Token: 0x17001C47 RID: 7239
		// (get) Token: 0x060063E7 RID: 25575 RVA: 0x002EF81C File Offset: 0x002EDA1C
		internal static string DisableFileCacheFlag
		{
			get
			{
				return "Disabled";
			}
		}

		// Token: 0x17001C48 RID: 7240
		// (get) Token: 0x060063E8 RID: 25576 RVA: 0x002EF823 File Offset: 0x002EDA23
		internal static string PermanentlyDisableFileCacheFlag
		{
			get
			{
				return "PermanentlyDisabled";
			}
		}

		// Token: 0x17001C49 RID: 7241
		// (get) Token: 0x060063E9 RID: 25577 RVA: 0x002EF82A File Offset: 0x002EDA2A
		// (set) Token: 0x060063EA RID: 25578 RVA: 0x002EF85C File Offset: 0x002EDA5C
		internal static bool FileCacheEnabled
		{
			get
			{
				return !File.Exists(Path.Combine(SPPersistedObjectDerivedCollectionCache.CacheDirectory, SPPersistedObjectDerivedCollectionCache.DisableFileCacheFlag)) && !File.Exists(Path.Combine(SPPersistedObjectDerivedCollectionCache.CacheDirectory, SPPersistedObjectDerivedCollectionCache.PermanentlyDisableFileCacheFlag));
			}
			set
			{
				using (SecurityContext.RevertToSelf())
				{
					bool flag = File.Exists(Path.Combine(SPPersistedObjectDerivedCollectionCache.CacheDirectory, SPPersistedObjectDerivedCollectionCache.DisableFileCacheFlag));
					bool flag2 = File.Exists(Path.Combine(SPPersistedObjectDerivedCollectionCache.CacheDirectory, SPPersistedObjectDerivedCollectionCache.PermanentlyDisableFileCacheFlag));
					if (value && flag && !flag2)
					{
						ULS.SendTraceTag(17946011U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectDerivedCollectionCache.set_FileCacheEnabled: Enabling collection file cache.");
						try
						{
							SPPersistedObjectDerivedCollectionCache.DeleteCollectionCacheFiles();
							SPServer.DeleteFileOrDirectory(new FileInfo(Path.Combine(SPPersistedObjectDerivedCollectionCache.CacheDirectory, SPPersistedObjectDerivedCollectionCache.DisableFileCacheFlag)));
							goto IL_0123;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(17946012U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache: Cannot enabled file cache. Exception: {0}", new object[] { ex });
							goto IL_0123;
						}
					}
					if (!value && !flag)
					{
						ULS.SendTraceTag(17946013U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectDerivedCollectionCache.set_FileCacheEnabled: Disabling collection file cache and delete all cache files.");
						try
						{
							SPPersistedObjectDerivedCollectionCache.EnsureCacheDirectoryExists();
							SPPersistedObjectDerivedCollectionCache.DeleteCollectionCacheFiles();
							using (FileStream fileStream = SPServer.OpenFile(new FileInfo(Path.Combine(SPPersistedObjectDerivedCollectionCache.CacheDirectory, SPPersistedObjectDerivedCollectionCache.DisableFileCacheFlag)), true))
							{
								fileStream.Flush();
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(17946014U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache: Cannot disable file cache. Exception: {0}", new object[] { ex2 });
						}
					}
					IL_0123:;
				}
			}
		}

		// Token: 0x060063EB RID: 25579 RVA: 0x002EF9FC File Offset: 0x002EDBFC
		public static void EnsureCacheDirectoryExists()
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(SPPersistedObjectDerivedCollectionCache.CacheDirectory);
			if (!directoryInfo.Exists)
			{
				try
				{
					SPServer.CreateDirectory(SPPersistedObjectDerivedCollectionCache.CacheDirectory, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17946015U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Cannot create container collection cache folder. Exception: {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x060063EC RID: 25580 RVA: 0x002EFA60 File Offset: 0x002EDC60
		public unsafe static void PutToFile(long configVersion, Dictionary<Guid, SPPersistedObjectClassRecord> classDict, List<SPPersistedObjectDependencyRecord> dependencyRecords, List<SPPersistedObjectContainerFields> objectContainerFields)
		{
			if (classDict == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(17946016U, ULSCat.msoulscat_WSS_ConfigCache, "classDict", typeof(Dictionary<Guid, SPPersistedObjectClassRecord>));
			}
			if (dependencyRecords == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(17946017U, ULSCat.msoulscat_WSS_ConfigCache, "dependencyRecords", typeof(List<SPPersistedObjectDependencyRecord>));
			}
			if (objectContainerFields == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(17946018U, ULSCat.msoulscat_WSS_ConfigCache, "objectContainerFields", typeof(List<SPPersistedObjectContainerFields>));
			}
			if (!SPSecurity.AdministrationAllowedInCurrentProcess)
			{
				ULS.SendTraceTag(17946019U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.PutToFile: no-op since current process is not administrative process.");
				return;
			}
			using (new SPMonitoredScope("Write object container fields collection to File", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						SPPersistedObjectDerivedCollectionCache.EnsureCacheDirectoryExists();
						string cacheFileName = SPPersistedObjectDerivedCollectionCache.CacheFileName;
						string text = cacheFileName + ".tmp";
						FileInfo fileInfo = new FileInfo(text);
						try
						{
							using (BinaryWriter binaryWriter = new BinaryWriter(SPServer.OpenFile(fileInfo, true)))
							{
								SPPersistedObjectContainerCollectionHeader sppersistedObjectContainerCollectionHeader;
								sppersistedObjectContainerCollectionHeader.CacheVersion = 1;
								sppersistedObjectContainerCollectionHeader.ConfigVersion = configVersion;
								sppersistedObjectContainerCollectionHeader.ClassCount = classDict.Count;
								sppersistedObjectContainerCollectionHeader.DependencyCount = dependencyRecords.Count;
								sppersistedObjectContainerCollectionHeader.ObjectCount = objectContainerFields.Count;
								byte[] array = new byte[sizeof(SPPersistedObjectContainerCollectionHeader)];
								IntPtr intPtr = new IntPtr((void*)(&sppersistedObjectContainerCollectionHeader));
								Marshal.Copy(intPtr, array, 0, sizeof(SPPersistedObjectContainerCollectionHeader));
								binaryWriter.Write(array);
								binaryWriter.Write(3482482376776109891L);
								binaryWriter.Write(3482203161068915779L);
								List<SPPersistedObjectClassRecord> list = new List<SPPersistedObjectClassRecord>(classDict.Values);
								list.Sort(new SPPOCRComparer());
								byte[] array2 = new byte[sizeof(SPPersistedObjectClassRecord)];
								foreach (SPPersistedObjectClassRecord sppersistedObjectClassRecord in list)
								{
									SPPersistedObjectClassRecord sppersistedObjectClassRecord2 = sppersistedObjectClassRecord;
									IntPtr intPtr2 = new IntPtr((void*)(&sppersistedObjectClassRecord2));
									Marshal.Copy(intPtr2, array2, 0, sizeof(SPPersistedObjectClassRecord));
									binaryWriter.Write(array2);
								}
								binaryWriter.Write(3554260755106843715L);
								binaryWriter.Write(3482499986142283076L);
								byte[] array3 = new byte[sizeof(SPPersistedObjectDependencyRecord)];
								foreach (SPPersistedObjectDependencyRecord sppersistedObjectDependencyRecord in dependencyRecords)
								{
									SPPersistedObjectDependencyRecord sppersistedObjectDependencyRecord2 = sppersistedObjectDependencyRecord;
									IntPtr intPtr3 = new IntPtr((void*)(&sppersistedObjectDependencyRecord2));
									Marshal.Copy(intPtr3, array3, 0, sizeof(SPPersistedObjectDependencyRecord));
									binaryWriter.Write(array3);
								}
								binaryWriter.Write(3554557580180211012L);
								binaryWriter.Write(3482499986141889103L);
								byte[] array4 = new byte[sizeof(SPPersistedObjectContainerFields)];
								foreach (SPPersistedObjectContainerFields sppersistedObjectContainerFields in objectContainerFields)
								{
									SPPersistedObjectContainerFields sppersistedObjectContainerFields2 = sppersistedObjectContainerFields;
									IntPtr intPtr4 = new IntPtr((void*)(&sppersistedObjectContainerFields2));
									Marshal.Copy(intPtr4, array4, 0, sizeof(SPPersistedObjectContainerFields));
									binaryWriter.Write(array4);
								}
								binaryWriter.Write(3554557580179817039L);
								binaryWriter.Write(3554539970814037827L);
								binaryWriter.Flush();
							}
							if (SPConfigurationDatabaseDebuggingSettings.UseCacheFileReplaceInsteadOfCopy)
							{
								SPServer.ReplaceFile(fileInfo, cacheFileName);
							}
							else
							{
								SPServer.CopyFile(fileInfo, cacheFileName, true);
							}
							if (SPConfigurationDatabaseDebuggingSettings.RefreshInMemoryDerivedCollectionCacheOnUpdate && SPPersistedObjectDerivedCollectionCache.s_cacheState != null && SPPersistedObjectDerivedCollectionCache.s_cacheState.ConfigVersion < configVersion)
							{
								ULS.SendTraceTag(19162262U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.PutToFile(...): refreshing in-memory cache after update: old version [{0}], new version [{1}].", new object[]
								{
									SPPersistedObjectDerivedCollectionCache.s_cacheState.ConfigVersion,
									configVersion
								});
								if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
								{
									SPPersistedObjectDerivedCollectionCache.s_cacheState = new SPPersistedObjectDerivedCollectionCacheState(configVersion, classDict, dependencyRecords, objectContainerFields);
								}
								else
								{
									List<SPPersistedObjectContainerFields> list2 = new List<SPPersistedObjectContainerFields>(objectContainerFields);
									list2.Sort(new SPPOCFComparerById());
									SPPersistedObjectDerivedCollectionCache.s_cacheState = new SPPersistedObjectDerivedCollectionCacheState(configVersion, classDict, dependencyRecords, objectContainerFields, list2);
								}
							}
							ULS.SendTraceTag(17946048U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.PutToFile(...) succeeded. Updated file {0}, class count={1}, dependency count={2}, object count={3}, config version=[{4}]", new object[] { cacheFileName, classDict.Count, dependencyRecords.Count, objectContainerFields.Count, configVersion });
						}
						catch (IOException ex)
						{
							ULS.SendTraceTag(17946049U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.PutToFile(...) got IOException. Message: {0}", new object[] { ex.Message });
							throw;
						}
						finally
						{
							try
							{
								SPServer.DeleteFileOrDirectory(fileInfo);
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(17946050U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.PutToFile(...) could not delete temp file {0}. Exception: {1}", new object[] { text, ex2 });
							}
						}
					}
					SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementFileUpdateCounter();
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(17946051U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache:PutToFile: The child collection cache could not be updated.  The cache needs to be rebuilt. {0}", new object[] { ex3.ToString() });
					throw;
				}
			}
		}

		// Token: 0x060063ED RID: 25581 RVA: 0x002F002C File Offset: 0x002EE22C
		private static bool VerifyMagicNumber(BinaryReader br, long lMagic)
		{
			bool flag = true;
			try
			{
				long num = br.ReadInt64();
				if (num != lMagic)
				{
					ULS.SendTraceTag(17946052U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache:VerifyMagicNumber: Mismatch while verifying magic number expected {0:X8}, read {1:X8}.", new object[] { lMagic, num });
					flag = false;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17946053U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache:VerifyMagicNumber: Encountered exception while verifying magic number {0:X8}. {1}.", new object[]
				{
					lMagic,
					ex.ToString()
				});
				flag = false;
			}
			return flag;
		}

		// Token: 0x060063EE RID: 25582 RVA: 0x002F00C4 File Offset: 0x002EE2C4
		public static bool ReadFromFile(out SPPersistedObjectDerivedCollectionCacheState cacheState)
		{
			return SPPersistedObjectDerivedCollectionCache.ReadFromFile(null, out cacheState);
		}

		// Token: 0x060063EF RID: 25583 RVA: 0x002F00D0 File Offset: 0x002EE2D0
		public unsafe static bool ReadFromFile(SPPersistedObjectDerivedCollectionCacheState oldCacheState, out SPPersistedObjectDerivedCollectionCacheState cacheState)
		{
			bool flag = true;
			long num = 0L;
			Dictionary<Guid, SPPersistedObjectClassRecord> dictionary = null;
			List<SPPersistedObjectDependencyRecord> list = null;
			List<SPPersistedObjectContainerFields> list2 = null;
			cacheState = null;
			using (new SPMonitoredScope("Read object container fields collection from File", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[0]))
			{
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						string cacheFileName = SPPersistedObjectDerivedCollectionCache.CacheFileName;
						FileInfo fileInfo = new FileInfo(cacheFileName);
						int num2 = 0;
						int num3 = SPConstants.MaxFileAccessAttempts >> 1;
						if (!fileInfo.Exists)
						{
							flag = false;
						}
						else
						{
							while (flag && fileInfo.Exists && num2 < num3)
							{
								try
								{
									using (FileStream fileStream = SPServer.OpenFile(fileInfo, false))
									{
										if (fileStream != null)
										{
											using (BinaryReader binaryReader = new BinaryReader(fileStream))
											{
												num = 0L;
												dictionary = new Dictionary<Guid, SPPersistedObjectClassRecord>();
												list = new List<SPPersistedObjectDependencyRecord>();
												list2 = new List<SPPersistedObjectContainerFields>();
												byte[] array = binaryReader.ReadBytes(sizeof(SPPersistedObjectContainerCollectionHeader));
												SPPersistedObjectContainerCollectionHeader sppersistedObjectContainerCollectionHeader;
												IntPtr intPtr = new IntPtr((void*)(&sppersistedObjectContainerCollectionHeader));
												Marshal.Copy(array, 0, intPtr, sizeof(SPPersistedObjectContainerCollectionHeader));
												if (sppersistedObjectContainerCollectionHeader.CacheVersion != 1 || sppersistedObjectContainerCollectionHeader.ClassCount <= 0 || sppersistedObjectContainerCollectionHeader.DependencyCount < 0 || sppersistedObjectContainerCollectionHeader.ObjectCount <= 0)
												{
													flag = false;
													break;
												}
												num = sppersistedObjectContainerCollectionHeader.ConfigVersion;
												if (oldCacheState != null && oldCacheState.ConfigVersion == num)
												{
													cacheState = oldCacheState;
													break;
												}
												if (!(flag = SPPersistedObjectDerivedCollectionCache.VerifyMagicNumber(binaryReader, 3482482376776109891L)))
												{
													break;
												}
												if (!(flag = SPPersistedObjectDerivedCollectionCache.VerifyMagicNumber(binaryReader, 3482203161068915779L)))
												{
													break;
												}
												int i;
												for (i = 0; i < sppersistedObjectContainerCollectionHeader.ClassCount; i++)
												{
													SPPersistedObjectClassRecord sppersistedObjectClassRecord;
													IntPtr intPtr2 = new IntPtr((void*)(&sppersistedObjectClassRecord));
													byte[] array2 = binaryReader.ReadBytes(sizeof(SPPersistedObjectClassRecord));
													if (array2.Length < sizeof(SPPersistedObjectClassRecord))
													{
														flag = false;
														break;
													}
													Marshal.Copy(array2, 0, intPtr2, sizeof(SPPersistedObjectClassRecord));
													dictionary[sppersistedObjectClassRecord.Id] = sppersistedObjectClassRecord;
												}
												if (i != sppersistedObjectContainerCollectionHeader.ClassCount)
												{
													flag = false;
													break;
												}
												if (!(flag = SPPersistedObjectDerivedCollectionCache.VerifyMagicNumber(binaryReader, 3554260755106843715L)))
												{
													break;
												}
												if (!(flag = SPPersistedObjectDerivedCollectionCache.VerifyMagicNumber(binaryReader, 3482499986142283076L)))
												{
													break;
												}
												for (i = 0; i < sppersistedObjectContainerCollectionHeader.DependencyCount; i++)
												{
													SPPersistedObjectDependencyRecord sppersistedObjectDependencyRecord;
													IntPtr intPtr3 = new IntPtr((void*)(&sppersistedObjectDependencyRecord));
													byte[] array3 = binaryReader.ReadBytes(sizeof(SPPersistedObjectDependencyRecord));
													if (array3.Length < sizeof(SPPersistedObjectDependencyRecord))
													{
														flag = false;
														break;
													}
													Marshal.Copy(array3, 0, intPtr3, sizeof(SPPersistedObjectDependencyRecord));
													list.Add(sppersistedObjectDependencyRecord);
												}
												if (i != sppersistedObjectContainerCollectionHeader.DependencyCount)
												{
													flag = false;
													break;
												}
												if (!(flag = SPPersistedObjectDerivedCollectionCache.VerifyMagicNumber(binaryReader, 3554557580180211012L)))
												{
													break;
												}
												if (!(flag = SPPersistedObjectDerivedCollectionCache.VerifyMagicNumber(binaryReader, 3482499986141889103L)))
												{
													break;
												}
												for (i = 0; i < sppersistedObjectContainerCollectionHeader.ObjectCount; i++)
												{
													SPPersistedObjectContainerFields sppersistedObjectContainerFields;
													IntPtr intPtr4 = new IntPtr((void*)(&sppersistedObjectContainerFields));
													byte[] array4 = binaryReader.ReadBytes(sizeof(SPPersistedObjectContainerFields));
													if (array4.Length < sizeof(SPPersistedObjectContainerFields))
													{
														flag = false;
														break;
													}
													Marshal.Copy(array4, 0, intPtr4, sizeof(SPPersistedObjectContainerFields));
													list2.Add(sppersistedObjectContainerFields);
												}
												if (i != sppersistedObjectContainerCollectionHeader.ObjectCount)
												{
													flag = false;
													break;
												}
												if (!(flag = SPPersistedObjectDerivedCollectionCache.VerifyMagicNumber(binaryReader, 3554557580179817039L)))
												{
													break;
												}
												if (!(flag = SPPersistedObjectDerivedCollectionCache.VerifyMagicNumber(binaryReader, 3554539970814037827L)))
												{
													break;
												}
												if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
												{
													cacheState = new SPPersistedObjectDerivedCollectionCacheState(num, dictionary, list, list2);
												}
												else
												{
													List<SPPersistedObjectContainerFields> list3 = new List<SPPersistedObjectContainerFields>(list2);
													list3.Sort(new SPPOCFComparerById());
													cacheState = new SPPersistedObjectDerivedCollectionCacheState(num, dictionary, list, list2, list3);
												}
											}
										}
										ULS.SendTraceTag(17946054U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.ReadFromFile(...) succeeded. Read file {0}, class count={1}, dependency count={2}, object count={3}, configVersion=[{4}], oldConfigVersion=[{5}]", new object[]
										{
											cacheFileName,
											dictionary.Count,
											list.Count,
											list2.Count,
											num,
											(oldCacheState == null) ? "null" : oldCacheState.ConfigVersion.ToString(CultureInfo.InvariantCulture)
										});
									}
									break;
								}
								catch (IOException ex)
								{
									ULS.SendTraceTag(17946055U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.ReadFromFile(...) got IOException. Try # {0}. Message: {1}", new object[] { num2, ex.Message });
									Thread.Sleep(SPServer.GetDelay(num2));
									num2++;
								}
							}
							if (num2 >= num3)
							{
								flag = false;
							}
						}
					}
				}
				catch (Exception ex2)
				{
					flag = false;
					ULS.SendTraceTag(17946056U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectDerivedCollectionCache:ReadFromFile: Failed reading from the configuration collection file system cache.  The cache needs to be rebuilt. {0}", new object[] { ex2.ToString() });
				}
			}
			if (!flag)
			{
				cacheState = null;
			}
			return flag;
		}

		// Token: 0x060063F0 RID: 25584 RVA: 0x002F0614 File Offset: 0x002EE814
		public static void Update(SPConfigurationDatabase configDb, SPFileSystemCache fileCache, SPPersistedObjectDerivedCollectionCacheState cacheState, Dictionary<Guid, SPPersistedObjectClassRecord> classDict, long newestObjectVersion, SPConfigurationDatabase.RefreshCacheFlags refreshCacheFlags, List<SPPersistedObject> newObjects, List<Guid> deletedObjectGuids, Dictionary<Guid, List<Guid>> objectDependencies, Dictionary<Guid, List<Guid>> objectDependenciesOutgoing)
		{
			bool flag = (refreshCacheFlags & SPConfigurationDatabase.RefreshCacheFlags.CheckExistingObjectCacheEntries) != SPConfigurationDatabase.RefreshCacheFlags.None;
			bool flag2 = (refreshCacheFlags & SPConfigurationDatabase.RefreshCacheFlags.FullRefresh) != SPConfigurationDatabase.RefreshCacheFlags.None;
			if (cacheState == null)
			{
				cacheState = new SPPersistedObjectDerivedCollectionCacheState();
			}
			List<SPPersistedObjectDependencyRecord> list = cacheState.DependencyRecords;
			if (list == null)
			{
				list = new List<SPPersistedObjectDependencyRecord>();
			}
			List<SPPersistedObjectContainerFields> list2 = cacheState.ByParentIdAndId;
			if (list2 == null)
			{
				list2 = new List<SPPersistedObjectContainerFields>();
			}
			SPPOCFComparerByParentIdAndId sppocfcomparerByParentIdAndId = new SPPOCFComparerByParentIdAndId();
			Dictionary<Guid, SPPersistedObject> dictionary = new Dictionary<Guid, SPPersistedObject>();
			HashSet<Guid> hashSet = new HashSet<Guid>(deletedObjectGuids);
			foreach (SPPersistedObject sppersistedObject in newObjects)
			{
				SPPersistedObjectContainerFields sppersistedObjectContainerFields = new SPPersistedObjectContainerFields(sppersistedObject);
				int num = list2.BinarySearch(sppersistedObjectContainerFields, sppocfcomparerByParentIdAndId);
				if (num < 0)
				{
					if (!deletedObjectGuids.Contains(sppersistedObject.Id))
					{
						dictionary[sppersistedObject.Id] = sppersistedObject;
						ULS.SendTraceTag(17946057U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.Update: Found new/reparented object [{0}], fields [{1}].", new object[] { sppersistedObject, sppersistedObjectContainerFields });
					}
				}
				else
				{
					list2[num] = sppersistedObjectContainerFields;
					ULS.SendTraceTag(17946058U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectDerivedCollectionCache.Update: Updating cache for existing object [{0}], fields [{1}].", new object[] { sppersistedObject, sppersistedObjectContainerFields });
				}
			}
			if (dictionary.Count > 0 || deletedObjectGuids.Count > 0)
			{
				List<SPPersistedObjectContainerFields> list3 = new List<SPPersistedObjectContainerFields>();
				bool flag3 = false;
				foreach (SPPersistedObjectContainerFields sppersistedObjectContainerFields2 in list2)
				{
					if (!hashSet.Contains(sppersistedObjectContainerFields2.Id))
					{
						if (dictionary.ContainsKey(sppersistedObjectContainerFields2.Id))
						{
							SPPersistedObject sppersistedObject2 = dictionary[sppersistedObjectContainerFields2.Id];
							SPPersistedObjectContainerFields sppersistedObjectContainerFields3 = new SPPersistedObjectContainerFields(sppersistedObject2);
							list3.Add(sppersistedObjectContainerFields3);
							ULS.SendTraceTag(17946059U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.Update: Found reparented object [{0}], fields [{1}].", new object[] { sppersistedObject2, sppersistedObjectContainerFields3 });
							if (sppersistedObject2.ParentId != sppersistedObjectContainerFields2.ParentId)
							{
								flag3 = true;
							}
							else
							{
								ULS.SendTraceTag(17946060U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.Update: Object that appeared to be reparented had matching parent: object [{0}], fields [{1}].", new object[] { sppersistedObject2, sppersistedObjectContainerFields3 });
							}
							dictionary.Remove(sppersistedObjectContainerFields2.Id);
							hashSet.Add(sppersistedObjectContainerFields2.Id);
						}
						else
						{
							list3.Add(sppersistedObjectContainerFields2);
						}
					}
				}
				foreach (KeyValuePair<Guid, SPPersistedObject> keyValuePair in dictionary)
				{
					flag3 = true;
					SPPersistedObjectContainerFields sppersistedObjectContainerFields4 = new SPPersistedObjectContainerFields(keyValuePair.Value);
					list3.Add(sppersistedObjectContainerFields4);
					ULS.SendTraceTag(17946061U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.Update: Adding new object [{0}], fields [{1}].", new object[] { keyValuePair.Value, sppersistedObjectContainerFields4 });
				}
				if (flag3)
				{
					ULS.SendTraceTag(17946062U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.Update: Resorting array.");
					list3.Sort(sppocfcomparerByParentIdAndId);
				}
				list2 = list3;
			}
			SPPODRComparerByObjectId sppodrcomparerByObjectId = new SPPODRComparerByObjectId();
			SPPODRComparerByDependantId sppodrcomparerByDependantId = new SPPODRComparerByDependantId();
			List<SPPersistedObjectDependencyRecord> list4 = new List<SPPersistedObjectDependencyRecord>(list);
			list4.Sort(sppodrcomparerByDependantId);
			bool flag4 = true;
			foreach (KeyValuePair<Guid, List<Guid>> keyValuePair2 in objectDependenciesOutgoing)
			{
				hashSet.Contains(keyValuePair2.Key);
				int num2 = list4.BinarySearch(new SPPersistedObjectDependencyRecord
				{
					DependantId = keyValuePair2.Key
				}, sppodrcomparerByDependantId);
				if (num2 < 0)
				{
					num2 = ~num2;
				}
				List<Guid> list5 = new List<Guid>();
				while (num2 < list4.Count && list4[num2].DependantId == keyValuePair2.Key)
				{
					if (hashSet.Contains(keyValuePair2.Key) || hashSet.Contains(list4[num2].ObjectId))
					{
						flag4 = true;
						break;
					}
					list5.Add(list4[num2].ObjectId);
					num2++;
				}
				if (flag4 || !SPPersistedObjectCollectionCache.CompareObjectIdListEqual(keyValuePair2.Value, list5, true))
				{
					flag4 = true;
					break;
				}
			}
			if (flag4)
			{
				List<SPPersistedObjectDependencyRecord> list6 = new List<SPPersistedObjectDependencyRecord>();
				foreach (SPPersistedObjectDependencyRecord sppersistedObjectDependencyRecord in list4)
				{
					if (!objectDependenciesOutgoing.ContainsKey(sppersistedObjectDependencyRecord.DependantId) && !hashSet.Contains(sppersistedObjectDependencyRecord.DependantId) && !hashSet.Contains(sppersistedObjectDependencyRecord.ObjectId))
					{
						list6.Add(sppersistedObjectDependencyRecord);
					}
				}
				foreach (KeyValuePair<Guid, List<Guid>> keyValuePair3 in objectDependenciesOutgoing)
				{
					if (!hashSet.Contains(keyValuePair3.Key))
					{
						foreach (Guid guid in keyValuePair3.Value)
						{
							if (!hashSet.Contains(guid))
							{
								list6.Add(new SPPersistedObjectDependencyRecord
								{
									DependantId = keyValuePair3.Key,
									ObjectId = guid
								});
							}
						}
					}
				}
				list6.Sort(sppodrcomparerByObjectId);
				list = list6;
			}
			SPPersistedObjectDerivedCollectionCache.PutToFile(newestObjectVersion, classDict, list, list2);
			if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
			{
				SPPersistedObjectCollectionCache.DirtyAllCollections(configDb);
			}
			SPPersistedObjectDerivedCollectionCache.RefreshDerivedMemoryCaches(configDb);
			SPPersistedObjectDerivedCollectionCache.ValidateUpdate(configDb, fileCache, newestObjectVersion, refreshCacheFlags, newObjects, deletedObjectGuids, objectDependencies);
			if (flag2 && flag)
			{
				SPPersistedObjectDerivedCollectionCache.ReconcileObjectCacheWithDerivedCache(configDb);
			}
		}

		// Token: 0x060063F1 RID: 25585 RVA: 0x002F0C68 File Offset: 0x002EEE68
		internal static bool ValidateUpdate(SPConfigurationDatabase configDb, SPFileSystemCache fileCache, long newestObjectVersion, SPConfigurationDatabase.RefreshCacheFlags refreshCacheFlags, List<SPPersistedObject> newObjects, List<Guid> deletedObjectGuids, Dictionary<Guid, List<Guid>> objectDependencies)
		{
			bool flag = true;
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.VerboseEx;
			if (!ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigCache, ulstraceLevel) && !SPPersistedObjectCollectionCache.ValidateDerivedCollectionCacheUpdateEnabled(configDb))
			{
				return flag;
			}
			try
			{
				List<SPPersistedObjectContainerFields> list = null;
				List<SPPersistedObjectContainerFields> list2 = null;
				Dictionary<Guid, SPPersistedObjectContainerFields> dictionary = null;
				List<SPPersistedObjectDependencyRecord> list3 = null;
				SPPersistedObjectClassDictionary sppersistedObjectClassDictionary = null;
				if (SPPersistedObjectDerivedCollectionCache.FetchDerivedMemoryCaches(configDb, out list, out list2, out dictionary, out list3, out sppersistedObjectClassDictionary))
				{
					SPPOCFComparerByParentIdAndId sppocfcomparerByParentIdAndId = new SPPOCFComparerByParentIdAndId();
					SPPOCFComparerById sppocfcomparerById = new SPPOCFComparerById();
					SPPODRComparerByObjectId sppodrcomparerByObjectId = new SPPODRComparerByObjectId();
					HashSet<Guid> hashSet = new HashSet<Guid>(deletedObjectGuids);
					if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
					{
						if (list.Count != dictionary.Count)
						{
							ULS.SendTraceTag(25262149U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: ParentId and Id Dict cache size mismatch: ParentId has [{0}] and Id has [{1}].", new object[] { list.Count, dictionary.Count });
							flag = false;
						}
					}
					else if (list.Count != list2.Count)
					{
						ULS.SendTraceTag(17946063U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: ParentId and Id cache size mismatch: ParentId has [{0}] and Id has [{1}].", new object[] { list.Count, list2.Count });
						flag = false;
					}
					for (int i = 0; i < list.Count - 1; i++)
					{
						if (sppocfcomparerByParentIdAndId.Compare(list[i], list[i + 1]) >= 0)
						{
							ULS.SendTraceTag(17946064U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: ParentId cache is not sorted: Element at address {0} [{1}] has comparison of {2} to element at address {3} [{4}].", new object[]
							{
								i,
								list[i].ToString(),
								sppocfcomparerByParentIdAndId.Compare(list[i], list[i + 1]),
								i + 1,
								list[i + 1].ToString()
							});
							flag = false;
						}
					}
					if (!SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
					{
						for (int i = 0; i < list2.Count - 1; i++)
						{
							if (sppocfcomparerById.Compare(list2[i], list2[i + 1]) >= 0)
							{
								ULS.SendTraceTag(17946065U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Id cache is not sorted: Element at address {0} [{1}] has comparison of {2} to element at address {3} [{4}].", new object[]
								{
									i,
									list2[i].ToString(),
									sppocfcomparerByParentIdAndId.Compare(list2[i], list2[i + 1]),
									i + 1,
									list2[i + 1].ToString()
								});
								flag = false;
							}
						}
					}
					for (int i = 0; i < list3.Count - 1; i++)
					{
						if (sppodrcomparerByObjectId.Compare(list3[i], list3[i + 1]) >= 0)
						{
							ULS.SendTraceTag(17946066U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Dependency cache is not sorted: Element at address {0} [{1}] has comparison of {2} to element at address {3} [{4}].", new object[]
							{
								i,
								list3[i].ToString(),
								sppodrcomparerByObjectId.Compare(list3[i], list3[i + 1]),
								i + 1,
								list3[i + 1].ToString()
							});
							flag = false;
						}
					}
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.VerboseEx))
					{
						Dictionary<Guid, SPPersistedObjectContainerFields> containerFieldsForAllObjects = fileCache.GetContainerFieldsForAllObjects();
						if (list.Count != containerFieldsForAllObjects.Count)
						{
							ULS.SendTraceTag(17946067U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Persisted cache and regenerated cache size mismatch: Persisted cache has [{0}] and regenerated cache has [{1}].", new object[] { list.Count, containerFieldsForAllObjects.Count });
							flag = false;
						}
						foreach (KeyValuePair<Guid, SPPersistedObjectContainerFields> keyValuePair in containerFieldsForAllObjects)
						{
							bool flag2 = hashSet.Contains(keyValuePair.Key);
							int i = list.BinarySearch(keyValuePair.Value, sppocfcomparerByParentIdAndId);
							if (i < 0 != flag2)
							{
								ULS.SendTraceTag(17946068U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: ParentId cache mismatch for fields entry [{0}] and index {1}.", new object[]
								{
									keyValuePair.Value.ToString(),
									i
								});
								flag = false;
							}
							if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
							{
								bool flag3 = !dictionary.ContainsKey(keyValuePair.Value.Id);
								if (flag3 != flag2)
								{
									ULS.SendTraceTag(25262150U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Id dict cache mismatch for fields entry [{0}].", new object[] { keyValuePair.Value.ToString() });
									flag = false;
								}
							}
							else
							{
								i = list2.BinarySearch(keyValuePair.Value, sppocfcomparerById);
								if (i < 0 != flag2)
								{
									ULS.SendTraceTag(17946069U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Id cache mismatch for fields entry [{0}] and index {1}.", new object[]
									{
										keyValuePair.Value.ToString(),
										i
									});
									flag = false;
								}
							}
						}
					}
					foreach (SPPersistedObject sppersistedObject in newObjects)
					{
						SPPersistedObjectContainerFields sppersistedObjectContainerFields = new SPPersistedObjectContainerFields(sppersistedObject);
						int i = list.BinarySearch(sppersistedObjectContainerFields, sppocfcomparerByParentIdAndId);
						bool flag4 = hashSet.Contains(sppersistedObject.Id);
						if (i < 0 != flag4)
						{
							ULS.SendTraceTag(17946070U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: ParentId cache mismatch for object [{0}] and index {1} and value [{2}].", new object[]
							{
								sppersistedObject,
								i,
								list[Math.Abs(i)]
							});
							flag = false;
						}
						if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
						{
							bool flag5 = !dictionary.ContainsKey(sppersistedObject.Id);
							if (flag5 != flag4)
							{
								ULS.SendTraceTag(25262151U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Id dict cache mismatch for object [{0}] and value [{1}].", new object[]
								{
									sppersistedObject,
									dictionary[sppersistedObject.Id]
								});
								flag = false;
							}
						}
						else
						{
							i = list2.BinarySearch(sppersistedObjectContainerFields, sppocfcomparerById);
							if (i < 0 != flag4)
							{
								ULS.SendTraceTag(17946071U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Id cache mismatch for object [{0}] and index {1} and value [{2}].", new object[]
								{
									sppersistedObject,
									i,
									list2[Math.Abs(i)]
								});
								flag = false;
							}
						}
						List<Guid> childCollection = SPPersistedObjectDerivedCollectionCache.GetChildCollection(configDb, sppersistedObject.Id, typeof(object).GUID);
						List<Guid> list4 = SPPersistedObjectCollectionCache.Get(sppersistedObject, SPPersistedObjectCollectionType.Children, typeof(object), false, false, true, false, false);
						if (!SPPersistedObjectCollectionCache.CompareObjectIdListEqual(childCollection, list4, true))
						{
							ULS.SendTraceTag(17946072U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Child collection mismatch for object [{0}]: cache has {1} elements and DB has {2}.", new object[]
							{
								sppersistedObject,
								(childCollection == null) ? 0 : childCollection.Count,
								(list4 == null) ? 0 : list4.Count
							});
							flag = false;
						}
						List<Guid> dependencyCollection = SPPersistedObjectDerivedCollectionCache.GetDependencyCollection(configDb, sppersistedObject.Id, typeof(object).GUID);
						List<Guid> list5 = null;
						if (objectDependencies != null)
						{
							objectDependencies.TryGetValue(sppersistedObject.Id, out list5);
						}
						if (!SPPersistedObjectCollectionCache.CompareObjectIdListEqual(dependencyCollection, list5, true))
						{
							ULS.SendTraceTag(17946074U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Dependency collection mismatch for object [{0}]: cache has {1} elements and DB from refresh query has {2}.", new object[]
							{
								sppersistedObject,
								(dependencyCollection == null) ? 0 : dependencyCollection.Count,
								(list5 == null) ? 0 : list5.Count
							});
							flag = false;
						}
						List<Guid> list6 = SPPersistedObjectCollectionCache.Get(sppersistedObject, SPPersistedObjectCollectionType.Dependency, typeof(object), false, false, true, false, false);
						if (!SPPersistedObjectCollectionCache.CompareObjectIdListEqual(list5, list6, true))
						{
							ULS.SendTraceTag(17946075U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Dependency collection mismatch for object [{0}]: DB data from refresh has {1} elements and DB from collection query has {2}.", new object[]
							{
								sppersistedObject,
								(list5 == null) ? 0 : list5.Count,
								(list6 == null) ? 0 : list6.Count
							});
							flag = false;
						}
						SPConfigurationDatabase.QualifiedObjectName qualifiedObjectName;
						qualifiedObjectName.Parent = sppersistedObject.ParentId;
						qualifiedObjectName.Class = sppersistedObject.GetType();
						qualifiedObjectName.Name = sppersistedObject.Name;
						Guid guid = configDb.FetchId(qualifiedObjectName);
						Guid? childIdByName = SPPersistedObjectDerivedCollectionCache.GetChildIdByName(configDb, sppersistedObject.ParentId, sppersistedObject.GetType().GUID, sppersistedObject.Name);
						if (childIdByName == null != flag4)
						{
							ULS.SendTraceTag(17946076U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Name cache mismatch for object [{0}]: object in cache is {1} but isDeleted is {2}.", new object[]
							{
								sppersistedObject,
								childIdByName != null,
								flag4
							});
							flag = false;
						}
						if (!flag4 && childIdByName != null && childIdByName.Value != guid)
						{
							ULS.SendTraceTag(17946077U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Name cache mismatch for object [{0}]: object in cache has GUID {1} but DB has GUID {2}..", new object[] { sppersistedObject, childIdByName.Value, guid });
							flag = false;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17946078U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Hit exception while validating cache update: {0}.", new object[] { ex });
				flag = false;
			}
			if (!flag)
			{
				ULS.SendTraceTag(18429699U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Detected one or more inconsistencies in the derived collection cache.");
			}
			return flag;
		}

		// Token: 0x060063F2 RID: 25586 RVA: 0x002F168C File Offset: 0x002EF88C
		internal static void ReconcileObjectCacheWithDerivedCache(SPConfigurationDatabase configDb)
		{
			if (SPConfigurationDatabaseDebuggingSettings.DeleteUnknownObjectFilesInCollectionCacheRefresh)
			{
				HashSet<Guid> hashSet = new HashSet<Guid>();
				HashSet<Guid> hashSet2 = new HashSet<Guid>();
				SPPersistedObjectDerivedCollectionCacheState sppersistedObjectDerivedCollectionCacheState = null;
				if (SPPersistedObjectDerivedCollectionCache.GetObjectIdsFromObjectAndDerivedCache(configDb, out hashSet, out hashSet2, out sppersistedObjectDerivedCollectionCacheState))
				{
					List<Guid> list = new List<Guid>(hashSet.Except<Guid>(hashSet2));
					List<Guid> list2 = new List<Guid>(hashSet2.Except<Guid>(hashSet));
					if (list2.Count > 0)
					{
						ULS.SendTraceTag(18474250U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "ReconcileObjectCacheWithDerivedCache: {0} objects found in derived cache that were not in the object cache.", new object[] { list2.Count });
						return;
					}
					if (list.Count > 0)
					{
						using (List<Guid>.Enumerator enumerator = list.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								Guid guid = enumerator.Current;
								configDb.FileCache.Remove(guid);
								configDb.InitializeObjectCaches(null, guid);
							}
							return;
						}
					}
					ULS.SendTraceTag(18474251U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "ReconcileObjectCacheWithDerivedCache: Object cache and derived cache object sets match.");
				}
			}
		}

		// Token: 0x060063F3 RID: 25587 RVA: 0x002F178C File Offset: 0x002EF98C
		internal static bool GetObjectIdsFromObjectAndDerivedCache(SPConfigurationDatabase configDb, out HashSet<Guid> hsObjectCache, out HashSet<Guid> hsDerivedCache, out SPPersistedObjectDerivedCollectionCacheState cacheState)
		{
			hsObjectCache = null;
			hsDerivedCache = null;
			cacheState = null;
			hsObjectCache = configDb.FileCache.GetAllLocalObjectIds();
			if (hsObjectCache != null && SPPersistedObjectDerivedCollectionCache.ReadFromFile(out cacheState) && cacheState != null)
			{
				hsDerivedCache = new HashSet<Guid>();
				if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
				{
					using (Dictionary<Guid, SPPersistedObjectContainerFields>.Enumerator enumerator = cacheState.ByIdDict.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<Guid, SPPersistedObjectContainerFields> keyValuePair = enumerator.Current;
							hsDerivedCache.Add(keyValuePair.Key);
						}
						goto IL_00BB;
					}
				}
				foreach (SPPersistedObjectContainerFields sppersistedObjectContainerFields in cacheState.ById)
				{
					hsDerivedCache.Add(sppersistedObjectContainerFields.Id);
				}
			}
			IL_00BB:
			return hsObjectCache != null && hsDerivedCache != null;
		}

		// Token: 0x060063F4 RID: 25588 RVA: 0x002F1880 File Offset: 0x002EFA80
		internal static bool GetObjectContainerFieldsFromObjectAndDerivedCache(SPConfigurationDatabase configDb, out List<SPPersistedObjectContainerFields> ocfObjectCache, out List<SPPersistedObjectContainerFields> ocfDerivedCache, out SPPersistedObjectDerivedCollectionCacheState cacheState)
		{
			ocfObjectCache = null;
			ocfDerivedCache = null;
			cacheState = null;
			SPPOCFComparerByParentIdAndId sppocfcomparerByParentIdAndId = new SPPOCFComparerByParentIdAndId();
			Dictionary<Guid, SPPersistedObjectContainerFields> containerFieldsForAllObjects = configDb.FileCache.GetContainerFieldsForAllObjects();
			if (containerFieldsForAllObjects != null)
			{
				ocfObjectCache = new List<SPPersistedObjectContainerFields>(containerFieldsForAllObjects.Values);
				ocfObjectCache.Sort(sppocfcomparerByParentIdAndId);
				if (SPPersistedObjectDerivedCollectionCache.ReadFromFile(out cacheState) && cacheState != null)
				{
					ocfDerivedCache = cacheState.ByParentIdAndId;
				}
			}
			return ocfObjectCache != null && ocfDerivedCache != null;
		}

		// Token: 0x060063F5 RID: 25589 RVA: 0x002F18E3 File Offset: 0x002EFAE3
		internal static bool ValidateAndRefreshIfNecessary()
		{
			return SPPersistedObjectDerivedCollectionCache.ValidateAndRefreshIfNecessary(SPConfigurationDatabase.Local);
		}

		// Token: 0x060063F6 RID: 25590 RVA: 0x002F18F0 File Offset: 0x002EFAF0
		internal static bool ValidateAndRefreshIfNecessary(SPConfigurationDatabase configDb)
		{
			bool flag = false;
			bool flag2 = false;
			if (configDb.FileCache == null || !configDb.FileCache.Enabled)
			{
				ULS.SendTraceTag(18429700U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Config file caches disabled.  Skipping collection cache validation.");
				return false;
			}
			if (!SPConfigurationDatabase.AllowDerivedCollectionCacheBuild)
			{
				ULS.SendTraceTag(18474252U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Derived collection cache build disabled.  Skipping collection cache validation.");
				return false;
			}
			try
			{
				int i = 0;
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18429701U), ULSCat.msoulscat_WSS_ConfigCache, TraceSeverity.Medium, "ValidateAndRefreshIfNecessary: Validating the cache", new ISPScopedPerformanceMonitor[]
				{
					new SPCPUCycleCounter()
				}))
				{
					while (i < SPConstants.MaxFileAccessAttempts)
					{
						try
						{
							using (SecurityContext.RevertToSelf())
							{
								FileInfo fileInfo = new FileInfo(configDb.CacheIniPath);
								using (fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.None))
								{
									ULS.SendTraceTag(18958550U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Lock acquired (if needed), validating and refreshing config file system cache. Stack trace: {0}", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium) });
									SPPOCFComparerByParentIdAndId sppocfcomparerByParentIdAndId = new SPPOCFComparerByParentIdAndId();
									List<SPPersistedObjectContainerFields> list = null;
									List<SPPersistedObjectContainerFields> list2 = null;
									SPPersistedObjectDerivedCollectionCacheState sppersistedObjectDerivedCollectionCacheState = null;
									if (SPPersistedObjectDerivedCollectionCache.GetObjectContainerFieldsFromObjectAndDerivedCache(configDb, out list, out list2, out sppersistedObjectDerivedCollectionCacheState))
									{
										if (list2.Count == list.Count)
										{
											for (int j = 0; j < list2.Count; j++)
											{
												if (sppocfcomparerByParentIdAndId.Compare(list2[j], list[j]) != 0)
												{
													ULS.SendTraceTag(18429702U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "ValidateAndRefreshIfNecessary: File system collection fields are out of sync with derived collection cache file -- forcing refresh.");
													flag2 = true;
													break;
												}
											}
											if (!flag2)
											{
												List<SPPersistedObjectDependencyRecord> dependencyRecords = sppersistedObjectDerivedCollectionCacheState.DependencyRecords;
												if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
												{
													Dictionary<Guid, SPPersistedObjectContainerFields> byIdDict = sppersistedObjectDerivedCollectionCacheState.ByIdDict;
													int num = 0;
													while (dependencyRecords != null && byIdDict != null)
													{
														if (num >= dependencyRecords.Count)
														{
															break;
														}
														if (!byIdDict.ContainsKey(dependencyRecords[num].ObjectId))
														{
															ULS.SendTraceTag(25262152U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "ValidateAndRefreshIfNecessary: Parent object [{0}] in dependency list not found in object container fields -- forcing refresh.", new object[] { dependencyRecords[num].ObjectId });
															flag2 = true;
															break;
														}
														if (!byIdDict.ContainsKey(dependencyRecords[num].DependantId))
														{
															ULS.SendTraceTag(25262153U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "ValidateAndRefreshIfNecessary: Dependent object [{0}] of parent object [{1}] not found in object container fields -- forcing refresh.", new object[]
															{
																dependencyRecords[num].DependantId,
																dependencyRecords[num].ObjectId
															});
															flag2 = true;
															break;
														}
														num++;
													}
												}
												else
												{
													List<SPPersistedObjectContainerFields> byId = sppersistedObjectDerivedCollectionCacheState.ById;
													SPPOCFComparerById sppocfcomparerById = new SPPOCFComparerById();
													int num2 = 0;
													while (dependencyRecords != null && byId != null)
													{
														if (num2 >= dependencyRecords.Count)
														{
															break;
														}
														SPPersistedObjectContainerFields sppersistedObjectContainerFields = new SPPersistedObjectContainerFields
														{
															Id = dependencyRecords[num2].ObjectId
														};
														int num3 = byId.BinarySearch(sppersistedObjectContainerFields, sppocfcomparerById);
														if (num3 < 0)
														{
															ULS.SendTraceTag(18474253U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "ValidateAndRefreshIfNecessary: Parent object [{0}] in dependency list not found in object container fields -- forcing refresh.", new object[] { dependencyRecords[num2].ObjectId });
															flag2 = true;
															break;
														}
														sppersistedObjectContainerFields.Id = dependencyRecords[num2].DependantId;
														num3 = byId.BinarySearch(sppersistedObjectContainerFields, sppocfcomparerById);
														if (num3 < 0)
														{
															ULS.SendTraceTag(18474254U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "ValidateAndRefreshIfNecessary: Dependent object [{0}] of parent object [{1}] not found in object container fields -- forcing refresh.", new object[]
															{
																dependencyRecords[num2].DependantId,
																dependencyRecords[num2].ObjectId
															});
															flag2 = true;
															break;
														}
														num2++;
													}
												}
											}
										}
										else
										{
											ULS.SendTraceTag(18429703U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "ValidateAndRefreshIfNecessary: File system collection field count does not match derived collection cache file -- forcing refresh.");
											flag2 = true;
										}
									}
									else
									{
										if (list == null)
										{
											ULS.SendTraceTag(18429705U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "ValidateAndRefreshIfNecessary: Container fields could not be read from the object file cache -- forcing refresh.");
										}
										else
										{
											ULS.SendTraceTag(18429704U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "ValidateAndRefreshIfNecessary: Derived collection cache is not available -- forcing refresh.");
										}
										flag2 = true;
									}
								}
								break;
							}
						}
						catch (IOException ex)
						{
							ULS.SendTraceTag(18429706U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "IOException in ValidateAndRefreshIfNecessary. Try # {0}. Retrying. Exception message :{1}", new object[] { i, ex.Message });
							Thread.Sleep(SPServer.GetDelay(i));
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(18429707U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Exception in ValidateAndRefreshIfNecessary. Exception message :{0}", new object[] { ex2.Message });
							throw;
						}
						i++;
					}
				}
				if (flag2)
				{
					ULS.SendTraceTag(18429708U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "Mismatch detected in ValidateAndRefreshIfNecessary: Performing full refresh of derived collection cache.");
					long num4 = (long)SPConstants.InvalidRowVersion;
					List<SPPersistedObject> list3 = null;
					List<Guid> list4 = null;
					SPConfigurationDatabase.RefreshCacheFlags refreshCacheFlags = SPConfigurationDatabase.RefreshCacheFlags.FullRefresh | SPConfigurationDatabase.RefreshCacheFlags.CheckExistingObjectCacheEntries;
					flag = configDb.RefreshCache(0L, refreshCacheFlags, ref list3, ref list4, ref num4);
				}
				else
				{
					ULS.SendTraceTag(18429709U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "ValidateAndRefreshIfNecessary: Derived collection cache is consistent -- not performing full refresh.");
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(18429710U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache.ValidateAndRefreshIfNecessary: Hit exception while validating cache: {0}.", new object[] { ex3 });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060063F7 RID: 25591 RVA: 0x002F1E94 File Offset: 0x002F0094
		internal static List<SPPersistedObjectContainerFields> GetChildObjectContainerCollection(List<SPPersistedObjectContainerFields> objectContainerFields, SPPersistedObjectClassDictionary classDict, Guid parentId, Guid classId, bool includeSubclasses)
		{
			List<SPPersistedObjectContainerFields> list = new List<SPPersistedObjectContainerFields>();
			SPPOCFComparerByParentIdAndId sppocfcomparerByParentIdAndId = new SPPOCFComparerByParentIdAndId();
			int num = objectContainerFields.BinarySearch(new SPPersistedObjectContainerFields
			{
				ParentId = parentId
			}, sppocfcomparerByParentIdAndId);
			if (num < 0)
			{
				num = ~num;
			}
			while (num < objectContainerFields.Count && (parentId == Guid.Empty || objectContainerFields[num].ParentId == parentId))
			{
				SPPersistedObjectContainerFields sppersistedObjectContainerFields = objectContainerFields[num];
				if (sppersistedObjectContainerFields.ClassId == classId || (includeSubclasses && classDict.IsSubclassOf(sppersistedObjectContainerFields.ClassId, classId)))
				{
					list.Add(sppersistedObjectContainerFields);
				}
				num++;
			}
			return list;
		}

		// Token: 0x060063F8 RID: 25592 RVA: 0x002F1F34 File Offset: 0x002F0134
		public static List<Guid> GetChildCollection(SPConfigurationDatabase configDb, Guid parentId, Guid classId)
		{
			List<Guid> list = null;
			List<SPPersistedObjectContainerFields> list2 = null;
			List<SPPersistedObjectContainerFields> list3 = null;
			Dictionary<Guid, SPPersistedObjectContainerFields> dictionary = null;
			List<SPPersistedObjectDependencyRecord> list4 = null;
			SPPersistedObjectClassDictionary sppersistedObjectClassDictionary = null;
			if (SPPersistedObjectDerivedCollectionCache.FetchDerivedMemoryCaches(configDb, out list2, out list3, out dictionary, out list4, out sppersistedObjectClassDictionary))
			{
				list = new List<Guid>();
				List<SPPersistedObjectContainerFields> childObjectContainerCollection = SPPersistedObjectDerivedCollectionCache.GetChildObjectContainerCollection(list2, sppersistedObjectClassDictionary, parentId, classId, true);
				if (childObjectContainerCollection.Count > 0)
				{
					foreach (SPPersistedObjectContainerFields sppersistedObjectContainerFields in childObjectContainerCollection)
					{
						list.Add(sppersistedObjectContainerFields.Id);
					}
				}
			}
			return list;
		}

		// Token: 0x060063F9 RID: 25593 RVA: 0x002F1FCC File Offset: 0x002F01CC
		public static Guid? GetChildIdByName(SPConfigurationDatabase configDb, Guid parentId, Guid classId, string name)
		{
			bool flag = false;
			return SPPersistedObjectDerivedCollectionCache.GetChildIdByName(configDb, parentId, classId, name, out flag);
		}

		// Token: 0x060063FA RID: 25594 RVA: 0x002F1FE8 File Offset: 0x002F01E8
		public static Guid? GetChildIdByName(SPConfigurationDatabase configDb, Guid parentId, Guid classId, string name, out bool didLookup)
		{
			Guid? guid = null;
			didLookup = false;
			List<SPPersistedObjectContainerFields> list = null;
			List<SPPersistedObjectContainerFields> list2 = null;
			Dictionary<Guid, SPPersistedObjectContainerFields> dictionary = null;
			List<SPPersistedObjectDependencyRecord> list3 = null;
			SPPersistedObjectClassDictionary sppersistedObjectClassDictionary = null;
			if (SPPersistedObjectDerivedCollectionCache.FetchDerivedMemoryCaches(configDb, out list, out list2, out dictionary, out list3, out sppersistedObjectClassDictionary))
			{
				didLookup = true;
				List<SPPersistedObjectContainerFields> childObjectContainerCollection = SPPersistedObjectDerivedCollectionCache.GetChildObjectContainerCollection(list, sppersistedObjectClassDictionary, parentId, classId, false);
				foreach (SPPersistedObjectContainerFields sppersistedObjectContainerFields in childObjectContainerCollection)
				{
					if (name == null || string.Compare(sppersistedObjectContainerFields.NameAsString, name, StringComparison.OrdinalIgnoreCase) == 0)
					{
						guid = new Guid?(sppersistedObjectContainerFields.Id);
						break;
					}
				}
				if (guid == null)
				{
					Type type = SPTypeSerializer.s_TypeGuidMap[classId];
					ULS.SendTraceTag(17946079U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Name lookup failure in derived cache for [Name:{0}],[Parent:{1}], [type:{2} [{3}]]. Stack Trace:{4}", new object[]
					{
						name,
						parentId,
						classId,
						(type == null) ? string.Empty : type.FullName,
						SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium)
					});
				}
			}
			return guid;
		}

		// Token: 0x060063FB RID: 25595 RVA: 0x002F2110 File Offset: 0x002F0310
		public static TriState CheckObjectExistsInCacheById(SPConfigurationDatabase configDb, Guid objectId)
		{
			TriState triState = TriState.NA;
			SPPersistedObjectDerivedCollectionCacheState sppersistedObjectDerivedCollectionCacheState = null;
			if (SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(configDb) && SPPersistedObjectDerivedCollectionCache.FetchDerivedMemoryCaches(configDb, out sppersistedObjectDerivedCollectionCacheState))
			{
				if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
				{
					bool flag = sppersistedObjectDerivedCollectionCacheState.ByIdDict.ContainsKey(objectId);
					triState = ((!flag) ? TriState.False : TriState.True);
				}
				else
				{
					SPPersistedObjectContainerFields sppersistedObjectContainerFields = default(SPPersistedObjectContainerFields);
					sppersistedObjectContainerFields.Id = objectId;
					SPPOCFComparerById sppocfcomparerById = new SPPOCFComparerById();
					int num = sppersistedObjectDerivedCollectionCacheState.ById.BinarySearch(sppersistedObjectContainerFields, sppocfcomparerById);
					triState = ((num < 0) ? TriState.False : TriState.True);
				}
			}
			return triState;
		}

		// Token: 0x060063FC RID: 25596 RVA: 0x002F2184 File Offset: 0x002F0384
		public static List<Guid> GetDependencyCollection(SPConfigurationDatabase configDb, Guid parentId, Guid classId)
		{
			List<Guid> list = null;
			List<SPPersistedObjectContainerFields> list2 = null;
			List<SPPersistedObjectContainerFields> list3 = null;
			Dictionary<Guid, SPPersistedObjectContainerFields> dictionary = null;
			List<SPPersistedObjectDependencyRecord> list4 = null;
			SPPersistedObjectClassDictionary sppersistedObjectClassDictionary = null;
			if (SPPersistedObjectDerivedCollectionCache.FetchDerivedMemoryCaches(configDb, out list2, out list3, out dictionary, out list4, out sppersistedObjectClassDictionary))
			{
				list = new List<Guid>();
				SPPODRComparerByObjectId sppodrcomparerByObjectId = new SPPODRComparerByObjectId();
				SPPersistedObjectDependencyRecord sppersistedObjectDependencyRecord = new SPPersistedObjectDependencyRecord
				{
					ObjectId = parentId
				};
				int num = list4.BinarySearch(sppersistedObjectDependencyRecord, sppodrcomparerByObjectId);
				if (num < 0)
				{
					num = ~num;
				}
				SPPOCFComparerById sppocfcomparerById = new SPPOCFComparerById();
				while (num < list4.Count && (parentId == Guid.Empty || list4[num].ObjectId == parentId))
				{
					if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
					{
						if (!dictionary.ContainsKey(list4[num].DependantId))
						{
							ULS.SendTraceTag(25262154U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Failed to find dependent object [{0}] of parent object [{1}]. Stack Trace:{2}", new object[]
							{
								list4[num].DependantId,
								parentId,
								SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium)
							});
						}
						else
						{
							SPPersistedObjectContainerFields sppersistedObjectContainerFields = dictionary[list4[num].DependantId];
							if (sppersistedObjectContainerFields.ClassId == classId || sppersistedObjectClassDictionary.IsSubclassOf(sppersistedObjectContainerFields.ClassId, classId))
							{
								list.Add(list4[num].DependantId);
							}
						}
					}
					else
					{
						SPPersistedObjectContainerFields sppersistedObjectContainerFields2 = new SPPersistedObjectContainerFields
						{
							Id = list4[num].DependantId
						};
						int num2 = list3.BinarySearch(sppersistedObjectContainerFields2, sppocfcomparerById);
						if (num2 < 0)
						{
							ULS.SendTraceTag(17946080U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Failed to find dependent object [{0}] of parent object [{1}]. Stack Trace:{2}", new object[]
							{
								list4[num].DependantId,
								parentId,
								SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium)
							});
						}
						else
						{
							SPPersistedObjectContainerFields sppersistedObjectContainerFields3 = list3[num2];
							if (sppersistedObjectContainerFields3.ClassId == classId || sppersistedObjectClassDictionary.IsSubclassOf(sppersistedObjectContainerFields3.ClassId, classId))
							{
								list.Add(list4[num].DependantId);
							}
						}
					}
					num++;
				}
			}
			return list;
		}

		// Token: 0x060063FD RID: 25597 RVA: 0x002F23B8 File Offset: 0x002F05B8
		public static bool RefreshDerivedMemoryCaches(SPConfigurationDatabase configDb)
		{
			bool flag = false;
			string cacheFileName = SPPersistedObjectDerivedCollectionCache.CacheFileName;
			new FileInfo(cacheFileName);
			if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && !SPFarm.IsBeingCreated && configDb.Id != Guid.Empty && (!SPConfigurationDatabaseDebuggingSettings.RequireFileCacheEnabledForDerivedCacheRefresh || (configDb.FileCache != null && configDb.FileCache.Enabled)))
			{
				SPPersistedObjectDerivedCollectionCacheState sppersistedObjectDerivedCollectionCacheState = null;
				SPPersistedObjectDerivedCollectionCacheState sppersistedObjectDerivedCollectionCacheState2 = SPPersistedObjectDerivedCollectionCache.s_cacheState;
				bool flag2 = SPPersistedObjectDerivedCollectionCache.ReadFromFile(sppersistedObjectDerivedCollectionCacheState2, out sppersistedObjectDerivedCollectionCacheState);
				if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
				{
					if (flag2 && sppersistedObjectDerivedCollectionCacheState != null && sppersistedObjectDerivedCollectionCacheState.ClassDict != null && sppersistedObjectDerivedCollectionCacheState.DependencyRecords != null && sppersistedObjectDerivedCollectionCacheState.ByParentIdAndId != null && sppersistedObjectDerivedCollectionCacheState.ByParentIdAndId.Count > 0 && sppersistedObjectDerivedCollectionCacheState.ByIdDict != null && sppersistedObjectDerivedCollectionCacheState.ByIdDict.Count > 0)
					{
						flag = true;
						SPPersistedObjectDerivedCollectionCache.s_cacheState = sppersistedObjectDerivedCollectionCacheState;
					}
					else if (SPConfigurationDatabase.EverMadeChangesInThisProcess)
					{
						SPPersistedObjectDerivedCollectionCache.s_cacheState = null;
					}
				}
				else if (flag2 && sppersistedObjectDerivedCollectionCacheState != null && sppersistedObjectDerivedCollectionCacheState.ClassDict != null && sppersistedObjectDerivedCollectionCacheState.DependencyRecords != null && sppersistedObjectDerivedCollectionCacheState.ByParentIdAndId != null && sppersistedObjectDerivedCollectionCacheState.ByParentIdAndId.Count > 0 && sppersistedObjectDerivedCollectionCacheState.ById != null && sppersistedObjectDerivedCollectionCacheState.ById.Count > 0)
				{
					flag = true;
					SPPersistedObjectDerivedCollectionCache.s_cacheState = sppersistedObjectDerivedCollectionCacheState;
				}
				else if (SPConfigurationDatabase.EverMadeChangesInThisProcess)
				{
					SPPersistedObjectDerivedCollectionCache.s_cacheState = null;
				}
			}
			return flag;
		}

		// Token: 0x060063FE RID: 25598 RVA: 0x002F24F0 File Offset: 0x002F06F0
		public static bool FetchDerivedMemoryCaches(SPConfigurationDatabase configDb, out List<SPPersistedObjectContainerFields> objectContainerFields, out List<SPPersistedObjectContainerFields> objectContainerFieldsById, out Dictionary<Guid, SPPersistedObjectContainerFields> objectContainerFieldsByIdDict, out List<SPPersistedObjectDependencyRecord> dependencyRecords, out SPPersistedObjectClassDictionary classDict)
		{
			objectContainerFields = null;
			objectContainerFieldsById = null;
			objectContainerFieldsByIdDict = null;
			dependencyRecords = null;
			classDict = null;
			SPPersistedObjectDerivedCollectionCacheState sppersistedObjectDerivedCollectionCacheState = null;
			if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && !SPFarm.IsBeingCreated)
			{
				sppersistedObjectDerivedCollectionCacheState = SPPersistedObjectDerivedCollectionCache.s_cacheState;
			}
			if (sppersistedObjectDerivedCollectionCacheState != null)
			{
				classDict = new SPPersistedObjectClassDictionary();
				classDict.InitializeFromDictionary(sppersistedObjectDerivedCollectionCacheState.ClassDict);
				dependencyRecords = sppersistedObjectDerivedCollectionCacheState.DependencyRecords;
				objectContainerFields = sppersistedObjectDerivedCollectionCacheState.ByParentIdAndId;
				if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
				{
					objectContainerFieldsByIdDict = sppersistedObjectDerivedCollectionCacheState.ByIdDict;
				}
				else
				{
					objectContainerFieldsById = sppersistedObjectDerivedCollectionCacheState.ById;
				}
			}
			if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
			{
				return classDict != null && dependencyRecords != null && objectContainerFields != null && objectContainerFields.Count > 0 && objectContainerFieldsByIdDict != null && objectContainerFieldsByIdDict.Count > 0;
			}
			return classDict != null && dependencyRecords != null && objectContainerFields != null && objectContainerFields.Count > 0 && objectContainerFieldsById != null && objectContainerFieldsById.Count > 0;
		}

		// Token: 0x060063FF RID: 25599 RVA: 0x002F25C0 File Offset: 0x002F07C0
		public static bool FetchDerivedMemoryCaches(SPConfigurationDatabase configDb, out SPPersistedObjectDerivedCollectionCacheState cacheState)
		{
			cacheState = null;
			if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && !SPFarm.IsBeingCreated)
			{
				cacheState = SPPersistedObjectDerivedCollectionCache.s_cacheState;
			}
			if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
			{
				return cacheState != null && cacheState.ClassDict != null && cacheState.DependencyRecords != null && cacheState.ByParentIdAndId != null && cacheState.ByParentIdAndId.Count > 0 && cacheState.ByIdDict != null && cacheState.ByIdDict.Count > 0;
			}
			return cacheState != null && cacheState.ClassDict != null && cacheState.DependencyRecords != null && cacheState.ByParentIdAndId != null && cacheState.ByParentIdAndId.Count > 0 && cacheState.ById != null && cacheState.ById.Count > 0;
		}

		// Token: 0x06006400 RID: 25600 RVA: 0x002F267D File Offset: 0x002F087D
		public static void ClearDerivedMemoryCaches()
		{
			SPPersistedObjectDerivedCollectionCache.s_cacheState = null;
		}

		// Token: 0x06006401 RID: 25601 RVA: 0x002F2688 File Offset: 0x002F0888
		internal static void DeleteCollectionCacheFiles()
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(SPPersistedObjectDerivedCollectionCache.CacheDirectory);
			if (directoryInfo != null && directoryInfo.Exists)
			{
				FileInfo[] files = directoryInfo.GetFiles("*" + SPPersistedObjectDerivedCollectionCache.CacheFileExtension);
				foreach (FileInfo fileInfo in files)
				{
					SPServer.DeleteFileOrDirectory(fileInfo);
				}
			}
			SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementCacheClearCounter();
		}

		// Token: 0x04003BA2 RID: 15266
		private const int s_CacheVersion = 1;

		// Token: 0x04003BA3 RID: 15267
		private const long s_lMagicCollectStart = 3482482376776109891L;

		// Token: 0x04003BA4 RID: 15268
		private const long s_lMagicCollectEnd = 3554539970814037827L;

		// Token: 0x04003BA5 RID: 15269
		private const long s_lMagicClassesStart = 3482203161068915779L;

		// Token: 0x04003BA6 RID: 15270
		private const long s_lMagicClassesEnd = 3554260755106843715L;

		// Token: 0x04003BA7 RID: 15271
		private const long s_lMagicDepListStart = 3482499986142283076L;

		// Token: 0x04003BA8 RID: 15272
		private const long s_lMagicDepListEnd = 3554557580180211012L;

		// Token: 0x04003BA9 RID: 15273
		private const long s_lMagicObjListStart = 3482499986141889103L;

		// Token: 0x04003BAA RID: 15274
		private const long s_lMagicObjListEnd = 3554557580179817039L;

		// Token: 0x04003BAB RID: 15275
		private static object s_cacheLock;

		// Token: 0x04003BAC RID: 15276
		private static SPPersistedObjectDerivedCollectionCacheState s_cacheState;
	}
}
