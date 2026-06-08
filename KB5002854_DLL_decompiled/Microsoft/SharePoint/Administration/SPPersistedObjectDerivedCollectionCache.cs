using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPPersistedObjectDerivedCollectionCache
{
	private const int s_CacheVersion = 1;

	private const long s_lMagicCollectStart = 3482482376776109891L;

	private const long s_lMagicCollectEnd = 3554539970814037827L;

	private const long s_lMagicClassesStart = 3482203161068915779L;

	private const long s_lMagicClassesEnd = 3554260755106843715L;

	private const long s_lMagicDepListStart = 3482499986142283076L;

	private const long s_lMagicDepListEnd = 3554557580180211012L;

	private const long s_lMagicObjListStart = 3482499986141889103L;

	private const long s_lMagicObjListEnd = 3554557580179817039L;

	private static object s_cacheLock;

	private static SPPersistedObjectDerivedCollectionCacheState s_cacheState;

	internal static object CacheLock => LazyInitializer.EnsureInitialized(ref s_cacheLock);

	internal static string CacheDirectory => SPAdministrationServiceUtilities.ConfigurationCacheDirectoryPath + "DerivedCollection\\";

	internal static string CacheFileName => CacheDirectory + "Collections" + CacheFileExtension;

	internal static string CacheFileExtension => ".dcc";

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
					ULS.SendTraceTag(17946011u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectDerivedCollectionCache.set_FileCacheEnabled: Enabling collection file cache.");
					try
					{
						DeleteCollectionCacheFiles();
						SPServer.DeleteFileOrDirectory(new FileInfo(Path.Combine(CacheDirectory, DisableFileCacheFlag)));
						return;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17946012u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache: Cannot enabled file cache. Exception: {0}", ex);
						return;
					}
				}
				if (value || flag)
				{
					return;
				}
				ULS.SendTraceTag(17946013u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectDerivedCollectionCache.set_FileCacheEnabled: Disabling collection file cache and delete all cache files.");
				try
				{
					EnsureCacheDirectoryExists();
					DeleteCollectionCacheFiles();
					using FileStream fileStream = SPServer.OpenFile(new FileInfo(Path.Combine(CacheDirectory, DisableFileCacheFlag)), forWriting: true);
					fileStream.Flush();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(17946014u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache: Cannot disable file cache. Exception: {0}", ex2);
				}
			}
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
				ULS.SendTraceTag(17946015u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Cannot create container collection cache folder. Exception: {0}", ex);
			}
		}
	}

	public unsafe static void PutToFile(long configVersion, Dictionary<Guid, SPPersistedObjectClassRecord> classDict, List<SPPersistedObjectDependencyRecord> dependencyRecords, List<SPPersistedObjectContainerFields> objectContainerFields)
	{
		if (classDict == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(17946016u, ULSCat.msoulscat_WSS_ConfigCache, "classDict", typeof(Dictionary<Guid, SPPersistedObjectClassRecord>));
		}
		if (dependencyRecords == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(17946017u, ULSCat.msoulscat_WSS_ConfigCache, "dependencyRecords", typeof(List<SPPersistedObjectDependencyRecord>));
		}
		if (objectContainerFields == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(17946018u, ULSCat.msoulscat_WSS_ConfigCache, "objectContainerFields", typeof(List<SPPersistedObjectContainerFields>));
		}
		if (!SPSecurity.AdministrationAllowedInCurrentProcess)
		{
			ULS.SendTraceTag(17946019u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.PutToFile: no-op since current process is not administrative process.");
			return;
		}
		using (new SPMonitoredScope("Write object container fields collection to File", TraceSeverity.Medium))
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					EnsureCacheDirectoryExists();
					string cacheFileName = CacheFileName;
					string text = cacheFileName + ".tmp";
					FileInfo fi = new FileInfo(text);
					try
					{
						using (BinaryWriter binaryWriter = new BinaryWriter(SPServer.OpenFile(fi, forWriting: true)))
						{
							SPPersistedObjectContainerCollectionHeader sPPersistedObjectContainerCollectionHeader = default(SPPersistedObjectContainerCollectionHeader);
							sPPersistedObjectContainerCollectionHeader.CacheVersion = 1;
							sPPersistedObjectContainerCollectionHeader.ConfigVersion = configVersion;
							sPPersistedObjectContainerCollectionHeader.ClassCount = classDict.Count;
							sPPersistedObjectContainerCollectionHeader.DependencyCount = dependencyRecords.Count;
							sPPersistedObjectContainerCollectionHeader.ObjectCount = objectContainerFields.Count;
							byte[] array = new byte[sizeof(SPPersistedObjectContainerCollectionHeader)];
							IntPtr source = new IntPtr(&sPPersistedObjectContainerCollectionHeader);
							Marshal.Copy(source, array, 0, sizeof(SPPersistedObjectContainerCollectionHeader));
							binaryWriter.Write(array);
							binaryWriter.Write(3482482376776109891L);
							binaryWriter.Write(3482203161068915779L);
							List<SPPersistedObjectClassRecord> list = new List<SPPersistedObjectClassRecord>(classDict.Values);
							list.Sort(new SPPOCRComparer());
							byte[] array2 = new byte[sizeof(SPPersistedObjectClassRecord)];
							foreach (SPPersistedObjectClassRecord item in list)
							{
								SPPersistedObjectClassRecord sPPersistedObjectClassRecord = item;
								IntPtr source2 = new IntPtr(&sPPersistedObjectClassRecord);
								Marshal.Copy(source2, array2, 0, sizeof(SPPersistedObjectClassRecord));
								binaryWriter.Write(array2);
							}
							binaryWriter.Write(3554260755106843715L);
							binaryWriter.Write(3482499986142283076L);
							byte[] array3 = new byte[sizeof(SPPersistedObjectDependencyRecord)];
							foreach (SPPersistedObjectDependencyRecord dependencyRecord in dependencyRecords)
							{
								SPPersistedObjectDependencyRecord sPPersistedObjectDependencyRecord = dependencyRecord;
								IntPtr source3 = new IntPtr(&sPPersistedObjectDependencyRecord);
								Marshal.Copy(source3, array3, 0, sizeof(SPPersistedObjectDependencyRecord));
								binaryWriter.Write(array3);
							}
							binaryWriter.Write(3554557580180211012L);
							binaryWriter.Write(3482499986141889103L);
							byte[] array4 = new byte[sizeof(SPPersistedObjectContainerFields)];
							foreach (SPPersistedObjectContainerFields objectContainerField in objectContainerFields)
							{
								SPPersistedObjectContainerFields sPPersistedObjectContainerFields = objectContainerField;
								IntPtr source4 = new IntPtr(&sPPersistedObjectContainerFields);
								Marshal.Copy(source4, array4, 0, sizeof(SPPersistedObjectContainerFields));
								binaryWriter.Write(array4);
							}
							binaryWriter.Write(3554557580179817039L);
							binaryWriter.Write(3554539970814037827L);
							binaryWriter.Flush();
						}
						if (SPConfigurationDatabaseDebuggingSettings.UseCacheFileReplaceInsteadOfCopy)
						{
							SPServer.ReplaceFile(fi, cacheFileName);
						}
						else
						{
							SPServer.CopyFile(fi, cacheFileName, overwrite: true);
						}
						if (SPConfigurationDatabaseDebuggingSettings.RefreshInMemoryDerivedCollectionCacheOnUpdate && s_cacheState != null && s_cacheState.ConfigVersion < configVersion)
						{
							ULS.SendTraceTag(19162262u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.PutToFile(...): refreshing in-memory cache after update: old version [{0}], new version [{1}].", s_cacheState.ConfigVersion, configVersion);
							if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
							{
								s_cacheState = new SPPersistedObjectDerivedCollectionCacheState(configVersion, classDict, dependencyRecords, objectContainerFields);
							}
							else
							{
								List<SPPersistedObjectContainerFields> list2 = new List<SPPersistedObjectContainerFields>(objectContainerFields);
								list2.Sort(new SPPOCFComparerById());
								s_cacheState = new SPPersistedObjectDerivedCollectionCacheState(configVersion, classDict, dependencyRecords, objectContainerFields, list2);
							}
						}
						ULS.SendTraceTag(17946048u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.PutToFile(...) succeeded. Updated file {0}, class count={1}, dependency count={2}, object count={3}, config version=[{4}]", cacheFileName, classDict.Count, dependencyRecords.Count, objectContainerFields.Count, configVersion);
					}
					catch (IOException ex)
					{
						ULS.SendTraceTag(17946049u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.PutToFile(...) got IOException. Message: {0}", ex.Message);
						throw;
					}
					finally
					{
						try
						{
							SPServer.DeleteFileOrDirectory(fi);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(17946050u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.PutToFile(...) could not delete temp file {0}. Exception: {1}", text, ex2);
						}
					}
				}
				SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementFileUpdateCounter();
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(17946051u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache:PutToFile: The child collection cache could not be updated.  The cache needs to be rebuilt. {0}", ex3.ToString());
				throw;
			}
		}
	}

	private static bool VerifyMagicNumber(BinaryReader br, long lMagic)
	{
		bool result = true;
		try
		{
			long num = br.ReadInt64();
			if (num != lMagic)
			{
				ULS.SendTraceTag(17946052u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache:VerifyMagicNumber: Mismatch while verifying magic number expected {0:X8}, read {1:X8}.", lMagic, num);
				result = false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17946053u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache:VerifyMagicNumber: Encountered exception while verifying magic number {0:X8}. {1}.", lMagic, ex.ToString());
			result = false;
		}
		return result;
	}

	public static bool ReadFromFile(out SPPersistedObjectDerivedCollectionCacheState cacheState)
	{
		return ReadFromFile(null, out cacheState);
	}

	public unsafe static bool ReadFromFile(SPPersistedObjectDerivedCollectionCacheState oldCacheState, out SPPersistedObjectDerivedCollectionCacheState cacheState)
	{
		bool flag = true;
		long num = 0L;
		Dictionary<Guid, SPPersistedObjectClassRecord> dictionary = null;
		List<SPPersistedObjectDependencyRecord> list = null;
		List<SPPersistedObjectContainerFields> list2 = null;
		cacheState = null;
		using (new SPMonitoredScope("Read object container fields collection from File", TraceSeverity.Verbose))
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					string cacheFileName = CacheFileName;
					FileInfo fileInfo = new FileInfo(cacheFileName);
					int num2 = 0;
					int num3 = SPConstants.MaxFileAccessAttempts >> 1;
					if (!fileInfo.Exists)
					{
						flag = false;
					}
					else
					{
						SPPersistedObjectContainerCollectionHeader sPPersistedObjectContainerCollectionHeader = default(SPPersistedObjectContainerCollectionHeader);
						SPPersistedObjectClassRecord value = default(SPPersistedObjectClassRecord);
						SPPersistedObjectDependencyRecord item = default(SPPersistedObjectDependencyRecord);
						SPPersistedObjectContainerFields item2 = default(SPPersistedObjectContainerFields);
						while (flag && fileInfo.Exists && num2 < num3)
						{
							try
							{
								using FileStream fileStream = SPServer.OpenFile(fileInfo, forWriting: false);
								if (fileStream == null)
								{
									goto IL_0351;
								}
								using (BinaryReader binaryReader = new BinaryReader(fileStream))
								{
									num = 0L;
									dictionary = new Dictionary<Guid, SPPersistedObjectClassRecord>();
									list = new List<SPPersistedObjectDependencyRecord>();
									list2 = new List<SPPersistedObjectContainerFields>();
									byte[] source = binaryReader.ReadBytes(sizeof(SPPersistedObjectContainerCollectionHeader));
									IntPtr destination = new IntPtr(&sPPersistedObjectContainerCollectionHeader);
									Marshal.Copy(source, 0, destination, sizeof(SPPersistedObjectContainerCollectionHeader));
									if (sPPersistedObjectContainerCollectionHeader.CacheVersion != 1 || sPPersistedObjectContainerCollectionHeader.ClassCount <= 0 || sPPersistedObjectContainerCollectionHeader.DependencyCount < 0 || sPPersistedObjectContainerCollectionHeader.ObjectCount <= 0)
									{
										flag = false;
										break;
									}
									num = sPPersistedObjectContainerCollectionHeader.ConfigVersion;
									if (oldCacheState != null && oldCacheState.ConfigVersion == num)
									{
										cacheState = oldCacheState;
										break;
									}
									int num4 = 0;
									if (!(flag = VerifyMagicNumber(binaryReader, 3482482376776109891L)) || !(flag = VerifyMagicNumber(binaryReader, 3482203161068915779L)))
									{
										break;
									}
									for (num4 = 0; num4 < sPPersistedObjectContainerCollectionHeader.ClassCount; num4++)
									{
										IntPtr destination2 = new IntPtr(&value);
										byte[] array = binaryReader.ReadBytes(sizeof(SPPersistedObjectClassRecord));
										if (array.Length < sizeof(SPPersistedObjectClassRecord))
										{
											flag = false;
											break;
										}
										Marshal.Copy(array, 0, destination2, sizeof(SPPersistedObjectClassRecord));
										dictionary[value.Id] = value;
									}
									if (num4 != sPPersistedObjectContainerCollectionHeader.ClassCount)
									{
										flag = false;
									}
									else
									{
										if (!(flag = VerifyMagicNumber(binaryReader, 3554260755106843715L)) || !(flag = VerifyMagicNumber(binaryReader, 3482499986142283076L)))
										{
											break;
										}
										for (num4 = 0; num4 < sPPersistedObjectContainerCollectionHeader.DependencyCount; num4++)
										{
											IntPtr destination3 = new IntPtr(&item);
											byte[] array2 = binaryReader.ReadBytes(sizeof(SPPersistedObjectDependencyRecord));
											if (array2.Length < sizeof(SPPersistedObjectDependencyRecord))
											{
												flag = false;
												break;
											}
											Marshal.Copy(array2, 0, destination3, sizeof(SPPersistedObjectDependencyRecord));
											list.Add(item);
										}
										if (num4 != sPPersistedObjectContainerCollectionHeader.DependencyCount)
										{
											flag = false;
										}
										else
										{
											if (!(flag = VerifyMagicNumber(binaryReader, 3554557580180211012L)) || !(flag = VerifyMagicNumber(binaryReader, 3482499986141889103L)))
											{
												break;
											}
											for (num4 = 0; num4 < sPPersistedObjectContainerCollectionHeader.ObjectCount; num4++)
											{
												IntPtr destination4 = new IntPtr(&item2);
												byte[] array3 = binaryReader.ReadBytes(sizeof(SPPersistedObjectContainerFields));
												if (array3.Length < sizeof(SPPersistedObjectContainerFields))
												{
													flag = false;
													break;
												}
												Marshal.Copy(array3, 0, destination4, sizeof(SPPersistedObjectContainerFields));
												list2.Add(item2);
											}
											if (num4 != sPPersistedObjectContainerCollectionHeader.ObjectCount)
											{
												flag = false;
											}
											else if ((flag = VerifyMagicNumber(binaryReader, 3554557580179817039L)) && (flag = VerifyMagicNumber(binaryReader, 3554539970814037827L)))
											{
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
												goto IL_0351;
											}
										}
										break;
									}
								}
								goto end_IL_0063;
								IL_0351:
								ULS.SendTraceTag(17946054u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.ReadFromFile(...) succeeded. Read file {0}, class count={1}, dependency count={2}, object count={3}, configVersion=[{4}], oldConfigVersion=[{5}]", cacheFileName, dictionary.Count, list.Count, list2.Count, num, (oldCacheState == null) ? "null" : oldCacheState.ConfigVersion.ToString(CultureInfo.InvariantCulture));
								end_IL_0063:;
							}
							catch (IOException ex)
							{
								ULS.SendTraceTag(17946055u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.ReadFromFile(...) got IOException. Try # {0}. Message: {1}", num2, ex.Message);
								Thread.Sleep(SPServer.GetDelay(num2));
								num2++;
								continue;
							}
							break;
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
				ULS.SendTraceTag(17946056u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectDerivedCollectionCache:ReadFromFile: Failed reading from the configuration collection file system cache.  The cache needs to be rebuilt. {0}", ex2.ToString());
			}
		}
		if (!flag)
		{
			cacheState = null;
		}
		return flag;
	}

	public static void Update(SPConfigurationDatabase configDb, SPFileSystemCache fileCache, SPPersistedObjectDerivedCollectionCacheState cacheState, Dictionary<Guid, SPPersistedObjectClassRecord> classDict, long newestObjectVersion, SPConfigurationDatabase.RefreshCacheFlags refreshCacheFlags, List<SPPersistedObject> newObjects, List<Guid> deletedObjectGuids, Dictionary<Guid, List<Guid>> objectDependencies, Dictionary<Guid, List<Guid>> objectDependenciesOutgoing)
	{
		bool flag = (refreshCacheFlags & SPConfigurationDatabase.RefreshCacheFlags.CheckExistingObjectCacheEntries) != 0;
		bool flag2 = (refreshCacheFlags & SPConfigurationDatabase.RefreshCacheFlags.FullRefresh) != 0;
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
		SPPOCFComparerByParentIdAndId comparer = new SPPOCFComparerByParentIdAndId();
		Dictionary<Guid, SPPersistedObject> dictionary = new Dictionary<Guid, SPPersistedObject>();
		HashSet<Guid> hashSet = new HashSet<Guid>(deletedObjectGuids);
		foreach (SPPersistedObject newObject in newObjects)
		{
			SPPersistedObjectContainerFields sPPersistedObjectContainerFields = new SPPersistedObjectContainerFields(newObject);
			int num = list2.BinarySearch(sPPersistedObjectContainerFields, comparer);
			if (num < 0)
			{
				if (!deletedObjectGuids.Contains(newObject.Id))
				{
					dictionary[newObject.Id] = newObject;
					ULS.SendTraceTag(17946057u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.Update: Found new/reparented object [{0}], fields [{1}].", newObject, sPPersistedObjectContainerFields);
				}
			}
			else
			{
				list2[num] = sPPersistedObjectContainerFields;
				ULS.SendTraceTag(17946058u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPPersistedObjectDerivedCollectionCache.Update: Updating cache for existing object [{0}], fields [{1}].", newObject, sPPersistedObjectContainerFields);
			}
		}
		if (dictionary.Count > 0 || deletedObjectGuids.Count > 0)
		{
			List<SPPersistedObjectContainerFields> list3 = new List<SPPersistedObjectContainerFields>();
			bool flag3 = false;
			foreach (SPPersistedObjectContainerFields item in list2)
			{
				if (hashSet.Contains(item.Id))
				{
					continue;
				}
				if (dictionary.ContainsKey(item.Id))
				{
					SPPersistedObject sPPersistedObject = dictionary[item.Id];
					SPPersistedObjectContainerFields sPPersistedObjectContainerFields2 = new SPPersistedObjectContainerFields(sPPersistedObject);
					list3.Add(sPPersistedObjectContainerFields2);
					ULS.SendTraceTag(17946059u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.Update: Found reparented object [{0}], fields [{1}].", sPPersistedObject, sPPersistedObjectContainerFields2);
					if (sPPersistedObject.ParentId != item.ParentId)
					{
						flag3 = true;
					}
					else
					{
						ULS.SendTraceTag(17946060u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.Update: Object that appeared to be reparented had matching parent: object [{0}], fields [{1}].", sPPersistedObject, sPPersistedObjectContainerFields2);
					}
					dictionary.Remove(item.Id);
					hashSet.Add(item.Id);
				}
				else
				{
					list3.Add(item);
				}
			}
			foreach (KeyValuePair<Guid, SPPersistedObject> item2 in dictionary)
			{
				flag3 = true;
				SPPersistedObjectContainerFields sPPersistedObjectContainerFields3 = new SPPersistedObjectContainerFields(item2.Value);
				list3.Add(sPPersistedObjectContainerFields3);
				ULS.SendTraceTag(17946061u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.Update: Adding new object [{0}], fields [{1}].", item2.Value, sPPersistedObjectContainerFields3);
			}
			if (flag3)
			{
				ULS.SendTraceTag(17946062u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPPersistedObjectDerivedCollectionCache.Update: Resorting array.");
				list3.Sort(comparer);
			}
			list2 = list3;
		}
		SPPODRComparerByObjectId comparer2 = new SPPODRComparerByObjectId();
		SPPODRComparerByDependantId comparer3 = new SPPODRComparerByDependantId();
		List<SPPersistedObjectDependencyRecord> list4 = new List<SPPersistedObjectDependencyRecord>(list);
		list4.Sort(comparer3);
		bool flag4 = true;
		foreach (KeyValuePair<Guid, List<Guid>> item3 in objectDependenciesOutgoing)
		{
			hashSet.Contains(item3.Key);
			int i = list4.BinarySearch(new SPPersistedObjectDependencyRecord
			{
				DependantId = item3.Key
			}, comparer3);
			if (i < 0)
			{
				i = ~i;
			}
			List<Guid> list5 = new List<Guid>();
			for (; i < list4.Count && list4[i].DependantId == item3.Key; i++)
			{
				if (hashSet.Contains(item3.Key) || hashSet.Contains(list4[i].ObjectId))
				{
					flag4 = true;
					break;
				}
				list5.Add(list4[i].ObjectId);
			}
			if (flag4 || !SPPersistedObjectCollectionCache.CompareObjectIdListEqual(item3.Value, list5, equateNullAndEmpty: true))
			{
				flag4 = true;
				break;
			}
		}
		if (flag4)
		{
			List<SPPersistedObjectDependencyRecord> list6 = new List<SPPersistedObjectDependencyRecord>();
			foreach (SPPersistedObjectDependencyRecord item4 in list4)
			{
				if (!objectDependenciesOutgoing.ContainsKey(item4.DependantId) && !hashSet.Contains(item4.DependantId) && !hashSet.Contains(item4.ObjectId))
				{
					list6.Add(item4);
				}
			}
			foreach (KeyValuePair<Guid, List<Guid>> item5 in objectDependenciesOutgoing)
			{
				if (hashSet.Contains(item5.Key))
				{
					continue;
				}
				foreach (Guid item6 in item5.Value)
				{
					if (!hashSet.Contains(item6))
					{
						list6.Add(new SPPersistedObjectDependencyRecord
						{
							DependantId = item5.Key,
							ObjectId = item6
						});
					}
				}
			}
			list6.Sort(comparer2);
			list = list6;
		}
		PutToFile(newestObjectVersion, classDict, list, list2);
		if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
		{
			SPPersistedObjectCollectionCache.DirtyAllCollections(configDb);
		}
		RefreshDerivedMemoryCaches(configDb);
		ValidateUpdate(configDb, fileCache, newestObjectVersion, refreshCacheFlags, newObjects, deletedObjectGuids, objectDependencies);
		if (flag2 && flag)
		{
			ReconcileObjectCacheWithDerivedCache(configDb);
		}
	}

	internal static bool ValidateUpdate(SPConfigurationDatabase configDb, SPFileSystemCache fileCache, long newestObjectVersion, SPConfigurationDatabase.RefreshCacheFlags refreshCacheFlags, List<SPPersistedObject> newObjects, List<Guid> deletedObjectGuids, Dictionary<Guid, List<Guid>> objectDependencies)
	{
		bool flag = true;
		ULSTraceLevel level = ULSTraceLevel.VerboseEx;
		if (!ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigCache, level) && !SPPersistedObjectCollectionCache.ValidateDerivedCollectionCacheUpdateEnabled(configDb))
		{
			return flag;
		}
		try
		{
			List<SPPersistedObjectContainerFields> objectContainerFields = null;
			List<SPPersistedObjectContainerFields> objectContainerFieldsById = null;
			Dictionary<Guid, SPPersistedObjectContainerFields> objectContainerFieldsByIdDict = null;
			List<SPPersistedObjectDependencyRecord> dependencyRecords = null;
			SPPersistedObjectClassDictionary classDict = null;
			if (FetchDerivedMemoryCaches(configDb, out objectContainerFields, out objectContainerFieldsById, out objectContainerFieldsByIdDict, out dependencyRecords, out classDict))
			{
				SPPOCFComparerByParentIdAndId sPPOCFComparerByParentIdAndId = new SPPOCFComparerByParentIdAndId();
				SPPOCFComparerById sPPOCFComparerById = new SPPOCFComparerById();
				SPPODRComparerByObjectId sPPODRComparerByObjectId = new SPPODRComparerByObjectId();
				HashSet<Guid> hashSet = new HashSet<Guid>(deletedObjectGuids);
				if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
				{
					if (objectContainerFields.Count != objectContainerFieldsByIdDict.Count)
					{
						ULS.SendTraceTag(25262149u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: ParentId and Id Dict cache size mismatch: ParentId has [{0}] and Id has [{1}].", objectContainerFields.Count, objectContainerFieldsByIdDict.Count);
						flag = false;
					}
				}
				else if (objectContainerFields.Count != objectContainerFieldsById.Count)
				{
					ULS.SendTraceTag(17946063u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: ParentId and Id cache size mismatch: ParentId has [{0}] and Id has [{1}].", objectContainerFields.Count, objectContainerFieldsById.Count);
					flag = false;
				}
				for (int i = 0; i < objectContainerFields.Count - 1; i++)
				{
					if (sPPOCFComparerByParentIdAndId.Compare(objectContainerFields[i], objectContainerFields[i + 1]) >= 0)
					{
						ULS.SendTraceTag(17946064u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: ParentId cache is not sorted: Element at address {0} [{1}] has comparison of {2} to element at address {3} [{4}].", i, objectContainerFields[i].ToString(), sPPOCFComparerByParentIdAndId.Compare(objectContainerFields[i], objectContainerFields[i + 1]), i + 1, objectContainerFields[i + 1].ToString());
						flag = false;
					}
				}
				if (!SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
				{
					for (int i = 0; i < objectContainerFieldsById.Count - 1; i++)
					{
						if (sPPOCFComparerById.Compare(objectContainerFieldsById[i], objectContainerFieldsById[i + 1]) >= 0)
						{
							ULS.SendTraceTag(17946065u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Id cache is not sorted: Element at address {0} [{1}] has comparison of {2} to element at address {3} [{4}].", i, objectContainerFieldsById[i].ToString(), sPPOCFComparerByParentIdAndId.Compare(objectContainerFieldsById[i], objectContainerFieldsById[i + 1]), i + 1, objectContainerFieldsById[i + 1].ToString());
							flag = false;
						}
					}
				}
				for (int i = 0; i < dependencyRecords.Count - 1; i++)
				{
					if (sPPODRComparerByObjectId.Compare(dependencyRecords[i], dependencyRecords[i + 1]) >= 0)
					{
						ULS.SendTraceTag(17946066u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Dependency cache is not sorted: Element at address {0} [{1}] has comparison of {2} to element at address {3} [{4}].", i, dependencyRecords[i].ToString(), sPPODRComparerByObjectId.Compare(dependencyRecords[i], dependencyRecords[i + 1]), i + 1, dependencyRecords[i + 1].ToString());
						flag = false;
					}
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.VerboseEx))
				{
					Dictionary<Guid, SPPersistedObjectContainerFields> containerFieldsForAllObjects = fileCache.GetContainerFieldsForAllObjects();
					if (objectContainerFields.Count != containerFieldsForAllObjects.Count)
					{
						ULS.SendTraceTag(17946067u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Persisted cache and regenerated cache size mismatch: Persisted cache has [{0}] and regenerated cache has [{1}].", objectContainerFields.Count, containerFieldsForAllObjects.Count);
						flag = false;
					}
					foreach (KeyValuePair<Guid, SPPersistedObjectContainerFields> item2 in containerFieldsForAllObjects)
					{
						bool flag2 = hashSet.Contains(item2.Key);
						int i = objectContainerFields.BinarySearch(item2.Value, sPPOCFComparerByParentIdAndId);
						if (i < 0 != flag2)
						{
							ULS.SendTraceTag(17946068u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: ParentId cache mismatch for fields entry [{0}] and index {1}.", item2.Value.ToString(), i);
							flag = false;
						}
						if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
						{
							bool flag3 = !objectContainerFieldsByIdDict.ContainsKey(item2.Value.Id);
							if (flag3 != flag2)
							{
								ULS.SendTraceTag(25262150u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Id dict cache mismatch for fields entry [{0}].", item2.Value.ToString());
								flag = false;
							}
							continue;
						}
						i = objectContainerFieldsById.BinarySearch(item2.Value, sPPOCFComparerById);
						if (i < 0 != flag2)
						{
							ULS.SendTraceTag(17946069u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Id cache mismatch for fields entry [{0}] and index {1}.", item2.Value.ToString(), i);
							flag = false;
						}
					}
				}
				SPConfigurationDatabase.QualifiedObjectName qName = default(SPConfigurationDatabase.QualifiedObjectName);
				foreach (SPPersistedObject newObject in newObjects)
				{
					SPPersistedObjectContainerFields item = new SPPersistedObjectContainerFields(newObject);
					int i = objectContainerFields.BinarySearch(item, sPPOCFComparerByParentIdAndId);
					bool flag4 = hashSet.Contains(newObject.Id);
					if (i < 0 != flag4)
					{
						ULS.SendTraceTag(17946070u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: ParentId cache mismatch for object [{0}] and index {1} and value [{2}].", newObject, i, objectContainerFields[Math.Abs(i)]);
						flag = false;
					}
					if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
					{
						bool flag5 = !objectContainerFieldsByIdDict.ContainsKey(newObject.Id);
						if (flag5 != flag4)
						{
							ULS.SendTraceTag(25262151u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Id dict cache mismatch for object [{0}] and value [{1}].", newObject, objectContainerFieldsByIdDict[newObject.Id]);
							flag = false;
						}
					}
					else
					{
						i = objectContainerFieldsById.BinarySearch(item, sPPOCFComparerById);
						if (i < 0 != flag4)
						{
							ULS.SendTraceTag(17946071u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Id cache mismatch for object [{0}] and index {1} and value [{2}].", newObject, i, objectContainerFieldsById[Math.Abs(i)]);
							flag = false;
						}
					}
					List<Guid> childCollection = GetChildCollection(configDb, newObject.Id, typeof(object).GUID);
					List<Guid> list = SPPersistedObjectCollectionCache.Get(newObject, SPPersistedObjectCollectionType.Children, typeof(object), checkInMemoryCache: false, checkFileSystemCache: false, checkDatabase: true, updateMemoryCache: false, returnEmptyCollection: false);
					if (!SPPersistedObjectCollectionCache.CompareObjectIdListEqual(childCollection, list, equateNullAndEmpty: true))
					{
						ULS.SendTraceTag(17946072u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Child collection mismatch for object [{0}]: cache has {1} elements and DB has {2}.", newObject, childCollection?.Count ?? 0, list?.Count ?? 0);
						flag = false;
					}
					List<Guid> dependencyCollection = GetDependencyCollection(configDb, newObject.Id, typeof(object).GUID);
					List<Guid> value = null;
					objectDependencies?.TryGetValue(newObject.Id, out value);
					if (!SPPersistedObjectCollectionCache.CompareObjectIdListEqual(dependencyCollection, value, equateNullAndEmpty: true))
					{
						ULS.SendTraceTag(17946074u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Dependency collection mismatch for object [{0}]: cache has {1} elements and DB from refresh query has {2}.", newObject, dependencyCollection?.Count ?? 0, value?.Count ?? 0);
						flag = false;
					}
					List<Guid> list2 = SPPersistedObjectCollectionCache.Get(newObject, SPPersistedObjectCollectionType.Dependency, typeof(object), checkInMemoryCache: false, checkFileSystemCache: false, checkDatabase: true, updateMemoryCache: false, returnEmptyCollection: false);
					if (!SPPersistedObjectCollectionCache.CompareObjectIdListEqual(value, list2, equateNullAndEmpty: true))
					{
						ULS.SendTraceTag(17946075u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Dependency collection mismatch for object [{0}]: DB data from refresh has {1} elements and DB from collection query has {2}.", newObject, value?.Count ?? 0, list2?.Count ?? 0);
						flag = false;
					}
					qName.Parent = newObject.ParentId;
					qName.Class = newObject.GetType();
					qName.Name = newObject.Name;
					Guid guid = configDb.FetchId(qName);
					Guid? childIdByName = GetChildIdByName(configDb, newObject.ParentId, newObject.GetType().GUID, newObject.Name);
					if (!childIdByName.HasValue != flag4)
					{
						ULS.SendTraceTag(17946076u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Name cache mismatch for object [{0}]: object in cache is {1} but isDeleted is {2}.", newObject, childIdByName.HasValue, flag4);
						flag = false;
					}
					if (!flag4 && childIdByName.HasValue && childIdByName.Value != guid)
					{
						ULS.SendTraceTag(17946077u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Name cache mismatch for object [{0}]: object in cache has GUID {1} but DB has GUID {2}..", newObject, childIdByName.Value, guid);
						flag = false;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17946078u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Hit exception while validating cache update: {0}.", ex);
			flag = false;
		}
		if (!flag)
		{
			ULS.SendTraceTag(18429699u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectDerivedCollectionCache.ValidateUpdate: Detected one or more inconsistencies in the derived collection cache.");
		}
		return flag;
	}

	internal static void ReconcileObjectCacheWithDerivedCache(SPConfigurationDatabase configDb)
	{
		if (!SPConfigurationDatabaseDebuggingSettings.DeleteUnknownObjectFilesInCollectionCacheRefresh)
		{
			return;
		}
		HashSet<Guid> hsObjectCache = new HashSet<Guid>();
		HashSet<Guid> hsDerivedCache = new HashSet<Guid>();
		SPPersistedObjectDerivedCollectionCacheState cacheState = null;
		if (!GetObjectIdsFromObjectAndDerivedCache(configDb, out hsObjectCache, out hsDerivedCache, out cacheState))
		{
			return;
		}
		List<Guid> list = new List<Guid>(hsObjectCache.Except(hsDerivedCache));
		List<Guid> list2 = new List<Guid>(hsDerivedCache.Except(hsObjectCache));
		if (list2.Count > 0)
		{
			ULS.SendTraceTag(18474250u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "ReconcileObjectCacheWithDerivedCache: {0} objects found in derived cache that were not in the object cache.", list2.Count);
			return;
		}
		if (list.Count > 0)
		{
			foreach (Guid item in list)
			{
				configDb.FileCache.Remove(item);
				configDb.InitializeObjectCaches(null, item);
			}
			return;
		}
		ULS.SendTraceTag(18474251u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "ReconcileObjectCacheWithDerivedCache: Object cache and derived cache object sets match.");
	}

	internal static bool GetObjectIdsFromObjectAndDerivedCache(SPConfigurationDatabase configDb, out HashSet<Guid> hsObjectCache, out HashSet<Guid> hsDerivedCache, out SPPersistedObjectDerivedCollectionCacheState cacheState)
	{
		hsObjectCache = null;
		hsDerivedCache = null;
		cacheState = null;
		hsObjectCache = configDb.FileCache.GetAllLocalObjectIds();
		if (hsObjectCache != null && ReadFromFile(out cacheState) && cacheState != null)
		{
			hsDerivedCache = new HashSet<Guid>();
			if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
			{
				foreach (KeyValuePair<Guid, SPPersistedObjectContainerFields> item in cacheState.ByIdDict)
				{
					hsDerivedCache.Add(item.Key);
				}
			}
			else
			{
				foreach (SPPersistedObjectContainerFields item2 in cacheState.ById)
				{
					hsDerivedCache.Add(item2.Id);
				}
			}
		}
		if (hsObjectCache != null)
		{
			return hsDerivedCache != null;
		}
		return false;
	}

	internal static bool GetObjectContainerFieldsFromObjectAndDerivedCache(SPConfigurationDatabase configDb, out List<SPPersistedObjectContainerFields> ocfObjectCache, out List<SPPersistedObjectContainerFields> ocfDerivedCache, out SPPersistedObjectDerivedCollectionCacheState cacheState)
	{
		ocfObjectCache = null;
		ocfDerivedCache = null;
		cacheState = null;
		SPPOCFComparerByParentIdAndId comparer = new SPPOCFComparerByParentIdAndId();
		Dictionary<Guid, SPPersistedObjectContainerFields> containerFieldsForAllObjects = configDb.FileCache.GetContainerFieldsForAllObjects();
		if (containerFieldsForAllObjects != null)
		{
			ocfObjectCache = new List<SPPersistedObjectContainerFields>(containerFieldsForAllObjects.Values);
			ocfObjectCache.Sort(comparer);
			if (ReadFromFile(out cacheState) && cacheState != null)
			{
				ocfDerivedCache = cacheState.ByParentIdAndId;
			}
		}
		if (ocfObjectCache != null)
		{
			return ocfDerivedCache != null;
		}
		return false;
	}

	internal static bool ValidateAndRefreshIfNecessary()
	{
		return ValidateAndRefreshIfNecessary(SPConfigurationDatabase.Local);
	}

	internal static bool ValidateAndRefreshIfNecessary(SPConfigurationDatabase configDb)
	{
		bool result = false;
		bool flag = false;
		if (configDb.FileCache == null || !configDb.FileCache.Enabled)
		{
			ULS.SendTraceTag(18429700u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Config file caches disabled.  Skipping collection cache validation.");
			return false;
		}
		if (!SPConfigurationDatabase.AllowDerivedCollectionCacheBuild)
		{
			ULS.SendTraceTag(18474252u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Derived collection cache build disabled.  Skipping collection cache validation.");
			return false;
		}
		try
		{
			int i = 0;
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18429701u), ULSCat.msoulscat_WSS_ConfigCache, TraceSeverity.Medium, "ValidateAndRefreshIfNecessary: Validating the cache", new SPCPUCycleCounter()))
			{
				for (; i < SPConstants.MaxFileAccessAttempts; i++)
				{
					try
					{
						using (SecurityContext.RevertToSelf())
						{
							FileInfo fileInfo = new FileInfo(configDb.CacheIniPath);
							using (fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.None))
							{
								ULS.SendTraceTag(18958550u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Lock acquired (if needed), validating and refreshing config file system cache. Stack trace: {0}", SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium));
								SPPOCFComparerByParentIdAndId sPPOCFComparerByParentIdAndId = new SPPOCFComparerByParentIdAndId();
								List<SPPersistedObjectContainerFields> ocfObjectCache = null;
								List<SPPersistedObjectContainerFields> ocfDerivedCache = null;
								SPPersistedObjectDerivedCollectionCacheState cacheState = null;
								if (GetObjectContainerFieldsFromObjectAndDerivedCache(configDb, out ocfObjectCache, out ocfDerivedCache, out cacheState))
								{
									if (ocfDerivedCache.Count == ocfObjectCache.Count)
									{
										for (int j = 0; j < ocfDerivedCache.Count; j++)
										{
											if (sPPOCFComparerByParentIdAndId.Compare(ocfDerivedCache[j], ocfObjectCache[j]) != 0)
											{
												ULS.SendTraceTag(18429702u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "ValidateAndRefreshIfNecessary: File system collection fields are out of sync with derived collection cache file -- forcing refresh.");
												flag = true;
												break;
											}
										}
										if (flag)
										{
											break;
										}
										List<SPPersistedObjectDependencyRecord> dependencyRecords = cacheState.DependencyRecords;
										if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
										{
											Dictionary<Guid, SPPersistedObjectContainerFields> byIdDict = cacheState.ByIdDict;
											int num = 0;
											while (dependencyRecords != null && byIdDict != null && num < dependencyRecords.Count)
											{
												if (!byIdDict.ContainsKey(dependencyRecords[num].ObjectId))
												{
													ULS.SendTraceTag(25262152u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "ValidateAndRefreshIfNecessary: Parent object [{0}] in dependency list not found in object container fields -- forcing refresh.", dependencyRecords[num].ObjectId);
													flag = true;
													break;
												}
												if (!byIdDict.ContainsKey(dependencyRecords[num].DependantId))
												{
													ULS.SendTraceTag(25262153u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "ValidateAndRefreshIfNecessary: Dependent object [{0}] of parent object [{1}] not found in object container fields -- forcing refresh.", dependencyRecords[num].DependantId, dependencyRecords[num].ObjectId);
													flag = true;
													break;
												}
												num++;
											}
											break;
										}
										List<SPPersistedObjectContainerFields> byId = cacheState.ById;
										SPPOCFComparerById comparer = new SPPOCFComparerById();
										int num2 = 0;
										while (dependencyRecords != null && byId != null && num2 < dependencyRecords.Count)
										{
											SPPersistedObjectContainerFields item = new SPPersistedObjectContainerFields
											{
												Id = dependencyRecords[num2].ObjectId
											};
											int num3 = byId.BinarySearch(item, comparer);
											if (num3 < 0)
											{
												ULS.SendTraceTag(18474253u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "ValidateAndRefreshIfNecessary: Parent object [{0}] in dependency list not found in object container fields -- forcing refresh.", dependencyRecords[num2].ObjectId);
												flag = true;
												break;
											}
											item.Id = dependencyRecords[num2].DependantId;
											num3 = byId.BinarySearch(item, comparer);
											if (num3 < 0)
											{
												ULS.SendTraceTag(18474254u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "ValidateAndRefreshIfNecessary: Dependent object [{0}] of parent object [{1}] not found in object container fields -- forcing refresh.", dependencyRecords[num2].DependantId, dependencyRecords[num2].ObjectId);
												flag = true;
												break;
											}
											num2++;
										}
										break;
									}
									ULS.SendTraceTag(18429703u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "ValidateAndRefreshIfNecessary: File system collection field count does not match derived collection cache file -- forcing refresh.");
									flag = true;
								}
								else
								{
									if (ocfObjectCache == null)
									{
										ULS.SendTraceTag(18429705u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "ValidateAndRefreshIfNecessary: Container fields could not be read from the object file cache -- forcing refresh.");
									}
									else
									{
										ULS.SendTraceTag(18429704u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "ValidateAndRefreshIfNecessary: Derived collection cache is not available -- forcing refresh.");
									}
									flag = true;
								}
							}
						}
					}
					catch (IOException ex)
					{
						ULS.SendTraceTag(18429706u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "IOException in ValidateAndRefreshIfNecessary. Try # {0}. Retrying. Exception message :{1}", i, ex.Message);
						Thread.Sleep(SPServer.GetDelay(i));
						continue;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(18429707u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Exception in ValidateAndRefreshIfNecessary. Exception message :{0}", ex2.Message);
						throw;
					}
					break;
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(18429708u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "Mismatch detected in ValidateAndRefreshIfNecessary: Performing full refresh of derived collection cache.");
				long newestObjectVersion = SPConstants.InvalidRowVersion;
				List<SPPersistedObject> newObjects = null;
				List<Guid> deletedObjects = null;
				SPConfigurationDatabase.RefreshCacheFlags refreshCacheFlags = SPConfigurationDatabase.RefreshCacheFlags.FullRefresh | SPConfigurationDatabase.RefreshCacheFlags.CheckExistingObjectCacheEntries;
				result = configDb.RefreshCache(0L, refreshCacheFlags, ref newObjects, ref deletedObjects, ref newestObjectVersion);
			}
			else
			{
				ULS.SendTraceTag(18429709u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "ValidateAndRefreshIfNecessary: Derived collection cache is consistent -- not performing full refresh.");
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(18429710u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCache.ValidateAndRefreshIfNecessary: Hit exception while validating cache: {0}.", ex3);
			result = false;
		}
		return result;
	}

	internal static List<SPPersistedObjectContainerFields> GetChildObjectContainerCollection(List<SPPersistedObjectContainerFields> objectContainerFields, SPPersistedObjectClassDictionary classDict, Guid parentId, Guid classId, bool includeSubclasses)
	{
		List<SPPersistedObjectContainerFields> list = new List<SPPersistedObjectContainerFields>();
		SPPOCFComparerByParentIdAndId comparer = new SPPOCFComparerByParentIdAndId();
		int i = objectContainerFields.BinarySearch(new SPPersistedObjectContainerFields
		{
			ParentId = parentId
		}, comparer);
		if (i < 0)
		{
			i = ~i;
		}
		for (; i < objectContainerFields.Count && (parentId == Guid.Empty || objectContainerFields[i].ParentId == parentId); i++)
		{
			SPPersistedObjectContainerFields item = objectContainerFields[i];
			if (item.ClassId == classId || (includeSubclasses && classDict.IsSubclassOf(item.ClassId, classId)))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static List<Guid> GetChildCollection(SPConfigurationDatabase configDb, Guid parentId, Guid classId)
	{
		List<Guid> list = null;
		List<SPPersistedObjectContainerFields> objectContainerFields = null;
		List<SPPersistedObjectContainerFields> objectContainerFieldsById = null;
		Dictionary<Guid, SPPersistedObjectContainerFields> objectContainerFieldsByIdDict = null;
		List<SPPersistedObjectDependencyRecord> dependencyRecords = null;
		SPPersistedObjectClassDictionary classDict = null;
		if (FetchDerivedMemoryCaches(configDb, out objectContainerFields, out objectContainerFieldsById, out objectContainerFieldsByIdDict, out dependencyRecords, out classDict))
		{
			list = new List<Guid>();
			List<SPPersistedObjectContainerFields> childObjectContainerCollection = GetChildObjectContainerCollection(objectContainerFields, classDict, parentId, classId, includeSubclasses: true);
			if (childObjectContainerCollection.Count > 0)
			{
				foreach (SPPersistedObjectContainerFields item in childObjectContainerCollection)
				{
					list.Add(item.Id);
				}
			}
		}
		return list;
	}

	public static Guid? GetChildIdByName(SPConfigurationDatabase configDb, Guid parentId, Guid classId, string name)
	{
		bool didLookup = false;
		return GetChildIdByName(configDb, parentId, classId, name, out didLookup);
	}

	public static Guid? GetChildIdByName(SPConfigurationDatabase configDb, Guid parentId, Guid classId, string name, out bool didLookup)
	{
		Guid? result = null;
		didLookup = false;
		List<SPPersistedObjectContainerFields> objectContainerFields = null;
		List<SPPersistedObjectContainerFields> objectContainerFieldsById = null;
		Dictionary<Guid, SPPersistedObjectContainerFields> objectContainerFieldsByIdDict = null;
		List<SPPersistedObjectDependencyRecord> dependencyRecords = null;
		SPPersistedObjectClassDictionary classDict = null;
		if (FetchDerivedMemoryCaches(configDb, out objectContainerFields, out objectContainerFieldsById, out objectContainerFieldsByIdDict, out dependencyRecords, out classDict))
		{
			didLookup = true;
			List<SPPersistedObjectContainerFields> childObjectContainerCollection = GetChildObjectContainerCollection(objectContainerFields, classDict, parentId, classId, includeSubclasses: false);
			foreach (SPPersistedObjectContainerFields item in childObjectContainerCollection)
			{
				if (name == null || string.Compare(item.NameAsString, name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					result = item.Id;
					break;
				}
			}
			if (!result.HasValue)
			{
				Type type = SPTypeSerializer.s_TypeGuidMap[classId];
				ULS.SendTraceTag(17946079u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Name lookup failure in derived cache for [Name:{0}],[Parent:{1}], [type:{2} [{3}]]. Stack Trace:{4}", name, parentId, classId, (type == null) ? string.Empty : type.FullName, SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium));
			}
		}
		return result;
	}

	public static TriState CheckObjectExistsInCacheById(SPConfigurationDatabase configDb, Guid objectId)
	{
		TriState result = TriState.NA;
		SPPersistedObjectDerivedCollectionCacheState cacheState = null;
		if (SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(configDb) && FetchDerivedMemoryCaches(configDb, out cacheState))
		{
			if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
			{
				result = (cacheState.ByIdDict.ContainsKey(objectId) ? TriState.True : TriState.False);
			}
			else
			{
				SPPersistedObjectContainerFields item = new SPPersistedObjectContainerFields
				{
					Id = objectId
				};
				SPPOCFComparerById comparer = new SPPOCFComparerById();
				int num = cacheState.ById.BinarySearch(item, comparer);
				result = ((num >= 0) ? TriState.True : TriState.False);
			}
		}
		return result;
	}

	public static List<Guid> GetDependencyCollection(SPConfigurationDatabase configDb, Guid parentId, Guid classId)
	{
		List<Guid> list = null;
		List<SPPersistedObjectContainerFields> objectContainerFields = null;
		List<SPPersistedObjectContainerFields> objectContainerFieldsById = null;
		Dictionary<Guid, SPPersistedObjectContainerFields> objectContainerFieldsByIdDict = null;
		List<SPPersistedObjectDependencyRecord> dependencyRecords = null;
		SPPersistedObjectClassDictionary classDict = null;
		if (FetchDerivedMemoryCaches(configDb, out objectContainerFields, out objectContainerFieldsById, out objectContainerFieldsByIdDict, out dependencyRecords, out classDict))
		{
			list = new List<Guid>();
			SPPODRComparerByObjectId comparer = new SPPODRComparerByObjectId();
			SPPersistedObjectDependencyRecord item = new SPPersistedObjectDependencyRecord
			{
				ObjectId = parentId
			};
			int i = dependencyRecords.BinarySearch(item, comparer);
			if (i < 0)
			{
				i = ~i;
			}
			SPPOCFComparerById comparer2 = new SPPOCFComparerById();
			for (; i < dependencyRecords.Count && (parentId == Guid.Empty || dependencyRecords[i].ObjectId == parentId); i++)
			{
				if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
				{
					if (!objectContainerFieldsByIdDict.ContainsKey(dependencyRecords[i].DependantId))
					{
						ULS.SendTraceTag(25262154u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Failed to find dependent object [{0}] of parent object [{1}]. Stack Trace:{2}", dependencyRecords[i].DependantId, parentId, SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium));
					}
					else
					{
						SPPersistedObjectContainerFields sPPersistedObjectContainerFields = objectContainerFieldsByIdDict[dependencyRecords[i].DependantId];
						if (sPPersistedObjectContainerFields.ClassId == classId || classDict.IsSubclassOf(sPPersistedObjectContainerFields.ClassId, classId))
						{
							list.Add(dependencyRecords[i].DependantId);
						}
					}
					continue;
				}
				SPPersistedObjectContainerFields item2 = new SPPersistedObjectContainerFields
				{
					Id = dependencyRecords[i].DependantId
				};
				int num = objectContainerFieldsById.BinarySearch(item2, comparer2);
				if (num < 0)
				{
					ULS.SendTraceTag(17946080u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Failed to find dependent object [{0}] of parent object [{1}]. Stack Trace:{2}", dependencyRecords[i].DependantId, parentId, SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium));
				}
				else
				{
					SPPersistedObjectContainerFields sPPersistedObjectContainerFields2 = objectContainerFieldsById[num];
					if (sPPersistedObjectContainerFields2.ClassId == classId || classDict.IsSubclassOf(sPPersistedObjectContainerFields2.ClassId, classId))
					{
						list.Add(dependencyRecords[i].DependantId);
					}
				}
			}
		}
		return list;
	}

	public static bool RefreshDerivedMemoryCaches(SPConfigurationDatabase configDb)
	{
		bool result = false;
		string cacheFileName = CacheFileName;
		new FileInfo(cacheFileName);
		if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && !SPFarm.IsBeingCreated && configDb.Id != Guid.Empty && (!SPConfigurationDatabaseDebuggingSettings.RequireFileCacheEnabledForDerivedCacheRefresh || (configDb.FileCache != null && configDb.FileCache.Enabled)))
		{
			SPPersistedObjectDerivedCollectionCacheState cacheState = null;
			SPPersistedObjectDerivedCollectionCacheState oldCacheState = s_cacheState;
			bool flag = ReadFromFile(oldCacheState, out cacheState);
			if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
			{
				if (flag && cacheState != null && cacheState.ClassDict != null && cacheState.DependencyRecords != null && cacheState.ByParentIdAndId != null && cacheState.ByParentIdAndId.Count > 0 && cacheState.ByIdDict != null && cacheState.ByIdDict.Count > 0)
				{
					result = true;
					s_cacheState = cacheState;
				}
				else if (SPConfigurationDatabase.EverMadeChangesInThisProcess)
				{
					s_cacheState = null;
				}
			}
			else if (flag && cacheState != null && cacheState.ClassDict != null && cacheState.DependencyRecords != null && cacheState.ByParentIdAndId != null && cacheState.ByParentIdAndId.Count > 0 && cacheState.ById != null && cacheState.ById.Count > 0)
			{
				result = true;
				s_cacheState = cacheState;
			}
			else if (SPConfigurationDatabase.EverMadeChangesInThisProcess)
			{
				s_cacheState = null;
			}
		}
		return result;
	}

	public static bool FetchDerivedMemoryCaches(SPConfigurationDatabase configDb, out List<SPPersistedObjectContainerFields> objectContainerFields, out List<SPPersistedObjectContainerFields> objectContainerFieldsById, out Dictionary<Guid, SPPersistedObjectContainerFields> objectContainerFieldsByIdDict, out List<SPPersistedObjectDependencyRecord> dependencyRecords, out SPPersistedObjectClassDictionary classDict)
	{
		objectContainerFields = null;
		objectContainerFieldsById = null;
		objectContainerFieldsByIdDict = null;
		dependencyRecords = null;
		classDict = null;
		SPPersistedObjectDerivedCollectionCacheState sPPersistedObjectDerivedCollectionCacheState = null;
		if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && !SPFarm.IsBeingCreated)
		{
			sPPersistedObjectDerivedCollectionCacheState = s_cacheState;
		}
		if (sPPersistedObjectDerivedCollectionCacheState != null)
		{
			classDict = new SPPersistedObjectClassDictionary();
			classDict.InitializeFromDictionary(sPPersistedObjectDerivedCollectionCacheState.ClassDict);
			dependencyRecords = sPPersistedObjectDerivedCollectionCacheState.DependencyRecords;
			objectContainerFields = sPPersistedObjectDerivedCollectionCacheState.ByParentIdAndId;
			if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
			{
				objectContainerFieldsByIdDict = sPPersistedObjectDerivedCollectionCacheState.ByIdDict;
			}
			else
			{
				objectContainerFieldsById = sPPersistedObjectDerivedCollectionCacheState.ById;
			}
		}
		if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
		{
			if (classDict != null && dependencyRecords != null && objectContainerFields != null && objectContainerFields.Count > 0 && objectContainerFieldsByIdDict != null)
			{
				return objectContainerFieldsByIdDict.Count > 0;
			}
			return false;
		}
		if (classDict != null && dependencyRecords != null && objectContainerFields != null && objectContainerFields.Count > 0 && objectContainerFieldsById != null)
		{
			return objectContainerFieldsById.Count > 0;
		}
		return false;
	}

	public static bool FetchDerivedMemoryCaches(SPConfigurationDatabase configDb, out SPPersistedObjectDerivedCollectionCacheState cacheState)
	{
		cacheState = null;
		if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && !SPFarm.IsBeingCreated)
		{
			cacheState = s_cacheState;
		}
		if (SPConfigurationDatabaseDebuggingSettings.UseHashTableInsteadOfBinarySearchCode)
		{
			if (cacheState != null && cacheState.ClassDict != null && cacheState.DependencyRecords != null && cacheState.ByParentIdAndId != null && cacheState.ByParentIdAndId.Count > 0 && cacheState.ByIdDict != null)
			{
				return cacheState.ByIdDict.Count > 0;
			}
			return false;
		}
		if (cacheState != null && cacheState.ClassDict != null && cacheState.DependencyRecords != null && cacheState.ByParentIdAndId != null && cacheState.ByParentIdAndId.Count > 0 && cacheState.ById != null)
		{
			return cacheState.ById.Count > 0;
		}
		return false;
	}

	public static void ClearDerivedMemoryCaches()
	{
		s_cacheState = null;
	}

	internal static void DeleteCollectionCacheFiles()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(CacheDirectory);
		if (directoryInfo != null && directoryInfo.Exists)
		{
			FileInfo[] files = directoryInfo.GetFiles("*" + CacheFileExtension);
			FileInfo[] array = files;
			foreach (FileInfo fi in array)
			{
				SPServer.DeleteFileOrDirectory(fi);
			}
		}
		SPPersistedObjectCollectionCache.s_CollectionCacheProvider.IncrementCacheClearCounter();
	}
}
