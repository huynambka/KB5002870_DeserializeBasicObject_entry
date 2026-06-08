using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class UnusedItemManager
{
	internal enum EvictionMode
	{
		EvictAll,
		EvictSome,
		AskResourceManagerHowMuchToEvict,
		EvictStale,
		TrimOrEvictAll
	}

	[Serializable]
	internal sealed class StalenessException : Exception
	{
		internal StalenessException()
		{
		}
	}

	private sealed class EvictableItemListHead : EvictableItem
	{
		internal EvictableItemListHead()
			: base(null, string.Empty)
		{
		}

		internal override long GetAggregatedMemorySize()
		{
			throw new NotImplementedException();
		}

		internal override long GetAggregatedTotalReferences()
		{
			throw new NotImplementedException();
		}

		internal override DateTime GetAggregatedLastReference()
		{
			throw new NotImplementedException();
		}

		internal override TimeSpan GetAggregatedElapsedCreationTime()
		{
			throw new NotImplementedException();
		}

		protected override long CalculateInternalMemorySize()
		{
			throw new NotImplementedException();
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}
	}

	private sealed class EvictableItemReverseComparer : IComparer<EvictableItem>
	{
		public int Compare(EvictableItem x, EvictableItem y)
		{
			double num = x.LastScore - y.LastScore;
			if (num < 0.0)
			{
				return 1;
			}
			if (num > 0.0)
			{
				return -1;
			}
			return 0;
		}
	}

	private const double StalenessScore = double.MaxValue;

	private static readonly EvictableItemReverseComparer s_evictableItemReverseComparer = new EvictableItemReverseComparer();

	private EvictableItemListHead m_head;

	private LockInfo m_evictableItemsLock = new LockInfo();

	private LockInfo m_evictionLock = new LockInfo();

	private string m_nameForTrace;

	private int m_itemsCount;

	private int m_trimmedItemsCount;

	private ResourceManager m_resourceManager;

	private bool m_deferredDispose;

	private LockInfo m_throttledQuotaGroupIDsLock = new LockInfo();

	private Dictionary<string, object> m_throttledQuotaGroupIDs = new Dictionary<string, object>();

	public bool DeferredDispose
	{
		get
		{
			return m_deferredDispose;
		}
		set
		{
			m_deferredDispose = value;
		}
	}

	internal long CurrentUnusedSize => m_itemsCount;

	internal bool IsEmpty => m_head.Next == null;

	internal bool AllItemsAreTrimmed => m_itemsCount == m_trimmedItemsCount;

	internal UnusedItemManager()
	{
	}

	public override string ToString()
	{
		return m_nameForTrace;
	}

	internal void AddThrottledQuotaGroupID(string id)
	{
		using (new ExcelServerLock(m_throttledQuotaGroupIDsLock))
		{
			if (!m_throttledQuotaGroupIDs.ContainsKey(id))
			{
				m_throttledQuotaGroupIDs.Add(id, null);
			}
		}
	}

	internal void SetResourceManager(ResourceManager resourceManager)
	{
		m_resourceManager = resourceManager;
	}

	internal void Init(string nameForTrace)
	{
		m_head = new EvictableItemListHead();
		m_nameForTrace = nameForTrace;
	}

	internal void Close()
	{
		ULS.SendTraceTag(79135u, UlsInformation.CalculationServer, ULSTraceLevel.High, "UnusedItemManager.Close: {0}: Evicting all stale items.", this);
		Evict(EvictionMode.EvictStale);
		ULS.SendTraceTag(79136u, UlsInformation.CalculationServer, ULSTraceLevel.High, "UnusedItemManager.Close: {0}: Evicting all unused items.", this);
		EvictAll();
		if (m_head != null)
		{
			m_head.Dispose();
			m_head = null;
		}
	}

	internal void Evict(EvictionMode evictionMode)
	{
		long bytesReleased = 0L;
		long bytesToRelease = 0L;
		bool evictedNotStaleItems = false;
		using (new ExcelServerLock(m_evictionLock))
		{
			int num = (int)Math.Min(m_resourceManager.MaxUnusedObjectAge.TotalSeconds, 2147483647.0);
			m_trimmedItemsCount = 0;
			ExcelServerLock.TryEnter(m_evictableItemsLock, 540000);
			List<EvictableItem> list;
			try
			{
				if (m_itemsCount == 0)
				{
					return;
				}
				list = new List<EvictableItem>(m_itemsCount);
				ULS.SendTraceTag(79137u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "UnusedItemManager.Evict: Start eviction of {0}, Total Unused Items Size: {1}, mode = {2}", this, CurrentUnusedSize, evictionMode.ToString());
				ULS.SendTraceTag(79138u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.Evict: Calculating evictable items scores");
				if (evictionMode == EvictionMode.EvictSome)
				{
					bytesToRelease = (long)(0.5 * (double)CurrentUnusedSize);
				}
				EvictableItem evictableItem = m_head.Next;
				Dictionary<string, object> dictionary = null;
				if (evictionMode == EvictionMode.EvictStale)
				{
					using (new ExcelServerLock(m_throttledQuotaGroupIDsLock))
					{
						dictionary = m_throttledQuotaGroupIDs;
						m_throttledQuotaGroupIDs = new Dictionary<string, object>();
					}
				}
				while (evictableItem != null)
				{
					EvictableItem next = evictableItem.Next;
					if (evictableItem.Disposed || evictableItem.InBadState)
					{
						UnsafeRemoveItem(evictableItem);
					}
					else if (evictableItem.UnsafeUsageCount == 0)
					{
						bool flag = true;
						if (evictionMode != EvictionMode.EvictAll)
						{
							if (evictableItem.Trimmed)
							{
								m_trimmedItemsCount++;
							}
							else if (evictableItem.Stale)
							{
								ULS.SendTraceTag(79139u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.Evict: Item was found stale. Item={0}", string.Concat(evictableItem.GetType(), ": ", evictableItem));
								evictableItem.LastScore = double.MaxValue;
							}
							else if (evictableItem.UnusedTimeStamp.HasExpired(num))
							{
								ULS.SendTraceTag(79168u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.Evict: Item was found too old. Item={0} UnusedTimestamp:{1} MaxUnusedAgeInSeconds={2}", string.Concat(evictableItem.GetType(), ": ", evictableItem), evictableItem.UnusedTimeStamp, num);
								evictableItem.LastScore = double.MaxValue;
								evictableItem.DontTrim = true;
							}
							else if (evictionMode != EvictionMode.EvictStale)
							{
								double num2 = double.MaxValue;
								try
								{
									double num3 = evictableItem.GetAggregatedMemorySize();
									double num4 = DateTime.Now.Subtract(evictableItem.GetAggregatedLastReference()).Ticks;
									double num5 = evictableItem.GetAggregatedElapsedCreationTime().Ticks;
									double num6 = evictableItem.GetAggregatedTotalReferences();
									if (num3 == 0.0)
									{
										num3 = 1.0;
									}
									if (num5 == 0.0)
									{
										num5 = 1.0;
									}
									if (num4 == 0.0)
									{
										num4 = 1.0;
									}
									if (num6 == 0.0)
									{
										num6 = 1.0;
									}
									num2 = num3 * num4 / (num5 * num6);
									ULS.SendTraceTag(79170u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.Evict: {0}: score: ({1} * {2}) / ({3} * {4}) = {5}  {6}", evictableItem.GetType(), num3, num4, num5, num6, num2, evictableItem);
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(79171u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "UnusedItemManager.Evict: Caught an exception during evictable item stats collection. Treating the item as stale. Please file a bug. item={0} exception={1}", evictableItem, ex);
								}
								evictableItem.LastScore = num2;
							}
							else if (dictionary.ContainsKey(evictableItem.QuotaGroupID))
							{
								evictableItem.LastScore = double.MaxValue;
								evictableItem.ForceStale();
							}
							else
							{
								flag = false;
							}
						}
						if (flag)
						{
							list.Add(evictableItem);
						}
					}
					evictableItem = next;
				}
			}
			finally
			{
				ExcelServerLock.Exit(m_evictableItemsLock);
			}
			ULS.SendTraceTag(79173u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.Evict: Eviction List: (Sorted by score)");
			if (evictionMode != EvictionMode.EvictAll && evictionMode != EvictionMode.EvictStale)
			{
				list.Sort(s_evictableItemReverseComparer);
			}
			TrimOrDispose(evictionMode, list, bytesToRelease, tryTrimming: true, ref evictedNotStaleItems, ref bytesReleased);
			ULS.SendTraceTag(79174u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.Evict: {0} bytes released {1}", bytesReleased, evictedNotStaleItems ? string.Empty : "(All stale)");
			if (evictionMode == EvictionMode.EvictAll)
			{
				ULS.SendTraceTag(79175u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.Evict: all items have been evicted");
			}
			ULS.SendTraceTag(79176u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.Evict: Finished the eviction");
		}
	}

	internal void AddItem(EvictableItem item)
	{
		ExceptionHelper.VerifyArgumentNonNull(item, "item");
		ExcelServerLock.TryEnter(m_evictableItemsLock, 540000);
		try
		{
			item.Next = m_head.Next;
			if (m_head.Next != null)
			{
				m_head.Next.Prev = item;
			}
			item.Prev = m_head;
			m_head.Next = item;
			m_itemsCount++;
		}
		finally
		{
			ExcelServerLock.Exit(m_evictableItemsLock);
		}
		ULS.SendTraceTag(79178u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.AddItem: {0}: Adding to Unused Items {1}", item.GetType(), item);
		if (DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.DumpUimOnAddRemove))
		{
			DumpContents();
		}
	}

	private void DisposeOfItem(EvictableItem item)
	{
		if (!DeferredDispose)
		{
			DeferredItemDispose(item);
		}
		else
		{
			ExcelServerThreadPool.QueueUserWorkItem(DeferredItemDispose);
		}
	}

	private void DeferredItemDispose(object state)
	{
		try
		{
			EvictableItem evictableItem = (EvictableItem)state;
			evictableItem.Dispose();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(79179u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "UnusedItemManager.DeferredItemDispose: When trying to dispose unused item, got error:{0}", ex);
		}
	}

	private void EvictAll()
	{
		ULS.SendTraceTag(79181u, UlsInformation.CalculationServer, ULSTraceLevel.High, "UnusedItemManager.EvictAll: {0}: Evicting all unused items.", this);
		EvictableItem evictableItem = m_head.Next;
		while (evictableItem != null)
		{
			EvictableItem next = evictableItem.Next;
			UnsafeRemoveItem(evictableItem);
			evictableItem.Dispose();
			evictableItem = next;
		}
	}

	private void UnsafeRemoveItem(EvictableItem item)
	{
		ExceptionHelper.VerifyArgumentNonNull(item, "item");
		if (item.Next != null)
		{
			item.Next.Prev = item.Prev;
		}
		item.Prev.Next = item.Next;
		item.Prev = null;
		item.Next = null;
		m_itemsCount--;
		if (DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.DumpUimOnAddRemove))
		{
			DumpContents();
		}
	}

	private void DumpContents()
	{
		EvictableItem next = m_head.Next;
		if (next != null)
		{
			ULS.SendTraceTag(79183u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.DumpContents: -----------------");
			ULS.SendTraceTag(79184u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.DumpContents: {0} trace", this);
			ULS.SendTraceTag(79185u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.DumpContents: Unused Items: (Size, ElapsedCreationTime, TotalNumberOfReferences, LastReference) Caps == aggregates ");
		}
		while (next != null)
		{
			if (!next.Disposed)
			{
				ULS.SendTraceTag(79186u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.DumpContents: [{0}: {1} UsageCount={2} {3} {4}]", next.GetType(), next.Stale ? "(stale)" : "", next.UsageCount, next, next.GetStatsForTrace(ULSTraceLevel.Verbose));
			}
			next = next.Next;
		}
		if (m_head.Next != null)
		{
			ULS.SendTraceTag(79187u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.DumpContents: Total Memory Size: " + CurrentUnusedSize);
			ULS.SendTraceTag(79188u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.DumpContents: -----------------");
		}
	}

	private void TrimOrDispose(EvictionMode evictionMode, List<EvictableItem> itemsToEvict, long bytesToRelease, bool tryTrimming, ref bool evictedNotStaleItems, ref long bytesReleased)
	{
		List<EvictableItem> list = null;
		foreach (EvictableItem item in itemsToEvict)
		{
			try
			{
				if (item.UsageCount > 0)
				{
					ULS.SendTraceTag(79189u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.TrimOrDispose: An item is used again. Skip to the next item. Item={0}", item);
					continue;
				}
				if (item.Disposed)
				{
					ULS.SendTraceTag(79190u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.TrimOrDispose: An item is already dispose. Skip to the next item. Item={0}", item);
					continue;
				}
				if (evictionMode != EvictionMode.EvictAll && !item.DontTrim && tryTrimming && !item.Stale)
				{
					try
					{
						long bytesTrimmed = 0L;
						bool flag = false;
						if (!item.Trimmed)
						{
							ULS.SendTraceTag(79191u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.TrimOrDispose: found an untrimmed item, which we are going to try to trim: {0}", item);
							flag = item.TryTrimming(out bytesTrimmed);
							if (flag)
							{
								m_trimmedItemsCount++;
								ULS.SendTraceTag(79192u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.TrimOrDispose: EvictableItem.TryTrimming returned success for {0}", item);
							}
							else
							{
								ULS.SendTraceTag(79193u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.TrimOrDispose: unable to trim {0}", item);
							}
						}
						if (item.Trimmed || flag)
						{
							ULS.SendTraceTag(79194u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.TrimOrDispose: the following item is trimmed: {0}", item);
							bytesReleased += bytesTrimmed;
							if (list == null)
							{
								list = new List<EvictableItem>();
							}
							list.Add(item);
							continue;
						}
						ULS.SendTraceTag(79195u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.TrimOrDispose: the following item was not trimmed and will now be disposed: {0}", item);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(79196u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "UnusedItemManager:TrimOrDispose - caught an exception while trying to trim an item. Exception: {0}, Item: {1}", ex, item);
					}
				}
				if (!item.Collection.SyncRemoveItem(item))
				{
					continue;
				}
				if (item.Trimmed && evictionMode != EvictionMode.EvictAll)
				{
					m_trimmedItemsCount--;
				}
				long num = 0L;
				bool flag2 = false;
				num = item.GetAggregatedMemorySize();
				if (evictionMode != EvictionMode.EvictAll && evictionMode != EvictionMode.TrimOrEvictAll)
				{
					flag2 = item.Stale || item.LastScore == double.MaxValue;
					if (!flag2 && !evictedNotStaleItems)
					{
						evictedNotStaleItems = true;
					}
				}
				DisposeOfItem(item);
				bytesReleased += num;
				if (evictionMode != EvictionMode.EvictAll && evictionMode != EvictionMode.TrimOrEvictAll)
				{
					ULS.SendTraceTag(79198u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UnusedItemManager.Evict: Disposed {0}: {1} score: {2} released: {3}  {4}", item.GetType(), flag2 ? "(stale)" : "", item.LastScore, num, item);
					if (evictedNotStaleItems && ((evictionMode == EvictionMode.EvictSome && bytesReleased >= bytesToRelease) || m_resourceManager.HaveEvictedEnoughResources()))
					{
						break;
					}
				}
			}
			catch (Exception ex2)
			{
				if (ExceptionHelper.IsUnrecoverable(ex2))
				{
					throw;
				}
				ULS.SendExceptionTag(79199u, UlsInformation.CalculationServer, ex2, HelperMethods.WatsonErrorMessage, ex2);
				item.InBadState = true;
			}
		}
		if (evictionMode != EvictionMode.EvictAll && evictionMode != EvictionMode.TrimOrEvictAll && ((evictionMode == EvictionMode.EvictSome && bytesReleased < bytesToRelease) || !m_resourceManager.HaveEvictedEnoughResources()) && list != null && list.Count > 0)
		{
			ULS.SendTraceTag(79200u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "UnusedItemManager.TrimOrDispose: {0}: Not enough memory was released during trimming. Going to try eviction.", m_nameForTrace);
			TrimOrDispose(evictionMode, list, bytesToRelease, tryTrimming: false, ref evictedNotStaleItems, ref bytesReleased);
		}
	}
}
