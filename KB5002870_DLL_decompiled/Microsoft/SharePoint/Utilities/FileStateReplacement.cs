using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;

namespace Microsoft.SharePoint.Utilities;

internal class FileStateReplacement : IDisposable
{
	private class WriteOnlyHostBlobStore : HostBlobStore
	{
		private class UpdateImpl : Update
		{
			private readonly WriteOnlyHostBlobStore _store;

			private readonly ulong _startBsn;

			private readonly List<Blob> _pendingBlobs;

			private readonly HashSet<ulong> _pendingDeletes;

			private readonly HashSet<ulong> _pendingCommits;

			private bool _deleteAllExistingState;

			private ulong _bsnLastAllocated;

			public UpdateImpl(WriteOnlyHostBlobStore store, StoreUpdateOptions options, IHostBlobStoreIdAllocator idAllocator)
				: base(store, options, idAllocator)
			{
				if (store.CommitResults != null)
				{
					throw new InvalidOperationException("Store has already been committed");
				}
				_store = store;
				_startBsn = _store.GetCurrentStoreBsn(base.TransactionContext);
				_bsnLastAllocated = _startBsn;
				_pendingBlobs = new List<Blob>();
				_pendingDeletes = new HashSet<ulong>();
				_pendingCommits = new HashSet<ulong>();
			}

			public override ulong GetTargetBlobSize(BlobChangeFrequency freq)
			{
				return (ulong)IntegrationUtils.GetTargetBlobSize();
			}

			protected override Blob OnPutBlob(ulong hostBlobId, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
			{
				Blob blob = new Blob(hostBlobId, base.IdAllocator.AllocateBsn(), data, changeFrequency, tag, (base.TransactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
				_pendingBlobs.Add(blob);
				return blob;
			}

			protected override void OnPutBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
			{
				Blob item = new Blob(hostBlobId, bsn, data, changeFrequency, tag, (base.TransactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
				_pendingBlobs.Add(item);
			}

			protected override void OnCommitMultiSessionUpdateBlob(ulong hostBlobId)
			{
				_pendingCommits.Add(hostBlobId);
			}

			protected override void OnDeleteBlob(ulong hostBlobId)
			{
				_pendingDeletes.Add(hostBlobId);
			}

			protected override void OnDeleteAllExistingState()
			{
				_deleteAllExistingState = true;
			}

			public override void Abort()
			{
				throw new NotImplementedException();
			}

			protected override void OnCommit()
			{
				if (_store.GetCurrentStoreBsn(base.TransactionContext) != _startBsn)
				{
					throw new InvalidOperationException("Update cannot be commited when store has changed");
				}
				HostBlobStorePullCommit.CommitResults commitResults = new HostBlobStorePullCommit.CommitResults();
				commitResults.PutBlobs = _pendingBlobs;
				commitResults.DeleteBlobs = _pendingDeletes.ToList();
				commitResults.CommitMultiSessionUpdateBlobs = _pendingCommits.ToList();
				commitResults.DeleteAllExistingState = _deleteAllExistingState;
				commitResults.IdAllocator = base.IdAllocator.CreateForkedAllocator();
				commitResults.StoreUpdateOptions = null;
				HostBlobStorePullCommit.CommitResults commitResults2 = commitResults;
				if (_store.CommitResults != null)
				{
					throw new InvalidOperationException("Store has already been committed");
				}
				_store.CommitResults = commitResults2;
			}
		}

		private readonly DirectAccessFile.FileState _fileState;

		public override ArrayGuid UniqueId => _fileState.DirectAccessFile.DocId;

		public override HostBlobStoreIds HostBlobStoreIds => new HostBlobStoreIds(_fileState.DirectAccessFile.NextBsn, _fileState.DirectAccessFile.NextBsnAllocated);

		public HostBlobStorePullCommit.CommitResults CommitResults { get; private set; }

		public WriteOnlyHostBlobStore(DirectAccessFile.FileState fileState)
		{
			_fileState = fileState;
		}

		public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
		{
			foreach (StoreQuery query in queries)
			{
				if (query is BlobQuery)
				{
					BlobQuery blobQuery = query as BlobQuery;
					blobQuery.QueriedBlob = null;
					continue;
				}
				if (query is ChangesQuery)
				{
					ChangesQuery changesQuery = query as ChangesQuery;
					changesQuery.QueriedBlobs = new List<Blob>(0);
					changesQuery.NewWaterlineBsn = 0uL;
					changesQuery.AreChangesIncomplete = false;
					continue;
				}
				if (query is BackingFileExistsQuery)
				{
					BackingFileExistsQuery backingFileExistsQuery = query as BackingFileExistsQuery;
					backingFileExistsQuery.Exists = false;
					continue;
				}
				throw new ArgumentException("Unknown query type to ExecuteQuery.");
			}
		}

		public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
		{
			if (transactionContext != TransactionContext.Normal)
			{
				return _fileState.DirectAccessFile.NextBsnAllocated;
			}
			return _fileState.DirectAccessFile.NextBsn;
		}

		public override void RefreshCoherentView()
		{
		}

		public override HostBlobStoreMetrics GetMetrics()
		{
			return null;
		}

		public override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
		{
			return new UpdateImpl(this, options, idAllocator);
		}

		public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint = null)
		{
			return new DefaultHostBlobStoreIdAllocator(transactionContext, coherencyIdState, allocatorStartingPoint);
		}

		public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
		{
			if (isNewFile)
			{
				return (ulong)IntegrationUtils.GetNewFileTargetBlobSize();
			}
			return (ulong)IntegrationUtils.GetTargetBlobSize();
		}
	}

	private readonly DirectAccessFile.FileState _fileState;

	private readonly DisposalEscrow _disposal;

	private bool _disposed;

	private WriteOnlyHostBlobStore _writeOnlyHostBlobStore;

	private CobaltFilePartition _filePartition;

	private HostBlobStorePullCommit.CommitResults _commitResults;

	private DirectAccessFile.FileUpdateProperties _fileUpdateProperties;

	private bool _committed;

	public CobaltEndpoint Endpoint
	{
		get
		{
			if (_disposed)
			{
				throw new ObjectDisposedException("FileStateReplacement");
			}
			if (_filePartition == null)
			{
				throw new InvalidOperationException("Already commited");
			}
			return _filePartition.CobaltEndpoint;
		}
	}

	public ulong CommittedLength { get; private set; }

	public FileStateReplacement(DirectAccessFile.FileState fileState)
	{
		_disposal = new DisposalEscrow();
		_fileState = fileState;
		_writeOnlyHostBlobStore = new WriteOnlyHostBlobStore(_fileState);
		_filePartition = CobaltFilePartition.Create(_disposal, new HostBlobStoreEmptyOverride(_writeOnlyHostBlobStore), newFile: true);
	}

	public void Commit(bool allowLengthChange)
	{
		if (_committed)
		{
			throw new InvalidOperationException("Already commited");
		}
		if (_filePartition != null)
		{
			bool success;
			byte[] fileHash = _filePartition.GetFileHash(out success, DataHashComputeOption.RecomputeEverything);
			_filePartition.CommitChanges();
			Bytes stream = _filePartition.GetStream(GenericFda.ContentStreamId);
			_fileUpdateProperties = new DirectAccessFile.FileUpdateProperties(stream.Length, success ? fileHash : null);
			_commitResults = _writeOnlyHostBlobStore.CommitResults;
			_writeOnlyHostBlobStore = null;
			_filePartition = null;
		}
		if (_fileUpdateProperties.FileSize != _fileState.SizeFromDb && !allowLengthChange)
		{
			throw new InvalidOperationException("Length changed");
		}
		CommittedLength = (ulong)_fileUpdateProperties.FileSize;
		_fileState.DirectAccessFile.UpdateFileBlobs(null, _fileState.DirectAccessFile.StreamSchema, _fileState.Level, _fileState.HistVersion, _fileState.Partition, _fileState.ContentVersion ?? 0, _commitResults.IdAllocator.StartingStoreBsn, _commitResults.IdAllocator.FinishingStoreBsn, _fileUpdateProperties, _commitResults.PutBlobs, _commitResults.DeleteAllExistingState, _commitResults.DeleteBlobs);
		_committed = true;
	}

	public void Dispose()
	{
		_disposed = true;
		_disposal.Dispose();
	}
}
