using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal abstract class EvictableItem : MandatoryDisposeObject
{
	internal abstract class WrapperBase
	{
	}

	internal sealed class Wrapper<T> : WrapperBase, IDisposable where T : EvictableItem
	{
		private T m_t;

		private bool m_constructed;

		internal T Item
		{
			get
			{
				return m_t;
			}
			set
			{
				if (m_t != null)
				{
					RemoveBackReference();
					m_t.MarkUnused();
				}
				m_t = value;
				if (m_t != null)
				{
					m_t.MarkUsed();
					AddBackReference();
				}
			}
		}

		internal Wrapper(T t, bool useByCollection)
		{
			m_t = t;
			if (m_t != null)
			{
				if (useByCollection)
				{
					m_t.MarkUsedByCollection();
				}
				else
				{
					m_t.MarkUsed();
				}
				AddBackReference();
			}
			m_constructed = true;
		}

		internal Wrapper(T t)
			: this(t, useByCollection: false)
		{
		}

		internal Wrapper()
			: this((T)null, useByCollection: false)
		{
		}

		~Wrapper()
		{
			_ = m_constructed;
		}

		public void Dispose()
		{
			try
			{
				Item = null;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(78345u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "EvictableItem.Wrapper.Dispose: There was an exception when trying to dispose a wrapper. Error was: {0}. Item: {1}", ex, (m_t != null) ? m_t.ToString() : "");
				m_t = null;
			}
			GC.SuppressFinalize(this);
		}

		public override string ToString()
		{
			string text = "Null";
			if (Item != null)
			{
				T item = Item;
				text = item.ToString();
			}
			return "Wrapper (" + text + ")";
		}

		internal Wrapper<T> Copy()
		{
			return new Wrapper<T>(m_t);
		}

		private void AddBackReference()
		{
		}

		private void RemoveBackReference()
		{
		}
	}

	private class ParentItemEntry
	{
		private EvictableItem m_parentItem;

		private bool m_neverUpdatedWithMemorySize = true;

		internal EvictableItem ParentItem => m_parentItem;

		internal bool NeverUpdatedWithMemorySize
		{
			get
			{
				return m_neverUpdatedWithMemorySize;
			}
			set
			{
				m_neverUpdatedWithMemorySize = value;
			}
		}

		internal ParentItemEntry(EvictableItem parentItem)
		{
			m_parentItem = parentItem;
		}
	}

	private string m_quotaGroupID;

	private int m_usageCount;

	private LockInfo m_usageCountLock = new LockInfo();

	private bool m_stale;

	private bool m_disposed;

	private bool m_ready;

	private bool m_excluded;

	private bool m_private;

	private bool m_badState;

	private bool m_trimmed;

	private bool m_dontTrim;

	private string m_nameForTrace;

	private EvictableItem m_prev;

	private EvictableItem m_next;

	private IEvictableItemCollection m_collection;

	private UnusedItemManager m_unusedItemManager;

	private LinkedList<ParentItemEntry> m_parentItems = new LinkedList<ParentItemEntry>();

	private LockInfo m_parentItemsLock = new LockInfo();

	private long m_lastMemorySize;

	private long m_totalReferences;

	private TimeSpan m_elapsedCreationTime;

	private DateTime m_lastReference = DateTime.MinValue;

	private DateTime m_secondToLastReference;

	private DateTime m_creationStart;

	private LockInfo m_lastReferenceLock = new LockInfo();

	private double m_lastScore;

	private TimeStamp m_unusedTimeStamp = new TimeStamp();

	private LockInfo m_dependentEvictionItemsStatsLock = new LockInfo();

	private long m_dependentEvictionItemsMemorySize;

	private long m_dependentEvictionItemsTotalReferences;

	private TimeSpan m_dependentEvictionItemsElapsedCreationTime = new TimeSpan(0L);

	private DateTime m_dependentEvictionItemsLastReference = DateTime.Now;

	internal int UnsafeUsageCount => m_usageCount;

	internal string QuotaGroupID => m_quotaGroupID;

	internal int UsageCount
	{
		get
		{
			using (new ExcelServerLock(m_usageCountLock))
			{
				return m_usageCount;
			}
		}
	}

	internal bool Stale
	{
		get
		{
			if (!m_stale)
			{
				m_stale = IsStale();
				if (m_stale)
				{
					ULS.SendTraceTag(78281u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "EvictableItem.Stale: Item's IsStale() logic returned true. Setting stale flag. Item={0}", this);
					ForceStale();
				}
			}
			else
			{
				ULS.SendTraceTag(78282u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "EvictableItem.Stale: Item is already stale. Item={0}", this);
			}
			return m_stale;
		}
	}

	internal EvictableItem Prev
	{
		get
		{
			return m_prev;
		}
		set
		{
			m_prev = value;
		}
	}

	internal EvictableItem Next
	{
		get
		{
			return m_next;
		}
		set
		{
			m_next = value;
		}
	}

	internal bool Ready => m_ready;

	internal bool IsPrivate => m_private;

	internal bool InBadState
	{
		get
		{
			return m_badState;
		}
		set
		{
			m_badState = value;
		}
	}

	internal long TotalReferences => m_totalReferences;

	internal TimeSpan ElapsedCreationTime => m_elapsedCreationTime;

	internal DateTime LastReference => m_secondToLastReference;

	internal long LastMemorySize => m_lastMemorySize;

	internal double LastScore
	{
		get
		{
			return m_lastScore;
		}
		set
		{
			m_lastScore = value;
		}
	}

	internal bool IsInUnusedItemsCache => Prev != null;

	internal bool Disposed => m_disposed;

	internal IEvictableItemCollection Collection
	{
		get
		{
			return m_collection;
		}
		set
		{
			m_collection = value;
		}
	}

	internal bool ExcludedFromUnusedItemManager => m_excluded;

	internal TimeStamp UnusedTimeStamp => m_unusedTimeStamp;

	internal bool Trimmed
	{
		get
		{
			return m_trimmed;
		}
		set
		{
			m_trimmed = value;
		}
	}

	internal bool DontTrim
	{
		get
		{
			return m_dontTrim;
		}
		set
		{
			m_dontTrim = value;
		}
	}

	protected string NameForTrace => m_nameForTrace;

	protected bool FlaggedStale => m_stale;

	internal EvictableItem(UnusedItemManager unusedItemManager, string quotaGroupID)
	{
		m_unusedItemManager = unusedItemManager;
		m_quotaGroupID = quotaGroupID;
	}

	public override string ToString()
	{
		return GetType().Name + ": " + m_nameForTrace;
	}

	internal void AddParent(EvictableItem parent)
	{
		using (new ExcelServerLock(m_parentItemsLock))
		{
			foreach (ParentItemEntry parentItem in m_parentItems)
			{
				if (object.ReferenceEquals(parentItem.ParentItem, parent))
				{
					return;
				}
			}
			m_parentItems.AddLast(new ParentItemEntry(parent));
		}
	}

	internal void SetNameForTrace(string value)
	{
		m_nameForTrace = value;
	}

	internal void SetReady()
	{
		m_ready = true;
		if (!m_excluded && !m_private && m_unusedItemManager != null && !IsInUnusedItemsCache)
		{
			m_unusedItemManager.AddItem(this);
		}
	}

	internal void SetPrivate()
	{
		ULS.SendTraceTag(78285u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "EvictableItem.SetPrivate: setting a {0} to be private. Item={1}", GetType(), this);
		m_private = true;
		if (!string.IsNullOrEmpty(m_nameForTrace))
		{
			m_nameForTrace = "(private) " + m_nameForTrace;
		}
	}

	internal int UnsafeIncrementUsageCount()
	{
		if (!m_excluded)
		{
			if (!VerifyValidUsageCount(out var e))
			{
				throw e;
			}
			m_usageCount++;
			if (m_usageCount == 1)
			{
				ULS.SendTraceTag(78286u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "EvictableItem.UnsafeIncrementUsageCount: {0}: started being used: {1} {2} {3} {4}", GetType(), Stale ? "(stale)" : "", IsPrivate ? "(private)" : "", GetStatsForTrace(ULSTraceLevel.Verbose), this);
			}
			OnIncrementUsageCount(m_usageCount);
		}
		return m_usageCount;
	}

	internal int UnsafeDecrementUsageCount()
	{
		if (!m_excluded)
		{
			m_usageCount--;
			if (!VerifyValidUsageCount(out var e))
			{
				throw e;
			}
			if (m_usageCount == 0)
			{
				ULS.SendTraceTag(78287u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "EvictableItem.UnsafeDecrementUsageCount: {0}: stopped being used: {1} {2} {3} {4}", GetType(), Stale ? "(stale)" : "", IsPrivate ? "(private)" : "", GetStatsForTrace(ULSTraceLevel.Verbose), this);
			}
			OnDecrementUsageCount(m_usageCount);
		}
		return m_usageCount;
	}

	internal virtual void ForceStale()
	{
		ULS.SendTraceTag(78288u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "EvictableItem.ForceStale: {0}: got stale - {1}", GetType(), this);
		m_stale = true;
		if (m_collection != null)
		{
			m_collection.SyncAddStaleChild(this);
		}
	}

	internal void ExcludeFromUnusedItemCache()
	{
		m_usageCount = 1;
		m_excluded = true;
	}

	internal void UpdateReference()
	{
		if (!m_excluded)
		{
			using (new ExcelServerLock(m_lastReferenceLock))
			{
				m_totalReferences++;
				m_secondToLastReference = m_lastReference;
				m_lastReference = DateTime.Now;
			}
		}
	}

	internal void UpdateDependentEvictableItemReference(DateTime reference)
	{
		if (!m_excluded)
		{
			using (new ExcelServerLock(m_dependentEvictionItemsStatsLock))
			{
				m_dependentEvictionItemsTotalReferences++;
				m_dependentEvictionItemsLastReference = reference;
			}
		}
	}

	internal void RemoveDependentEvictableItemReference(long references)
	{
		if (!m_excluded)
		{
			using (new ExcelServerLock(m_dependentEvictionItemsStatsLock))
			{
				m_dependentEvictionItemsTotalReferences -= references;
			}
		}
	}

	internal void UpdateDependentEvictableItemMemorySize(long memorySize)
	{
		if (m_excluded)
		{
			return;
		}
		ExcelServerLock.TryEnter(m_dependentEvictionItemsStatsLock, 540000);
		try
		{
			m_dependentEvictionItemsMemorySize += memorySize;
		}
		catch (OverflowException)
		{
			m_dependentEvictionItemsMemorySize = long.MaxValue;
		}
		finally
		{
			ExcelServerLock.Exit(m_dependentEvictionItemsStatsLock);
		}
	}

	internal void UpdateDependentEvictableItemElapsedCreationTime(TimeSpan elapsedCreationTime)
	{
		if (m_excluded)
		{
			return;
		}
		ExcelServerLock.TryEnter(m_dependentEvictionItemsStatsLock, 540000);
		try
		{
			m_dependentEvictionItemsElapsedCreationTime += elapsedCreationTime;
		}
		catch (OverflowException)
		{
			m_dependentEvictionItemsElapsedCreationTime = TimeSpan.MaxValue;
		}
		finally
		{
			ExcelServerLock.Exit(m_dependentEvictionItemsStatsLock);
		}
	}

	internal string GetStatsForTrace(ULSTraceLevel ulsTraceLevel)
	{
		if (ULS.ShouldTrace(UlsInformation.CalculationServer, ulsTraceLevel))
		{
			return string.Format(CultureInfo.InvariantCulture, "s: {0}, S: {1}, ct: {2}, CT: {3}, ref: {4}, REF: {5}, lastref: {6}, LASTREF: {7}", LastMemorySize, GetAggregatedMemorySize(), ElapsedCreationTime.ToString(), GetAggregatedElapsedCreationTime().ToString(), TotalReferences, GetAggregatedTotalReferences(), LastReference, GetAggregatedLastReference());
		}
		return string.Empty;
	}

	internal virtual long GetAggregatedMemorySize()
	{
		long lastMemorySize = LastMemorySize;
		return lastMemorySize + m_dependentEvictionItemsMemorySize;
	}

	internal virtual long GetAggregatedTotalReferences()
	{
		long totalReferences = TotalReferences;
		return totalReferences + m_dependentEvictionItemsTotalReferences;
	}

	internal virtual DateTime GetAggregatedLastReference()
	{
		DateTime dateTime = LastReference;
		DateTime dependentEvictionItemsLastReference = m_dependentEvictionItemsLastReference;
		if (dateTime < dependentEvictionItemsLastReference)
		{
			dateTime = dependentEvictionItemsLastReference;
		}
		return dateTime;
	}

	internal virtual TimeSpan GetAggregatedElapsedCreationTime()
	{
		TimeSpan elapsedCreationTime = ElapsedCreationTime;
		return elapsedCreationTime + m_dependentEvictionItemsElapsedCreationTime;
	}

	internal void StartCreationTiming()
	{
		m_creationStart = DateTime.Now;
	}

	internal void EndCreationTiming()
	{
		m_elapsedCreationTime = DateTime.Now - m_creationStart;
	}

	internal bool TryTrimming(out long bytesTrimmed)
	{
		bytesTrimmed = 0L;
		object obj = null;
		bool result = false;
		if (!Trimmed && CanBeTrimmed() && UnsafeUsageCount == 0)
		{
			ExcelServerLock.TryEnter(m_usageCountLock, 540000);
			try
			{
				if (!Trimmed && CanBeTrimmed() && UnsafeUsageCount == 0)
				{
					result = true;
					try
					{
						obj = PrepareForTrimming();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(78291u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "EvictableItem.TryTrimming: PrepareForTrimming threw an exception: {0}; item: {1}", ex, this);
						Trimmed = false;
						result = false;
					}
				}
			}
			finally
			{
				ExcelServerLock.Exit(m_usageCountLock);
			}
			if (Trimmed && obj != null)
			{
				bytesTrimmed = FinishTrimming(obj);
			}
		}
		return result;
	}

	internal virtual bool CanBeTrimmed()
	{
		return false;
	}

	internal virtual object PrepareForTrimming()
	{
		ULS.SendTraceTag(78293u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "EvictableItem.PrepareForTrimming: Preparing to trim an EvictableItem: {0}", this);
		Trimmed = true;
		return null;
	}

	internal virtual long FinishTrimming(object objectToTrim)
	{
		return 0L;
	}

	protected void DumpUsageCountWrappers()
	{
	}

	protected void MarkUsedByCollection()
	{
		using (new ExcelServerLock(m_usageCountLock))
		{
			if (Stale)
			{
				ULS.SendTraceTag(78297u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "EvictableItem.MarkUsedByCollection: Item was found stale. Throwing a StalenessException. Item={0}", this);
				throw new UnusedItemManager.StalenessException();
			}
			UnsafeIncrementUsageCount();
			if (m_usageCount == 1)
			{
				NotifyStartedBeingUsed();
			}
		}
	}

	protected void MarkUsed()
	{
		using (new ExcelServerLock(m_usageCountLock))
		{
			UnsafeIncrementUsageCount();
		}
	}

	protected void MarkUnused()
	{
		bool flag = false;
		using (new ExcelServerLock(m_usageCountLock))
		{
			if (UnsafeDecrementUsageCount() == 0 && !m_disposed)
			{
				if (m_private)
				{
					ULS.SendTraceTag(78303u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "EvictableItem.MarkUnused: A private item stopped being used, disposing it: {0} {1}", GetType(), ToString());
					flag = true;
				}
				else if (!m_ready)
				{
					ULS.SendTraceTag(78304u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "EvictableItem.MarkUnused: Disposing of an item because it is not ready: {0} {1}", GetType(), ToString());
					flag = true;
				}
				if (!flag)
				{
					NotifyStartedBeingUnused();
				}
			}
		}
		if (flag)
		{
			Dispose();
		}
	}

	protected virtual bool IsStale()
	{
		return false;
	}

	protected void UpdateParentsMemorySizeOnDispose()
	{
		if (!ShouldUpdateParentEvictionStats())
		{
			return;
		}
		using (new ExcelServerLock(m_parentItemsLock))
		{
			foreach (ParentItemEntry parentItem in m_parentItems)
			{
				if (parentItem != null && !parentItem.NeverUpdatedWithMemorySize)
				{
					parentItem.ParentItem.UpdateDependentEvictableItemMemorySize(-1 * LastMemorySize);
				}
			}
		}
	}

	protected virtual bool ShouldUpdateParentEvictionStats()
	{
		return true;
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (!m_disposed && disposing && m_stale && m_collection != null)
			{
				m_collection.SyncRemoveStaleChild(this);
			}
			m_disposed = true;
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	protected virtual void OnIncrementUsageCount(int currentCount)
	{
	}

	protected virtual void OnDecrementUsageCount(int m_currentCount)
	{
	}

	protected abstract long CalculateInternalMemorySize();

	protected override void ObjectFinalized()
	{
	}

	private long UnsafeCalculateMemorySize()
	{
		long lastMemorySize = m_lastMemorySize;
		m_lastMemorySize = CalculateInternalMemorySize();
		long result = m_lastMemorySize - lastMemorySize;
		ULS.SendTraceTag(78338u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "EvictableItem.UnsafeCalculateMemorySize: OldSize:{0} NewSize:{1} Item:{2}", lastMemorySize, m_lastMemorySize, NameForTrace);
		return result;
	}

	private void NotifyStartedBeingUnused()
	{
		if (m_excluded || m_private)
		{
			return;
		}
		m_unusedTimeStamp.Stamp();
		long num = UnsafeCalculateMemorySize();
		if (num == 0 || !ShouldUpdateParentEvictionStats())
		{
			return;
		}
		using (new ExcelServerLock(m_parentItemsLock))
		{
			foreach (ParentItemEntry parentItem in m_parentItems)
			{
				parentItem.ParentItem.UpdateDependentEvictableItemMemorySize(num);
				parentItem.NeverUpdatedWithMemorySize = false;
			}
		}
	}

	private static void NotifyStartedBeingUsed()
	{
	}

	private bool VerifyValidUsageCount(out Exception e)
	{
		e = null;
		if (m_usageCount < 0)
		{
			e = new InvalidOperationException("Usage count is not valid.");
		}
		return e == null;
	}
}
