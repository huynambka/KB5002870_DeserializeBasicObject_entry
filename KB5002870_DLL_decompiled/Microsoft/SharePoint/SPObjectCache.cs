using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPObjectCache<TKey, TValue> where TValue : class
{
	private const int maxTryExpireItemsLoopCount = 5;

	private const string itemsSynchronizerName = "_Items";

	private SPReaderWriterLock itemsSynchronizer;

	private string name;

	private Dictionary<TKey, SPObjectCachedItem<TValue>> liveItems;

	private long totalCacheHitCount;

	private long totalCacheMissCount;

	private long totalCacheResurrectedCount;

	private long totalLiveItemsInBytes;

	private long totalLiveItemsCount;

	private long totalAlwaysLiveItemsInBytes;

	private long totalAlwaysLiveItemsCount;

	private Dictionary<TKey, SPObjectCachedItemWeakReference<TValue>> expiredItems;

	private long totalExpiredItemsInBytes;

	private long totalExpiredItemsCount;

	private long totalGCItemsInBytes;

	private long totalGCItemsCount;

	private int checkTrimIntervalInMilliseconds;

	private AutoResetEvent trimEvent;

	private long highWaterMarkLiveItemsInBytes;

	private long lowWaterMarkLiveItemsInBytes;

	public SPObjectCache(string cacheName, long highWaterMarkInBytes, long lowWaterMarkInBytes, int intervalInMilliseconds)
	{
		if (string.IsNullOrEmpty(cacheName))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963261794u, ULSCat.msoulscat_WSS_ObjectCache, "cacheName", typeof(ArgumentNullException));
		}
		if (0 >= highWaterMarkInBytes)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963261795u, ULSCat.msoulscat_WSS_ObjectCache, "highWaterMarkInBytes", typeof(ArgumentOutOfRangeException));
		}
		if (0 >= lowWaterMarkInBytes)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963261796u, ULSCat.msoulscat_WSS_ObjectCache, "lowWaterMarkInBytes", typeof(ArgumentOutOfRangeException));
		}
		if (lowWaterMarkInBytes >= highWaterMarkInBytes)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963261797u, ULSCat.msoulscat_WSS_ObjectCache, "lowWaterMarkInBytes highWaterMarkInBytes", null, "The highWaterMarkInBytes must be greater than the lowWaterMarkInBytes", typeof(ArgumentOutOfRangeException));
		}
		if (0 >= intervalInMilliseconds)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963261798u, ULSCat.msoulscat_WSS_ObjectCache, "intervalInMilliseconds", null, "The interval must be > 0", typeof(ArgumentOutOfRangeException));
		}
		name = cacheName;
		StringBuilder stringBuilder = new StringBuilder(name.Length + "_Items".Length);
		liveItems = new Dictionary<TKey, SPObjectCachedItem<TValue>>();
		stringBuilder.Append(name);
		stringBuilder.Append("_Items");
		itemsSynchronizer = new SPReaderWriterLock(stringBuilder.ToString());
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx))
		{
			itemsSynchronizer.UlsCategory = ULSCat.msoulscat_WSS_ObjectCache;
		}
		else
		{
			itemsSynchronizer.SendUlsLog = false;
		}
		stringBuilder.Length = 0;
		expiredItems = new Dictionary<TKey, SPObjectCachedItemWeakReference<TValue>>();
		checkTrimIntervalInMilliseconds = intervalInMilliseconds;
		highWaterMarkLiveItemsInBytes = highWaterMarkInBytes;
		lowWaterMarkLiveItemsInBytes = lowWaterMarkInBytes;
		ClearCounters();
		StartTrimThread();
	}

	public void Add(TKey key, TValue value, bool overwriteIfExists, bool doesExpire, int sizeInBytes)
	{
		if (value == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963261799u, ULSCat.msoulscat_WSS_ObjectCache, "value", null, "The value parameter cannot be null", typeof(ArgumentNullException));
		}
		if (0 >= sizeInBytes)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963261800u, ULSCat.msoulscat_WSS_ObjectCache, "sizeInBytes", null, "The sizeInBytes parameter must be > 0", typeof(ArgumentNullException));
		}
		SPObjectCachedItem<TValue> newLiveItem = new SPObjectCachedItem<TValue>(value, "SPObjectCachedItem", doesExpire, sizeInBytes);
		AddLiveItem(key, newLiveItem, overwriteIfExists);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		SPObjectCachedItem<TValue> item = null;
		TValue value2 = null;
		bool result = TryGetItemWithValue(key, out item, out value2);
		value = value2;
		return result;
	}

	public void Clear()
	{
		using (itemsSynchronizer.AcquireWriterLock())
		{
			liveItems.Clear();
			expiredItems.Clear();
			ClearCounters();
		}
	}

	public bool Remove(TKey key)
	{
		SPObjectCachedItem<TValue> item = null;
		TValue value = null;
		bool flag = false;
		flag = TryGetItemWithValue(key, out item, out value);
		if (flag)
		{
			using (new SPMonitoredScope("Remove item from the object cache"))
			{
				using (itemsSynchronizer.AcquireWriterLock())
				{
					if (liveItems.Remove(key))
					{
						totalLiveItemsCount--;
						totalLiveItemsInBytes -= item.SizeOfItemInBytes;
						if (!item.AllowItemToExpire)
						{
							totalAlwaysLiveItemsCount--;
							totalAlwaysLiveItemsInBytes -= item.SizeOfItemInBytes;
						}
					}
				}
			}
			ULS.SendTraceTag(1650684471u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0}, size {1} bytes was successfully removed from the object cache.", key.ToString(), item.SizeOfItemInBytes.ToString(CultureInfo.InvariantCulture));
		}
		return flag;
	}

	public void GetCounters(out long countTotalLiveItems, out long bytesTotalLiveItems, out long countTotalAlwaysLiveItems, out long bytesTotalAlwaysLiveItems, out long countTotalExpiredItems, out long bytesTotalExpiredItems, out long countTotalCacheHit, out long countTotalCacheMiss, out long countTotalGCItems, out long bytesTotalGCItems, out long countTotalResurrected)
	{
		countTotalLiveItems = totalLiveItemsCount;
		bytesTotalLiveItems = totalLiveItemsInBytes;
		countTotalAlwaysLiveItems = totalAlwaysLiveItemsCount;
		bytesTotalAlwaysLiveItems = totalAlwaysLiveItemsInBytes;
		countTotalExpiredItems = totalExpiredItemsCount;
		bytesTotalExpiredItems = totalExpiredItemsInBytes;
		countTotalCacheHit = totalCacheHitCount;
		countTotalCacheMiss = totalCacheMissCount;
		countTotalGCItems = totalGCItemsCount;
		bytesTotalGCItems = totalGCItemsInBytes;
		countTotalResurrected = totalCacheResurrectedCount;
	}

	private void ClearCounters()
	{
		totalLiveItemsCount = 0L;
		totalLiveItemsInBytes = 0L;
		totalAlwaysLiveItemsCount = 0L;
		totalAlwaysLiveItemsInBytes = 0L;
		totalExpiredItemsCount = 0L;
		totalExpiredItemsInBytes = 0L;
		totalCacheResurrectedCount = 0L;
		totalCacheHitCount = 0L;
		totalCacheMissCount = 0L;
		totalGCItemsCount = 0L;
		totalGCItemsInBytes = 0L;
	}

	private bool TryGetItemWithValue(TKey key, out SPObjectCachedItem<TValue> item, out TValue value)
	{
		SPObjectCachedItem<TValue> item2 = null;
		TValue value2 = null;
		bool flag = false;
		flag = TryGetLiveItem(key, out item2);
		if (flag)
		{
			if (item2.IsExpired)
			{
				flag = TryResurrectLiveItemValue(key, out value2);
			}
			else
			{
				value2 = item2.Item;
			}
		}
		item = item2;
		value = value2;
		return flag;
	}

	private bool TryGetLiveItem(TKey key, out SPObjectCachedItem<TValue> item)
	{
		SPObjectCachedItem<TValue> value = null;
		bool flag = false;
		using (itemsSynchronizer.AcquireReaderLock())
		{
			flag = liveItems.TryGetValue(key, out value);
		}
		if (flag)
		{
			ULS.SendTraceTag(963261805u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0} was found in the live item cache", key.ToString());
			if (value.UpdateQueriedStatistics())
			{
				IncrementCacheHitOrMiss(wasCacheHit: true);
			}
		}
		else
		{
			ULS.SendTraceTag(963261806u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0} was not found in the live item cache", key.ToString());
			IncrementCacheHitOrMiss(wasCacheHit: false);
		}
		item = value;
		return flag;
	}

	private bool TryResurrectLiveItemValue(TKey key, out TValue value)
	{
		TValue val = null;
		bool flag = false;
		SPObjectCachedItemWeakReference<TValue> value2 = null;
		bool flag2 = false;
		using (itemsSynchronizer.AcquireReaderLock())
		{
			flag = expiredItems.TryGetValue(key, out value2);
		}
		if (flag)
		{
			ULS.SendTraceTag(963261808u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0} was found in the expired item cache.", key.ToString());
			if (value2.IsAlive)
			{
				val = (TValue)value2.Target;
				if (null != val)
				{
					flag2 = TryToResurrectItem(value2.SizeOfItemInBytes, val, key);
				}
				else
				{
					IncrementCacheHitOrMiss(wasCacheHit: false);
				}
			}
			else
			{
				IncrementCacheHitOrMiss(wasCacheHit: false);
			}
		}
		else
		{
			ULS.SendTraceTag(963261809u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0} was NOT found in the expired item cache.", key.ToString());
			IncrementCacheHitOrMiss(wasCacheHit: false);
		}
		if (!flag2)
		{
			value = null;
		}
		else
		{
			value = val;
		}
		return flag2;
	}

	private void AddLiveItem(TKey key, SPObjectCachedItem<TValue> newLiveItem, bool overwriteIfExists)
	{
		bool flag = false;
		SPObjectCachedItem<TValue> value = null;
		using (itemsSynchronizer.AcquireReaderLock())
		{
			flag = liveItems.TryGetValue(key, out value);
		}
		if (flag && value.IsExpired)
		{
			bool flag2 = false;
			SPObjectCachedItemWeakReference<TValue> value2 = null;
			using (itemsSynchronizer.AcquireReaderLock())
			{
				flag2 = expiredItems.TryGetValue(key, out value2);
			}
			if (!flag2)
			{
				ULS.SendTraceTag(963261813u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "An expired item in the live item cache was found with key {0} in the SPObjectCache but it was not found in the expired item cache", key.ToString());
			}
			else if (overwriteIfExists)
			{
				ULS.SendTraceTag(963261814u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0} was found in the expired item cache will be overwritten", key.ToString());
				newLiveItem.AssignQueriedStatistics(value);
			}
			else if (value2.IsAlive)
			{
				ULS.SendTraceTag(963261815u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "Unable to add item with key {0} because an expired item exists that has not been garbage collected and thus the item can be retrieved.", key.ToString());
				throw new ArgumentException();
			}
		}
		else if (flag && !value.IsExpired)
		{
			if (!overwriteIfExists)
			{
				ULS.SendTraceTag(963262000u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "Unable to add item with key {0} because the item exists in the live item cache and is not expired.", key.ToString());
				throw new ArgumentException();
			}
			ULS.SendTraceTag(963261818u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0} was found in the live item cache and is not expired. The item will be overwritten", key.ToString());
			newLiveItem.AssignQueriedStatistics(value);
		}
		AddOrUpdateItem(key, newLiveItem);
	}

	private void AddOrUpdateItem(TKey key, SPObjectCachedItem<TValue> newLiveItem)
	{
		newLiveItem.UpdateQueriedStatistics();
		ULS.SendTraceTag(1702245168u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Adding or updating an item to the object cache");
		using (itemsSynchronizer.AcquireWriterLock())
		{
			bool flag = false;
			SPObjectCachedItem<TValue> value = null;
			if (liveItems.TryGetValue(key, out value))
			{
				liveItems[key] = newLiveItem;
				if (value.IsExpired)
				{
					totalLiveItemsCount++;
					if (expiredItems.Remove(key))
					{
						totalExpiredItemsCount--;
						totalExpiredItemsInBytes -= value.SizeOfItemInBytes;
					}
				}
				else if (!value.IsExpired)
				{
					totalLiveItemsInBytes -= value.SizeOfItemInBytes;
				}
				if (!value.AllowItemToExpire)
				{
					totalAlwaysLiveItemsInBytes -= value.SizeOfItemInBytes;
					totalAlwaysLiveItemsCount--;
				}
			}
			else
			{
				liveItems.Add(key, newLiveItem);
				totalLiveItemsCount++;
			}
			if (!newLiveItem.AllowItemToExpire)
			{
				totalAlwaysLiveItemsCount++;
				totalAlwaysLiveItemsInBytes += newLiveItem.SizeOfItemInBytes;
			}
			totalLiveItemsInBytes += newLiveItem.SizeOfItemInBytes;
		}
		ULS.SendTraceTag(963262001u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0}, size {1} bytes was added to the live item cache", key.ToString(), newLiveItem.SizeOfItemInBytes.ToString(CultureInfo.InvariantCulture));
	}

	private bool TryToResurrectItem(int sizeInBytesOfValue, TValue value, TKey key)
	{
		bool flag = false;
		using (new SPMonitoredScope("Resurrect item from the object cache"))
		{
			using (itemsSynchronizer.AcquireWriterLock())
			{
				SPObjectCachedItem<TValue> sPObjectCachedItem = liveItems[key];
				if (sPObjectCachedItem == null)
				{
					ULS.SendTraceTag(963261810u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "Item with key {0} was NOT found in the live item cache.", key.ToString());
					totalCacheMissCount++;
				}
				else
				{
					sPObjectCachedItem.Resurrect(value);
					if (expiredItems.Remove(key))
					{
						totalExpiredItemsCount--;
						totalExpiredItemsInBytes -= sizeInBytesOfValue;
					}
					totalLiveItemsCount++;
					totalLiveItemsInBytes += sizeInBytesOfValue;
					totalCacheHitCount++;
					totalCacheResurrectedCount++;
					flag = true;
				}
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(963261812u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0}, size {1} bytes was successfully promoted from expired to live item.", key.ToString(), sizeInBytesOfValue.ToString(CultureInfo.InvariantCulture));
		}
		return flag;
	}

	private void IncrementCacheHitOrMiss(bool wasCacheHit)
	{
		using (itemsSynchronizer.AcquireWriterLock())
		{
			if (wasCacheHit)
			{
				totalCacheHitCount++;
			}
			else
			{
				totalCacheMissCount++;
			}
		}
	}

	private void TrimThreadRoutine()
	{
		SPSafeThread.Execute(delegate
		{
			TrimThreadRoutineImpl();
		});
	}

	private void TrimThreadRoutineImpl()
	{
		ULS.SendTraceTag(963262002u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "The SPObjectCache trim thread has started");
		while (true)
		{
			long totalSize = 0L;
			long totalCount = 0L;
			long smallestSize = 0L;
			long biggestSize = 0L;
			bool flag = false;
			int interval = 0;
			if (trimEvent == null)
			{
				ULS.SendTraceTag(963262003u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The SPObjectCache trim thread event is null. Thread is being aborted now.");
				Thread.CurrentThread.Abort();
			}
			try
			{
				ULS.SendTraceTag(963262004u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "The SPObjectCache trim thread will wait for the trim thread event to signal.");
				if (trimEvent.WaitOne(checkTrimIntervalInMilliseconds, exitContext: false))
				{
					ULS.SendTraceTag(963262005u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "The trim thread event was signaled.");
				}
				else
				{
					ULS.SendTraceTag(963262006u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "The trim thread event timed out.");
				}
				using (new SPTaskUsageMonitoredScope(null, "SPObjectCache Trim Operation Scope"))
				{
					GetLiveItemsStatistics(out totalSize, out totalCount, out smallestSize, out biggestSize, out interval);
					ULS.SendTraceTag(963262007u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Live object cache size in the SPObjectCache is currently {0}. High water mark size is {1}.", totalSize.ToString(CultureInfo.InvariantCulture), biggestSize.ToString(CultureInfo.InvariantCulture));
					if (totalSize >= biggestSize)
					{
						long num = 0L;
						long amountTrimmedInBytes = 0L;
						long num2 = totalSize - smallestSize;
						long num3 = num2;
						ULS.SendTraceTag(963262008u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Total amount to trim from the SPObjectCache has been calculated to be {0} bytes.", num2.ToString(CultureInfo.InvariantCulture));
						for (int i = 0; i < 5; i++)
						{
							ExpireLiveItems(num3, out amountTrimmedInBytes, interval);
							num += amountTrimmedInBytes;
							ULS.SendTraceTag(963262009u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Amount trimmed from the SPObjectCache for iteration {0} is {1} bytes. Total amount trimmed thus far is {2} bytes using expire interval of {3} ms.", i.ToString(CultureInfo.InvariantCulture), amountTrimmedInBytes.ToString(CultureInfo.InvariantCulture), num.ToString(CultureInfo.InvariantCulture), interval.ToString(CultureInfo.InvariantCulture));
							num3 = ((num < num2) ? (num2 - num) : 0);
							if (0 == num3)
							{
								break;
							}
							if (2 > interval)
							{
								ULS.SendTraceTag(963262049u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The expire interval for the SPObjectCache has reached an undefined interval of {0} ms. Trimming will continue with an interval of 0 ms.", interval.ToString(CultureInfo.InvariantCulture));
								break;
							}
							interval /= 2;
							ULS.SendTraceTag(963262050u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "The amount of bytes to trim has not been reached yet. Increasing expire interval to {0} ms.", interval.ToString(CultureInfo.InvariantCulture));
						}
						if (0 != num3)
						{
							ULS.SendTraceTag(963262051u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Total amount to trim from the SPObjectCache is {0} bytes. There is still {1} bytes to trim. One more iteration will be made with an interval of 0 ms.", num2.ToString(CultureInfo.InvariantCulture), num3.ToString(CultureInfo.InvariantCulture));
							ExpireLiveItems(num3, out amountTrimmedInBytes, 0);
							num += amountTrimmedInBytes;
							ULS.SendTraceTag(963262052u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Amount trimmed from the SPObjectCache for the final iteration was {0} bytes. Total amount trimmed is {1} bytes", amountTrimmedInBytes.ToString(CultureInfo.InvariantCulture), num.ToString(CultureInfo.InvariantCulture));
						}
					}
					RemoveGarbageCollectedItems();
				}
			}
			catch (ThreadAbortException ex)
			{
				ULS.SendTraceTag(1681023343u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "The trim thread for the object cache has failed unexpectedly. The trim thread will continue again at the next interval. The following exception was thrown: {0}", ex.ToString());
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1650684472u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The trim thread for the object cache has failed unexpectedly. The trim thread will continue again at the next interval. The following exception was thrown: {0}", ex2.ToString());
			}
		}
	}

	private void ExpireLiveItems(long amountToTrimInBytes, out long amountTrimmedInBytes, int intervalInMilliseconds)
	{
		amountTrimmedInBytes = 0L;
		using (new SPMonitoredScope("Expire items from the object cache"))
		{
			using (itemsSynchronizer.AcquireWriterLock())
			{
				foreach (KeyValuePair<TKey, SPObjectCachedItem<TValue>> liveItem in liveItems)
				{
					if (liveItem.Value.AllowItemToExpire && !liveItem.Value.IsExpired)
					{
						long frequency = 0L;
						long ticks = 0L;
						long num = 0L;
						liveItem.Value.GetQueriedStatistics(out frequency, out ticks);
						num = (DateTimeOffset.UtcNow.UtcTicks - ticks) / 10000;
						if (num >= intervalInMilliseconds)
						{
							int sizeOfItemInBytes = liveItem.Value.SizeOfItemInBytes;
							ULS.SendTraceTag(963262053u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Live object with key {0} of size {1} from the SPObjectCache will be expired.", liveItem.Key.ToString(), sizeOfItemInBytes.ToString(CultureInfo.InvariantCulture));
							SPObjectCachedItemWeakReference<TValue> value = new SPObjectCachedItemWeakReference<TValue>(liveItem.Value.Expire(), sizeOfItemInBytes);
							expiredItems.Add(liveItem.Key, value);
							totalExpiredItemsCount++;
							totalExpiredItemsInBytes += sizeOfItemInBytes;
							totalLiveItemsCount--;
							totalLiveItemsInBytes -= sizeOfItemInBytes;
							amountTrimmedInBytes += sizeOfItemInBytes;
						}
					}
					if (amountTrimmedInBytes >= amountToTrimInBytes)
					{
						break;
					}
				}
			}
		}
	}

	private void RemoveGarbageCollectedItems()
	{
		LinkedList<TKey> linkedList = new LinkedList<TKey>();
		long num = 0L;
		long num2 = 0L;
		using (new SPMonitoredScope("Garbage collect items from the object cache"))
		{
			using (itemsSynchronizer.AcquireWriterLock())
			{
				if (expiredItems.Count == 0)
				{
					return;
				}
				foreach (KeyValuePair<TKey, SPObjectCachedItemWeakReference<TValue>> expiredItem in expiredItems)
				{
					if (!expiredItem.Value.IsAlive)
					{
						linkedList.AddFirst(expiredItem.Key);
						num += expiredItem.Value.SizeOfItemInBytes;
						num2++;
						ULS.SendTraceTag(963262054u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Expired object with key {0} of size {1} bytes from the SPObjectCache has been GCed.", expiredItem.Key.ToString(), expiredItem.Value.SizeOfItemInBytes.ToString(CultureInfo.InvariantCulture));
					}
				}
				if (linkedList.Count == 0)
				{
					return;
				}
				foreach (TKey item in linkedList)
				{
					expiredItems.Remove(item);
					liveItems.Remove(item);
				}
				totalExpiredItemsCount -= num2;
				totalExpiredItemsInBytes -= num;
				totalGCItemsCount += num2;
				totalGCItemsInBytes += num;
			}
		}
	}

	private void StartTrimThread()
	{
		if (trimEvent != null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963262057u, ULSCat.msoulscat_WSS_ObjectCache, "trimEvent", null, "The SPObjectCache trim event is in an inconsistent state.", typeof(ArgumentException));
		}
		trimEvent = new AutoResetEvent(initialState: false);
		ThreadStart start = TrimThreadRoutine;
		Thread thread = new Thread(start);
		thread.Name = "SPObjectCacheTrimThread";
		thread.IsBackground = true;
		ULS.SendTraceTag(963262058u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Starting the {0} thread to monitor the object cache size.", thread.Name);
		thread.Start();
	}

	private void GetLiveItemsStatistics(out long totalSize, out long totalCount, out long smallestSize, out long biggestSize, out int interval)
	{
		totalSize = totalLiveItemsInBytes;
		totalCount = totalLiveItemsCount;
		smallestSize = lowWaterMarkLiveItemsInBytes;
		biggestSize = highWaterMarkLiveItemsInBytes;
		interval = checkTrimIntervalInMilliseconds;
	}
}
