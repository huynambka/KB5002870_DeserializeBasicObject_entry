using System;
using System.Collections.Generic;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.SerializationElements.LocalHostBlobStore;

namespace Cobalt;

public class LocalHostBlobStore : LocalHostBlobStoreBase<LocalHostBlobStore.Config, LocalHostBlobStore.LocalStoreBlobImpl>
{
	public new class Config : LocalHostBlobStoreBase<Config, LocalStoreBlobImpl>.Config
	{
		public long InitialMemoryBudgetInBytes { get; set; }

		public bool AlwaysStoreLeafOrOdbBlobsToDisk { get; set; }

		public bool DisposeFileAtomData { get; set; }

		public bool TryDeleteFolderWhenDisposed { get; set; }

		public Config()
		{
			InitialMemoryBudgetInBytes = 12582912L;
		}
	}

	public class LocalStoreBlobImpl : LocalStoreBlob
	{
		[NonSerialized]
		private AtomAllocator.AllocatorAtom _atom;

		public override BackingStoreKind BackingStoreKind
		{
			get
			{
				if (_atom == null)
				{
					return BackingStoreKind.Memory;
				}
				return _atom.Kind;
			}
		}

		public static LocalStoreBlobImpl Create(AtomAllocator atomAllocator, bool alwaysStoreLeafOrOdbBlobsToDisk, ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag, BlobCommitType commitType = BlobCommitType.CommittedBlob)
		{
			BackingStoreKind? forceBackingStoreKind = null;
			if (alwaysStoreLeafOrOdbBlobsToDisk && (tag & BlobTag.LeafOrOdbData) == BlobTag.LeafOrOdbData)
			{
				forceBackingStoreKind = BackingStoreKind.Disk;
			}
			return new LocalStoreBlobImpl(hostBlobId, bsn, atomAllocator.Allocate(data, forceBackingStoreKind), changeFrequency, tag, commitType);
		}

		public LocalStoreBlobImpl(ulong hostBlobId, ulong bsn, AtomAllocator.AllocatorAtom data, BlobChangeFrequency changeFrequency, BlobTag tag, BlobCommitType commitType)
			: base(hostBlobId, bsn, (Atom)data, changeFrequency, tag, commitType)
		{
			_atom = data;
		}

		public LocalStoreBlobImpl CommittedFromMultiSession()
		{
			if (base.CommitType != BlobCommitType.MultiSessionUpdateBlob)
			{
				throw new InvalidOperationException();
			}
			AtomAllocator.AllocatorAtom atom = _atom;
			_atom = null;
			return new LocalStoreBlobImpl(base.HostBlobId, base.Bsn, atom, base.ChangeFrequency, base.Tag, BlobCommitType.CommittedBlob);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (_atom != null)
				{
					_atom.Dispose();
				}
				_atom = null;
			}
			base.Dispose(disposing);
		}
	}

	public const long DefaultMemoryBudgetInBytes = 12582912L;

	private AtomAllocator _atomAllocator;

	private DisposalDictionary<ulong, LocalStoreBlobImpl> _blobs;

	public long MemoryBudgetInBytes
	{
		get
		{
			return _atomAllocator.MemoryBudgetInBytes;
		}
		set
		{
			_atomAllocator.MemoryBudgetInBytes = value;
		}
	}

	protected override IDictionary<ulong, LocalStoreBlobImpl> Blobs => _blobs;

	public LocalHostBlobStore(Config config = null, FilePath dirPathForFileBackedBlobs = null, bool synchronize = false, HostBlobStoreIds hostBlobStoreIds = null)
		: base(config, synchronize, hostBlobStoreIds)
	{
		_atomAllocator = new AtomAllocator(base.CurrentConfig.InitialMemoryBudgetInBytes, 0L, 0L, dirPathForFileBackedBlobs ?? HostServices.Current.FolderForTemporaryBufferAllocations, dirPathForFileBackedBlobs != null && base.CurrentConfig.TryDeleteFolderWhenDisposed && base.CurrentConfig.DisposeFileAtomData, (dirPathForFileBackedBlobs == null) ? new CreateFileStream(HostServices.Current.CreateFileStreamForTemporaryBufferAllocation) : null);
		_blobs = new DisposalDictionary<ulong, LocalStoreBlobImpl>(base.CurrentConfig.DisposeFileAtomData);
	}

	public static LocalHostBlobStore CreateFromSerializedState(Atom serializedBlob, Config config, FilePath dirPathForFileBackedBlobs = null, bool synchronize = false)
	{
		SerializedHostStoreElement serializedHostStoreElement = SerializedHostStoreElement.Read(serializedBlob, 0uL);
		LocalHostBlobStore localHostBlobStore = new LocalHostBlobStore(config, dirPathForFileBackedBlobs, synchronize);
		IHostBlobStoreIdAllocator hostBlobStoreIdAllocator = localHostBlobStore.CreateIdAllocator();
		hostBlobStoreIdAllocator.EnsureUpToBsn(serializedHostStoreElement.CurrentStoreBsn);
		hostBlobStoreIdAllocator.EnsureUpToHostBlobId(checked(serializedHostStoreElement.NextBlobId - 1));
		DisposalDictionary<ulong, LocalStoreBlobImpl> disposalDictionary = new DisposalDictionary<ulong, LocalStoreBlobImpl>();
		foreach (SerializedHostBlobElementCustomTagFormat item in serializedHostStoreElement.GetChildrenOfType<SerializedHostBlobElementCustomTagFormat>())
		{
			disposalDictionary.Add(item.HostBlobId, localHostBlobStore.AllocateBlob(item.HostBlobId, item.Bsn, item.Data, item.ChangeFrequency, LocalHostBlobStoreBase<Config, LocalStoreBlobImpl>.UInt64ToBlobTag(item.Tag), BlobCommitType.CommittedBlob));
			hostBlobStoreIdAllocator.EnsureUpToBsn(item.Bsn);
			hostBlobStoreIdAllocator.EnsureUpToHostBlobId(item.HostBlobId);
		}
		HashSet<ulong> hashSet = new HashSet<ulong>();
		localHostBlobStore.CommitUpdate(hostBlobStoreIdAllocator, deleteAllExistingState: true, hashSet, hashSet, disposalDictionary, TransactionContext.Normal, null);
		return localHostBlobStore;
	}

	public static LocalHostBlobStore CreateFromDeepStoreCopy(HostBlobStore source, Config config, FilePath dirPathForFileBackedBlobs = null, bool synchronize = false)
	{
		LocalHostBlobStore localHostBlobStore = new LocalHostBlobStore(config, dirPathForFileBackedBlobs, synchronize);
		ulong waterlineBsn = 0uL;
		ChangesQuery changesQuery2;
		do
		{
			ChangesQuery changesQuery = new ChangesQuery();
			changesQuery.WaterlineBsn = waterlineBsn;
			changesQuery.BlobBytesQuota = 8388608uL;
			changesQuery2 = changesQuery;
			source.ExecuteQuery(changesQuery2);
			DisposalDictionary<ulong, LocalStoreBlobImpl> disposalDictionary = new DisposalDictionary<ulong, LocalStoreBlobImpl>();
			IHostBlobStoreIdAllocator hostBlobStoreIdAllocator = localHostBlobStore.CreateIdAllocator();
			foreach (Blob queriedBlob in changesQuery2.QueriedBlobs)
			{
				disposalDictionary.Add(queriedBlob.HostBlobId, localHostBlobStore.AllocateBlob(queriedBlob.HostBlobId, queriedBlob.Bsn, queriedBlob.Data, queriedBlob.ChangeFrequency, queriedBlob.Tag, queriedBlob.CommitType));
				hostBlobStoreIdAllocator.EnsureUpToBsn(queriedBlob.Bsn);
				hostBlobStoreIdAllocator.EnsureUpToHostBlobId(queriedBlob.HostBlobId);
			}
			if (!changesQuery2.AreChangesIncomplete)
			{
				hostBlobStoreIdAllocator.EnsureUpToBsn(changesQuery2.NewWaterlineBsn);
			}
			HashSet<ulong> hashSet = new HashSet<ulong>();
			localHostBlobStore.CommitUpdate(hostBlobStoreIdAllocator, deleteAllExistingState: false, hashSet, hashSet, disposalDictionary, TransactionContext.Normal, null);
			waterlineBsn = changesQuery2.NewWaterlineBsn;
		}
		while (changesQuery2.AreChangesIncomplete);
		return localHostBlobStore;
	}

	public LocalHostBlobStore(LocalHostBlobStore copyFrom, bool synchronize = false)
		: base((LocalHostBlobStoreBase<Config, LocalStoreBlobImpl>)copyFrom, synchronize)
	{
		if (copyFrom.CurrentConfig.DisposeFileAtomData)
		{
			throw new InvalidOperationException("copyFrom is configured with Config.DisposeFileAtomData which is not supported for copying");
		}
		try
		{
			if (copyFrom.Lock != null)
			{
				copyFrom.Lock.EnterReadLock();
			}
			_blobs = new DisposalDictionary<ulong, LocalStoreBlobImpl>(enableDispose: false);
			_blobs.CopyMergeFrom(copyFrom._blobs);
			_atomAllocator = copyFrom._atomAllocator;
		}
		finally
		{
			if (copyFrom.Lock != null)
			{
				copyFrom.Lock.ExitReadLock();
			}
		}
	}

	protected override LocalStoreBlobImpl AllocateBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag, BlobCommitType commitType)
	{
		return LocalStoreBlobImpl.Create(_atomAllocator, base.CurrentConfig.AlwaysStoreLeafOrOdbBlobsToDisk, hostBlobId, bsn, data, changeFrequency, tag, commitType);
	}

	protected override void CommitBlobStoreCore(bool deleteAllExistingState, IEnumerable<ulong> deletes, IEnumerable<ulong> multiSessionUpdateCommits, DisposalDictionary<ulong, LocalStoreBlobImpl> blobUpdates)
	{
		if (deleteAllExistingState)
		{
			_blobs.Clear();
		}
		foreach (ulong delete in deletes)
		{
			_blobs.Remove(delete);
		}
		foreach (ulong multiSessionUpdateCommit in multiSessionUpdateCommits)
		{
			if (!_blobs.TryGetValue(multiSessionUpdateCommit, out var value))
			{
				throw new InvalidOperationException();
			}
			_blobs[multiSessionUpdateCommit] = value.CommittedFromMultiSession();
		}
		_blobs.MoveFrom(blobUpdates);
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposing || _blobs == null)
		{
			return;
		}
		try
		{
			if (Lock != null)
			{
				Lock.EnterReadLock();
			}
			_blobs.Dispose();
			_blobs = null;
			_atomAllocator.Dispose();
			_atomAllocator = null;
		}
		finally
		{
			if (Lock != null)
			{
				Lock.ExitWriteLock();
			}
		}
	}
}
