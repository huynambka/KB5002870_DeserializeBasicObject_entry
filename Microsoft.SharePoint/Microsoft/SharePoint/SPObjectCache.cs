using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200154A RID: 5450
	internal class SPObjectCache<TKey, TValue> where TValue : class
	{
		// Token: 0x0600DF45 RID: 57157 RVA: 0x00581188 File Offset: 0x0057F388
		public SPObjectCache(string cacheName, long highWaterMarkInBytes, long lowWaterMarkInBytes, int intervalInMilliseconds)
		{
			if (string.IsNullOrEmpty(cacheName))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963261794U, ULSCat.msoulscat_WSS_ObjectCache, "cacheName", typeof(ArgumentNullException));
			}
			if (0L >= highWaterMarkInBytes)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963261795U, ULSCat.msoulscat_WSS_ObjectCache, "highWaterMarkInBytes", typeof(ArgumentOutOfRangeException));
			}
			if (0L >= lowWaterMarkInBytes)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963261796U, ULSCat.msoulscat_WSS_ObjectCache, "lowWaterMarkInBytes", typeof(ArgumentOutOfRangeException));
			}
			if (lowWaterMarkInBytes >= highWaterMarkInBytes)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963261797U, ULSCat.msoulscat_WSS_ObjectCache, "lowWaterMarkInBytes highWaterMarkInBytes", null, "The highWaterMarkInBytes must be greater than the lowWaterMarkInBytes", typeof(ArgumentOutOfRangeException));
			}
			if (0 >= intervalInMilliseconds)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963261798U, ULSCat.msoulscat_WSS_ObjectCache, "intervalInMilliseconds", null, "The interval must be > 0", typeof(ArgumentOutOfRangeException));
			}
			this.name = cacheName;
			StringBuilder stringBuilder = new StringBuilder(this.name.Length + "_Items".Length);
			this.liveItems = new Dictionary<TKey, SPObjectCachedItem<TValue>>();
			stringBuilder.Append(this.name);
			stringBuilder.Append("_Items");
			this.itemsSynchronizer = new SPReaderWriterLock(stringBuilder.ToString());
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx))
			{
				this.itemsSynchronizer.UlsCategory = ULSCat.msoulscat_WSS_ObjectCache;
			}
			else
			{
				this.itemsSynchronizer.SendUlsLog = false;
			}
			stringBuilder.Length = 0;
			this.expiredItems = new Dictionary<TKey, SPObjectCachedItemWeakReference<TValue>>();
			this.checkTrimIntervalInMilliseconds = intervalInMilliseconds;
			this.highWaterMarkLiveItemsInBytes = highWaterMarkInBytes;
			this.lowWaterMarkLiveItemsInBytes = lowWaterMarkInBytes;
			this.ClearCounters();
			this.StartTrimThread();
		}

		// Token: 0x0600DF46 RID: 57158 RVA: 0x00581314 File Offset: 0x0057F514
		public void Add(TKey key, TValue value, bool overwriteIfExists, bool doesExpire, int sizeInBytes)
		{
			if (value == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963261799U, ULSCat.msoulscat_WSS_ObjectCache, "value", null, "The value parameter cannot be null", typeof(ArgumentNullException));
			}
			if (0 >= sizeInBytes)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963261800U, ULSCat.msoulscat_WSS_ObjectCache, "sizeInBytes", null, "The sizeInBytes parameter must be > 0", typeof(ArgumentNullException));
			}
			SPObjectCachedItem<TValue> spobjectCachedItem = new SPObjectCachedItem<TValue>(value, "SPObjectCachedItem", doesExpire, sizeInBytes);
			this.AddLiveItem(key, spobjectCachedItem, overwriteIfExists);
		}

		// Token: 0x0600DF47 RID: 57159 RVA: 0x00581390 File Offset: 0x0057F590
		public bool TryGetValue(TKey key, out TValue value)
		{
			SPObjectCachedItem<TValue> spobjectCachedItem = null;
			TValue tvalue = default(TValue);
			bool flag = this.TryGetItemWithValue(key, out spobjectCachedItem, out tvalue);
			value = tvalue;
			return flag;
		}

		// Token: 0x0600DF48 RID: 57160 RVA: 0x005813BC File Offset: 0x0057F5BC
		public void Clear()
		{
			using (this.itemsSynchronizer.AcquireWriterLock())
			{
				this.liveItems.Clear();
				this.expiredItems.Clear();
				this.ClearCounters();
			}
		}

		// Token: 0x0600DF49 RID: 57161 RVA: 0x00581410 File Offset: 0x0057F610
		public bool Remove(TKey key)
		{
			SPObjectCachedItem<TValue> spobjectCachedItem = null;
			TValue tvalue = default(TValue);
			bool flag = false;
			flag = this.TryGetItemWithValue(key, out spobjectCachedItem, out tvalue);
			if (flag)
			{
				using (new SPMonitoredScope("Remove item from the object cache"))
				{
					using (this.itemsSynchronizer.AcquireWriterLock())
					{
						bool flag2 = this.liveItems.Remove(key);
						if (flag2)
						{
							this.totalLiveItemsCount -= 1L;
							this.totalLiveItemsInBytes -= (long)spobjectCachedItem.SizeOfItemInBytes;
							if (!spobjectCachedItem.AllowItemToExpire)
							{
								this.totalAlwaysLiveItemsCount -= 1L;
								this.totalAlwaysLiveItemsInBytes -= (long)spobjectCachedItem.SizeOfItemInBytes;
							}
						}
					}
				}
				ULS.SendTraceTag(1650684471U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0}, size {1} bytes was successfully removed from the object cache.", new object[]
				{
					key.ToString(),
					spobjectCachedItem.SizeOfItemInBytes.ToString(CultureInfo.InvariantCulture)
				});
			}
			return flag;
		}

		// Token: 0x0600DF4A RID: 57162 RVA: 0x00581538 File Offset: 0x0057F738
		public void GetCounters(out long countTotalLiveItems, out long bytesTotalLiveItems, out long countTotalAlwaysLiveItems, out long bytesTotalAlwaysLiveItems, out long countTotalExpiredItems, out long bytesTotalExpiredItems, out long countTotalCacheHit, out long countTotalCacheMiss, out long countTotalGCItems, out long bytesTotalGCItems, out long countTotalResurrected)
		{
			countTotalLiveItems = this.totalLiveItemsCount;
			bytesTotalLiveItems = this.totalLiveItemsInBytes;
			countTotalAlwaysLiveItems = this.totalAlwaysLiveItemsCount;
			bytesTotalAlwaysLiveItems = this.totalAlwaysLiveItemsInBytes;
			countTotalExpiredItems = this.totalExpiredItemsCount;
			bytesTotalExpiredItems = this.totalExpiredItemsInBytes;
			countTotalCacheHit = this.totalCacheHitCount;
			countTotalCacheMiss = this.totalCacheMissCount;
			countTotalGCItems = this.totalGCItemsCount;
			bytesTotalGCItems = this.totalGCItemsInBytes;
			countTotalResurrected = this.totalCacheResurrectedCount;
		}

		// Token: 0x0600DF4B RID: 57163 RVA: 0x005815A8 File Offset: 0x0057F7A8
		private void ClearCounters()
		{
			this.totalLiveItemsCount = 0L;
			this.totalLiveItemsInBytes = 0L;
			this.totalAlwaysLiveItemsCount = 0L;
			this.totalAlwaysLiveItemsInBytes = 0L;
			this.totalExpiredItemsCount = 0L;
			this.totalExpiredItemsInBytes = 0L;
			this.totalCacheResurrectedCount = 0L;
			this.totalCacheHitCount = 0L;
			this.totalCacheMissCount = 0L;
			this.totalGCItemsCount = 0L;
			this.totalGCItemsInBytes = 0L;
		}

		// Token: 0x0600DF4C RID: 57164 RVA: 0x00581610 File Offset: 0x0057F810
		private bool TryGetItemWithValue(TKey key, out SPObjectCachedItem<TValue> item, out TValue value)
		{
			SPObjectCachedItem<TValue> spobjectCachedItem = null;
			TValue tvalue = default(TValue);
			bool flag = this.TryGetLiveItem(key, out spobjectCachedItem);
			if (flag)
			{
				if (spobjectCachedItem.IsExpired)
				{
					flag = this.TryResurrectLiveItemValue(key, out tvalue);
				}
				else
				{
					tvalue = spobjectCachedItem.Item;
				}
			}
			item = spobjectCachedItem;
			value = tvalue;
			return flag;
		}

		// Token: 0x0600DF4D RID: 57165 RVA: 0x0058165C File Offset: 0x0057F85C
		private bool TryGetLiveItem(TKey key, out SPObjectCachedItem<TValue> item)
		{
			SPObjectCachedItem<TValue> spobjectCachedItem = null;
			bool flag = false;
			using (this.itemsSynchronizer.AcquireReaderLock())
			{
				flag = this.liveItems.TryGetValue(key, out spobjectCachedItem);
			}
			if (flag)
			{
				ULS.SendTraceTag(963261805U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0} was found in the live item cache", new object[] { key.ToString() });
				if (spobjectCachedItem.UpdateQueriedStatistics())
				{
					this.IncrementCacheHitOrMiss(true);
				}
			}
			else
			{
				ULS.SendTraceTag(963261806U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0} was not found in the live item cache", new object[] { key.ToString() });
				this.IncrementCacheHitOrMiss(false);
			}
			item = spobjectCachedItem;
			return flag;
		}

		// Token: 0x0600DF4E RID: 57166 RVA: 0x00581728 File Offset: 0x0057F928
		private bool TryResurrectLiveItemValue(TKey key, out TValue value)
		{
			TValue tvalue = default(TValue);
			bool flag = false;
			SPObjectCachedItemWeakReference<TValue> spobjectCachedItemWeakReference = null;
			bool flag2 = false;
			using (this.itemsSynchronizer.AcquireReaderLock())
			{
				flag = this.expiredItems.TryGetValue(key, out spobjectCachedItemWeakReference);
			}
			if (flag)
			{
				ULS.SendTraceTag(963261808U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0} was found in the expired item cache.", new object[] { key.ToString() });
				if (spobjectCachedItemWeakReference.IsAlive)
				{
					tvalue = (TValue)((object)spobjectCachedItemWeakReference.Target);
					if (default(TValue) != tvalue)
					{
						flag2 = this.TryToResurrectItem(spobjectCachedItemWeakReference.SizeOfItemInBytes, tvalue, key);
					}
					else
					{
						this.IncrementCacheHitOrMiss(false);
					}
				}
				else
				{
					this.IncrementCacheHitOrMiss(false);
				}
			}
			else
			{
				ULS.SendTraceTag(963261809U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0} was NOT found in the expired item cache.", new object[] { key.ToString() });
				this.IncrementCacheHitOrMiss(false);
			}
			if (!flag2)
			{
				value = default(TValue);
			}
			else
			{
				value = tvalue;
			}
			return flag2;
		}

		// Token: 0x0600DF4F RID: 57167 RVA: 0x00581854 File Offset: 0x0057FA54
		private void AddLiveItem(TKey key, SPObjectCachedItem<TValue> newLiveItem, bool overwriteIfExists)
		{
			bool flag = false;
			SPObjectCachedItem<TValue> spobjectCachedItem = null;
			using (this.itemsSynchronizer.AcquireReaderLock())
			{
				flag = this.liveItems.TryGetValue(key, out spobjectCachedItem);
			}
			if (flag && spobjectCachedItem.IsExpired)
			{
				bool flag2 = false;
				SPObjectCachedItemWeakReference<TValue> spobjectCachedItemWeakReference = null;
				using (this.itemsSynchronizer.AcquireReaderLock())
				{
					flag2 = this.expiredItems.TryGetValue(key, out spobjectCachedItemWeakReference);
				}
				if (!flag2)
				{
					ULS.SendTraceTag(963261813U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "An expired item in the live item cache was found with key {0} in the SPObjectCache but it was not found in the expired item cache", new object[] { key.ToString() });
				}
				else if (overwriteIfExists)
				{
					ULS.SendTraceTag(963261814U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0} was found in the expired item cache will be overwritten", new object[] { key.ToString() });
					newLiveItem.AssignQueriedStatistics(spobjectCachedItem);
				}
				else if (spobjectCachedItemWeakReference.IsAlive)
				{
					ULS.SendTraceTag(963261815U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "Unable to add item with key {0} because an expired item exists that has not been garbage collected and thus the item can be retrieved.", new object[] { key.ToString() });
					throw new ArgumentException();
				}
			}
			else if (flag && !spobjectCachedItem.IsExpired)
			{
				if (!overwriteIfExists)
				{
					ULS.SendTraceTag(963262000U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "Unable to add item with key {0} because the item exists in the live item cache and is not expired.", new object[] { key.ToString() });
					throw new ArgumentException();
				}
				ULS.SendTraceTag(963261818U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0} was found in the live item cache and is not expired. The item will be overwritten", new object[] { key.ToString() });
				newLiveItem.AssignQueriedStatistics(spobjectCachedItem);
			}
			this.AddOrUpdateItem(key, newLiveItem);
		}

		// Token: 0x0600DF50 RID: 57168 RVA: 0x00581A34 File Offset: 0x0057FC34
		private void AddOrUpdateItem(TKey key, SPObjectCachedItem<TValue> newLiveItem)
		{
			newLiveItem.UpdateQueriedStatistics();
			ULS.SendTraceTag(1702245168U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Adding or updating an item to the object cache");
			using (this.itemsSynchronizer.AcquireWriterLock())
			{
				SPObjectCachedItem<TValue> spobjectCachedItem = null;
				bool flag = this.liveItems.TryGetValue(key, out spobjectCachedItem);
				if (flag)
				{
					this.liveItems[key] = newLiveItem;
					if (spobjectCachedItem.IsExpired)
					{
						this.totalLiveItemsCount += 1L;
						if (this.expiredItems.Remove(key))
						{
							this.totalExpiredItemsCount -= 1L;
							this.totalExpiredItemsInBytes -= (long)spobjectCachedItem.SizeOfItemInBytes;
						}
					}
					else if (!spobjectCachedItem.IsExpired)
					{
						this.totalLiveItemsInBytes -= (long)spobjectCachedItem.SizeOfItemInBytes;
					}
					if (!spobjectCachedItem.AllowItemToExpire)
					{
						this.totalAlwaysLiveItemsInBytes -= (long)spobjectCachedItem.SizeOfItemInBytes;
						this.totalAlwaysLiveItemsCount -= 1L;
					}
				}
				else
				{
					this.liveItems.Add(key, newLiveItem);
					this.totalLiveItemsCount += 1L;
				}
				if (!newLiveItem.AllowItemToExpire)
				{
					this.totalAlwaysLiveItemsCount += 1L;
					this.totalAlwaysLiveItemsInBytes += (long)newLiveItem.SizeOfItemInBytes;
				}
				this.totalLiveItemsInBytes += (long)newLiveItem.SizeOfItemInBytes;
			}
			ULS.SendTraceTag(963262001U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0}, size {1} bytes was added to the live item cache", new object[]
			{
				key.ToString(),
				newLiveItem.SizeOfItemInBytes.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x0600DF51 RID: 57169 RVA: 0x00581BF4 File Offset: 0x0057FDF4
		private bool TryToResurrectItem(int sizeInBytesOfValue, TValue value, TKey key)
		{
			bool flag = false;
			using (new SPMonitoredScope("Resurrect item from the object cache"))
			{
				using (this.itemsSynchronizer.AcquireWriterLock())
				{
					SPObjectCachedItem<TValue> spobjectCachedItem = this.liveItems[key];
					if (spobjectCachedItem == null)
					{
						ULS.SendTraceTag(963261810U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "Item with key {0} was NOT found in the live item cache.", new object[] { key.ToString() });
						this.totalCacheMissCount += 1L;
					}
					else
					{
						spobjectCachedItem.Resurrect(value);
						if (this.expiredItems.Remove(key))
						{
							this.totalExpiredItemsCount -= 1L;
							this.totalExpiredItemsInBytes -= (long)sizeInBytesOfValue;
						}
						this.totalLiveItemsCount += 1L;
						this.totalLiveItemsInBytes += (long)sizeInBytesOfValue;
						this.totalCacheHitCount += 1L;
						this.totalCacheResurrectedCount += 1L;
						flag = true;
					}
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(963261812U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Item with key {0}, size {1} bytes was successfully promoted from expired to live item.", new object[]
				{
					key.ToString(),
					sizeInBytesOfValue.ToString(CultureInfo.InvariantCulture)
				});
			}
			return flag;
		}

		// Token: 0x0600DF52 RID: 57170 RVA: 0x00581D5C File Offset: 0x0057FF5C
		private void IncrementCacheHitOrMiss(bool wasCacheHit)
		{
			using (this.itemsSynchronizer.AcquireWriterLock())
			{
				if (wasCacheHit)
				{
					this.totalCacheHitCount += 1L;
				}
				else
				{
					this.totalCacheMissCount += 1L;
				}
			}
		}

		// Token: 0x0600DF53 RID: 57171 RVA: 0x00581DBC File Offset: 0x0057FFBC
		private void TrimThreadRoutine()
		{
			SPSafeThread.Execute(delegate
			{
				this.TrimThreadRoutineImpl();
			});
		}

		// Token: 0x0600DF54 RID: 57172 RVA: 0x00581DD0 File Offset: 0x0057FFD0
		private void TrimThreadRoutineImpl()
		{
			ULS.SendTraceTag(963262002U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "The SPObjectCache trim thread has started");
			for (;;)
			{
				long num = 0L;
				long num2 = 0L;
				long num3 = 0L;
				long num4 = 0L;
				int num5 = 0;
				if (this.trimEvent == null)
				{
					ULS.SendTraceTag(963262003U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The SPObjectCache trim thread event is null. Thread is being aborted now.");
					Thread.CurrentThread.Abort();
				}
				try
				{
					ULS.SendTraceTag(963262004U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "The SPObjectCache trim thread will wait for the trim thread event to signal.");
					bool flag = this.trimEvent.WaitOne(this.checkTrimIntervalInMilliseconds, false);
					if (flag)
					{
						ULS.SendTraceTag(963262005U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "The trim thread event was signaled.");
					}
					else
					{
						ULS.SendTraceTag(963262006U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "The trim thread event timed out.");
					}
					using (new SPTaskUsageMonitoredScope(null, "SPObjectCache Trim Operation Scope"))
					{
						this.GetLiveItemsStatistics(out num, out num2, out num3, out num4, out num5);
						ULS.SendTraceTag(963262007U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Live object cache size in the SPObjectCache is currently {0}. High water mark size is {1}.", new object[]
						{
							num.ToString(CultureInfo.InvariantCulture),
							num4.ToString(CultureInfo.InvariantCulture)
						});
						if (num >= num4)
						{
							long num6 = 0L;
							long num7 = 0L;
							long num8 = num - num3;
							long num9 = num8;
							ULS.SendTraceTag(963262008U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Total amount to trim from the SPObjectCache has been calculated to be {0} bytes.", new object[] { num8.ToString(CultureInfo.InvariantCulture) });
							for (int i = 0; i < 5; i++)
							{
								this.ExpireLiveItems(num9, out num7, num5);
								num6 += num7;
								ULS.SendTraceTag(963262009U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Amount trimmed from the SPObjectCache for iteration {0} is {1} bytes. Total amount trimmed thus far is {2} bytes using expire interval of {3} ms.", new object[]
								{
									i.ToString(CultureInfo.InvariantCulture),
									num7.ToString(CultureInfo.InvariantCulture),
									num6.ToString(CultureInfo.InvariantCulture),
									num5.ToString(CultureInfo.InvariantCulture)
								});
								if (num6 >= num8)
								{
									num9 = 0L;
								}
								else
								{
									num9 = num8 - num6;
								}
								if (0L == num9)
								{
									break;
								}
								if (2 > num5)
								{
									ULS.SendTraceTag(963262049U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The expire interval for the SPObjectCache has reached an undefined interval of {0} ms. Trimming will continue with an interval of 0 ms.", new object[] { num5.ToString(CultureInfo.InvariantCulture) });
									break;
								}
								num5 /= 2;
								ULS.SendTraceTag(963262050U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "The amount of bytes to trim has not been reached yet. Increasing expire interval to {0} ms.", new object[] { num5.ToString(CultureInfo.InvariantCulture) });
							}
							if (0L != num9)
							{
								ULS.SendTraceTag(963262051U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Total amount to trim from the SPObjectCache is {0} bytes. There is still {1} bytes to trim. One more iteration will be made with an interval of 0 ms.", new object[]
								{
									num8.ToString(CultureInfo.InvariantCulture),
									num9.ToString(CultureInfo.InvariantCulture)
								});
								this.ExpireLiveItems(num9, out num7, 0);
								num6 += num7;
								ULS.SendTraceTag(963262052U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Amount trimmed from the SPObjectCache for the final iteration was {0} bytes. Total amount trimmed is {1} bytes", new object[]
								{
									num7.ToString(CultureInfo.InvariantCulture),
									num6.ToString(CultureInfo.InvariantCulture)
								});
							}
						}
						this.RemoveGarbageCollectedItems();
					}
				}
				catch (ThreadAbortException ex)
				{
					ULS.SendTraceTag(1681023343U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "The trim thread for the object cache has failed unexpectedly. The trim thread will continue again at the next interval. The following exception was thrown: {0}", new object[] { ex.ToString() });
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1650684472U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The trim thread for the object cache has failed unexpectedly. The trim thread will continue again at the next interval. The following exception was thrown: {0}", new object[] { ex2.ToString() });
				}
			}
		}

		// Token: 0x0600DF55 RID: 57173 RVA: 0x005821C4 File Offset: 0x005803C4
		private void ExpireLiveItems(long amountToTrimInBytes, out long amountTrimmedInBytes, int intervalInMilliseconds)
		{
			amountTrimmedInBytes = 0L;
			using (new SPMonitoredScope("Expire items from the object cache"))
			{
				using (this.itemsSynchronizer.AcquireWriterLock())
				{
					foreach (KeyValuePair<TKey, SPObjectCachedItem<TValue>> keyValuePair in this.liveItems)
					{
						if (keyValuePair.Value.AllowItemToExpire && !keyValuePair.Value.IsExpired)
						{
							long num = 0L;
							long num2 = 0L;
							keyValuePair.Value.GetQueriedStatistics(out num, out num2);
							long num3 = (DateTimeOffset.UtcNow.UtcTicks - num2) / 10000L;
							if (num3 >= (long)intervalInMilliseconds)
							{
								int sizeOfItemInBytes = keyValuePair.Value.SizeOfItemInBytes;
								uint num4 = 963262053U;
								ULSCatBase msoulscat_WSS_ObjectCache = ULSCat.msoulscat_WSS_ObjectCache;
								ULSTraceLevel ulstraceLevel = ULSTraceLevel.VerboseEx;
								string text = "Live object with key {0} of size {1} from the SPObjectCache will be expired.";
								object[] array = new object[2];
								object[] array2 = array;
								int num5 = 0;
								TKey key = keyValuePair.Key;
								array2[num5] = key.ToString();
								array[1] = sizeOfItemInBytes.ToString(CultureInfo.InvariantCulture);
								ULS.SendTraceTag(num4, msoulscat_WSS_ObjectCache, ulstraceLevel, text, array);
								SPObjectCachedItemWeakReference<TValue> spobjectCachedItemWeakReference = new SPObjectCachedItemWeakReference<TValue>(keyValuePair.Value.Expire(), sizeOfItemInBytes);
								this.expiredItems.Add(keyValuePair.Key, spobjectCachedItemWeakReference);
								this.totalExpiredItemsCount += 1L;
								this.totalExpiredItemsInBytes += (long)sizeOfItemInBytes;
								this.totalLiveItemsCount -= 1L;
								this.totalLiveItemsInBytes -= (long)sizeOfItemInBytes;
								amountTrimmedInBytes += (long)sizeOfItemInBytes;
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

		// Token: 0x0600DF56 RID: 57174 RVA: 0x005823B8 File Offset: 0x005805B8
		private void RemoveGarbageCollectedItems()
		{
			LinkedList<TKey> linkedList = new LinkedList<TKey>();
			long num = 0L;
			long num2 = 0L;
			using (new SPMonitoredScope("Garbage collect items from the object cache"))
			{
				using (this.itemsSynchronizer.AcquireWriterLock())
				{
					if (this.expiredItems.Count != 0)
					{
						foreach (KeyValuePair<TKey, SPObjectCachedItemWeakReference<TValue>> keyValuePair in this.expiredItems)
						{
							if (!keyValuePair.Value.IsAlive)
							{
								linkedList.AddFirst(keyValuePair.Key);
								num += (long)keyValuePair.Value.SizeOfItemInBytes;
								num2 += 1L;
								uint num3 = 963262054U;
								ULSCatBase msoulscat_WSS_ObjectCache = ULSCat.msoulscat_WSS_ObjectCache;
								ULSTraceLevel ulstraceLevel = ULSTraceLevel.VerboseEx;
								string text = "Expired object with key {0} of size {1} bytes from the SPObjectCache has been GCed.";
								object[] array = new object[2];
								object[] array2 = array;
								int num4 = 0;
								TKey key = keyValuePair.Key;
								array2[num4] = key.ToString();
								array[1] = keyValuePair.Value.SizeOfItemInBytes.ToString(CultureInfo.InvariantCulture);
								ULS.SendTraceTag(num3, msoulscat_WSS_ObjectCache, ulstraceLevel, text, array);
							}
						}
						if (linkedList.Count != 0)
						{
							foreach (TKey tkey in linkedList)
							{
								this.expiredItems.Remove(tkey);
								this.liveItems.Remove(tkey);
							}
							this.totalExpiredItemsCount -= num2;
							this.totalExpiredItemsInBytes -= num;
							this.totalGCItemsCount += num2;
							this.totalGCItemsInBytes += num;
						}
					}
				}
			}
		}

		// Token: 0x0600DF57 RID: 57175 RVA: 0x005825C8 File Offset: 0x005807C8
		private void StartTrimThread()
		{
			if (this.trimEvent != null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963262057U, ULSCat.msoulscat_WSS_ObjectCache, "trimEvent", null, "The SPObjectCache trim event is in an inconsistent state.", typeof(ArgumentException));
			}
			this.trimEvent = new AutoResetEvent(false);
			ThreadStart threadStart = new ThreadStart(this.TrimThreadRoutine);
			Thread thread = new Thread(threadStart);
			thread.Name = "SPObjectCacheTrimThread";
			thread.IsBackground = true;
			ULS.SendTraceTag(963262058U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx, "Starting the {0} thread to monitor the object cache size.", new object[] { thread.Name });
			thread.Start();
		}

		// Token: 0x0600DF58 RID: 57176 RVA: 0x00582663 File Offset: 0x00580863
		private void GetLiveItemsStatistics(out long totalSize, out long totalCount, out long smallestSize, out long biggestSize, out int interval)
		{
			totalSize = this.totalLiveItemsInBytes;
			totalCount = this.totalLiveItemsCount;
			smallestSize = this.lowWaterMarkLiveItemsInBytes;
			biggestSize = this.highWaterMarkLiveItemsInBytes;
			interval = this.checkTrimIntervalInMilliseconds;
		}

		// Token: 0x04008C4F RID: 35919
		private const int maxTryExpireItemsLoopCount = 5;

		// Token: 0x04008C50 RID: 35920
		private const string itemsSynchronizerName = "_Items";

		// Token: 0x04008C51 RID: 35921
		private SPReaderWriterLock itemsSynchronizer;

		// Token: 0x04008C52 RID: 35922
		private string name;

		// Token: 0x04008C53 RID: 35923
		private Dictionary<TKey, SPObjectCachedItem<TValue>> liveItems;

		// Token: 0x04008C54 RID: 35924
		private long totalCacheHitCount;

		// Token: 0x04008C55 RID: 35925
		private long totalCacheMissCount;

		// Token: 0x04008C56 RID: 35926
		private long totalCacheResurrectedCount;

		// Token: 0x04008C57 RID: 35927
		private long totalLiveItemsInBytes;

		// Token: 0x04008C58 RID: 35928
		private long totalLiveItemsCount;

		// Token: 0x04008C59 RID: 35929
		private long totalAlwaysLiveItemsInBytes;

		// Token: 0x04008C5A RID: 35930
		private long totalAlwaysLiveItemsCount;

		// Token: 0x04008C5B RID: 35931
		private Dictionary<TKey, SPObjectCachedItemWeakReference<TValue>> expiredItems;

		// Token: 0x04008C5C RID: 35932
		private long totalExpiredItemsInBytes;

		// Token: 0x04008C5D RID: 35933
		private long totalExpiredItemsCount;

		// Token: 0x04008C5E RID: 35934
		private long totalGCItemsInBytes;

		// Token: 0x04008C5F RID: 35935
		private long totalGCItemsCount;

		// Token: 0x04008C60 RID: 35936
		private int checkTrimIntervalInMilliseconds;

		// Token: 0x04008C61 RID: 35937
		private AutoResetEvent trimEvent;

		// Token: 0x04008C62 RID: 35938
		private long highWaterMarkLiveItemsInBytes;

		// Token: 0x04008C63 RID: 35939
		private long lowWaterMarkLiveItemsInBytes;
	}
}
