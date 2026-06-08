using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.Serialization;
using Cobalt.SerializationElements.LocalHostBlobStore;

namespace Cobalt;

public abstract class LocalHostBlobStoreBase<TConfig, TBlob> : HostBlobStore, IDisposable where TConfig : LocalHostBlobStoreBase<TConfig, TBlob>.Config, new() where TBlob : LocalHostBlobStoreBase<TConfig, TBlob>.LocalStoreBlob
{
	public class Config
	{
		public ulong TargetBlobSize { get; set; }

		public bool IsExceedingHostBlobTargetSizeFatal { get; set; }

		public bool EnableMultiSessionUpdates { get; set; }

		public string UsageDescription { get; set; }

		public ExternalCreateIdAllocator ExternalCreateIdAllocator { get; set; }

		public Config()
		{
			TargetBlobSize = 8192uL;
		}
	}

	public delegate IHostBlobStoreIdAllocator ExternalCreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint);

	public abstract class LocalStoreBlob : Blob, IDisposable
	{
		public abstract BackingStoreKind BackingStoreKind { get; }

		protected LocalStoreBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag, BlobCommitType commitType = BlobCommitType.CommittedBlob)
			: base(hostBlobId, bsn, data, changeFrequency, tag, commitType)
		{
		}

		public void Dispose()
		{
			Dispose(disposing: true);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				DataInternal = null;
			}
		}
	}

	protected class UpdateImpl : Update
	{
		private LocalHostBlobStoreBase<TConfig, TBlob> _hostBlobStore;

		private readonly StoreUpdateOptions _options;

		private DisposalDictionary<ulong, TBlob> _pendingBlobs;

		private HashSet<ulong> _pendingDeletes = new HashSet<ulong>();

		private readonly HashSet<ulong> _multiSessionUpdateCommits = new HashSet<ulong>();

		private bool _deleteAllExistingState;

		private readonly HostBlobStoreMetrics _metrics = new HostBlobStoreMetrics();

		public override bool IsExceedingHostBlobTargetSizeFatal
		{
			get
			{
				TConfig currentConfig = _hostBlobStore.CurrentConfig;
				return currentConfig.IsExceedingHostBlobTargetSizeFatal;
			}
		}

		public UpdateImpl(LocalHostBlobStoreBase<TConfig, TBlob> hostBlobStore, StoreUpdateOptions options, IHostBlobStoreIdAllocator idAllocator)
			: base(hostBlobStore, options, idAllocator)
		{
			options = options ?? StoreUpdateOptions.Default;
			_hostBlobStore = hostBlobStore;
			_pendingBlobs = new DisposalDictionary<ulong, TBlob>();
			_options = options;
		}

		public override ulong GetTargetBlobSize(BlobChangeFrequency freq)
		{
			TConfig currentConfig = _hostBlobStore.CurrentConfig;
			return currentConfig.TargetBlobSize;
		}

		protected override Blob OnPutBlob(ulong hostBlobId, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
		{
			checked
			{
				try
				{
					if (_hostBlobStore.Lock != null)
					{
						_hostBlobStore.Lock.EnterWriteLock();
					}
					if (_pendingBlobs.ContainsKey(hostBlobId) || _pendingDeletes.Contains(hostBlobId))
					{
						throw new ArgumentException("Specified hostBlobId is already pending update or deletion");
					}
					Stopwatch stopwatch = Stopwatch.StartNew();
					TBlob val = _hostBlobStore.AllocateBlob(hostBlobId, base.IdAllocator.AllocateBsn(), data, changeFrequency, tag, (_options.TransactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
					_pendingBlobs.Add(hostBlobId, val);
					_metrics.WrittenBlobs++;
					_metrics.WrittenBlobBytes += (ulong)data.Length;
					_metrics.TimeToWriteBlobsInMilliseconds += Convert.ToUInt64(stopwatch.ElapsedMilliseconds);
					return val;
				}
				finally
				{
					if (_hostBlobStore.Lock != null)
					{
						_hostBlobStore.Lock.ExitWriteLock();
					}
				}
			}
		}

		protected override void OnPutBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
		{
			checked
			{
				try
				{
					if (_hostBlobStore.Lock != null)
					{
						_hostBlobStore.Lock.EnterWriteLock();
					}
					if (_pendingBlobs.ContainsKey(hostBlobId) || _pendingDeletes.Contains(hostBlobId))
					{
						throw new ArgumentException("Specified hostBlobId is already pending update or deletion");
					}
					Stopwatch stopwatch = Stopwatch.StartNew();
					TBlob value = _hostBlobStore.AllocateBlob(hostBlobId, bsn, data, changeFrequency, tag, (_options.TransactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
					_pendingBlobs.Add(hostBlobId, value);
					_metrics.WrittenBlobs++;
					_metrics.WrittenBlobBytes += (ulong)data.Length;
					_metrics.TimeToWriteBlobsInMilliseconds += Convert.ToUInt64(stopwatch.ElapsedMilliseconds);
				}
				finally
				{
					if (_hostBlobStore.Lock != null)
					{
						_hostBlobStore.Lock.ExitWriteLock();
					}
				}
			}
		}

		protected override void OnCommitMultiSessionUpdateBlob(ulong hostBlobId)
		{
			_multiSessionUpdateCommits.Add(hostBlobId);
		}

		protected override void OnDeleteBlob(ulong hostBlobId)
		{
			if (_pendingBlobs.ContainsKey(hostBlobId) || _pendingDeletes.Contains(hostBlobId))
			{
				throw new ArgumentException("Specified hostBlobId is already pending update or deletion");
			}
			_pendingDeletes.Add(hostBlobId);
			checked
			{
				_metrics.DeletedBlobs++;
			}
		}

		protected override void OnDeleteAllExistingState()
		{
			_deleteAllExistingState = true;
		}

		protected override void OnCommit()
		{
			if (_hostBlobStore == null)
			{
				throw new InvalidOperationException("Update has already been committed or aborted");
			}
			checked
			{
				_metrics.Roundtrips++;
				_metrics.Updates++;
				_hostBlobStore.CommitUpdate(base.IdAllocator, _deleteAllExistingState, _pendingDeletes, _multiSessionUpdateCommits, _pendingBlobs, _options.TransactionContext, _metrics);
				Zombie();
			}
		}

		public override void Abort()
		{
			Zombie();
		}

		private void Zombie()
		{
			_hostBlobStore = null;
			if (_pendingBlobs != null)
			{
				_pendingBlobs.Dispose();
			}
			_pendingBlobs = null;
			_pendingDeletes = null;
		}
	}

	private static readonly Guid BsnExtremeAllocationKillSwitch = new Guid("{240BB601-FF56-4AC8-A696-5DF198E66BF1}");

	protected readonly ReaderWriterLockSlim Lock;

	private HostBlobStoreIds _hostBlobStoreIds;

	private readonly ArrayGuid _uniqueId;

	private readonly HostBlobStoreMetrics _metrics = new HostBlobStoreMetrics();

	public TConfig CurrentConfig { get; private set; }

	public override ArrayGuid UniqueId => _uniqueId;

	public override HostBlobStoreReader Reader
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SupportedQueriesFlags SupportedQueries => SupportedQueriesFlags.BlobQuery | SupportedQueriesFlags.ChangesQuery | SupportedQueriesFlags.ExpectedAccessQuery | SupportedQueriesFlags.ApproxStoreSize;

	public override HostBlobStoreIds HostBlobStoreIds => _hostBlobStoreIds;

	public override bool MultiSessionUpdatesSupported
	{
		get
		{
			TConfig currentConfig = CurrentConfig;
			return currentConfig.EnableMultiSessionUpdates;
		}
	}

	public long StoreSize
	{
		get
		{
			try
			{
				if (Lock != null)
				{
					Lock.EnterReadLock();
				}
				return Blobs.Aggregate(0L, delegate(long acc, KeyValuePair<ulong, TBlob> x)
				{
					TBlob value = x.Value;
					return checked(acc + value.Data.Length);
				});
			}
			finally
			{
				if (Lock != null)
				{
					Lock.ExitReadLock();
				}
			}
		}
	}

	public bool HasMultiSessionState
	{
		get
		{
			try
			{
				if (Lock != null)
				{
					Lock.EnterReadLock();
				}
				return Blobs.Any(delegate(KeyValuePair<ulong, TBlob> x)
				{
					TBlob value = x.Value;
					return value.CommitType == BlobCommitType.MultiSessionUpdateBlob;
				});
			}
			finally
			{
				if (Lock != null)
				{
					Lock.ExitReadLock();
				}
			}
		}
	}

	protected abstract IDictionary<ulong, TBlob> Blobs { get; }

	public event EventHandler TransactionCommitted;

	protected LocalHostBlobStoreBase(TConfig config = null, bool synchronize = false, HostBlobStoreIds hostBlobStoreIds = null)
	{
		_hostBlobStoreIds = hostBlobStoreIds ?? new HostBlobStoreIds(0uL);
		config = config ?? new TConfig();
		_uniqueId = ArrayGuid.NewGuid();
		Lock = (synchronize ? new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion) : null);
		CurrentConfig = config;
	}

	protected LocalHostBlobStoreBase(LocalHostBlobStoreBase<TConfig, TBlob> copyFrom, bool synchronize = false)
	{
		try
		{
			if (copyFrom.Lock != null)
			{
				copyFrom.Lock.EnterReadLock();
			}
			Lock = (synchronize ? new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion) : null);
			_hostBlobStoreIds = copyFrom._hostBlobStoreIds;
			CurrentConfig = copyFrom.CurrentConfig;
			_uniqueId = copyFrom._uniqueId;
		}
		finally
		{
			if (copyFrom.Lock != null)
			{
				copyFrom.Lock.ExitReadLock();
			}
		}
	}

	protected virtual void OnTransactionCommitted(EventArgs e)
	{
		this.TransactionCommitted?.Invoke(this, e);
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		object[] array = new object[2];
		TConfig currentConfig = CurrentConfig;
		array[0] = currentConfig.UsageDescription;
		array[1] = queries.Count().ToString(CultureInfo.InvariantCulture);
		checked
		{
			using (new LogScope(ComponentId.LocalHostBlobStore, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "LocalHostBlobStore({0}).ExecuteQuery: Executing {1} queries.", array))
			{
				try
				{
					if (Lock != null)
					{
						Lock.EnterReadLock();
					}
					_metrics.Roundtrips++;
					_metrics.Queries++;
					foreach (StoreQuery query in queries)
					{
						if (query is BlobQuery)
						{
							BlobQuery blobQuery = query as BlobQuery;
							LocalStoreBlob blob = GetBlob(blobQuery.HostBlobId, blobQuery.IncludeMultiSessionUpdateHostBlobs);
							if (blob == null)
							{
								_metrics.ReadBlobsNotFound++;
							}
							if (blob != null)
							{
								blobQuery.QueriedBlob = blob;
								_metrics.ReadBlobsFound++;
								_metrics.ReadBlobBytes += (ulong)blob.Data.Length;
							}
						}
						else if (query is ChangesQuery)
						{
							ChangesQuery changesQuery = query as ChangesQuery;
							List<LocalStoreBlob> list = new List<LocalStoreBlob>();
							bool flag = changesQuery.StrictQuota;
							ulong num = unchecked((ulong)(((long?)changesQuery.BlobBytesQuota) ?? (-1L)));
							changesQuery.AreChangesIncomplete = false;
							changesQuery.NewWaterlineBsn = changesQuery.WaterlineBsn;
							List<LocalStoreBlob> list2 = new List<LocalStoreBlob>(GetBlobs(changesQuery.IncludeMultiSessionUpdateHostBlobs));
							list2.Sort((LocalStoreBlob localStoreBlob, LocalStoreBlob localStoreBlob2) => localStoreBlob.Bsn.CompareTo(localStoreBlob2.Bsn));
							foreach (LocalStoreBlob item in list2)
							{
								if (!changesQuery.ExcludeFilter.ShouldExcludeBlobWithTag(item.Tag) && item.Bsn > changesQuery.WaterlineBsn)
								{
									if (flag && num < (ulong)item.Data.Length)
									{
										changesQuery.AreChangesIncomplete = true;
										break;
									}
									list.Add(item);
									changesQuery.NewWaterlineBsn = item.Bsn;
									flag = true;
									num = Utils.SubtractMinZero(num, (ulong)item.Data.Length);
									_metrics.ChangeQueriedBlobs++;
									_metrics.ChangeQueriedBlobBytes += (ulong)item.Data.Length;
								}
							}
							if (!KillSwitch.IsActive(BsnExtremeAllocationKillSwitch, "4/11/2018", "BsnExtremeAllocationKillSwitch"))
							{
								list.Sort((LocalStoreBlob x, LocalStoreBlob y) => x.Bsn.CompareTo(y.Bsn));
							}
							else
							{
								list.Sort((LocalStoreBlob x, LocalStoreBlob y) => (int)x.Bsn - (int)y.Bsn);
							}
							changesQuery.QueriedBlobs = list.Cast<Blob>().ToArray();
						}
						else if (query is ExpectedAccessQuery)
						{
							ExpectedAccessQuery expectedAccessQuery = (ExpectedAccessQuery)query;
							expectedAccessQuery.ExpectedAccess = ExpectedStoreAccess.FullAccess;
						}
						else
						{
							if (!(query is ApproxStoreSizeQuery))
							{
								throw new ArgumentException("Unknown query type to ExecuteQuery.");
							}
							ApproxStoreSizeQuery approxStoreSizeQuery = (ApproxStoreSizeQuery)query;
							approxStoreSizeQuery.ApproxSize = GetTotalStoreSize(includeMultiSessionUpdateHostBlobs: false);
						}
					}
				}
				finally
				{
					_metrics.TimeToReadBlobsInMilliseconds += Convert.ToUInt64(LogScope.Current.ElapsedMsecTimeInScope);
					if (Lock != null)
					{
						Lock.ExitReadLock();
					}
				}
			}
		}
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
	{
		return new UpdateImpl(this, options, idAllocator);
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint)
	{
		TConfig currentConfig = CurrentConfig;
		if (currentConfig.ExternalCreateIdAllocator == null)
		{
			return base.CreateIdAllocator(transactionContext, coherencyIdState, allocatorStartingPoint);
		}
		TConfig currentConfig2 = CurrentConfig;
		return currentConfig2.ExternalCreateIdAllocator(transactionContext, coherencyIdState, allocatorStartingPoint);
	}

	public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
	{
		TConfig currentConfig = CurrentConfig;
		return currentConfig.TargetBlobSize;
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		return _metrics;
	}

	public Atom SerializeStoreDump()
	{
		checked
		{
			try
			{
				if (Lock != null)
				{
					Lock.EnterReadLock();
				}
				AtomBuilder atomBuilder = new AtomBuilder();
				BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
				SerializedHostStoreElement serializedHostStoreElement = new SerializedHostStoreElement();
				serializedHostStoreElement.NextBlobId = _hostBlobStoreIds.StoreBsn + 1;
				serializedHostStoreElement.NextBsnAllocator = _hostBlobStoreIds.StoreBsn + 1;
				serializedHostStoreElement.CurrentStoreBsn = _hostBlobStoreIds.StoreBsn;
				SerializedHostStoreElement element = serializedHostStoreElement;
				binarySerializationWriter.WriteStart(element, 1);
				foreach (LocalStoreBlob blob in GetBlobs(includeMultiSessionUpdateHostBlobs: false))
				{
					binarySerializationWriter.Write(new SerializedHostBlobElementCustomTagFormat
					{
						HostBlobId = blob.HostBlobId,
						Bsn = blob.Bsn,
						Data = blob.Data,
						ChangeFrequency = blob.ChangeFrequency,
						Tag = BlobTagToUInt64(blob.Tag)
					});
				}
				binarySerializationWriter.WriteEnd(element);
				binarySerializationWriter.Flush();
				return atomBuilder.FinishBuild();
			}
			finally
			{
				if (Lock != null)
				{
					Lock.ExitReadLock();
				}
			}
		}
	}

	public void UpdateWithBackupStoreUpdates(TeeHostBlobStore.BackupStoreUpdates backupUpdate)
	{
		try
		{
			if (Lock != null)
			{
				Lock.EnterWriteLock();
			}
			IHostBlobStoreIdAllocator hostBlobStoreIdAllocator = CreateIdAllocator();
			DisposalDictionary<ulong, TBlob> disposalDictionary = new DisposalDictionary<ulong, TBlob>();
			GetCurrentStoreBsn(TransactionContext.Normal);
			foreach (Blob pendingBlob in backupUpdate.PendingBlobs)
			{
				TBlob value = AllocateBlob(pendingBlob.HostBlobId, pendingBlob.Bsn, pendingBlob.Data, pendingBlob.ChangeFrequency, pendingBlob.Tag, BlobCommitType.CommittedBlob);
				disposalDictionary.Add(pendingBlob.HostBlobId, value);
				hostBlobStoreIdAllocator.EnsureUpToBsn(pendingBlob.Bsn);
				hostBlobStoreIdAllocator.EnsureUpToHostBlobId(pendingBlob.HostBlobId);
			}
			CommitUpdate(hostBlobStoreIdAllocator, backupUpdate.PendingDeleteAllExistingState, backupUpdate.PendingDeletes, new HashSet<ulong>(), disposalDictionary, TransactionContext.Normal, new HostBlobStoreMetrics());
		}
		finally
		{
			if (Lock != null)
			{
				Lock.EnterWriteLock();
			}
		}
	}

	protected void CommitUpdate(IHostBlobStoreIdAllocator idAllocator, bool deleteAllExistingState, ISet<ulong> deletes, ISet<ulong> multiSessionUpdateCommits, DisposalDictionary<ulong, TBlob> blobUpdates, TransactionContext transactionContext, HostBlobStoreMetrics metrics)
	{
		try
		{
			if (Lock != null)
			{
				Lock.EnterWriteLock();
			}
			if (GetCurrentStoreBsn(transactionContext) != idAllocator.StartingStoreBsn)
			{
				throw new ErrorExceptionTag(23659744u, ErrorValue.StoreBusyRetryLater);
			}
			IEnumerable<ulong> deletes2 = deletes;
			if (transactionContext != TransactionContext.MultiSession)
			{
				deletes2 = deletes.Concat((from b in Blobs.Values
					where b.CommitType != BlobCommitType.CommittedBlob && !multiSessionUpdateCommits.Contains(b.HostBlobId)
					select b.HostBlobId).ToArray());
			}
			CommitBlobStoreCore(deleteAllExistingState, deletes2, multiSessionUpdateCommits, blobUpdates);
			_hostBlobStoreIds = _hostBlobStoreIds.Commit(idAllocator, transactionContext);
			_metrics.AddFrom(metrics);
		}
		finally
		{
			if (Lock != null)
			{
				Lock.ExitWriteLock();
			}
		}
		OnTransactionCommitted(EventArgs.Empty);
	}

	public IEnumerable<LocalStoreBlob> GetBlobs(bool includeMultiSessionUpdateHostBlobs)
	{
		try
		{
			if (Lock != null)
			{
				Lock.EnterReadLock();
			}
			if (!includeMultiSessionUpdateHostBlobs)
			{
				return Blobs.Values.Where((TBlob b) => b.CommitType == BlobCommitType.CommittedBlob).ToList();
			}
			return Blobs.Values.ToArray();
		}
		finally
		{
			if (Lock != null)
			{
				Lock.ExitReadLock();
			}
		}
	}

	public LocalStoreBlob GetBlob(ulong hostBlobId, bool includeMultiSessionUpdateHostBlobs)
	{
		try
		{
			if (Lock != null)
			{
				Lock.EnterReadLock();
			}
			if (!Blobs.TryGetValue(hostBlobId, out var value))
			{
				return null;
			}
			return (includeMultiSessionUpdateHostBlobs || (value != null && value.CommitType == BlobCommitType.CommittedBlob)) ? value : null;
		}
		finally
		{
			if (Lock != null)
			{
				Lock.ExitReadLock();
			}
		}
	}

	public long GetTotalStoreSize(bool includeMultiSessionUpdateHostBlobs)
	{
		try
		{
			if (Lock != null)
			{
				Lock.EnterReadLock();
			}
			return Blobs.Aggregate(0L, delegate(long acc, KeyValuePair<ulong, TBlob> blob)
			{
				TBlob value = blob.Value;
				long num;
				if (value.CommitType != BlobCommitType.CommittedBlob && !includeMultiSessionUpdateHostBlobs)
				{
					num = 0L;
				}
				else
				{
					TBlob value2 = blob.Value;
					num = value2.Data.Length;
				}
				return checked(acc + num);
			});
		}
		finally
		{
			if (Lock != null)
			{
				Lock.ExitReadLock();
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	private static ulong BlobTagToUInt64(BlobTag blobTag)
	{
		return blobTag switch
		{
			BlobTag.General => 0uL, 
			BlobTag.HashedData => 2uL, 
			BlobTag.LeafOrOdbData => 1uL, 
			BlobTag.HashedData | BlobTag.LeafOrOdbData => 4uL, 
			_ => throw new NotSupportedException(), 
		};
	}

	protected static BlobTag UInt64ToBlobTag(ulong blobTag)
	{
		if ((long)blobTag <= 5L && (long)blobTag >= 0L)
		{
			switch (blobTag)
			{
			case 0uL:
			case 3uL:
			case 5uL:
				return BlobTag.General;
			case 2uL:
				return BlobTag.HashedData;
			case 1uL:
				return BlobTag.LeafOrOdbData;
			case 4uL:
				return BlobTag.HashedData | BlobTag.LeafOrOdbData;
			}
		}
		throw new ErrorExceptionTag(23659745u, ErrorValue.InvalidSerialization);
	}

	public LocalHostBlobStoreMetrics GetLocalHostBlobStoreMetrics()
	{
		checked
		{
			try
			{
				if (Lock != null)
				{
					Lock.EnterReadLock();
				}
				LocalHostBlobStoreMetrics localHostBlobStoreMetrics = new LocalHostBlobStoreMetrics();
				foreach (TBlob item in Blobs.Values.Where((TBlob x) => x.Data != null))
				{
					TBlob current = item;
					localHostBlobStoreMetrics.NumberOfBlobs++;
					localHostBlobStoreMetrics.TotalSize += current.Data.Length;
					if (current.BackingStoreKind == BackingStoreKind.Disk)
					{
						localHostBlobStoreMetrics.TotalSizeOfBlobsOnDisk += current.Data.Length;
						localHostBlobStoreMetrics.NumberOfBlobsOnDisk++;
					}
					else
					{
						localHostBlobStoreMetrics.TotalSizeOfBlobsInMemory += current.Data.Length;
						localHostBlobStoreMetrics.NumberOfBlobsInMemory++;
					}
					if ((current.Tag & BlobTag.LeafOrOdbData) == BlobTag.LeafOrOdbData)
					{
						localHostBlobStoreMetrics.TotalSizeOfOdbBlobs += current.Data.Length;
						localHostBlobStoreMetrics.NumberOfOdbBlobs++;
					}
					if (current.CommitType == BlobCommitType.MultiSessionUpdateBlob)
					{
						localHostBlobStoreMetrics.SizeOfMultiSessionBlobs += current.Data.Length;
						localHostBlobStoreMetrics.NumberOfMultiSessionBlobs++;
					}
				}
				return localHostBlobStoreMetrics;
			}
			finally
			{
				if (Lock != null)
				{
					Lock.ExitReadLock();
				}
			}
		}
	}

	protected abstract TBlob AllocateBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag, BlobCommitType commitType);

	protected abstract void CommitBlobStoreCore(bool deleteAllExistingState, IEnumerable<ulong> deletes, IEnumerable<ulong> multiSessionUpdateCommits, DisposalDictionary<ulong, TBlob> blobUpdates);

	protected void CommitIdAllocation(IHostBlobStoreIdAllocator idAllocator, TransactionContext transactionContext)
	{
		_hostBlobStoreIds = _hostBlobStoreIds.Commit(idAllocator, transactionContext);
	}
}
