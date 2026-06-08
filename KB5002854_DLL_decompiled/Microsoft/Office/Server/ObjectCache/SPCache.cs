using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ObjectCache;

[Guid("BF0642D2-ED7C-4d80-9739-2DC9F7B89593")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPCache : IDisposable
{
	internal struct MEMORYSTATUSEX
	{
		internal int m_length;

		internal int m_memoryLoad;

		internal long m_totalPhysical;

		internal long m_availablePhysical;

		internal long m_totalPageFile;

		internal long m_availablePageFile;

		internal long m_totalVirtual;

		internal long m_availableVirtual;

		internal long m_availableExtendedVirtual;

		internal MEMORYSTATUSEX(int memoryLoad, long totalPhysical, long availablePhysical, long totalPageFile, long availablePageFile, long totalVirtual, long availableVirtual, long availableExtendedVirtual)
		{
			m_length = 0;
			m_memoryLoad = memoryLoad;
			m_totalPhysical = totalPhysical;
			m_availablePhysical = availablePhysical;
			m_totalPageFile = totalPageFile;
			m_availablePageFile = availablePageFile;
			m_totalVirtual = totalVirtual;
			m_availableVirtual = availableVirtual;
			m_availableExtendedVirtual = availableExtendedVirtual;
			m_length = Marshal.SizeOf((object)this);
		}
	}

	internal sealed class MossObjectCache : IDisposable
	{
		internal string ObjectTypeName;

		internal string Key;

		internal ulong UsedBytes;

		internal ulong AllocatedBytes;

		internal TimeSpan RetentionPeriod;

		internal long CacheHits;

		internal long CacheReads;

		internal byte Priority;

		internal bool ExpireRecursively;

		internal Dictionary<byte, List<string>> UsageMap;

		internal Dictionary<string, List<string>> ParentIndex = new Dictionary<string, List<string>>();

		internal Dictionary<string, List<string>> IndexedValueIndex = new Dictionary<string, List<string>>();

		internal ISPReaderWriterLock CacheLock;

		internal Dictionary<string, SPCachedObject> ObjectCache;

		private SPCache ParentCache;

		internal Timer m_TrimmerTimer;

		internal int m_PerfmonHandle;

		internal float HitRatio
		{
			get
			{
				if (CacheHits <= 0)
				{
					return 0f;
				}
				return (float)CacheHits / (float)CacheReads;
			}
		}

		public int Count => ObjectCache.Count;

		internal MossObjectCache(string objectTypeName, byte priority, ulong usedBytes, ulong allocatedBytes, TimeSpan retentionPeriod, bool expireRecursively, SPCache parentCache)
		{
			CacheLock = SPReaderWriterLock.Create(objectTypeName, SPReaderWriterLock.DefaultUlsCategory, -1, LockRecursionPolicy.SupportsRecursion, 1000);
			UsedBytes = usedBytes;
			AllocatedBytes = allocatedBytes;
			ObjectTypeName = objectTypeName;
			Priority = priority;
			ExpireRecursively = expireRecursively;
			CacheHits = 0L;
			CacheReads = 0L;
			Key = GetKey(objectTypeName);
			UsageMap = new Dictionary<byte, List<string>>();
			checked
			{
				for (byte b = 0; b <= 3; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
				{
					UsageMap.Add(b, new List<string>());
				}
				m_PerfmonHandle = ULS.PerfmonInstanceCreate(POID.MOSSCacheInstance, objectTypeName);
				ObjectCache = new Dictionary<string, SPCachedObject>();
				RetentionPeriod = retentionPeriod;
				ParentCache = parentCache;
				TimeSpan timeSpan = new TimeSpan(0, 1, 0);
				m_TrimmerTimer = new Timer(TrimmerTimerCallback, this, timeSpan, timeSpan);
			}
		}

		~MossObjectCache()
		{
			End();
		}

		internal void End()
		{
			lock (this)
			{
				if (m_PerfmonHandle != 0)
				{
					ULS.PerfmonInstanceClose(m_PerfmonHandle);
				}
				m_PerfmonHandle = 0;
			}
		}

		public void Dispose()
		{
			GC.SuppressFinalize(this);
			if (m_TrimmerTimer != null)
			{
				m_TrimmerTimer.Dispose();
				m_TrimmerTimer = null;
			}
			End();
		}

		private static void TrimmerTimerCallback(object state)
		{
			MossObjectCache mossObjectCache = state as MossObjectCache;
			mossObjectCache.DeleteExpired();
		}

		internal SPCachedObject Get(string key)
		{
			Interlocked.Increment(ref CacheReads);
			SPCachedObject value = null;
			using (CacheLock.AcquireReaderLock())
			{
				if (!ObjectCache.TryGetValue(key, out value))
				{
					return null;
				}
			}
			Interlocked.Increment(ref CacheHits);
			checked
			{
				UpdateUsageMap(key, value.m_hitCountRead, value.m_hitCountRead + 1);
				value.m_hitCountRead++;
				return value;
			}
		}

		internal void GetTree(string id, List<SPCachedObject> cacheObjects)
		{
			SPCachedObject sPCachedObject = Get(id);
			if (sPCachedObject == null)
			{
				return;
			}
			cacheObjects.Add(sPCachedObject);
			IList<string> list = null;
			using (CacheLock.AcquireReaderLock())
			{
				if (!ParentIndex.TryGetValue(id, out var value) || value.Count == 0)
				{
					return;
				}
				list = new List<string>(value);
			}
			foreach (string item in list)
			{
				GetTree(item, cacheObjects);
			}
		}

		internal List<SPCachedObject> GetByIndex(string propertyName, string value)
		{
			List<SPCachedObject> list = new List<SPCachedObject>();
			List<string> list2 = null;
			using (CacheLock.AcquireReaderLock())
			{
				if (!IndexedValueIndex.TryGetValue(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { propertyName, value }), out var value2))
				{
					return list;
				}
				list2 = new List<string>(value2);
			}
			foreach (string item in list2)
			{
				SPCachedObject sPCachedObject = Get(item);
				if (sPCachedObject != null)
				{
					list.Add(sPCachedObject);
				}
			}
			return list;
		}

		internal void Put(string key, SPCachedObject obj)
		{
			IDisposable disposable = CacheLock.AcquireWriterLock();
			checked
			{
				try
				{
					if (obj.ExpireAfter.CompareTo(DateTime.UtcNow) <= 0)
					{
						obj.ExpireAfter = DateTime.UtcNow.Add(RetentionPeriod);
					}
					if (ObjectCache.TryGetValue(key, out var value))
					{
						obj.m_hitCountRead = value.m_hitCountRead;
						obj.m_hitCountWrite = value.m_hitCountWrite + 1;
						if (value.ParentID != null && string.CompareOrdinal(value.ParentID, obj.ParentID) != 0 && ParentIndex.ContainsKey(value.ParentID) && ParentIndex[value.ParentID].Contains(obj.Id))
						{
							ParentIndex[value.ParentID].Remove(obj.Id);
						}
						if (value.IndexValues != null && value.IndexValues.Count > 0)
						{
							foreach (KeyValuePair indexValue in value.IndexValues)
							{
								string key2 = indexValue.ToString();
								if (IndexedValueIndex.ContainsKey(key2) && IndexedValueIndex[key2].Contains(obj.Id))
								{
									IndexedValueIndex[key2].Remove(obj.Id);
								}
							}
						}
					}
					else
					{
						obj.m_hitCountRead = 0u;
						obj.m_hitCountWrite = 1u;
						AddToUsageMap(key);
						UsedBytes += obj.SizeBytes + 16;
					}
					ObjectCache[key] = obj;
					if (obj.ParentID != null && obj.ParentID.Length > 0)
					{
						if (!ParentIndex.ContainsKey(obj.ParentID))
						{
							ParentIndex.Add(obj.ParentID, new List<string>());
						}
						if (!ParentIndex[obj.ParentID].Contains(obj.Id))
						{
							ParentIndex[obj.ParentID].Add(obj.Id);
						}
					}
					if (obj.IndexValues == null || obj.IndexValues.Count <= 0)
					{
						return;
					}
					foreach (KeyValuePair indexValue2 in obj.IndexValues)
					{
						string key3 = indexValue2.ToString();
						if (!IndexedValueIndex.ContainsKey(key3))
						{
							IndexedValueIndex.Add(key3, new List<string>());
						}
						if (!IndexedValueIndex[key3].Contains(obj.Id))
						{
							IndexedValueIndex[key3].Add(obj.Id);
						}
					}
				}
				catch (Exception e)
				{
					LogException(e);
					throw;
				}
				finally
				{
					disposable.Dispose();
				}
			}
		}

		internal bool Delete(string key, bool recursive, DeletionReason reason)
		{
			IDisposable disposable = CacheLock.AcquireWriterLock();
			checked
			{
				SPCachedObject value;
				try
				{
					if (!ObjectCache.TryGetValue(key, out value))
					{
						return false;
					}
					if (reason == DeletionReason.Expired && value.ExpireAfter > DateTime.UtcNow)
					{
						return false;
					}
					if (value.IndexValues != null && value.IndexValues.Count > 0)
					{
						foreach (KeyValuePair indexValue in value.IndexValues)
						{
							string key2 = indexValue.ToString();
							if (IndexedValueIndex.ContainsKey(key2) && !IndexedValueIndex[key2].Contains(value.Id))
							{
								IndexedValueIndex[key2].Remove(value.Id);
							}
						}
					}
					UsedBytes -= value.SizeBytes + 16;
					RemoveFromUsageMap(key, value.m_hitCountRead);
					ObjectCache.Remove(key);
					if (recursive && ParentIndex.ContainsKey(key))
					{
						foreach (string item in ParentIndex[key])
						{
							Delete(item, recursive: true, DeletionReason.ParentDeleted);
						}
						ParentIndex.Remove(key);
					}
				}
				catch (Exception e)
				{
					LogException(e);
					throw;
				}
				finally
				{
					disposable.Dispose();
				}
				ParentCache.NotifyItemRemoved(this, new CacheItemRemovedEventArgs(key, value.Data, reason));
				return true;
			}
		}

		internal ulong GetSize(string key, bool recursive)
		{
			ulong num = 0uL;
			IDisposable disposable = CacheLock.AcquireReaderLock();
			try
			{
				if (ObjectCache.ContainsKey(key))
				{
					num = ObjectCache[key].SizeBytes;
					if (recursive && ParentIndex.ContainsKey(key))
					{
						foreach (string item in ParentIndex[key])
						{
							num = checked(num + ObjectCache[item].SizeBytes);
						}
					}
				}
			}
			finally
			{
				disposable.Dispose();
			}
			return num;
		}

		internal void Clear()
		{
			IDisposable disposable = CacheLock.AcquireWriterLock();
			checked
			{
				try
				{
					ObjectCache.Clear();
					ParentIndex.Clear();
					IndexedValueIndex.Clear();
					for (byte b = 0; b <= 3; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
					{
						UsageMap[b].Clear();
					}
					UsedBytes = 0uL;
					CacheHits = 0L;
					CacheReads = 0L;
				}
				catch (Exception e)
				{
					LogException(e);
					throw;
				}
				finally
				{
					disposable.Dispose();
				}
			}
		}

		internal void Enum(Dictionary<string, SPCachedObject> list)
		{
			IDisposable disposable = CacheLock.AcquireReaderLock();
			try
			{
				list = new Dictionary<string, SPCachedObject>();
				foreach (string key in ObjectCache.Keys)
				{
					list[key] = ObjectCache[key];
				}
			}
			catch (Exception e)
			{
				LogException(e);
				throw;
			}
			finally
			{
				disposable.Dispose();
			}
		}

		internal void DeleteExpired()
		{
			List<string> list = new List<string>();
			DateTime utcNow = DateTime.UtcNow;
			try
			{
				using (CacheLock.AcquireReaderLock())
				{
					foreach (SPCachedObject value in ObjectCache.Values)
					{
						if (value.ExpireAfter <= utcNow)
						{
							list.Add(value.Id);
						}
					}
				}
				foreach (string item in list)
				{
					Delete(item, ExpireRecursively, DeletionReason.Expired);
				}
			}
			catch (Exception e)
			{
				LogException(e);
				throw;
			}
		}

		internal void Trim(DateTime trimBefore)
		{
			IDisposable disposable = CacheLock.AcquireReaderLock();
			List<string> list = new List<string>();
			try
			{
				foreach (SPCachedObject value in ObjectCache.Values)
				{
					if (value.LastUpdateTime < trimBefore)
					{
						list.Add(value.Id);
					}
				}
			}
			catch (Exception e)
			{
				LogException(e);
				throw;
			}
			finally
			{
				disposable.Dispose();
			}
			foreach (string item in list)
			{
				Delete(item, ExpireRecursively, DeletionReason.Trim);
			}
		}

		internal static string GetKey(string objectTypeName)
		{
			return objectTypeName;
		}

		private static byte GetHitCountBucket(uint hitCount)
		{
			byte result = 0;
			switch (hitCount)
			{
			case 1u:
			case 2u:
			case 3u:
			case 4u:
				result = 1;
				break;
			case 5u:
			case 6u:
			case 7u:
			case 8u:
			case 9u:
			case 10u:
			case 11u:
			case 12u:
			case 13u:
			case 14u:
			case 15u:
			case 16u:
			case 17u:
			case 18u:
			case 19u:
			case 20u:
			case 21u:
			case 22u:
			case 23u:
			case 24u:
			case 25u:
			case 26u:
			case 27u:
			case 28u:
			case 29u:
			case 30u:
			case 31u:
			case 32u:
			case 33u:
			case 34u:
			case 35u:
			case 36u:
			case 37u:
			case 38u:
			case 39u:
			case 40u:
			case 41u:
			case 42u:
			case 43u:
			case 44u:
			case 45u:
			case 46u:
			case 47u:
			case 48u:
			case 49u:
			case 50u:
			case 51u:
			case 52u:
			case 53u:
			case 54u:
			case 55u:
			case 56u:
			case 57u:
			case 58u:
			case 59u:
			case 60u:
			case 61u:
			case 62u:
			case 63u:
			case 64u:
			case 65u:
			case 66u:
			case 67u:
			case 68u:
			case 69u:
			case 70u:
			case 71u:
			case 72u:
			case 73u:
			case 74u:
			case 75u:
			case 76u:
			case 77u:
			case 78u:
			case 79u:
			case 80u:
			case 81u:
			case 82u:
			case 83u:
			case 84u:
			case 85u:
			case 86u:
			case 87u:
			case 88u:
			case 89u:
			case 90u:
			case 91u:
			case 92u:
			case 93u:
			case 94u:
			case 95u:
			case 96u:
			case 97u:
			case 98u:
			case 99u:
				result = 2;
				break;
			default:
				result = 3;
				break;
			case 0u:
				break;
			}
			return result;
		}

		internal void AddToUsageMap(string id)
		{
			lock (UsageMap)
			{
				UsageMap[0].Add(id);
			}
		}

		internal void UpdateUsageMap(string id, uint oldHitCount, uint newHitCount)
		{
			byte hitCountBucket = GetHitCountBucket(oldHitCount);
			byte hitCountBucket2 = GetHitCountBucket(newHitCount);
			if (hitCountBucket != hitCountBucket2)
			{
				lock (UsageMap)
				{
					UsageMap[hitCountBucket].Remove(id);
					UsageMap[hitCountBucket2].Add(id);
				}
			}
		}

		internal void RemoveFromUsageMap(string id, uint oldHitCount)
		{
			lock (UsageMap)
			{
				UsageMap[GetHitCountBucket(oldHitCount)].Remove(id);
			}
		}

		internal void TrimByPriority(SPCachedObject[] incomingCachedObjects)
		{
			checked
			{
				try
				{
					byte b = 0;
					int num = 0;
					while ((double)UsedBytes >= (double)AllocatedBytes * 0.95 && b <= 3)
					{
						string text;
						lock (UsageMap)
						{
							IList<string> list = UsageMap[b];
							if (num >= list.Count)
							{
								num = 0;
								b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u));
								continue;
							}
							text = list[num++];
						}
						bool flag = false;
						if (incomingCachedObjects != null)
						{
							foreach (SPCachedObject sPCachedObject in incomingCachedObjects)
							{
								if (sPCachedObject.Id == text)
								{
									flag = true;
									break;
								}
							}
						}
						if (!flag)
						{
							Delete(text, ExpireRecursively, DeletionReason.Trim);
						}
					}
				}
				catch (Exception e)
				{
					LogException(e);
					throw;
				}
			}
		}
	}

	private const int NUM_BUCKETS = 3;

	private const string PERFMON_CAT_INSTANCE = "Office Server Cache instances";

	private const string PERFMON_CAT_CACHE = "Office Server Cache";

	internal static ulong m_totalAvailableMemory = 1048575uL;

	internal static long CacheHits;

	internal static long ReadAttempts;

	private Dictionary<string, int> m_Handles = new Dictionary<string, int>();

	internal Timer m_PerfCounterTimer;

	internal static Dictionary<string, MossObjectCache> m_MossObjectCaches;

	internal static ISPReaderWriterLock m_Lock = SPReaderWriterLock.Create("Office Server Cache", SPReaderWriterLock.DefaultUlsCategory, -1, LockRecursionPolicy.NoRecursion, 1000);

	private static SPCache m_SPCache = new SPCache();

	public static SPCache Cache => m_SPCache;

	public float HitRatio
	{
		get
		{
			if (CacheHits <= 0)
			{
				return 0f;
			}
			return (float)CacheHits / (float)ReadAttempts;
		}
	}

	public ulong TotalCacheHits => checked((ulong)CacheHits);

	public ulong TotalReadAttempts => checked((ulong)ReadAttempts);

	public int Count
	{
		get
		{
			using (m_Lock.AcquireReaderLock())
			{
				int num = 0;
				foreach (MossObjectCache value in m_MossObjectCaches.Values)
				{
					num = checked(num + value.Count);
				}
				return num;
			}
		}
	}

	public ulong UsedBytes
	{
		get
		{
			using (m_Lock.AcquireReaderLock())
			{
				ulong num = 0uL;
				foreach (MossObjectCache value in m_MossObjectCaches.Values)
				{
					num = checked(num + value.UsedBytes);
				}
				return num;
			}
		}
	}

	public ulong AllocatedBytes
	{
		get
		{
			using (m_Lock.AcquireReaderLock())
			{
				ulong num = 0uL;
				foreach (MossObjectCache value in m_MossObjectCaches.Values)
				{
					num = checked(num + value.AllocatedBytes);
				}
				return num;
			}
		}
	}

	public event EventHandler<CacheItemRemovedEventArgs> ItemRemoved;

	[DllImport("kernel32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buffer);

	private SPCache()
	{
		m_MossObjectCaches = new Dictionary<string, MossObjectCache>();
		m_totalAvailableMemory = GetPhysicalMemory();
		m_PerfCounterTimer = new Timer(WriteAllPerfCounters, this, 1000, 1000);
	}

	public void Dispose()
	{
		if (m_PerfCounterTimer != null)
		{
			m_PerfCounterTimer.Dispose();
		}
		GC.SuppressFinalize(m_PerfCounterTimer);
	}

	private static void LogException(Exception e)
	{
		ULS.SendMappedEventTag(1731685230u, ULSEvent.eventOSrvSPCacheException, e.ToString());
	}

	internal void InitializeMossObjectCache(string objectTypeName, byte priority, ulong maxBytes, TimeSpan retentionPeriod, bool expireRecursively)
	{
		MossObjectCache mossObjectCache = null;
		string key = MossObjectCache.GetKey(objectTypeName);
		using (m_Lock.AcquireUpgradableReaderLock())
		{
			if (m_MossObjectCaches.ContainsKey(key))
			{
				return;
			}
			if (!FitsInPhysicalMemory(maxBytes))
			{
				maxBytes = checked((ulong)((double)m_totalAvailableMemory * 0.9) - UsedBytes);
			}
			using (m_Lock.AcquireWriterLock())
			{
				if (!m_MossObjectCaches.ContainsKey(key))
				{
					mossObjectCache = new MossObjectCache(objectTypeName, priority, 0uL, maxBytes, retentionPeriod, expireRecursively, this);
					try
					{
						m_MossObjectCaches.Add(key, mossObjectCache);
						return;
					}
					catch (Exception e)
					{
						LogException(e);
						throw;
					}
				}
			}
		}
	}

	private MossObjectCache GetMossObjectCache(string objectTypeName)
	{
		string key = MossObjectCache.GetKey(objectTypeName);
		using (m_Lock.AcquireReaderLock())
		{
			if (m_MossObjectCaches.TryGetValue(key, out var value))
			{
				return value;
			}
			return null;
		}
	}

	public bool ObjectCacheExists(string objectTypeName)
	{
		string key = MossObjectCache.GetKey(objectTypeName);
		using (m_Lock.AcquireReaderLock())
		{
			return m_MossObjectCaches.ContainsKey(key);
		}
	}

	public void CreateMossObjectCache(string objectTypeName, byte priority, TimeSpan retentionPeriod, ulong maxBytes)
	{
		CreateMossObjectCache(objectTypeName, priority, retentionPeriod, maxBytes, expireRecursively: false);
	}

	public void CreateMossObjectCache(string objectTypeName, byte priority, TimeSpan retentionPeriod, ulong maxBytes, bool expireRecursively)
	{
		InitializeMossObjectCache(objectTypeName, priority, maxBytes, retentionPeriod, expireRecursively);
	}

	public void ReleaseMossObjectCache(string objectTypeName)
	{
		string key = MossObjectCache.GetKey(objectTypeName);
		try
		{
			MossObjectCache value;
			using (m_Lock.AcquireWriterLock())
			{
				if (!m_MossObjectCaches.TryGetValue(key, out value))
				{
					return;
				}
				m_MossObjectCaches.Remove(key);
			}
			value.End();
			value.Dispose();
		}
		catch (Exception e)
		{
			LogException(e);
			throw;
		}
	}

	public void Put(string objectTypeName, SPCachedObject cacheObject)
	{
		Put(objectTypeName, new SPCachedObject[1] { cacheObject });
	}

	public void Put(string objectTypeName, SPCachedObject[] cacheObjects)
	{
		if (cacheObjects == null)
		{
			return;
		}
		MossObjectCache mossObjectCache = GetMossObjectCache(objectTypeName);
		if (mossObjectCache != null)
		{
			foreach (SPCachedObject sPCachedObject in cacheObjects)
			{
				sPCachedObject.m_objectTypeName = objectTypeName;
				sPCachedObject.m_lastUpdateTime = DateTime.UtcNow;
				mossObjectCache.Put(sPCachedObject.Id, sPCachedObject);
			}
			mossObjectCache.TrimByPriority(cacheObjects);
		}
	}

	public void Delete(string objectTypeName, string id)
	{
		MossObjectCache mossObjectCache = GetMossObjectCache(objectTypeName);
		mossObjectCache?.Delete(id, mossObjectCache.ExpireRecursively, DeletionReason.UserRequest);
	}

	public void Delete(string objectTypeName, string id, bool recursive)
	{
		GetMossObjectCache(objectTypeName)?.Delete(id, recursive, DeletionReason.UserRequest);
	}

	public void DeleteByIndexedValue(string objectTypeName, string indexedProperty, string IndexedValue)
	{
		MossObjectCache mossObjectCache = GetMossObjectCache(objectTypeName);
		if (mossObjectCache == null)
		{
			return;
		}
		List<SPCachedObject> byIndex = mossObjectCache.GetByIndex(indexedProperty, IndexedValue);
		foreach (SPCachedObject item in byIndex)
		{
			mossObjectCache.Delete(item.Id, mossObjectCache.ExpireRecursively, DeletionReason.UserRequest);
		}
	}

	public SPCachedObject GetCacheObject(string objectTypeName, string id)
	{
		MossObjectCache mossObjectCache = GetMossObjectCache(objectTypeName);
		if (mossObjectCache == null)
		{
			return null;
		}
		try
		{
			SPCachedObject sPCachedObject = mossObjectCache.Get(id);
			if (sPCachedObject != null)
			{
				Interlocked.Increment(ref CacheHits);
			}
			Interlocked.Increment(ref ReadAttempts);
			return sPCachedObject;
		}
		catch (Exception e)
		{
			LogException(e);
			throw;
		}
	}

	public object Get(string objectTypeName, string id)
	{
		return GetCacheObject(objectTypeName, id)?.Data;
	}

	public void GetTree(string objectTypeName, string id, ref List<SPCachedObject> cacheObjects)
	{
		MossObjectCache mossObjectCache = GetMossObjectCache(objectTypeName);
		checked
		{
			if (mossObjectCache != null)
			{
				int count = cacheObjects.Count;
				mossObjectCache.GetTree(id, cacheObjects);
				int count2 = cacheObjects.Count;
				if (count2 == count)
				{
					Interlocked.Increment(ref ReadAttempts);
					return;
				}
				Interlocked.Add(ref ReadAttempts, count2 - count);
				Interlocked.Add(ref CacheHits, count2 - count);
			}
		}
	}

	public List<SPCachedObject> GetByIndex(string objectTypeName, string propertyName, string value)
	{
		MossObjectCache mossObjectCache = GetMossObjectCache(objectTypeName);
		if (mossObjectCache == null)
		{
			return new List<SPCachedObject>();
		}
		List<SPCachedObject> byIndex = mossObjectCache.GetByIndex(propertyName, value);
		if (byIndex.Count == 0)
		{
			Interlocked.Increment(ref ReadAttempts);
		}
		else
		{
			Interlocked.Add(ref ReadAttempts, byIndex.Count);
			Interlocked.Add(ref CacheHits, byIndex.Count);
		}
		return byIndex;
	}

	public void Enum(string objectTypeName, out SPCachedObject[] cacheObjects)
	{
		MossObjectCache mossObjectCache = GetMossObjectCache(objectTypeName);
		if (mossObjectCache == null)
		{
			cacheObjects = new SPCachedObject[0];
			return;
		}
		Dictionary<string, SPCachedObject> dictionary = new Dictionary<string, SPCachedObject>();
		mossObjectCache.Enum(dictionary);
		cacheObjects = new SPCachedObject[dictionary.Count];
		int num = 0;
		foreach (SPCachedObject value in dictionary.Values)
		{
			cacheObjects[num] = value.Copy();
			num = checked(num + 1);
		}
	}

	public List<string> EnumObjectList(string objectTypeName)
	{
		MossObjectCache mossObjectCache = GetMossObjectCache(objectTypeName);
		if (mossObjectCache == null)
		{
			return new List<string>();
		}
		Dictionary<string, SPCachedObject> dictionary = new Dictionary<string, SPCachedObject>();
		mossObjectCache.Enum(dictionary);
		return new List<string>(dictionary.Keys);
	}

	public void Clear(string objectTypeName)
	{
		MossObjectCache mossObjectCache = GetMossObjectCache(objectTypeName);
		if (mossObjectCache == null)
		{
			return;
		}
		try
		{
			mossObjectCache.Clear();
		}
		catch (Exception e)
		{
			LogException(e);
			throw;
		}
	}

	public void DeleteExpired()
	{
		IList<MossObjectCache> list;
		using (m_Lock.AcquireReaderLock())
		{
			list = new List<MossObjectCache>(m_MossObjectCaches.Values);
		}
		try
		{
			foreach (MossObjectCache item in list)
			{
				item.DeleteExpired();
			}
		}
		catch (Exception e)
		{
			LogException(e);
			throw;
		}
	}

	public void Trim(string objectTypeName, DateTime trimBefore)
	{
		MossObjectCache mossObjectCache = GetMossObjectCache(objectTypeName);
		if (mossObjectCache == null)
		{
			return;
		}
		try
		{
			mossObjectCache.Trim(trimBefore);
		}
		catch (Exception e)
		{
			LogException(e);
			throw;
		}
	}

	public void Trim(DateTime trimBefore)
	{
		IList<MossObjectCache> list;
		using (m_Lock.AcquireReaderLock())
		{
			list = new List<MossObjectCache>(m_MossObjectCaches.Values);
		}
		try
		{
			foreach (MossObjectCache item in list)
			{
				item.Trim(trimBefore);
			}
		}
		catch (Exception e)
		{
			LogException(e);
			throw;
		}
	}

	public uint GetItemCount(string objectTypeName)
	{
		MossObjectCache mossObjectCache = GetMossObjectCache(objectTypeName);
		if (mossObjectCache == null)
		{
			return 0u;
		}
		return checked((uint)mossObjectCache.Count);
	}

	public void NotifyItemRemoved(object sender, CacheItemRemovedEventArgs e)
	{
		if (this.ItemRemoved != null)
		{
			this.ItemRemoved(sender, e);
		}
	}

	internal ulong GetPhysicalMemory()
	{
		long num = 2147483648L;
		try
		{
			MEMORYSTATUSEX buffer = new MEMORYSTATUSEX(0, 0L, 0L, 0L, 0L, 0L, 0L, 0L);
			if (GlobalMemoryStatusEx(ref buffer))
			{
				num = buffer.m_availablePhysical;
			}
			if (num < 0)
			{
				num = 2147483648L;
			}
		}
		catch
		{
			num = 2147483648L;
		}
		return checked((ulong)num);
	}

	internal bool FitsInPhysicalMemory(ulong bytes)
	{
		if (!((double)checked(UsedBytes + bytes) > (double)m_totalAvailableMemory * 0.9))
		{
			return true;
		}
		return false;
	}

	internal static void WriteAllPerfCounters(object state)
	{
		SPCache sPCache = (SPCache)state;
		sPCache.WritePerfCounters();
	}

	internal void WritePerfCounters()
	{
		checked
		{
			using (m_Lock.AcquireReaderLock())
			{
				ULS.PerfmonSet(PCID.CacheCount, m_MossObjectCaches.Count);
				foreach (string key in m_MossObjectCaches.Keys)
				{
					MossObjectCache mossObjectCache = m_MossObjectCaches[key];
					ULS.PerfmonInstanceSet(mossObjectCache.m_PerfmonHandle, PCID.CacheHitRatio, (long)(mossObjectCache.HitRatio * 100f));
					ULS.PerfmonInstanceSet(mossObjectCache.m_PerfmonHandle, PCID.CacheHits, mossObjectCache.CacheHits);
					ULS.PerfmonInstanceSet(mossObjectCache.m_PerfmonHandle, PCID.CacheReads, mossObjectCache.CacheReads);
					ULS.PerfmonInstanceSet(mossObjectCache.m_PerfmonHandle, PCID.AllocatedBytes, (long)mossObjectCache.AllocatedBytes);
					ULS.PerfmonInstanceSet(mossObjectCache.m_PerfmonHandle, PCID.UsedBytes, (long)mossObjectCache.UsedBytes);
					ULS.PerfmonInstanceSet(mossObjectCache.m_PerfmonHandle, PCID.ObjectCount, mossObjectCache.Count);
				}
			}
		}
	}
}
