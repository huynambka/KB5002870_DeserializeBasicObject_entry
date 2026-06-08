using System;
using System.Collections.Generic;
using System.Threading;
using Cobalt.AllMetrics;

namespace Cobalt.Base;

public abstract class InternTable<TKey, TValue> where TKey : class where TValue : class
{
	public class BasicInternTable : InternTable<TKey, TValue>
	{
		private ulong _tableHitCount;

		private ulong _tableMissCount;

		private readonly bool _isCollectingMetrics;

		public override ReferenceGuidHashTableMetrics Metrics
		{
			get
			{
				if (!IsCollectingMetrics)
				{
					return null;
				}
				ReferenceGuidHashTableMetrics referenceGuidHashTableMetrics = new ReferenceGuidHashTableMetrics();
				referenceGuidHashTableMetrics.MaxEntryCount = checked((ulong)Dictionary.Count);
				referenceGuidHashTableMetrics.TableHitCount = _tableHitCount;
				referenceGuidHashTableMetrics.TableMissCount = _tableMissCount;
				return referenceGuidHashTableMetrics;
			}
		}

		public override bool IsCollectingMetrics => _isCollectingMetrics;

		protected Dictionary<TKey, TValue> Dictionary { get; set; }

		protected IEqualityComparer<TKey> Comparer { get; private set; }

		public BasicInternTable(IEqualityComparer<TKey> comparer, bool collectMetrics = false)
		{
			_isCollectingMetrics = collectMetrics;
			Dictionary = new Dictionary<TKey, TValue>(comparer);
			Comparer = comparer;
		}

		public override TValue TryGet(TKey key)
		{
			Dictionary.TryGetValue(key, out var value);
			return value;
		}

		public override TValue Add(TKey key, TValue value)
		{
			TValue val = TryGet(key);
			checked
			{
				if (val != null)
				{
					if (IsCollectingMetrics)
					{
						_tableHitCount++;
					}
					return val;
				}
				OnBeforeAddNew();
				Dictionary.Add(key, value);
				if (IsCollectingMetrics)
				{
					_tableMissCount++;
				}
				return value;
			}
		}

		protected virtual void OnBeforeAddNew()
		{
		}
	}

	public class MaxSizeInternTable : BasicInternTable
	{
		private readonly int _maxCountOfEntries;

		private ulong _maxEntryCount;

		private ulong _tableRotationCount;

		public override ReferenceGuidHashTableMetrics Metrics
		{
			get
			{
				ReferenceGuidHashTableMetrics metrics = base.Metrics;
				if (metrics == null)
				{
					return null;
				}
				metrics.MaxEntryCount = Math.Max(_maxEntryCount, checked((ulong)base.Dictionary.Count));
				metrics.RotationCount = _tableRotationCount;
				return metrics;
			}
		}

		public MaxSizeInternTable(int maxCountOfEntries, IEqualityComparer<TKey> comparer, bool collectMetrics = false)
			: base(comparer, collectMetrics)
		{
			_maxCountOfEntries = maxCountOfEntries;
		}

		protected override void OnBeforeAddNew()
		{
			checked
			{
				if (base.Dictionary.Count >= _maxCountOfEntries)
				{
					_tableRotationCount++;
					if ((ulong)base.Dictionary.Count > _maxEntryCount)
					{
						_maxEntryCount = (ulong)base.Dictionary.Count;
					}
					base.Dictionary = new Dictionary<TKey, TValue>(base.Comparer);
				}
			}
		}
	}

	public sealed class SynchronizedInternTable : InternTable<TKey, TValue>
	{
		private readonly InternTable<TKey, TValue> _table;

		private readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);

		private long _tableHitOutsideOfWriteLockCount;

		public override ReferenceGuidHashTableMetrics Metrics
		{
			get
			{
				checked
				{
					try
					{
						_lock.EnterReadLock();
						ReferenceGuidHashTableMetrics metrics = _table.Metrics;
						if (metrics == null)
						{
							return null;
						}
						metrics.TableHitCount += (ulong)_tableHitOutsideOfWriteLockCount;
						return metrics;
					}
					finally
					{
						_lock.ExitReadLock();
					}
				}
			}
		}

		public override bool IsCollectingMetrics => _table.IsCollectingMetrics;

		public SynchronizedInternTable(InternTable<TKey, TValue> table)
		{
			if (table is SynchronizedInternTable)
			{
				throw new ArgumentException("Attempting to create a SynchronizedInternTable over top of an existing one. This can easily lead to deadlocks, and is unlikely the desired behavior.", "table");
			}
			_table = table;
		}

		public override TValue TryGet(TKey key)
		{
			try
			{
				_lock.EnterReadLock();
				return _table.TryGet(key);
			}
			finally
			{
				_lock.ExitReadLock();
			}
		}

		public override TValue Add(TKey key, TValue value)
		{
			TValue val = TryGet(key);
			if (val != null)
			{
				if (IsCollectingMetrics)
				{
					Interlocked.Increment(ref _tableHitOutsideOfWriteLockCount);
				}
				return val;
			}
			try
			{
				_lock.EnterWriteLock();
				return _table.Add(key, value);
			}
			finally
			{
				_lock.ExitWriteLock();
			}
		}
	}

	public abstract ReferenceGuidHashTableMetrics Metrics { get; }

	public abstract bool IsCollectingMetrics { get; }

	public static InternTable<TKey, TValue> Create(bool synchronize, int maxNumberOfEntries = 0, IEqualityComparer<TKey> comparer = null, bool collectMetrics = false)
	{
		if (maxNumberOfEntries < 0)
		{
			throw new ArgumentOutOfRangeException("maxNumberOfEntries", "The maximum number of entries must be nonnegative.");
		}
		InternTable<TKey, TValue> internTable = ((maxNumberOfEntries == 0) ? new BasicInternTable(comparer, collectMetrics) : new MaxSizeInternTable(maxNumberOfEntries, comparer, collectMetrics));
		if (!synchronize)
		{
			return internTable;
		}
		return new SynchronizedInternTable(internTable);
	}

	public abstract TValue TryGet(TKey key);

	public abstract TValue Add(TKey key, TValue value);
}
